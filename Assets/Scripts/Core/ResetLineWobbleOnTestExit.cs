#if UNITY_EDITOR
using UnityEditor;

[InitializeOnLoad]
static class ResetVectorUtilsOnPlayExit
{
    static ResetVectorUtilsOnPlayExit()
    {
        EditorApplication.playModeStateChanged += s =>
        {
            if (s == PlayModeStateChange.ExitingPlayMode || s == PlayModeStateChange.EnteredEditMode)
                VectorUtils.Reset();
        };
    }
}
#endif