using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 direction;

    public float speed = 30f;
    public float MaxBounceAngle = 75f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void ResetPaddle()
    {
        this.transform.position = new Vector2(0f, this.transform.position.y);
        this.rb.linearVelocity = Vector2.zero;
    }

    private void Update()
    {
        direction = Vector2.zero;

        // if (Keyboard.current == null)
        //   return;

        //  if (Keyboard.current.aKey.isPressed ||
        //    Keyboard.current.leftArrowKey.isPressed)
        //{
        //  direction = Vector2.left;
        //}
        //else if (Keyboard.current.dKey.isPressed ||
        //        Keyboard.current.rightArrowKey.isPressed)
        //{
        //  direction = Vector2.right;
        //}

        // Touchscreen joystick controls
        if (Gamepad.current != null)
        {
            Vector2 stickInput = Gamepad.current.leftStick.ReadValue();

            if (Mathf.Abs(stickInput.x) > 0.1f)
            {
                direction = new Vector2(stickInput.x, 0f);
            }
        }
    }

    private void FixedUpdate()
    {
        if (this.direction != Vector2.zero)
        {
            rb.AddForce(this.direction * speed);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        BallMovement ball = collision.gameObject.GetComponent<BallMovement>();

        if (ball != null)
        {
            Vector3 paddlePosition = this.transform.position;
            Vector2 contactPoint = collision.GetContact(0).point;

            float offset = paddlePosition.x - contactPoint.x;
            float width = collision.otherCollider.bounds.size.x / 2;

            float currentAngle = Vector2.SignedAngle(Vector2.up, ball.rigidbody2D.linearVelocity);
            float bounceAngle = (offset / width) * this.MaxBounceAngle;
            float newAngle = Mathf.Clamp(currentAngle + bounceAngle, -this.MaxBounceAngle, this.MaxBounceAngle);

            Quaternion rotation = Quaternion.AngleAxis(newAngle, Vector3.forward);
            ball.rigidbody2D.linearVelocity = rotation * Vector3.up * ball.rigidbody2D.linearVelocity.magnitude;
        }
    }

}
