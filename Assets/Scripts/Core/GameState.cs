using UnityEngine;

public class GameState : MonoBehaviour
{
    public static int levelNumber; //not set
    public AudioClip[] songList;
    public NoteTracker nT;
    public static bool canInput = false;
    public FadeInOut initializeScreen;
    public static float cameraDistM = 1;
    public static float conveyorL16ths;
    public static float conveyorR16ths;

    //public float zOut = 17;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void loadJSON(){
        Debug.Log("ON LEVEL " + GameState.levelNumber);
        TextAsset file = Resources.Load<TextAsset>($"SongLevels/level_{GameState.levelNumber}");
        JsonUtility.FromJsonOverwrite(file.text, nT);

        
    }
    
    void Start()
    {
        VectorUtils.Init();
        // 1. Disable VSync (Required, otherwise targetFrameRate is ignored)
        QualitySettings.vSyncCount = 0;

        // 2. Set the target frame rate (e.g., 60 FPS)
        Application.targetFrameRate = -1;

        StartCoroutine(initializeScreen.FadeIn(0.3f));
        Invoke("StartLevel",0.3f);
    }

    void StartLevel()
    {
        loadJSON();

        if (levelNumber == 0){
            canInput = false;
            StartCoroutine(nT.startTutorial());
            cameraDistM = 1.0f;
            SetCutsceneSFXPlay(true);
        }
        else{
            canInput = true;
            StartCoroutine(nT.startLevel());
            GameObject cam = GameObject.FindWithTag("MainCamera");
            //cam.transform.position -= cam.transform.forward * zOut;
            cameraDistM = 1.3f;
            SetCutsceneSFXPlay(false);
        }
    }
    void SetCutsceneSFXPlay(bool state)
    {
        GameObject[] sfx = GameObject.FindGameObjectsWithTag("CutsceneSFX");

        foreach (GameObject source in sfx)
        {
            source.GetComponent<AudioSource>().enabled = state;
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
