using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Rockets")]
    public GameObject rocketPrefab;
    public float fireInterval = 2f;
    public int rocketCount = 4;
    public int maxRockets = 8;

    private float fireTimer;

    void Update()
    {
        HandleMovement();
        HandleShooting();
    }

    void HandleMovement()
    {
        float moveX = 0f, moveY = 0f;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) moveY = 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) moveY = -1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) moveX = -1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) moveX = 1f;

        Vector2 moveDir = new Vector2(moveX, moveY).normalized;
        transform.position += (Vector3)(moveDir * moveSpeed * Time.deltaTime);
    }

    void HandleShooting()
    {
        fireTimer += Time.deltaTime;

        if (fireTimer >= fireInterval)
        {
            FireRockets();
            fireTimer = 0f;
        }
    }

    void FireRockets()
    {
        float angleStep = 360f / rocketCount;
        float angle = 0f;

        for (int i = 0; i < rocketCount; i++)
        {
            float rad = angle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

            GameObject rocket = Instantiate(rocketPrefab, transform.position, Quaternion.identity);
            rocket.GetComponent<Rocket>().SetDirection(dir);

            angle += angleStep;
        }
    }

    public void IncreaseRocketCount()
    {
        if (rocketCount < maxRockets)
            rocketCount++;
    }
}
