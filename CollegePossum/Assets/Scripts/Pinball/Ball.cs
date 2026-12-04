using UnityEngine;

public class Ball : MonoBehaviour
{
    // Ball Variables.
    private float stuckTime = 1.5f;
    private float stuckSpeed = 0.1f;
    private float unstuckForce = 10f;

    [SerializeField] private Transform innerCircle;
    private float scale = 0.07f;
    private Vector3 storedScale;

    private Rigidbody2D rb;
    private float stuckTimer = 0f;

    public bool touchedByPaddle = false;

    // Finds the Ball's Rigidbody.
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        storedScale = innerCircle.localScale;
    }

    private void Update()
    {
        // If the ball is stuck, add a force in a randomized direction until it
        // becomes unstuck.
        if (touchedByPaddle)
        {
            innerCircle.localScale -= Vector3.one * scale * Time.deltaTime;

            if (innerCircle.localScale.x <= 0 || innerCircle.localScale.y <= 0)
            {
                PinballManager.Instance.RemoveBall();
                Destroy(gameObject);
                return;
            }
            
        }
        // innerCircle.localScale -= Vector3.one * scale * Time.deltaTime;

        // if (innerCircle.localScale.x <= 0 || innerCircle.localScale.y <= 0)
        // {
        //     PinballManager.Instance.RemoveBall();
        //     Destroy(gameObject);
        //     return;
        // }

        if (rb.linearVelocity.magnitude < stuckSpeed)
        {
            stuckTimer += Time.deltaTime;

            if (stuckTimer >= stuckTime)
            {
                Vector2 dir = Random.insideUnitCircle.normalized;
                rb.AddForce(dir * unstuckForce, ForceMode2D.Impulse);
                stuckTimer = 0f;
            }
        }
        else
        {
            stuckTimer = 0f;
        }
    }

    // Checks if ball touched paddle. This products peg HP, disables the black hole,
    // and disables score until set as true.
    private void OnCollisionEnter2D(Collision2D c)
    {
        if (c.gameObject.CompareTag("Paddle"))
        {
            touchedByPaddle = true;
            Debug.Log("ball touched paddle!");
        }

        if (c.gameObject.CompareTag("Pin"))
        {
            innerCircle.localScale = storedScale;
        }
    }
}
