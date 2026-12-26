using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;
using System.Collections;
using UnityEngine.UIElements;
using Unity.VisualScripting;

public class StateAnimator : MonoBehaviour
{
    public bool started = false;
    public NoteInstance thisNote;
    public Vector3 target; //offset for when hit

    [Header ("Configure these")]

    public int reboundFrames = 18;
    public float reboundFrac;
    public float lFactor = 0.3f;
    public float missJank = 2;


    [SerializeField] private Material original;
    [SerializeField] private Material flash;

    //read NoteInstance success state and when not idle, play exactly one animation where top face is offset
    //also cause of the graphics the stem auto bends because it's just larping

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        thisNote = gameObject.transform.parent.parent.GetComponent<NoteInstance>();
    }

    // Update is called once per frame
    void Update()
    {
        if(thisNote.currentAnimateState != NoteInstance.animatedState.Idle)
        {
            if(started == true)
            {
                return; //object only animates once, is effectively dead after
            }
            started = true;
            //Debug.Log("Start animation for: " + thisNote.currentAnimateState);
            DecideAnimation();
        }
    }
    
    IEnumerator Flash()
    {
        LineRenderer[] model = gameObject.transform.parent.transform.parent.GetComponentsInChildren<LineRenderer>();
        while(true){
            foreach(LineRenderer lr in model)
            {
                //Debug.Log("set linerenderer " + lr.gameObject.name + " to be flashing?");
                if(lr.sharedMaterial == original)
                {
                    lr.material = flash;
                }
                else
                {
                    lr.material = original;
                }
            }
            yield return new WaitForSeconds(0.05f);
        }
    }
    void DecideAnimation()
    {
        switch (thisNote.currentAnimateState)
        {
            case NoteInstance.animatedState.Early:
                target += Camera.main.gameObject.transform.right*-missJank;
                StartCoroutine(LerpPosRot());
                break;
            case NoteInstance.animatedState.Perfect:
                StartCoroutine(LerpPosRot());
                break;
            case NoteInstance.animatedState.Late:
                target += Camera.main.gameObject.transform.right*missJank;
                StartCoroutine(LerpPosRot());
                break;
            case NoteInstance.animatedState.Missed:
                StartCoroutine(Flash());
                break;
            default:
                break;
        }

        //atp, target is the current offset goal to reach

        
    }
    IEnumerator LerpPosRot()
    {
        Vector3 target1 = transform.localPosition + target;
        Vector3 target2 = transform.localPosition + (target*(1-reboundFrac));

   

        transform.localPosition = target1;
        yield return null;
        yield return null;

        for(int i = 0; i < reboundFrames; i++)
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition,target2, lFactor);
            yield return null;
        }
        transform.localPosition = target2;
    }



}
