using UnityEngine;
using System.Collections;
using System;
using Unity.VisualScripting;
public class HammerAnimate : MonoBehaviour
{
    private int[] rotationFrames = {-6,5,6,10,15,46};
    private int[] reboundFrames = {-8,-3,-3,-2,-2,-1}; 
    public GameObject pivot;
    public float yDropSpeed = 0.1f;
    public float rBound = 25;

    public bool inside;
    public Vector3 originalRotation;
    public PlayerHammer pH;
    public int dir = 1;
    
    public GameObject finalParent;
    public Vector3 parentOriginalLocalPos;
    public float xOff = 9;
    public Pose originalPose = new Pose(
        Vector3.zero,
        Quaternion.identity
    );
    public float currentXOff;


    IEnumerator flipScale()
    {
        GameObject player = pH.gameObject;
        player.transform.localScale = new Vector3(0.01f,1,1);
        for (int x = 0; x < 9; x++)
        {
            yield return null;
            player.transform.localScale = Vector3.Lerp(player.transform.localScale,Vector3.one,0.55f);
        }
        player.transform.localScale = Vector3.one;
    }
    void Update()
    {
        if (pH.playerR.flipX == true && dir == -1)
        {
            dir = 1;
            StartCoroutine(flipScale());
        }
        else if (pH.playerR.flipX == false && dir == 1)
        {
            dir = -1;
            StartCoroutine(flipScale());
        }

        Vector3 s = finalParent.transform.localScale;
        finalParent.transform.localScale = new Vector3(dir, s.y, s.z);

        if(dir == -1)
        {
            currentXOff = Mathf.Lerp(currentXOff,xOff,0.5f);
        }
        else
        {
            currentXOff = Mathf.Lerp(currentXOff,0.0f,0.5f);
        }
        Vector3 p = finalParent.transform.localPosition;
        finalParent.transform.localPosition = new Vector3(parentOriginalLocalPos.x + currentXOff, p.y, p.z);
    }

    public enum HammerState
    { 
        Idle,
        Swinging,
        Bottom,
        Resetting
    }
    public HammerState currentState;



    void Awake()
    {
        parentOriginalLocalPos = gameObject.transform.parent.localPosition;
        currentState = HammerState.Idle;
        originalPose = new Pose(
            transform.localPosition,
            transform.localRotation
        );
        Debug.Log(originalPose);
        //StartCoroutine(Animate());
    }

    // Update is called once per frame
    public void triggerRebound()
    {
        StartCoroutine(Rebound());
    }


    public void StartSwing()
    {
        if (currentState == HammerState.Idle)
        {
            StartCoroutine(Animate());
        }
        else{
            Debug.Log("you have to reset the hammer first before swinging again.");
        }
    }

    
    public void StartSwing(float delay)
    {
        StartCoroutine(Animate(delay));

    }

    void OnCollisionEnter(Collision trigger)
    {
        ReboundFromHit();
        
    }
    public void ReboundFromHit()
    {
        Debug.Log("actually");
        inside=true;
        transform.RotateAround(pivot.transform.position, pivot.transform.forward, rBound * dir);
        transform.parent.position += yDropSpeed * Vector3.down * Time.deltaTime * -rBound; //proportional to 
    }
    void OnCollisionExit(Collision trigger)
    {
        inside=false;
    }

    IEnumerator Animate()
    {
        currentState = HammerState.Swinging;
        for (int i = 0; i < rotationFrames.Length; i++)
        {
            transform.RotateAround(pivot.transform.position, pivot.transform.forward, -rotationFrames[i]*dir);
            transform.parent.position += yDropSpeed * Vector3.down * Time.deltaTime * rotationFrames[i]; //proportional to 
            yield return null;
            if (inside)
            {
                break;
            }
        }
       
        StartCoroutine(Rebound());


    }
    IEnumerator Rebound()
    {
        for (int i = 0; i < reboundFrames.Length; i++)
        {
            transform.RotateAround(pivot.transform.position, pivot.transform.forward, -reboundFrames[i]*dir);
            transform.parent.position += yDropSpeed * Vector3.down * Time.deltaTime * reboundFrames[i]; //proportional to 
            yield return null;
        }


        if (currentState == HammerState.Resetting){
            yield break; //avoid being at "bottom" while resetting because this prevents swinging
        }
        if (currentState == HammerState.Idle){
            yield break; //avoid being at "bottom" while resetting because this prevents swinging
        }
        currentState = HammerState.Bottom;
    }

    IEnumerator Animate(float delay)
    {
        currentState = HammerState.Swinging;
        for (int i = 0; i < rotationFrames.Length; i++)
        {
            transform.RotateAround(pivot.transform.position, pivot.transform.forward, -rotationFrames[i]*dir);
            transform.parent.position += yDropSpeed * Vector3.down * Time.deltaTime * rotationFrames[i]; //proportional to 
            yield return null;
        }


        for (int i = 0; i < reboundFrames.Length; i++)
        {

            transform.RotateAround(pivot.transform.position, pivot.transform.forward, -reboundFrames[i]*dir);
            transform.parent.position += yDropSpeed * Vector3.down * Time.deltaTime * reboundFrames[i]; //proportional to 
            yield return null;
        }


        if (currentState == HammerState.Resetting){
            yield break; //avoid being at "bottom" while resetting because this prevents swinging
        }
        if (currentState == HammerState.Idle){
            yield break; //avoid being at "bottom" while resetting because this prevents swinging
        }
        currentState = HammerState.Bottom;
        


    }

    public void ResetHammer()
    {
        currentState = HammerState.Resetting;
        StartCoroutine(resetSmoothly());
    
    }

    IEnumerator resetSmoothly(){
        currentState = HammerState.Resetting;


        for (int x = 0; x < 3; x++)
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, originalPose.position, 0.7f);
            transform.localRotation = Quaternion.Lerp(transform.localRotation, originalPose.rotation, 0.7f);
            yield return new WaitForSeconds(0.01f); //will round up at 60fps, but also prevents higher framerates from making the animation too fast.
        }


        transform.SetLocalPositionAndRotation(
            originalPose.position,
            originalPose.rotation
        );

        transform.parent.localPosition = parentOriginalLocalPos;
        currentState = HammerState.Idle;
    }
}
