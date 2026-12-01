using UnityEngine;
using System.Collections.Generic;
[ExecuteAlways]
public class BallDraw : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public List<Vector3> pts;
    public LineRenderer lr;
    public int loops = 10;
    public float segmentsPerLoop = 32.0f;
    public float radius = 3.0f;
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
        VectorUtils.AnimationJitter(pts);

        lr.SetPositions(pts.ToArray());
    }
}
