using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 4.2f, -7.5f);

    void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, target.position + offset, 1 - Mathf.Exp(-6 * Time.deltaTime));
        transform.LookAt(target.position + Vector3.up * 1.2f);
    }
}
