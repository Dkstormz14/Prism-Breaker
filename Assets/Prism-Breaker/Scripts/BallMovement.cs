using UnityEngine;

public class BallMovement : MonoBehaviour
{
   public new Rigidbody2D rigidbody2D { get; private set; }
    public float speed = 500f;

    private void Awake()
    {
        this.rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Invoke(nameof(SetRandomTrajectory), 1f);
    }


    public void ResetBall()
    {
        this.transform.position = Vector2.zero;
        this.rigidbody2D.linearVelocity = Vector2.zero;
        Invoke(nameof(SetRandomTrajectory), 1f);
    }

    private void SetRandomTrajectory()
    {
        Vector2 force = Vector2.zero;
        force.x = Random.Range(-1f, 1f);
        force.y = -1f;

        this.rigidbody2D.AddForce(force.normalized * this.speed);
    }
}

