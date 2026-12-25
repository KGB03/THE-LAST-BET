using System.Collections.Generic;
using UnityEngine;

// 一局对赌里双方各自的弹匣：13 发容量、4 发实弹
public class Magazine
{
    private List<bool> rounds = new List<bool>();
    private int index = 0;

    public Magazine(int capacity, int liveCount)
    {
        bool ok = false;
        int tries = 0;

        while (!ok && tries < 64)
        {
            tries++;
            rounds.Clear();

            for (int i = 0; i < liveCount; i++) rounds.Add(true);
            for (int i = liveCount; i < capacity; i++) rounds.Add(false);

            // 洗牌
            for (int i = rounds.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                bool tmp = rounds[i];
                rounds[i] = rounds[j];
                rounds[j] = tmp;
            }

            ok = IsLayoutAcceptable();
        }

        if (!ok)
            Debug.LogError("[Magazine] 洗牌 64 次仍未满足前 4 发恰好 1 发实弹、最后 4 发至少 1 发实弹的规则。");

        index = 0;
    }

    // 原校验规则：前 4 发必须恰好 1 发实弹；最后 4 发至少 1 发实弹
    private bool IsLayoutAcceptable()
    {
        int frontLive = 0;
        for (int i = 0; i < 4 && i < rounds.Count; i++)
            if (rounds[i]) frontLive++;
        if (frontLive != 1) return false;

        bool back = false;
        for (int i = Mathf.Max(0, rounds.Count - 4); i < rounds.Count; i++)
            if (rounds[i]) back = true;

        return back;
    }

    public int Capacity { get { return rounds.Count; } }
    public int Remaining { get { return rounds.Count - index; } }
    public int RemainingLive
    {
        get
        {
            int count = 0;
            for (int i = index; i < rounds.Count; i++)
                if (rounds[i]) count++;
            return count;
        }
    }
    public int Index { get { return index; } }
    public bool IsEmpty { get { return index >= rounds.Count; } }

    public bool PeekNext() { return !IsEmpty && rounds[index]; }
    public bool PeekAt(int i) { return i >= 0 && i < rounds.Count && rounds[i]; }

    public bool Fire()
    {
        if (IsEmpty) return false;
        bool live = rounds[index];
        index++;
        return live;
    }

    public override string ToString()
    {
        string s = "";
        for (int i = 0; i < rounds.Count; i++)
        {
            if (i == index) s += "|";
            s += rounds[i] ? "实" : "空";
        }
        return s;
    }
}
