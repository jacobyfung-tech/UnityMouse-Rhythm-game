using System;
using UnityEngine;

public class ChangeSpawnpointCompensation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject targetL;
    public GameObject targetR;
    public GameObject spawnL;
    public GameObject spawnR;
    public float dist;
    void Start()
    {
        //dist = Vector3.Distance(transform.position,target.transform.position);
    }

    // Update is called once per frame
    void Update()
    {
        if(GameState.conveyorL16ths != default && GameState.conveyorR16ths != default)
        {
            float frac1 = Mathf.Sqrt(GameState.conveyorL16ths/16f);
            float frac2 = Mathf.Sqrt(GameState.conveyorR16ths/16f);
            spawnL.transform.position = Vector3.Lerp(spawnL.transform.position,targetL.transform.position,1f-frac1);
            spawnR.transform.position = Vector3.Lerp(spawnR.transform.position,targetR.transform.position,1f-frac2);
            Debug.Log(frac1);
            Debug.Log(frac2);
            this.enabled = false;
        }
    }
}
