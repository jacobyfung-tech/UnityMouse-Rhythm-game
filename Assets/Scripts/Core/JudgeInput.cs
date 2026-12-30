using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;
public class JudgeInput : MonoBehaviour
{
    public Queue<NoteInstance> lineL = new Queue<NoteInstance>(); 
    public Queue<NoteInstance> lineR = new Queue<NoteInstance>(); 
    public HammerAnimate hammerAnimator;
    public PlayerHammer playerAnimator;
    public NoteInstance note;

    public AudioSource audioSource;
    public AudioClip perfect;
    public AudioClip meh;
    public AudioClip miss;
    public AudioClip nowhere;
    public Coroutine lastCoroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    void PrintQueue(Queue<NoteInstance> line)
    {
        string s = "Queue (" + line.Count + "): ";
        foreach (NoteInstance n in line)
            s += n.name + ", ";

            

        Debug.Log(s);
    }
    IEnumerator LateDirectionChangeCheck(int noteDir)
    {
        double start = AudioSettings.dspTime;
        while(AudioSettings.dspTime-start < LatencyConstants.correctionWindow)
        {
            if(hammerAnimator.dir == noteDir)
            {
                Debug.Log("Objection!");
                Judge(hammerAnimator.dir);
                yield break; //Stops coroutine entirely, avoids playing complete miss sfx
            }
            Debug.Log("TRIED");
            yield return null;
        }
        Debug.Log("first time?");
        audioSource.clip = nowhere;
        audioSource.Play();
    }
    // Update is called once per frame
    public void Judge(int playerDir)
    {
        
        if (!GameState.canInput)
        {
            return;
        }

        Queue<NoteInstance> line;
        if(playerDir == 1)
        {
            line = lineR;
        }
        else
        {
            line = lineL;
        }
        
        if(line.Count < 1)
        {
            audioSource.clip = nowhere;
            audioSource.Play();
            return;
        }
        
        
        if (line == null || line.Peek() == null) return;    
        note = line.Peek();



        if(note.dir != playerDir) {
            Debug.Log("Should have started save checking");
            StartCoroutine(LateDirectionChangeCheck(note.dir)); //If player changes direction barely after swinging, this catches it so it feels fair
            return;
        }
        

        if(line.Count > 0 &&
            note.currentState == NoteInstance.state.HitWindowOpen)
        {
            note.missed = false;
            //Debug.Log("Registered on beat input");

            checkHowOff(true, line);
        }
        else
        {
            //note.missed = false;
            note.missed = true;
            //Debug.Log("Registered off beat input");
            
            checkHowOff(false, line);

        }
    }

    void checkHowOff(bool hit, Queue<NoteInstance> line)
    {
        float neutral = line.Peek().createdT + line.Peek().timeUntilHit;
        //Debug.Log("Apparently off by " + (Time.timeAsDouble-neutral) + "dequeing note " + note.gameObject.name);
        
        if(line.Peek().noteType == NoteInstance.type.Bomb)
        {
            line.Peek().Explosion();
        }


        if (hit)
        {
            if(System.Math.Abs(Time.timeAsDouble-neutral) < line.Peek().window / 3.0)
            {
                audioSource.clip = perfect;
                line.Peek().currentAnimateState = NoteInstance.animatedState.Perfect;
            }
            else
            {
                audioSource.clip = meh;
                if(Time.timeAsDouble-neutral > 0){ // if we have positive offset but not perfect, we're late
                    line.Peek().currentAnimateState = NoteInstance.animatedState.Late;
                }
                else
                {
                    line.Peek().currentAnimateState = NoteInstance.animatedState.Early;
                }
            }
        }
        else
        {
            audioSource.clip = miss;
            
        }
        audioSource.Play();
        line.Dequeue();

    }
    void Update()
    {
        if (!GameState.canInput)
        {
            return;
        }

        DequeueExpired(lineL);
        DequeueExpired(lineR);
        
    }
    void DequeueExpired(Queue<NoteInstance> line)
    {
        while (line.Count > 0 &&
            (line.Peek() == null ||
            line.Peek().currentState == NoteInstance.state.HitWindowClosed))
        {
            note = line.Peek();
            //Debug.Log("Dequed " + line.Peek().gameObject.name);

            //Debug.Log("dequeue " + note.gameObject.name + "because it was missed");
            audioSource.clip = miss;
            audioSource.Play();

            if (lastCoroutine != null) StopCoroutine(lastCoroutine);
            lastCoroutine = playerAnimator.StartCoroutine(playerAnimator.missedNote());
            line.Peek().currentAnimateState = NoteInstance.animatedState.Missed;
            line.Dequeue();   // notes out of window can be forgotten, will destroy themselves in a few seconds
        }
    }
}
