using UnityEngine;
using UnityEngine.InputSystem.Android;

public class Inputs : MonoBehaviour
{
    Vector2 mousePos = Input.mousePosition;
    //normalized mouse positions
    float xP; 
    float yP;

    float xPLast; 
    float yPLast;

    float deltaX;
    float deltaY;

    public bool aPress;
    public bool dPress;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void HandleMouse(float dX, float dY)
    {
        //Debug.Log("Mouse delta: (" + dX + ", " + dY + ")");
    }

    void CheckMouse()
    {
        mousePos = Input.mousePosition;
        xP = mousePos.x / Screen.width;
        yP = mousePos.y / Screen.height;

    }

    public float GetMouseX()
    {
        return deltaX;
    }
    public float GetMouseY()
    {
        return deltaY;
    }

    void LineThicknessMod(){ //debug to check if lineThickness is actually global
        return; //temp, plz stop accident
        if(Input.GetKey(KeyCode.A)){
            VectorUtils.lineThickness -= 0.05f;
            Debug.Log("New thickness:" + VectorUtils.lineThickness);
        }
        else if(Input.GetKey(KeyCode.D)){
            VectorUtils.lineThickness += 0.05f;
            Debug.Log("New thickness:" + VectorUtils.lineThickness);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        LineThicknessMod();

        dPress = Input.GetKey(KeyCode.D);
        aPress = Input.GetKey(KeyCode.A);
        
        CheckMouse();

        //between here, check delta of mouse since xPLast didn't update
        deltaX = xP - xPLast;
        deltaY = yP - yPLast;

        HandleMouse(deltaX, deltaY);

        xPLast = xP;
        yPLast = yP;
    }
}
