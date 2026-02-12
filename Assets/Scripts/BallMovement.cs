using UnityEngine;
using System.Collections;

public class BallMovement : MonoBehaviour
{
    public float speed = 10f;
    public float maxBounceAngle = 45f;
    public float speedIncrement = 1.1f; 
    public Transform spawnPoint;

    private Rigidbody rb;
    private GameManager gameManager;
    private AudioSource audioSource;
    private float initialSpeed;
    private float lastWinnerDir = 1f; 
    private MeshRenderer meshRenderer;
    private TrailRenderer trailRenderer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        meshRenderer = GetComponent<MeshRenderer>();
        trailRenderer = GetComponent<TrailRenderer>();
        gameManager = FindFirstObjectByType<GameManager>();
        initialSpeed = speed; 
    }

    void Start()
    {
        rb.useGravity = false;
        // prevents the ball from going through walls at high speeds
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        LaunchBall();
    }

    void LaunchBall()
    {
        if (gameManager.gameOver) return;

       meshRenderer.enabled = true;
    if (trailRenderer != null) 
    {
        trailRenderer.enabled = true;
        trailRenderer.Clear();
    }

    transform.position = spawnPoint.position;
    rb.linearVelocity = new Vector3(lastWinnerDir, 0f, 0f) * speed;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (gameManager.gameOver) return;

        if (collision.gameObject.CompareTag("Paddle"))
        {
            audioSource.pitch = 1f + (speed / 20f); 
            audioSource.Play();

            // determines if the ball is on the left or right of the paddle to decide bounce direction
            float directionX = (transform.position.x > collision.transform.position.x) ? 1f : -1f;

            // calculate where the ball hit the paddle (higher or lower than the center)
            float offset = transform.position.z - collision.transform.position.z;
            float halfHeight = collision.collider.bounds.size.z / 2f;
            float normalizedOffset = Mathf.Clamp(offset / halfHeight, -1f, 1f);
            
            // convert that offset into a radian angle
            float bounceAngle = normalizedOffset * maxBounceAngle * Mathf.Deg2Rad;

            // create a trajectory vector
            Vector3 newDir = new Vector3(directionX * Mathf.Cos(bounceAngle), 0f, Mathf.Sin(bounceAngle));
            
            // ball is changed to random color
            GetComponent<Renderer>().material.color = Random.ColorHSV();
            
            // apply velocity and increment speed for the next hit
            rb.linearVelocity = newDir.normalized * speed;
            speed *= speedIncrement; 
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            Vector3 currentVel = rb.linearVelocity;
            float newZ = -currentVel.z;
            if (Mathf.Abs(newZ) < 0.1f) newZ = (transform.position.z > 0) ? -0.5f : 0.5f;
            rb.linearVelocity = new Vector3(currentVel.x, 0f, newZ).normalized * speed;
            transform.position += rb.linearVelocity * Time.deltaTime;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (gameManager.gameOver) return;

        // Power Up Modifier
        if (other.CompareTag("PowerUp_Speed"))
        {
            speed *= 1.5f; // Boosts speed by 50%
            rb.linearVelocity = rb.linearVelocity.normalized * speed;
            other.gameObject.SetActive(false); // Make power-up disappear
        }
        
        // Stealth Modifier
        if (other.CompareTag("PowerUp_Stealth"))
        {
            StartCoroutine(FlashInvisibility(1.5f)); // Ball disappears for 1.5 seconds
            other.gameObject.SetActive(false);
        }

        // detect goals
        if (other.CompareTag("LeftGoal"))
        {
            gameManager.RightPlayerScores();
            ResetRound(-1f); 
        }
        else if (other.CompareTag("RightGoal"))
        {
            gameManager.LeftPlayerScores();
            ResetRound(1f); 
        }
    }

    private IEnumerator FlashInvisibility(float duration)
    {
        meshRenderer.enabled = false;
    if (trailRenderer != null) trailRenderer.enabled = false;

    yield return new WaitForSeconds(duration);

    // Bring them back
    meshRenderer.enabled = true;
    if (trailRenderer != null) 
    {
        trailRenderer.enabled = true;
        trailRenderer.Clear(); 
    }

    }

    public void ResetRound(float direction)
    {
        speed = initialSpeed; // Reset speed
        lastWinnerDir = direction; 
        rb.linearVelocity = Vector3.zero;
        
        // Tells the manager to reset collectibles
        gameManager.ResetBoardForNewRound();

        CancelInvoke(nameof(LaunchBall)); 
        Invoke(nameof(LaunchBall), 1f);
    }

    public void StopBall()
    {
        rb.linearVelocity = Vector3.zero;
    }
}