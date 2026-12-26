using UnityEngine;
using System.Collections.Generic;
[ExecuteAlways]
public class RectanglePrismRound : MonoBehaviour
{

    public List<Vector3> pointsTop;
    public List<Vector3> pointsBottom;
    public List<Vector3> pointsConnector;


    public float topThickness;
    //public bool loopPts; //whether last point should connect to first point, property in lineRenderer
    public LineRenderer botFace;
    public LineRenderer topFace;
    public LineRenderer connectorFace;

    public int pointsPerCorner;
    public float radius;

    public bool flag = false;

    public float jitter = 0.01f;

    public float edgeSize = 1;

    private int frameCount = 0;
    public Vector3[] basePointsCache;
    public Vector3[] topPointsCache;
    public Vector3[] connectorPointsCache;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       





    }

    // Update is called once per frame
    void setLineCounts(){

    }

    void AddCorners(List<Vector3> points,Vector3 offset){
        VectorUtils.DrawCircleQuarter(points, pointsPerCorner, radius, transform,new Vector3(edgeSize+offset.x,0+offset.y,edgeSize+offset.z),0f);
        VectorUtils.DrawCircleQuarter(points, pointsPerCorner, radius, transform,new Vector3(edgeSize+offset.x,0+offset.y,-edgeSize+offset.z),0.25f);
        VectorUtils.DrawCircleQuarter(points, pointsPerCorner, radius, transform,new Vector3(-edgeSize+offset.x,0+offset.y,-edgeSize+offset.z),.5f);
        VectorUtils.DrawCircleQuarter(points, pointsPerCorner, radius, transform,new Vector3(-edgeSize+offset.x,0+offset.y,edgeSize+offset.z),.75f);
    }

    void setThickness()
    {
        topFace.widthMultiplier = VectorUtils.lineThickness;
        botFace.widthMultiplier = VectorUtils.lineThickness;
        connectorFace.widthMultiplier = VectorUtils.lineThickness;
    }


    void cacheList(List<Vector3> current, ref Vector3[] cache)
    {
        if(cache.Length != current.Count)
        {
            cache = new Vector3[current.Count];
        }

        if(current == null)
        {
            return;
        }

        current.CopyTo(cache);

    }
    void Update(){ 
        if (!Stagger.Tick(transform))
        {
            return;
        }

        setThickness();

        

        botFace.positionCount = pointsPerCorner * 4;
        pointsBottom.Clear();
        AddCorners(pointsBottom,new Vector3(0,0,0));
        

       
        botFace.positionCount = pointsBottom.Count;
        VectorUtils.AnimationJitter(pointsBottom);

        cacheList(pointsBottom,ref basePointsCache);
        botFace.SetPositions(basePointsCache);

        
        topFace.positionCount = pointsPerCorner * 4;
        pointsTop.Clear();
        AddCorners(pointsTop,new Vector3(0,2,0));
        
        topFace.positionCount = pointsTop.Count;
        VectorUtils.AnimationJitter(pointsTop);


        cacheList(pointsTop,ref topPointsCache);
        topFace.SetPositions(topPointsCache);

        
        pointsConnector.Clear();
        VectorUtils.Connect2Faces(pointsConnector, pointsBottom, pointsTop, pointsBottom.Count);
        

        connectorFace.positionCount = pointsConnector.Count;
        VectorUtils.AnimationJitter(pointsConnector);

        cacheList(pointsConnector,ref connectorPointsCache);
        connectorFace.SetPositions(connectorPointsCache);

    

        
    }
}

