using UnityEngine;
using UnityEngine.UI;

public class JointController : MonoBehaviour
{
    [SerializeField] private Transform joint;
    [SerializeField] private Slider slider;
    [SerializeField] private Vector3 axis;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        joint.localRotation = Quaternion.Euler(axis * slider.value);
    }
}
