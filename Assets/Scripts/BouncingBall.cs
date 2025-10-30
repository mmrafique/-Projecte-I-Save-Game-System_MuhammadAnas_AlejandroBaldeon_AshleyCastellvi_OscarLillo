using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// Controla la pelota rebotadora. Detecta colisiones que son rebotes,
/// incrementa contador y registra posición para guardado.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class BouncingBall : SaveableObject
{
    public int bounceCount = 0;
    public BounceData bounceData = new BounceData();

    private int nextBounceIndex = 0;

    // Opcional: controla sensibilidad para considerar rebote
    public float minImpactForBounce = 0.5f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Consideramos rebote si la magnitud del impacto (relativa) supera threshold
        float impact = collision.relativeVelocity.magnitude;
        if (impact >= minImpactForBounce)
        {
            RegisterBounce();
        }
    }

    private void RegisterBounce()
    {
        bounceCount++;
        var pos = transform.position;
        float t = Time.time;
        var rec = new BounceRecord(t, new float[] { pos.x, pos.y, pos.z }, nextBounceIndex++);
        bounceData.records.Add(rec);
        Debug.Log($"Bounce #{bounceCount} at {pos}");
    }

    // Capture the entire state needed to reconstruct bounces & position
    public override object CaptureState()
    {
        // Creamos una copia simple para serializar
        BounceData dataCopy = new BounceData();
        dataCopy.records.AddRange(bounceData.records);
        return new BallSaveData(transform.position, gameObject.activeSelf, bounceCount, dataCopy);
    }

    public override void RestoreState(object state)
    {
        if (state is BallSaveData s)
        {
            transform.position = new Vector3(s.pos[0], s.pos[1], s.pos[2]);
            gameObject.SetActive(s.isActive);
            bounceCount = s.bounceCount;
            bounceData = s.bounceData ?? new BounceData();
            nextBounceIndex = bounceCount;
        }
    }
}

[System.Serializable]
public class BallSaveData
{
    public float[] pos;
    public bool isActive;
    public int bounceCount;
    public BounceData bounceData;

    public BallSaveData(Vector3 position, bool active, int bCount, BounceData bData)
    {
        pos = new float[] { position.x, position.y, position.z };
        isActive = active;
        bounceCount = bCount;
        bounceData = bData;
    }
}