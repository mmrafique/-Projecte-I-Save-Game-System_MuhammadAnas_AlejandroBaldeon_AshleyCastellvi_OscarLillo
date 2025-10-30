using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class BounceRecord
{
    public float time;       // tiempo desde inicio (opcional)
    public float[] position; // x,y,z
    public int bounceIndex;

    public BounceRecord(float t, float[] pos, int idx)
    {
        time = t;
        position = pos;
        bounceIndex = idx;
    }
}

[Serializable]
public class BounceData
{
    public List<BounceRecord> records = new List<BounceRecord>();
}