using UnityEngine;

public class PlayerMoveCC : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = -9.8f;
    public float pushForce = 2f;   // lực đẩy vật

    CharacterController controller;
    Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector3 move = Vector3.zero;

        if (Input.GetKey(KeyCode.W)) move += Vector3.forward;
        if (Input.GetKey(KeyCode.S)) move += Vector3.back;
        if (Input.GetKey(KeyCode.A)) move += Vector3.left;
        if (Input.GetKey(KeyCode.D)) move += Vector3.right;

        controller.Move(move * speed * Time.deltaTime);

        // Gravity giả cho CharacterController
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    // 🔥 PHẦN ĐẨY RIGIDBODY (QUAN TRỌNG)
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.collider.attachedRigidbody;

        // Không có Rigidbody hoặc Rigidbody bị khóa
        if (rb == null || rb.isKinematic) return;

        // Không đẩy theo phương Y (tránh hất lên trời)
        Vector3 pushDir = hit.moveDirection;
        pushDir.y = 0;

        rb.AddForce(pushDir * pushForce, ForceMode.Impulse);
    }
}
