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
    void Start()
    {
        
    }

     void setLineCounts(){
        lr.positionCount = (int)segmentsPerLoop*loops;
    
        lr.widthMultiplier = VectorUtils.lineThickness;
    }

    // Update is called once per frame
    void Update()
    {
        if (!Stagger.Tick(transform))
        {
            return;
        }

        setLineCounts();

        pts.Clear();
        VectorUtils.DrawSphere(pts, segmentsPerLoop*loops, radius, transform, loops);
        VectorUtils.AnimationJitter(pts,distortion);

        lr.SetPositions(pts.ToArray());
    }
}
