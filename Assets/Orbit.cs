using System;
using UnityEngine;

public class Orbit : MonoBehaviour
{
    public float distance;
    public static float rot;

    public float rotSpeed;
    public float rotMax;
    public GameObject center;
    public float yOff;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        center = GameObject.FindWithTag("OrbitCenter");
        Vector3 offset = transform.position - center.transform.position;
        rot = Mathf.Atan2(offset.z, offset.x);
        distance = Vector3.Distance(center.transform.position,transform.position);
        yOff = transform.position.y;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (!GameState.canInput)
        {
            return;
        }
        if(Input.GetKey(KeyCode.LeftArrow)) rotSpeed = Mathf.Lerp(rotSpeed,-rotMax,0.2f);
        else if(Input.GetKey(KeyCode.RightArrow)) rotSpeed = Mathf.Lerp(rotSpeed,rotMax,0.2f);
        else
        {
            rotSpeed = Mathf.Lerp(rotSpeed,0,0.2f);
        }


        Vector3 rotatedPos = new Vector3(
            Mathf.Cos(rot) * distance * GameState.cameraDistM,
            yOff * GameState.cameraDistM,
            Mathf.Sin(rot) * distance * GameState.cameraDistM
        );

        //Debug.Log(rotatedPos);


        rotatedPos += new Vector3(center.transform.position.x,0,center.transform.position.z);

        transform.position = rotatedPos;
        transform.LookAt(center.transform.position);



        rot += rotSpeed;

    }
}
