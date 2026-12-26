using UnityEngine;
[ExecuteAlways]
public class RotationConstant : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // meant to constantly rotate on the y axis for cool barbershop illusion (infinite spiral)
    public float rotationSpeed;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }
}
