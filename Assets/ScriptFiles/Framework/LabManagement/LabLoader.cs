using UnityEngine;

public class LabLoader : MonoBehaviour, ILabLoader
{
    public void LoadLab(string labId)
    {
        Debug.Log($"Loading {labId}");
        GameObject robotPrefab =
        Resources.Load<GameObject>("Prefabs/Robotics/6AxisArmRobot");

        Instantiate(robotPrefab);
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