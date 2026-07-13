using UnityEngine;

public class LabLoader : MonoBehaviour, ILabLoader
{
    public void LoadLab(string labId)
    {
        Debug.Log($"Loading {labId}");
    }

    public void UnloadLab()
    {

    }
}

/*
 Read JSON
Load Assets
Load Scene
 */