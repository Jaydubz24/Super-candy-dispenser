using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ballCounter : MonoBehaviour
{
    
    public static ballCounter counter = new ballCounter();

    int balls = 7;

    public Action<int> ballChange;

    public int numBall
    {
        get { return balls; }
        set { balls = value;
            ballChange?.Invoke(numBall);

        }
    }
   

    //add number of balls
    public void AddBall()
    {
        balls++;
        ballChange?.Invoke(numBall);
    }
    //subtract number of balls
    public void RemoveBall()
    {
        balls--;
        ballChange?.Invoke(numBall);
       
    }
}
