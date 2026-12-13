using UnityEngine;

public class CameraLookAt : MonoBehaviour
{
    public Transform target;
    public float turnSpeed = 5f;

    void LateUpdate()
    {
        if (target == null) return;
        Quaternion rot = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, rot, turnSpeed * Time.deltaTime);
    }
}
