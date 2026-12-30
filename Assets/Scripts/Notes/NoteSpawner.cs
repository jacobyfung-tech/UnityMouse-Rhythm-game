using UnityEngine;

public class NoteSpawner : MonoBehaviour
{

    public GameObject sp;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public static GameObject createNote(
        float timeUntilHit, 
        float window, 
        float offset, 
        GameObject spawn, 
        GameObject targ, 
        float yOff, 
        int frames, 
        int dir, 
        GameObject note,
        int indexRaw)
    {
        Debug.Log("note direction: " + dir);
        
        GameObject instance = Instantiate(note, spawn.transform.position, Quaternion.identity);
        NoteInstance scr = instance.GetComponent<NoteInstance>();
        scr.enabled = true;
        scr.target = targ;
        scr.timeUntilHit = timeUntilHit;
        scr.window = window;
        scr.calibrationOffset = offset;
        scr.initY = yOff;
        scr.frames = frames;
        scr.dir = dir;

        //scr.noteType = (NoteInstance.type)(indexRaw-1);

        return instance;


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
