using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BallPositionUI : MonoBehaviour
{
    [Header("Referencias")]
    public Transform ball;               // Arrastra aquí tu pelota (PlayerBall)
    public TextMeshProUGUI positionText; // Arrastra aquí tu texto (TextMeshPro)

    void Update()
    {
        if (ball != null && positionText != null)
        {
            Vector3 pos = ball.position;
            positionText.text = $"Posición actual: ({pos.x:F2}, {pos.y:F2})";
        }
    }
}