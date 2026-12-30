using System;
using UnityEngine;

public class FlashPulse : MonoBehaviour
{

    public LineRenderer[] model;
    private Color originS;
    private Color originE;
    public Color newS;
    public Color newE;
    public float speed;
    public float extraScale;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originS = model[0].startColor;
        originE = model[0].endColor;
    }

    // Update is called once per frame
    void Update()
    {
        float progress = Math.Abs(Mathf.Sin(Time.time*speed));

        transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one*extraScale, progress);

        foreach(LineRenderer l in model)
        {
            l.startColor = Color.Lerp(originS,newS,progress);
            l.endColor = Color.Lerp(originE,newE,progress);
        }
    }
}
