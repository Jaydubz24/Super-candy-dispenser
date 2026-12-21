using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameOver : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ball")
        {
            SceneManager.LoadScene("GameEnd");
        }
    }

    public void Restart()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
