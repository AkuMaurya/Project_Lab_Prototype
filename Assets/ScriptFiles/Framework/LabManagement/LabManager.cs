using UnityEngine;

public class LabManager : MonoBehaviour
{
    public static LabManager Instance;

    [SerializeField]
    private ILabLoader labLoader;

    public void LoadLab(string labId)
    {
        labLoader.LoadLab(labId);
    }
}
/*
     Register Labs
Track Active Lab
Create Session


     
     */