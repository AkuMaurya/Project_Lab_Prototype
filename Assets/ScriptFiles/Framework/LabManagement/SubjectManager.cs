using UnityEngine;

public class SubjectManager : MonoBehaviour
{
    public static SubjectManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void LoadLabs(string subjectId)
    {
        // Read robotics_labs.json
    }
}
/*
     Load Subjects
Return Labs

    Robotics
Chemistry
Physics
Medical
Electrical
Industrial
     */