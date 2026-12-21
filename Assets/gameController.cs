using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class gameController : MonoBehaviour
{
    public Text scoreText;

    private int score = 0;

   public void AddScore()
    {
        score += 100;
        scoreText.text = "SCORE: " + score;
    }
}
