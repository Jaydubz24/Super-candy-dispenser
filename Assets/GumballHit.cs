using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GumballHit : MonoBehaviour
{
    public static int points = 0;
    public Text scoreText; 

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ScoreScript.scoreValue += 100;
        points += 100;
        Debug.Log("Gumdrop has been hit! Points: " + points);
        gameObject.SetActive(false);
        
    }
   

}
