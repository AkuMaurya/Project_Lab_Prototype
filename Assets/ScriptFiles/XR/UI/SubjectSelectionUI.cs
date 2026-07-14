using UnityEngine;

public class SubjectSelectionUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowSubjects()
    {

        // Logic to display subjects for selection
    }

    public void SelectSubject(string subjectId)
    {
        SubjectManager.Instance.LoadLabs(subjectId);
    }
}
