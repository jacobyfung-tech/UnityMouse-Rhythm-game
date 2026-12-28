using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal;
[ExecuteAlways]
public class BallDraw : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] List<Vector3> pts;
    [SerializeField] LineRenderer lr;
    [SerializeField] int loops = 10;
    [SerializeField] float segmentsPerLoop = 32.0f;
    [SerializeField] float radius = 3.0f;
    [SerializeField] float distortion;
    [SerializeField] float r; //randomness of vibration
    [SerializeField] Vector3 rOff;
    public Vector3[] pointsCache = new Vector3[0];
    void Start()
    {
        
    }

     void setLineCounts(){
        lr.positionCount = (int)segmentsPerLoop*loops;
    
        lr.widthMultiplier = VectorUtils.lineThickness;
    }
    
    void cacheLists()
    {
        if(pointsCache.Length != pts.Count) pointsCache = new Vector3[pts.Count];

        pts.CopyTo(pointsCache);


    }
    // Update is called once per frame
    void Update()
    {
        if (!Stagger.Tick(transform))
        {
            return;
        }

        rOff = new Vector3(
            Random.Range(-r, r), 
            Random.Range(-r, r), 
            Random.Range(-r, r)
        );
        

        setLineCounts();

        pts.Clear();
        VectorUtils.DrawSphere(pts, segmentsPerLoop*loops, radius, transform, loops, rOff);
        VectorUtils.AnimationJitter(pts,distortion);

        cacheLists();
        lr.SetPositions(pointsCache);
    }
}
