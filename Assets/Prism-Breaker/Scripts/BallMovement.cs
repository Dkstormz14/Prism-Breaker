using UnityEngine;

public class BallMovement : MonoBehaviour
{
   public new Rigidbody2D rigidbody2D { get; private set; }
    public float speed = 500f;

    private void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Invoke(nameof(SetRandomTrajectory), 1f);
    }
    
   
       private void SetRandomTrajectory()
    {
        Vector2 direction = new Vector2(
            Random.Range(-1f, 1f),
            1f
        ).normalized;

        rigidbody2D.linearVelocity = direction * speed;
    }
}

