
using UnityEngine;

public class Vibration : MonoBehaviour
{
    [ExecuteAlways]

    public Vector3 localOrigin;
    public float r;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        localOrigin = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {

        transform.localPosition = localOrigin + new Vector3(
            Random.Range(-r, r), 
            Random.Range(-r, r), 
            Random.Range(-r, r)
        );
        
    }
}
