using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaunchBall : MonoBehaviour
{
    public Transform ballSpawnPoint;
    public GameObject ballPrefab;
    public float ballSpeed = 5;
    public float fireRate = 1.0f;
    float prevShot = 0.0f;

    private void Start()
    {
        prevShot = fireRate;
    }

    void Update()
    {
        prevShot += Time.deltaTime;
      if (ballCounter.counter.numBall > 0 ) 
        if (Input.GetKeyDown(KeyCode.Mouse0))
            if (prevShot > fireRate)
            {
                prevShot = prevShot % fireRate;
                GameObject ball = Instantiate(ballPrefab, ballSpawnPoint.position, ballSpawnPoint.rotation);
                ball.GetComponent<Rigidbody2D>().velocity = ballSpawnPoint.up * ballSpeed;

                ballCounter.counter.RemoveBall();
                
            }
            

           
         
    }
}
