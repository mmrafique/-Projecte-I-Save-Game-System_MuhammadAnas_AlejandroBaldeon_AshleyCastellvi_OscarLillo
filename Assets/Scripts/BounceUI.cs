using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BounceUI : MonoBehaviour
{
    public BouncingBall ball;      // Referencia a la pelota
    public TextMeshProUGUI counterText;  // Referencia al texto

    void Update()
    {
        if (ball != null && counterText != null)
        {
            counterText.text = "Rebotes: " + ball.bounceCount;
        }
    }
}