using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    [Header("Ball")]
    public GameObject ballPrefab;
    public Transform launchPoint;
    public Transform targetPoint;

    [Header("Launch")]
    public float apexHeight = 2.5f;
    public float interval = 2.5f;
    public float ballRadius = 0.0335f; // 실제 테니스공 반지름 약 3.35cm

    [Header("Ground Detection")]
    public LayerMask groundLayer;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            LaunchBall();
            timer = 0f;
        }
    }

    void LaunchBall()
    {
        Vector3 bouncePoint = GetBouncePointOnGround();

        GameObject ball = Instantiate(ballPrefab, launchPoint.position, Quaternion.identity);
        Rigidbody rb = ball.GetComponent<Rigidbody>();

        rb.linearVelocity = CalculateVelocityToPoint(
            launchPoint.position,
            bouncePoint,
            apexHeight
        );

        // 약한 전방 회전
        rb.angularVelocity = new Vector3(-25f, 0f, 0f);

        Destroy(ball, 8f);
    }

    Vector3 GetBouncePointOnGround()
    {
        Vector3 rayStart = targetPoint.position + Vector3.up * 10f;

        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, 30f, groundLayer))
        {
            // 공의 중심이 바닥보다 반지름만큼 위에 있어야 함
            return hit.point + Vector3.up * ballRadius;
        }

        // Raycast 실패 시 임시 fallback
        return targetPoint.position + Vector3.up * ballRadius;
    }

    Vector3 CalculateVelocityToPoint(Vector3 start, Vector3 end, float apex)
    {
        float gravity = Mathf.Abs(Physics.gravity.y);

        float startY = start.y;
        float endY = end.y;

        float apexY = Mathf.Max(startY, endY) + apex;

        float timeUp = Mathf.Sqrt(2f * (apexY - startY) / gravity);
        float timeDown = Mathf.Sqrt(2f * (apexY - endY) / gravity);
        float totalTime = timeUp + timeDown;

        Vector3 horizontal = new Vector3(end.x - start.x, 0f, end.z - start.z);
        Vector3 velocityXZ = horizontal / totalTime;

        float velocityY = Mathf.Sqrt(2f * gravity * (apexY - startY));

        return velocityXZ + Vector3.up * velocityY;
    }
}