using UnityEngine;
using System.Collections.Generic;
[ExecuteAlways]
public class CalcCylinderThick : MonoBehaviour
{
    public List<Vector3> TPoints;
    public List<Vector3> BPoints;
    public List<Vector3> midPoints;


    public Vector3[] TPointsCache = new Vector3[0];
    public Vector3[] BPointsCache = new Vector3[0];
    public Vector3[] MPointsCache = new Vector3[0];


    public LineRenderer topFace;
    public LineRenderer botFace;
    public LineRenderer connectorFace;

    public float jitter;

    public float segments;
    public float radius;
    

    public float height;

    public Transform lower;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        topFace.widthMultiplier = VectorUtils.lineThickness;
        botFace.widthMultiplier = VectorUtils.lineThickness;
        connectorFace.widthMultiplier = VectorUtils.lineThickness;
    }

    // Update is called once per frame
    void setLineCounts(){
        topFace.positionCount = (int)segments;
        botFace.positionCount = (int)segments;
        connectorFace.positionCount = (int)segments * 3/2 -1;
    
        topFace.widthMultiplier = VectorUtils.lineThickness;
        botFace.widthMultiplier = VectorUtils.lineThickness;
        connectorFace.widthMultiplier = VectorUtils.lineThickness;
    }

    void cacheLists()
    {
        if(TPointsCache.Length != TPoints.Count) TPointsCache = new Vector3[TPoints.Count];

        if(BPointsCache.Length != BPoints.Count) BPointsCache = new Vector3[BPoints.Count];

        if(MPointsCache.Length != midPoints.Count) MPointsCache = new Vector3[midPoints.Count];

        BPoints.CopyTo(BPointsCache);
        midPoints.CopyTo(MPointsCache);
        TPoints.CopyTo(TPointsCache);


    }
    void Update()
    {
        if (!Stagger.Tick(transform))
        {
            return;
        }



        setLineCounts();

        TPoints.Clear();
        VectorUtils.DrawCircle(TPoints, segments, radius, transform);
        VectorUtils.AnimationJitter(TPoints);
        cacheLists();
        topFace.SetPositions(TPointsCache);



        BPoints.Clear();
        VectorUtils.DrawCircle(BPoints, segments, radius, lower);
        VectorUtils.AnimationJitter(BPoints);
        cacheLists();
        botFace.SetPositions(BPointsCache);

        midPoints.Clear();
        VectorUtils.Connect2Faces(midPoints, TPoints, BPoints, segments);
        VectorUtils.AnimationJitter(midPoints);
        cacheLists();
        connectorFace.SetPositions(MPointsCache);
        
    }

    
}





