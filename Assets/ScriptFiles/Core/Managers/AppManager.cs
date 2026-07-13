using UnityEngine;

public class AppManager : MonoBehaviour
{
    [SerializeField] private SubjectSelectionUI subjectUI;

    private void Start()
    {
        subjectUI.ShowSubjects();
    }
}