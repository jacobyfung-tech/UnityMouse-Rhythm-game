using UnityEngine;
using System.Collections;
using System;
using Random = UnityEngine.Random;
using TMPro;

using UnityEditor.ShaderGraph.Internal;
//every animation object contains a sprite array, frame time, total time, and a reference to the sprite renderer and the script that is running it.
//next time you come back to this create a new animationobject for each keyframe and then play them in order with a coroutine. 

public class PlayerHammer : MonoBehaviour
{
    [Header("Sprite Animations")]
    public Sprite[] keyPose1;
    public Sprite[] transistion;
    public Sprite[] jumpscare;
    public Sprite[] keyPose2;
    public Sprite[] hammerSwing;
     public Sprite[] hammerSwingStayDown;
      public Sprite[] hammerDown;
    public Sprite[] glance;

    [Header("Timing")]
    public float frameTime;
    public float timer;
    public float rotationSpeed;

    [Header("References")]
    [SerializeField] private TextMeshProUGUI cornerText;
    public SpriteRenderer playerR;
    public HammerAnimate hammerAnim;
    public HammerInput hammerInput;
    public FadeInOut fadeInOut;
    public Explosion explosion;
    public GameObject entireObj;
    public Inputs input;
    public GameObject fakeBomb;


    [Header("Cutscene State")]
    public Coroutine lastCoroutine;

    [Header("Hammer")]
    public HammerIdle hammerIdle;

    [Header("Positions")]
    public Vector3 originalPos;

    [Header("Fly Away")]
    public float flySpeed = 0.02f;

    [Header("Hammer Barrage Range")]
    public float xRange = 25f;
    public float zRange = 12f;

    [Header("Hammer Position")]
    public Vector3 realHammerPos;

    [Header("Audio")]
    public AudioClip suprised;
    public AudioClip goofySkedaddleSFX;
    public AudioSource tutorial;
    public AudioClip blink;
    public AudioClip slide;
    public AudioClip buffer;
    public AudioClip buzzer;

    [Header("Camera")]
    public float initialOffset;
    public Vector3 original;
    public GameObject camera;
    public float cameraLSpeed;
    public float zoomOrig;

    public bool missed = false;
    [Header("Wobble")]
    public float originalWobble;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        originalWobble = VectorUtils.globalWobbleMult;
        original = camera.transform.position;

        StartCoroutine(syncHammer());

    }

    public void StartIntro()
    {        
        realHammerPos = hammerAnim.transform.position;
        originalPos = playerR.transform.position;
        StartCoroutine(introAnim());
        StartCoroutine(checkSkip());
        
    }
    IEnumerator syncHammer(){
        bool down = false;
        float swingDelay = 0.029f; 
        float boilDefault = 0.08f;

        while(true){
            yield return null;
            if(GameState.canInput){

                if (input.aPress)
                {
                    playerR.flipX = false;
                    Debug.Log("LEFT");
                }
                else if (input.dPress)
                {
                    playerR.flipX = true;
                }
                if (missed)
                {
                    continue;
                }
                else if(hammerAnim.currentState == HammerAnimate.HammerState.Swinging && !down)
                {
                    down = !down;
                    ////Debug.Log("syncing hammer a");
                    if (lastCoroutine != null) StopCoroutine(lastCoroutine);
                    lastCoroutine = AnimationUtils.playOnce(this, playerR, hammerSwingStayDown, swingDelay, swingDelay*hammerSwingStayDown.Length);

                }   
                else if(hammerAnim.currentState == HammerAnimate.HammerState.Resetting && down)
                {
                    down = !down;
                    if (lastCoroutine != null) StopCoroutine(lastCoroutine);


                    ////Debug.Log("reset hammer a");

                    lastCoroutine = AnimationUtils.playOnce(this, playerR, keyPose2, boilDefault, Mathf.Infinity);
                }
            }
        }
    }

    public IEnumerator missedNote()
    {
        Sprite lastSprite = playerR.sprite;

        missed = true;
        if (lastCoroutine != null) StopCoroutine(lastCoroutine);
        lastCoroutine = AnimationUtils.playOnce(this, playerR, jumpscare, 0.04f, 0.3f);
        yield return new WaitForSeconds(0.3f);
        missed = false;
        playerR.sprite = lastSprite;
        if (lastCoroutine != null) StopCoroutine(lastCoroutine);
        
    }

    // Update is called once per frame
    void Update()
    {

            
    }

    IEnumerator ChangeAnimation(SpriteRenderer playerR, Sprite[] frames, float frameTime, float duration, object script){
        

        
        ////Debug.Log("animation should have started");
        AnimationObject anims = new AnimationObject(playerR, frames, frameTime, duration, (MonoBehaviour)script);
        anims.Play();
        yield return new WaitForSeconds(duration);
        ////Debug.Log("animation should have finished");

        lastCoroutine = null;
        
    }
    IEnumerator PanCamera(Vector3 original,float cameraLSpeed){
        for(int i = 0; i < 500; i++){ 
            camera.transform.position = Vector3.Lerp(camera.transform.position,original,cameraLSpeed);
            yield return null;
        }
        camera.transform.position = original;
    }

    IEnumerator Spin(){
        yield return new WaitForSeconds(0.65f);
        AudioSource.PlayClipAtPoint(goofySkedaddleSFX, Camera.main.transform.position, 0.4f);
        float rotationSpeedT = rotationSpeed;
        while (true){
            yield return null;
            entireObj.transform.Rotate(Vector3.up * rotationSpeedT);
            rotationSpeedT = Mathf.Min(rotationSpeedT * 1.08f, 420f);
            entireObj.transform.position += new Vector3(0,rotationSpeedT/14f,0);
        }
    }

    IEnumerator checkSkip(){
        while (true){
            yield return null;
            if (Input.GetKeyDown(KeyCode.Space)){
                StopAllCoroutines();
                entireObj.transform.position = originalPos;
                hammerAnim.transform.position = realHammerPos;
                GameState.canInput = true;
                //Debug.Log("skipped cutscene");
                GameState.levelNumber++;
                StartCoroutine(fadeInOut.FadeOut(0.1f));
                break;
            }
        }
    }
    IEnumerator introAnim(){
        camera.transform.position = original+new Vector3(-initialOffset,0,0) + camera.transform.forward*zoomOrig;
        GameState.canInput = false;





        lastCoroutine = StartCoroutine(ChangeAnimation(playerR, keyPose1, frameTime, 1.8f, this));

        while(lastCoroutine != null){
            yield return null;
        }

        
        lastCoroutine = StartCoroutine(ChangeAnimation(playerR, transistion, frameTime, transistion.Length * frameTime, this));

        while(lastCoroutine != null){
            yield return null;
        }
        StartCoroutine(PanCamera(original,cameraLSpeed));

        AudioSource.PlayClipAtPoint(suprised, Camera.main.transform.position, 0.7f);
        lastCoroutine = StartCoroutine(ChangeAnimation(playerR, jumpscare, frameTime, 0.6f, this));

        Vector3 beforePos = playerR.transform.position;
        while(lastCoroutine != null){
            playerR.transform.position = Vector3.Lerp(playerR.transform.position, beforePos + new Vector3(-1,4,0),0.4f);
            yield return null;
        }

        for(int i = 0; i < 4; i++){ 
            playerR.transform.position = Vector3.Lerp(playerR.transform.position, beforePos,0.6f);
            yield return null;
        }
        playerR.transform.position = beforePos;


        lastCoroutine = StartCoroutine(ChangeAnimation(playerR, keyPose2, frameTime, 0.4f, this));

        while(lastCoroutine != null){
            yield return null;
        }

        Destroy(hammerIdle);    
        hammerInput.playCharge();
        hammerAnim.ResetHammer();

        lastCoroutine = StartCoroutine(ChangeAnimation(playerR, glance, frameTime, glance.Length*frameTime, this));

        while(lastCoroutine != null){
            yield return null;
        }




        float originalFrameTime = frameTime;

        realHammerPos = hammerAnim.transform.position;
        Vector3 hammerGlobal = hammerAnim.transform.position;
        Vector3 hammerOffset = hammerGlobal - transform.position;

        frameTime *= 0.7f;
        //float oRot = Orbit.rot;
        int maxSwings = 25;
        for (int i = 0; i < maxSwings; i++){
            //float targetRot = oRot + Random.Range(-15,15);

            lastCoroutine = StartCoroutine(ChangeAnimation(playerR, hammerSwing, frameTime, hammerSwing.Length * frameTime, this));
            hammerInput.StartCoroutine(hammerInput.playHit(frameTime*5)); //hammer reaches true bottom in animation at frame 5

            hammerAnim.StartSwing(frameTime);
            while(lastCoroutine != null){
                yield return null;
            }
            hammerAnim.ResetHammer();

            lastCoroutine = StartCoroutine(ChangeAnimation(playerR, keyPose2, frameTime, 0.27f-(i/60f), this));

            Vector3 newP;
            if (i < maxSwings-1){
                newP = originalPos + new Vector3(Random.Range(-xRange, xRange),0,Random.Range(-zRange,zRange));
            }
            else{
                newP = originalPos; //reset properly;
                transform.position = newP;
                hammerAnim.originalPose = new Pose(hammerAnim.transform.parent.InverseTransformPoint(newP + hammerOffset), hammerAnim.originalPose.rotation);
                while(tutorial.pitch > 0.05f)
                {
                    tutorial.pitch -= 0.02f;
                    yield return null;
                    yield return null;
                }
                tutorial.Stop();
                tutorial.pitch = 1;

                
                tutorial.clip = slide;
                tutorial.Play();
                
                StartCoroutine(PanCamera(original + new Vector3(10,0,0),cameraLSpeed));
                //fakeBomb.transform.position = target.transform.position - new Vector3(0,-25,0);
                double step = 0;
                double whole = 300;
                Vector3 currentPos = fakeBomb.transform.position;
                Vector3 target = new Vector3(fakeBomb.transform.position.x,playerR.transform.position.y,fakeBomb.transform.position.z);
                while(step/whole <= 1)
                {
                    fakeBomb.transform.position = Vector3.Lerp(currentPos,target,(float)(step/whole));
                    step++;
                    yield return null;
                }
                SpriteRenderer ui = fakeBomb.transform.GetChild(1).GetComponent<SpriteRenderer>();

                for(int x = 0; x < 1; x++){
                    ui.enabled = true;
                    tutorial.clip = blink;
                    tutorial.loop = false;
                    tutorial.Play();
                    yield return new WaitForSeconds(0.13f);
                    ui.enabled = false;
                    yield return new WaitForSeconds(0.15f);
                }
                ui.enabled = true;
                
                tutorial.Play();
                break;

            }

            

            


            Vector3 targetLocal = hammerAnim.transform.parent.InverseTransformPoint(newP + hammerOffset);
            
            while (lastCoroutine != null) {
                yield return null;
                transform.position = Vector3.Lerp(transform.position, newP, 0.65f);
                targetLocal = hammerAnim.transform.parent.InverseTransformPoint(newP + hammerOffset);
                hammerAnim.originalPose = new Pose(targetLocal, hammerAnim.originalPose.rotation);
                //Orbit.rot = Mathf.Lerp(Orbit.rot,targetRot,0.2f);
            }
            transform.position = newP;
            hammerAnim.originalPose = new Pose(targetLocal, hammerAnim.originalPose.rotation);
            frameTime /= 1.25f;
        }
        //Orbit.rot = oRot;



        yield return new WaitForSeconds(2.5f);
        tutorial.clip = buffer;
        tutorial.Play();
        yield return new WaitForSeconds(3.5f);

        hammerAnim.ResetHammer();
        lastCoroutine = StartCoroutine(ChangeAnimation(playerR, hammerSwing, frameTime, hammerSwing.Length * frameTime, this));
        hammerInput.StartCoroutine(hammerInput.playHit(frameTime*7)); //hammer reaches true bottom in animation at frame 5

        explosion.Explode();
        tutorial.clip = buzzer;
        tutorial.Play();
        StartCoroutine(Spin());
        Destroy(fakeBomb);


        frameTime = originalFrameTime/2;

        yield return new WaitForSeconds(0.4f);

        lastCoroutine = StartCoroutine(ChangeAnimation(playerR, jumpscare, frameTime, 1.9f, this));

        //Debug.Log("commence comedic flying");


        StartCoroutine(FlyAway());

        while(lastCoroutine != null){
            yield return null;
        }

        frameTime = originalFrameTime;

        //VectorUtils.globalWobbleMult = originalWobble;



    }

    IEnumerator FlyAway(){
        for(int i = 0; i < 45; i++){ 
            playerR.transform.position += new Vector3(Random.value/4 - .125f, Random.value/4 -.125f, 0);
            yield return null;
        }
        float originalFlySpeed = flySpeed;
        for(int i = 0; i < 155; i++){ 
            playerR.transform.position += new Vector3(-flySpeed+Random.value/4 - .125f, flySpeed/2+Random.value/4 - .125f, 0);
            flySpeed *= 1.1f;
            yield return null;
        }
        flySpeed = originalFlySpeed;

        yield return new WaitForSeconds(0.25f);

        for(int i = 0; i < 15; i++){ 
            playerR.transform.position = Vector3.Lerp(playerR.transform.position, originalPos, 0.6f);
            yield return null;
        }
        playerR.transform.position = originalPos;
        hammerAnim.transform.position = realHammerPos;
        GameState.canInput = true;

        StartCoroutine(ChangeText());
    }

    IEnumerator ChangeText()
    {
        String textNew = "[Press Space to Proceed.]";
        String built = "";
        for(int i = 0; i <= textNew.Length; i++)
        {
            yield return new WaitForSeconds(0.09f);
            built = textNew.Substring(0,i);
            cornerText.text = built;
        }
    }



}


