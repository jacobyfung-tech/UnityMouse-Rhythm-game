using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
public static class VectorUtils{ //static so future scripts can access this function without needing to create an instance of the class or redundant code


    public  const float globalWobbleOriginal = 0.02f;
    public static float globalWobble = globalWobbleOriginal;
    public static float globalWobbleMult = 1f;
    public static float lineThickness = 1.4f;

    public static int corners = 3;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        Reset();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Reset();
    }

    public static void Init()
    {
        Reset();
    }

    public static void Reset()
    {
        globalWobble = globalWobbleOriginal;
        globalWobbleMult = 1f;
        lineThickness = 1.2f;
    }


    public static void DrawCircle(List<Vector3> points, float segments, float radius, Transform transform){
        for(int segment = 0; segment < segments; segment++){

            Vector3 circleOffset = new Vector3(Mathf.Sin(segment/segments * 2 * Mathf.PI) * radius, 0,Mathf.Cos(segment/segments * 2 * Mathf.PI) * radius);
            points.Add(transform.TransformPoint(circleOffset));
            //Debug.Log(circleOffset);
        }
    }

    public static void DrawSphere(List<Vector3> points, float segments, float radius, Transform transform, int loops = 10){
        //imagine an apple peel, the loops is the amount of times it crosses it's own path on a top down plane
        float frac = 0;
        float amp = 0; //in theory, amp is the ever changing radius of the spriral probably used by a sine function so it increases, then decreases;
        float height = -Mathf.Cos(frac*Mathf.PI);
        for(int segment = 0; segment < segments; segment++){
            frac = segment/segments; //how far are we vertically
            height = -Mathf.Cos(frac*Mathf.PI);
            amp = Mathf.Sin(frac*Mathf.PI);

            Vector3 circleOffset = new Vector3(
                Mathf.Sin(segment/segments * 2 * Mathf.PI*loops) * radius * amp, 
                height*radius,
                Mathf.Cos(segment/segments * 2 * Mathf.PI*loops) * radius * amp
            );
            
            points.Add(transform.TransformPoint(circleOffset));
            //Debug.Log(circleOffset);
        }
    }
    //amp = Mathf.Sin(frac*Mathf.PI) - Mathf.Cos(frac*Mathf.PI); fun fact: doing this instead of the correct implementation makes a trophy/wine 

    public static void DrawCircleQuarter(List<Vector3> points, int segments, float radius, Transform transform, Vector3 center, float startTurns)
    {
        for (int i = 0; i <= segments; i++)
        {
            float angle = (startTurns + (i / (float)segments) * 0.25f) * 2f * Mathf.PI;
            Vector3 local = center + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * radius;
            points.Add(transform.TransformPoint(local));
        }
    }
    public static void DrawCircle(List<Vector3> points, float segments, float radius, Transform transform, float jaggedOffset){ //if jagged
        for(int segment = 0; segment < segments; segment++){

            Vector3 circleOffset = new Vector3(Mathf.Sin(segment/segments * 2 * Mathf.PI) * radius, jaggedOffset,Mathf.Cos(segment/segments * 2 * Mathf.PI) * radius);
            points.Add(transform.TransformPoint(circleOffset));
            //Debug.Log(circleOffset);

            jaggedOffset = -jaggedOffset; //flip the offset for the next point
        }
    }

    public static void DrawCircle(List<Vector3> points, float segments, float radius, Transform transform, float jaggedOffset, float yOffset){ //if jagged and y offset
        for(int segment = 0; segment < segments; segment++){

            Vector3 circleOffset = new Vector3(Mathf.Sin(segment/segments * 2 * Mathf.PI) * radius, yOffset + jaggedOffset,Mathf.Cos(segment/segments * 2 * Mathf.PI) * radius);
            points.Add(transform.TransformPoint(circleOffset));
            //Debug.Log(circleOffset);

            jaggedOffset = -jaggedOffset;
        }
    }

    public static void AnimationJitter(List<Vector3> points){ //randomize point positions slightly for lineboil effect
        float r = VectorUtils.globalWobble * VectorUtils.globalWobbleMult;
        if (r <= 0f) return;   // no wobble, no work
        float wobble = VectorUtils.globalWobble;

        for(int i = 0; i < points.Count; i++){
            points[i] += new Vector3(
            Random.Range(-r, r), 
            Random.Range(-r, r), 
            Random.Range(-r, r));
        }

        
    }


    public static void Connect2Faces(List<Vector3> midFace, List<Vector3> face1, List<Vector3> face2, float segmentsC)
    {
   
        bool UP = false;
        bool lastUP = false;
        for (int segment = 0; segment < segmentsC; segment++)
        {
            
            if (segment % 2 == 0){
                UP = !UP;
            }

            if (UP && !lastUP){
                midFace.Add(face1[segment]);
                midFace.Add(face2[segment]);
            }
            else if (!UP && lastUP){
                midFace.Add(face2[segment]);
                midFace.Add(face1[segment]);
            }
            else if (UP && lastUP){
                midFace.Add(face2[segment]);
            }
            else if (!UP && !lastUP ){
                midFace.Add(face1[segment]);
            }


            lastUP = UP;


        } //alternate 1 renderer to give illusion because i am NOT making 500 seperate linerenderers for each connector
    }
    
}
