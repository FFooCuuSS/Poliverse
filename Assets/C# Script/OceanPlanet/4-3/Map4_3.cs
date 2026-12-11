using System.Collections.Generic;
using UnityEngine;

public class Map4_3 : MonoBehaviour
{
    public GameObject[] segmentPrefabs;
    public float moveSpeed = 5f;
    //public float startX = -10f;
    public float spawnAheadX = 12f;
    public float despawnX = -15f;
    [Tooltip("다음 조각이 이어지려면 올라가 있어야 하는 높이")]
    public float riseY = 1.4f;

    private List<Segment4_3> segments = new List<Segment4_3>();
    private double startDsp;
    private float nextBelt;
    private float nextBeltY;
    private float unitWidth;
    private int index;
    private bool running;

    [Tooltip("잠수함 x보다 얼마나 왼쪽에서 첫 길이 시작할지. 0이면 잠수함 위치에서 시작")]
    public float startLead = 0f;

    public void Begin(float subX)
    {
        foreach (Segment4_3 s in segments)
        {
            if (s != null) Destroy(s.gameObject);
        }
        segments.Clear();

        startDsp = AudioSettings.dspTime;
        nextBelt = subX - startLead;
        nextBeltY = 0f;
        unitWidth = 0f;
        index = 0;
        running = true;
    }

    private void Update()
    {
        if (!running || segmentPrefabs.Length == 0) return;

        float scroll = moveSpeed * (float)(AudioSettings.dspTime - startDsp);
        float scrollY = unitWidth > 0f ? riseY * scroll / unitWidth : 0f;

        while (nextBelt - scroll < spawnAheadX)
        {
            if (!SpawnNext()) { running = false; return; }
        }

        for (int i = segments.Count - 1; i >= 0; i--)
        {
            Segment4_3 s = segments[i];
            float left = s.BeltX - scroll;

            if (left + s.Width < despawnX)
            {
                Destroy(s.gameObject);
                segments.RemoveAt(i);
                continue;
            }

            Vector3 p = s.transform.position;
            p.x = left + s.PivotToLeft;
            p.y = transform.position.y + s.BeltY - scrollY;
            s.transform.position = p;
        }
    }

    private bool SpawnNext()
    {
        GameObject prefab = segmentPrefabs[index % segmentPrefabs.Length];
        index++;

        GameObject go = Instantiate(prefab, transform);
        Segment4_3 s = go.GetComponent<Segment4_3>();

        if (s == null || s.Width <= 0.01f)
        {
            Debug.LogError("[4-3] 프리팹 루트에 Segment4_3이 없거나 이미지 폭을 못 읽음: " + prefab.name);
            Destroy(go);
            return false;
        }

        if (unitWidth <= 0f)
        {
            unitWidth = s.Width;
            nextBelt -= s.Width;
            nextBeltY = -riseY;
        }

        s.BeltX = nextBelt;
        nextBelt += s.Width;
        s.BeltY = nextBeltY;
        nextBeltY += riseY;

        segments.Add(s);
        return true;
    }

    public bool GetCenterY(float x, out float y)
    {
        y = 0f;
        bool hasPrev = false;
        Vector3 prev = Vector3.zero;

        foreach (Segment4_3 s in segments)
        {
            foreach (Transform c in s.centerPoints)
            {
                Vector3 cur = c.position;
                if (hasPrev && prev.x <= x && x <= cur.x)
                {
                    float t = Mathf.Approximately(cur.x, prev.x) ? 0f : (x - prev.x) / (cur.x - prev.x);
                    y = Mathf.Lerp(prev.y, cur.y, t);
                    return true;
                }
                prev = cur;
                hasPrev = true;
            }
        }
        return false;
    }
}