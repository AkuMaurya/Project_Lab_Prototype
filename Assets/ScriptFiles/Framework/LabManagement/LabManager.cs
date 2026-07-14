using UnityEngine;

public class LabManager : MonoBehaviour
{
    public static LabManager Instance;

    [SerializeField]
    private LabLoader labLoader;
    private void Awake()
    {
        Instance = this;
    }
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