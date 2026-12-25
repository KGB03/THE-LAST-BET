#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 文件桥：Unity 侧。
/// 外部程序把命令写进 &lt;项目&gt;/DSHBridge/cmd.txt，本脚本每 0.2 秒轮询一次，
/// 执行结果写到 &lt;项目&gt;/DSHBridge/result.txt。
/// 命令格式：每行 "op|arg1|arg2|arg3"
/// </summary>
[InitializeOnLoad]
public static class DSHBridge
{
    const float Interval = 0.2f;
    const int MaxLogs = 500;

    static readonly List<string> logs = new List<string>();
    static readonly Dictionary<string, Type> typeCache = new Dictionary<string, Type>();

    static string dir;
    static string cmdFile;
    static string resFile;
    static string aliveFile;
    static float lastTick;

    static DSHBridge()
    {
        try
        {
            dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "DSHBridge"));
            Directory.CreateDirectory(dir);
            cmdFile = Path.Combine(dir, "cmd.txt");
            resFile = Path.Combine(dir, "result.txt");
            aliveFile = Path.Combine(dir, "alive.txt");

            Application.logMessageReceived += OnLog;
            EditorApplication.update += Tick;

            WriteAlive("boot");
            Debug.Log("[DSHBridge] ready -> " + dir);
        }
        catch (Exception e)
        {
            Debug.LogError("[DSHBridge] init failed: " + e.Message);
        }
    }

    static void OnLog(string msg, string stack, LogType type)
    {
        if (logs.Count >= MaxLogs) logs.RemoveAt(0);
        logs.Add(type + "|" + msg);
    }

    static void WriteAlive(string tag)
    {
        try { File.WriteAllText(aliveFile, tag + " " + DateTime.Now.ToString("HH:mm:ss"), Encoding.UTF8); }
        catch { }
    }

    static void Tick()
    {
        if (EditorApplication.timeSinceStartup - lastTick < Interval) return;
        lastTick = (float)EditorApplication.timeSinceStartup;

        WriteAlive(EditorApplication.isPlaying ? "play" : "edit");

        if (!File.Exists(cmdFile)) return;

        string text;
        try
        {
            text = File.ReadAllText(cmdFile, Encoding.UTF8);
            File.Delete(cmdFile);
        }
        catch { return; }

        string result;
        try { result = Execute(text); }
        catch (Exception e) { result = "ERROR|fatal|" + e.GetType().Name + "|" + e.Message; }

        try { File.WriteAllText(resFile, result, Encoding.UTF8); }
        catch { }
    }

    // ================= 命令分发 =================

    static string Execute(string text)
    {
        var sb = new StringBuilder();
        foreach (var raw in text.Split('\n'))
        {
            string line = raw.Trim('\r', ' ', '\t');
            if (line.Length == 0 || line.StartsWith("#")) continue;

            string[] p = line.Split('|');
            string op = p[0];
            string a1 = p.Length > 1 ? p[1] : "";
            string a2 = p.Length > 2 ? p[2] : "";
            string a3 = p.Length > 3 ? p[3] : "";

            try
            {
                switch (op)
                {
                    case "create":   sb.AppendLine(OpCreate(a1, a2)); break;
                    case "addcomp":  sb.AppendLine(OpAddComp(a1, a2)); break;
                    case "setfield": sb.AppendLine(OpSetField(a1, a2, a3)); break;
                    case "delete":   sb.AppendLine(OpDelete(a1)); break;
                    case "play":     EditorApplication.isPlaying = true; sb.AppendLine("OK|play"); break;
                    case "stop":     EditorApplication.isPlaying = false; sb.AppendLine("OK|stop"); break;
                    case "pause":    EditorApplication.isPaused = !EditorApplication.isPaused; sb.AppendLine("OK|pause"); break;
                    case "logs":     sb.AppendLine(OpLogs()); break;
                    case "clearlogs": logs.Clear(); sb.AppendLine("OK|cleared"); break;
                    case "scene":    sb.AppendLine(OpScene()); break;
                    case "find":     sb.AppendLine(OpFind(a1, a2)); break;
                    case "save":     sb.AppendLine(OpSave()); break;
                    case "open":     sb.AppendLine(OpOpen(a1)); break;
                    case "info":     sb.AppendLine(OpInfo()); break;
                    case "state":    sb.AppendLine(OpState()); break;
                    case "resume":   EditorApplication.isPaused = false; sb.AppendLine("OK|resume"); break;
                    case "step":     EditorApplication.Step(); sb.AppendLine("OK|step"); break;
                    case "compile":  AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate); sb.AppendLine("OK|refresh"); break;
                    case "log":      Debug.Log(a1); sb.AppendLine("OK|log"); break;
                    case "findtext": sb.AppendLine(OpFindText(a1, a2)); break;
                    case "invoke":   sb.AppendLine(OpInvoke(a1, a2, a3)); break;
                    case "getfield": sb.AppendLine(OpGetField(a1, a2, a3)); break;
                    case "gettext":  sb.AppendLine(OpGetText(a1)); break;
                    case "invokestatic": sb.AppendLine(OpInvokeStatic(a1, a2)); break;
                    default:         sb.AppendLine("ERROR|unknown op " + op); break;
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                sb.AppendLine("ERROR|" + op + "|" + e.GetType().Name + "|" + e.Message);
            }
        }
        return sb.ToString();
    }

    // ================= 各命令实现 =================

    static GameObject FindGo(string path)
    {
        if (string.IsNullOrEmpty(path)) return null;

        GameObject go = GameObject.Find(path);
        if (go != null) return go;

        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.name == path) return root;
            Transform t = root.transform.Find(path);
            if (t != null) return t.gameObject;
        }
        return null;
    }

    static Type FindType(string name)
    {
        if (typeCache.TryGetValue(name, out Type cached)) return cached;

        Type found = null;
        Type fallback = null;
        foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type[] types;
            try { types = asm.GetTypes(); }
            catch { continue; }

            foreach (Type t in types)
            {
                if (t.Name != name && t.FullName != name) continue;
                if (t.FullName == name || typeof(UnityEngine.Object).IsAssignableFrom(t)) { found = t; break; }
                if (fallback == null) fallback = t;
            }
            if (found != null) break;
        }

        if (found == null) found = fallback;
        if (found != null) typeCache[name] = found;
        return found;
    }

    static string OpCreate(string name, string parentPath)
    {
        if (string.IsNullOrEmpty(name)) throw new Exception("name required");

        GameObject go = new GameObject(name);
        if (!string.IsNullOrEmpty(parentPath))
        {
            GameObject parent = FindGo(parentPath);
            if (parent == null) throw new Exception("parent not found: " + parentPath);
            go.transform.SetParent(parent.transform, false);
        }

        Undo.RegisterCreatedObjectUndo(go, "DSHBridge create");
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        return "OK|created|" + name;
    }

    static string OpAddComp(string targetPath, string typeName)
    {
        GameObject go = FindGo(targetPath);
        if (go == null) throw new Exception("target not found: " + targetPath);

        Type t = FindType(typeName);
        if (t == null) throw new Exception("type not found: " + typeName);

        Component c = go.AddComponent(t);
        if (c == null) throw new Exception("AddComponent returned null: " + typeName);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        return "OK|added|" + typeName + "|to|" + targetPath;
    }

    static string OpSetField(string targetPath, string typeName, string spec)
    {
        GameObject go = FindGo(targetPath);
        if (go == null) throw new Exception("target not found: " + targetPath);

        Type t = FindType(typeName);
        if (t == null) throw new Exception("type not found: " + typeName);

        Component comp = go.GetComponent(t);
        if (comp == null) throw new Exception("component not on object: " + typeName);

        int eq = spec.IndexOf('=');
        if (eq <= 0) throw new Exception("spec must be field=value, got: " + spec);

        string fieldName = spec.Substring(0, eq).Trim();
        string rawVal = spec.Substring(eq + 1);

        FieldInfo fi = null;
        for (Type bt = t; bt != null && fi == null; bt = bt.BaseType)
            fi = bt.GetField(fieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        if (fi == null) throw new Exception("field not found: " + fieldName + " on " + t.Name);

        object val;
        if (rawVal.StartsWith("@"))
        {
            GameObject refGo = FindGo(rawVal.Substring(1));
            if (refGo == null) throw new Exception("ref object not found: " + rawVal);
            Component refComp = refGo.GetComponent(fi.FieldType);
            if (refComp == null) throw new Exception("ref has no " + fi.FieldType.Name + ": " + rawVal);
            val = refComp;
        }
        else if (fi.FieldType == typeof(int)) val = int.Parse(rawVal);
        else if (fi.FieldType == typeof(float)) val = float.Parse(rawVal);
        else if (fi.FieldType == typeof(bool)) val = bool.Parse(rawVal);
        else if (fi.FieldType == typeof(string)) val = rawVal;
        else val = Convert.ChangeType(rawVal, fi.FieldType);

        fi.SetValue(comp, val);
        if (!EditorApplication.isPlaying)
        {
            EditorUtility.SetDirty(comp);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }
        return "OK|set|" + fieldName + "|" + rawVal;
    }

    static string OpDelete(string path)
    {
        GameObject go = FindGo(path);
        if (go == null) throw new Exception("not found: " + path);
        UnityEngine.Object.DestroyImmediate(go);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        return "OK|deleted|" + path;
    }

    static string OpLogs()
    {
        var sb = new StringBuilder();
        foreach (string l in logs) sb.AppendLine(l);
        return sb.ToString();
    }

    static string OpScene()
    {
        var sb = new StringBuilder();
        sb.AppendLine("scene|" + SceneManager.GetActiveScene().name);
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            Dump(root.transform, 0, sb);
        return sb.ToString();
    }

    static void Dump(Transform t, int depth, StringBuilder sb)
    {
        sb.Append(' ', depth * 2).Append(t.name);
        Component[] comps = t.GetComponents<Component>();
        sb.Append(" [");
        for (int i = 0; i < comps.Length; i++)
        {
            if (i > 0) sb.Append(", ");
            sb.Append(comps[i] == null ? "null" : comps[i].GetType().Name);
        }
        sb.AppendLine("]");

        foreach (Transform child in t) Dump(child, depth + 1, sb);
    }

    static string OpFind(string typeName, string namePart)
    {
        Type t = FindType(typeName);
        if (t == null) throw new Exception("type not found: " + typeName);

        var sb = new StringBuilder();
        foreach (UnityEngine.Object o in Resources.FindObjectsOfTypeAll(t))
        {
            if (o == null) continue;
            GameObject go = null;
            if (o is Component c) go = c.gameObject;
            else if (o is GameObject g) go = g;
            if (go == null || !go.scene.IsValid() || string.IsNullOrEmpty(go.scene.name)) continue;
            if (!string.IsNullOrEmpty(namePart) && go.name.IndexOf(namePart, StringComparison.Ordinal) < 0) continue;
            sb.AppendLine(go.name + "|" + GetPath(go.transform));
        }
        return sb.Length == 0 ? "OK|none" : sb.ToString();
    }

    static string GetPath(Transform t)
    {
        string p = t.name;
        while (t.parent != null)
        {
            t = t.parent;
            p = t.name + "/" + p;
        }
        return p;
    }

    static string OpSave()
    {
        Scene scene = SceneManager.GetActiveScene();
        bool ok = EditorSceneManager.SaveScene(scene, scene.path);
        AssetDatabase.SaveAssets();
        return ok ? "OK|saved|" + scene.path : "ERROR|save failed";
    }

    static string OpOpen(string scenePath)
    {
        if (!File.Exists(Path.Combine(Application.dataPath, "..", scenePath)))
            throw new Exception("scene not found: " + scenePath);
        EditorSceneManager.OpenScene(scenePath);
        return "OK|opened|" + scenePath;
    }

    static string OpInfo()
    {
        return "unity|" + Application.unityVersion
             + "\nplay|" + EditorApplication.isPlaying
             + "\nscene|" + SceneManager.GetActiveScene().name
             + "\npath|" + SceneManager.GetActiveScene().path
             + "\nproject|" + Path.GetFullPath(Path.Combine(Application.dataPath, ".."))
             + "\nlogcount|" + logs.Count;
    }

    // 诊断：play 循环到底在不在跑
    static string OpState()
    {
        return "play|" + EditorApplication.isPlaying
             + "\npaused|" + EditorApplication.isPaused
             + "\ncompiling|" + EditorApplication.isCompiling
             + "\nupdating|" + EditorApplication.isUpdating
             + "\ntimeScale|" + Time.timeScale
             + "\nframe|" + Time.frameCount
             + "\ntime|" + Time.time.ToString("F3")
             + "\nrealtime|" + Time.realtimeSinceStartup.ToString("F3")
             + "\ndebugger|" + System.Diagnostics.Debugger.IsAttached
             + "\nfocused|" + Application.isFocused;
    }

    static string OpFindText(string typeName, string fieldName)
    {
        Type t = FindType(typeName);
        if (t == null) throw new Exception("type not found: " + typeName);

        var sb = new StringBuilder();
        foreach (UnityEngine.Object o in Resources.FindObjectsOfTypeAll(t))
        {
            if (o is Component c)
            {
                FieldInfo fi = t.GetField(fieldName, BindingFlags.Public | BindingFlags.Instance);
                if (fi != null) sb.AppendLine(c.gameObject.name + "|" + fi.GetValue(c));
            }
        }
        return sb.Length == 0 ? "OK|none" : sb.ToString();
    }

    static string OpInvoke(string targetPath, string typeName, string methodName)
    {
        GameObject go = FindGo(targetPath);
        if (go == null) throw new Exception("target not found: " + targetPath);

        Type t = FindType(typeName);
        if (t == null) throw new Exception("type not found: " + typeName);

        Component comp = go.GetComponent(t);
        if (comp == null) throw new Exception("component not on object: " + typeName);

        MethodInfo mi = t.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance);
        if (mi == null) throw new Exception("method not found: " + methodName + " on " + t.Name);

        object r = mi.Invoke(comp, null);
        return "OK|invoked|" + methodName + (r != null ? "|" + r : "");
    }

    static string OpInvokeStatic(string typeName, string methodName)
    {
        Type t = FindType(typeName);
        if (t == null) throw new Exception("type not found: " + typeName);

        MethodInfo mi = t.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
        if (mi == null) throw new Exception("static method not found: " + methodName + " on " + t.Name);

        object r;
        try
        {
            r = mi.Invoke(null, null);
        }
        catch (TargetInvocationException tie)
        {
            Exception inner = tie.InnerException ?? tie;
            Debug.LogException(inner);
            throw inner;
        }
        return "OK|invokestatic|" + methodName + (r != null ? "|" + r : "");
    }

    static string OpGetText(string path)
    {
        GameObject go = FindGo(path);
        if (go == null) throw new Exception("not found: " + path);

        UnityEngine.UI.Text txt = go.GetComponent<UnityEngine.UI.Text>();
        if (txt == null) throw new Exception("no Text on: " + path);
        return "OK|text|" + txt.text;
    }

    static string OpGetField(string targetPath, string typeName, string fieldName)
    {
        GameObject go = FindGo(targetPath);
        if (go == null) throw new Exception("target not found: " + targetPath);

        Type t = FindType(typeName);
        if (t == null) throw new Exception("type not found: " + typeName);

        Component comp = go.GetComponent(t);
        if (comp == null) throw new Exception("component not on object: " + typeName);

        FieldInfo fi = t.GetField(fieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        if (fi == null) throw new Exception("field not found: " + fieldName + " on " + t.Name);

        object v = fi.GetValue(comp);
        return "OK|" + fieldName + "=" + (v == null ? "null" : v.ToString());
    }
}
#endif
