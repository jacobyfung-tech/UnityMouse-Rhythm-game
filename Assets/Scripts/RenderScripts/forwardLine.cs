using UnityEngine;
using System.Collections.Generic;
[ExecuteAlways]
public class bgLine : MonoBehaviour
{
    private LineRenderer line;



    public float pointDist;
    public float drawDist = 500f;
    public int pointC = 50;

    private Vector3[] points; // private so the Inspector can't override its length
    private List<Vector3> vectorList;

    void Awake()
    {
        line = GetComponent<LineRenderer>();

        pointDist = drawDist / pointC;
        points = new Vector3[pointC];
       
        line.positionCount = pointC;

        vectorList = new List<Vector3>(pointC);   // this was missing
        line.widthMultiplier = VectorUtils.lineThickness*1.25f;
        line.loop = false;
    }

    void Update()
    {
        
        line.widthMultiplier = VectorUtils.lineThickness*1.25f;
        Vector3 p1 = transform.position;
        for (int i = 0; i < points.Length; i++)
            points[i] = p1 + pointDist * i * transform.right;

        vectorList.Clear();
        vectorList.AddRange(points);
        VectorUtils.AnimationJitter(vectorList);

        vectorList.CopyTo(points);
        line.SetPositions(points);
    }
}