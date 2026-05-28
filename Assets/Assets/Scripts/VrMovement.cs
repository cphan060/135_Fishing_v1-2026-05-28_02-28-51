using UnityEngine;

public class VRMovement : MonoBehaviour
{
    public Transform head; // CenterEyeAnchor
    public float moveSpeed = 2f;

    void Update()
    {
        Vector2 input = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);

        // PC keyboard fallback
        if (input == Vector2.zero)
        {
            input = new Vector2(
                Input.GetAxis("Horizontal"),
                Input.GetAxis("Vertical")
            );
        }

        Vector3 forward = head.forward;
        Vector3 right = head.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = forward * input.y + right * input.x;

        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }
}