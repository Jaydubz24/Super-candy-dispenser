using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ball : MonoBehaviour
{
    public float life = 7;

    private void Awake()
    {
        Destroy(gameObject, life);
        
    }
    
    
   
}
