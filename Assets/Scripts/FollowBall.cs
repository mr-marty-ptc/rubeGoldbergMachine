using UnityEngine;

public class FollowBall : MonoBehaviour
{
    public GameObject target;
    public Vector3 offset;

    void Update()
    {
        if (target != null)
        {
            transform.position = target.transform.position + offset;
        }
    }
}
