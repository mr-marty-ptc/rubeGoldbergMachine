using UnityEngine;

public class SpinnerScript : MonoBehaviour
{
    public float rotationSpeed = 50f;
    void Update()
    {
        transform.Rotate(0f, 0f, Time.deltaTime * rotationSpeed);
    }
}
