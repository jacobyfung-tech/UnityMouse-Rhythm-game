using UnityEditor.UI;
using UnityEngine;

public class DisableInCutscene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!GameState.canInput)
        {
            gameObject.SetActive(false);
        }
    }
}
