using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanonRotate : MonoBehaviour
{
    private void Update()
    {
        //has the mouse position in 3d view for camera
        Vector3 posMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        //
        Vector3 relativePos = posMouse - transform.position;
        
        float rotational_z = Mathf.Atan2(relativePos.y, relativePos.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, rotational_z + 90);
    }
    

}

