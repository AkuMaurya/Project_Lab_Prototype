using UnityEngine;

public class PhaseManager : MonoBehaviour
{
    public enum LabPhase
    {
        Orientation,
        Practice,
        Assessment,
        Reflection
    }

    private LabPhase currentPhase;

    public LabPhase CurrentPhase => currentPhase;

    private void Start()
    {
        StartPhase(LabPhase.Orientation);
    }

    public void StartPhase(LabPhase phase)
    {
        currentPhase = phase;

        Debug.Log($"Started Phase : {phase}");

        switch (phase)
        {
            case LabPhase.Orientation:
                StartOrientation();
                break;

            case LabPhase.Practice:
                StartPractice();
                break;

            case LabPhase.Assessment:
                StartAssessment();
                break;

            case LabPhase.Reflection:
                StartReflection();
                break;
        }
    }

    public void NextPhase()
    {
        switch (currentPhase)
        {
            case LabPhase.Orientation:
                StartPhase(LabPhase.Practice);
                break;

            case LabPhase.Practice:
                StartPhase(LabPhase.Assessment);
                break;

            case LabPhase.Assessment:
                StartPhase(LabPhase.Reflection);
                break;
        }
    }

    private void StartOrientation()
    {
        Debug.Log("Showing Lab Instructions");
    }

    private void StartPractice()
    {
        Debug.Log("Student can move Robot Arm");
    }

    private void StartAssessment()
    {
        Debug.Log("Assessment Started");
    }

    private void StartReflection()
    {
        Debug.Log("Showing Feedback");
    }
}