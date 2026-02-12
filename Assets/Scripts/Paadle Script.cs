using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleScript : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // lock the paddle's rotation and movement on x/y axes to keep it on level with track
        rb.constraints =
            RigidbodyConstraints.FreezePositionX |
            RigidbodyConstraints.FreezePositionY |
            RigidbodyConstraints.FreezeRotation;
    }

    void FixedUpdate()
    {
        float input = 0f;

        // Input System
        if (Keyboard.current.dKey.isPressed)
            input = 1f;
        else if (Keyboard.current.aKey.isPressed)
            input = -1f;

        rb.linearVelocity = new Vector3(0f, 0f, input * speed);
    }
}