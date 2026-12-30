using UnityEngine;

public class HideMeshOfThis : MonoBehaviour
{
    void Start()
    {
        // Find all MeshRenderers in the current scene
        MeshRenderer[] allRenderers = GetComponentsInChildren<MeshRenderer>(true);

        // Loop through and disable each one
        foreach (MeshRenderer renderer in allRenderers)
        {
            renderer.enabled = false;
        }


        Debug.Log($"Disabled {allRenderers.Length} Mesh Renderers ({gameObject.name})");
    }
}
