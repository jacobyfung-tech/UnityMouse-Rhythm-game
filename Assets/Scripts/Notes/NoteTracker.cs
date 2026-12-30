using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;
using System.Collections;
using Unity.Mathematics;
using System;



public class NoteTracker : MonoBehaviour
{
    //JSON SHOULD REPLACE THESE BEFORE THIS STARTS
    public string levelTitle;

    public float BPM;
    public string[] levelChart;
    public int left16thNotes;
    public int right16thNotes;


    public double musicStartDSP = 0;
    public double elapsedTime = 0;
    public double nextBeatTiming = 0;
    public int beatsPassed = 1;

    public float sixteenthNote = 1;

    public static bool songPlaying = false;




    public float originalWobble;

    public PlayerHammer playerScript;
    public JudgeInput judge;



    public int levelNumber;

    public int QbeatsPassed = 0;

    public AudioSource calibrationSong;
    public AudioSource levelSong;

    public int lastQBeat;
    public int lastBeat;

    

    public float intensity = 4;
    
    public float rate = 0.26f;
    public AudioSource debugMetronome;

    public float yOff = 13.5f;
    public int frames = 9;

    public string loadedSongName;
    public AudioClip song;


    [Header("Targets & Spawns")]

    public GameObject targetRight;
    public GameObject targetLeft;

    public GameObject spawnRight;
    public GameObject spawnLeft;
    public GameObject[] notes;



    //in the future, read BPM and chart from json

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        songPlaying = false;
        originalWobble = VectorUtils.globalWobble;
        VectorUtils.Init();





    }


    public IEnumerator startTutorial(){
        levelSong.clip = Resources.Load<AudioClip>("Music/" + "eveningstarLoop");;
        yield return new WaitForSeconds(0.4f);
        playerScript.StartIntro();
        //ReadJson();

        //BPM = 97; //comment out once json files are implemented
        yield return StartCoroutine(RealStart());
    }

    public IEnumerator startLevel(){
        Debug.Log(loadedSongName);
        song = Resources.Load<AudioClip>("Music/" + loadedSongName);
        levelSong.clip = song;
        yield return new WaitForSeconds(0.4f);
        yield return StartCoroutine(RealStart());
    }

    IEnumerator RealStart()
    {
        sixteenthNote = (0.25f / BPM) * 60f;
        nextBeatTiming = sixteenthNote;
        musicStartDSP = AudioSettings.dspTime;
        //yield return new WaitForSeconds(0.02f); //dsp time is calculated correctly but visuals are late
        levelSong.Play();
        songPlaying = true;
        yield return null;
    }


    void CheckIndex(int beatsPassed)
    {
        String currentIndex = levelChart[beatsPassed % levelChart.Length];

        EvaluateIndex((currentIndex[0]-'0') * -1); //evaluate tens and ones digits independently
        EvaluateIndex(currentIndex[1]-'0');
    }
    void EvaluateIndex(int currentIndex)
    {
        int currentConveyorSpeed = 0;
        if(currentIndex != 0)
        {
            debugMetronome.Play(); //replace with the queue sound


            GameObject target;
            GameObject spawn;

            
            if(math.sign(currentIndex) == 1)
            {
                target = targetRight;
                spawn = spawnRight;
                currentConveyorSpeed = right16thNotes;
                GameState.conveyorR16ths = right16thNotes;
                Debug.Log("LEFT NOTE: " + currentConveyorSpeed);
            }
            else
            {
                target = targetLeft;
                spawn = spawnLeft;
                currentConveyorSpeed = left16thNotes;
                GameState.conveyorL16ths =  left16thNotes;
                Debug.Log("LEFT NOTE: " + currentConveyorSpeed);
            }


            Debug.Log(Mathf.Abs(currentIndex));

          
            GameObject note = NoteSpawner.createNote(
                currentConveyorSpeed * sixteenthNote,
                LatencyConstants.window,
                LatencyConstants.calibrationOffset,
                spawn,
                target,
                yOff,
                frames,
                math.sign(currentIndex),
                notes[Mathf.Abs(currentIndex)],
                currentIndex);
            
            if(math.sign(currentIndex) == 1)
            {
                judge.lineR.Enqueue(note.GetComponent<NoteInstance>());
            }
            else
            {
                judge.lineL.Enqueue(note.GetComponent<NoteInstance>());
            }
            
        }
    }
    void Update()
    {
        

        if (!songPlaying){
            return;
        }

        elapsedTime = AudioSettings.dspTime - musicStartDSP + LatencyConstants.calibrationOffset;

        beatsPassed = Mathf.FloorToInt((float)(elapsedTime / sixteenthNote));
        QbeatsPassed = Mathf.FloorToInt(beatsPassed/4f);


        if(QbeatsPassed != lastQBeat){
            //Debug.Log("hit");
            StartCoroutine(DecomposeGraphics());
            
        }

        while (lastBeat < beatsPassed)
        {
            lastBeat++;
            CheckIndex(lastBeat);   // pass the beat in, rather than reading beatsPassed
        }


        lastQBeat = Mathf.FloorToInt(beatsPassed/4f);
        //lastBeat = beatsPassed;
    }

    IEnumerator DecomposeGraphics(){

        float tWobble = VectorUtils.globalWobble * intensity;

        for (int i = 0; i < 10; i++){
            VectorUtils.globalWobble = tWobble;

            tWobble = Mathf.Lerp(tWobble, originalWobble, rate);
            
            //Debug.Log("set current wobble to " + tWobble);

            yield return null;
        }

        VectorUtils.globalWobble = originalWobble;
    }
}
