using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class StringCounter : MonoBehaviour
{
    TMPro.TMP_Text txt;
    // Start is called before the first frame update
    void Start()
    {
        txt = GetComponent<TMPro.TMP_Text>();

        ballCounter.counter.ballChange += UpdateText;
        UpdateText(ballCounter.counter.numBall);
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    void UpdateText(int i) //update the text with a number
    {
        txt.text = "x" + i.ToString();
    }
}
