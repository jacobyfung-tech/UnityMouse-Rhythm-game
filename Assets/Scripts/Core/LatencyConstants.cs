using UnityEngine;

public class LatencyConstants : MonoBehaviour
{
    

    /// <summary>
    /// How many seconds notes and timings are shifted to account for latency that is constant (for example, unavoidable audio lag)
    /// </summary>
    public static float calibrationOffset = -.0f; 
    
    /// <summary>
    /// The window of tolerance for inputs. This is expressed both ways in time, so the total window is twice this. 
    /// This includes the early, perfect, and late windows as well.
    /// </summary>
    public static float window = 0.13f; 

    /// <summary>
    /// If the player hits the correct window but is facing the wrong way, they have this much time to turn (compensating for sloppiness)
    /// </summary>
    public static float correctionWindow = 0.07f; 
    void Update()
    {
        

        //placeholder
        if(Input.GetKeyDown(KeyCode.UpArrow)){
            calibrationOffset += 0.01f;
            Debug.Log("Calibration offset: " + calibrationOffset);
        }
        else if(Input.GetKeyDown(KeyCode.DownArrow)){
            calibrationOffset -= 0.01f;
            Debug.Log("Calibration offset: " + calibrationOffset);
        }
    }
}
