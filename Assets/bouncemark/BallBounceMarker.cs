using System.IO;
using UnityEngine;

public class BallBounceMarker : MonoBehaviour
{
    [Header("Marker")]
    public GameObject markerPrefab;

    [Header("Ground")]
    public LayerMask groundLayer;

    [Header("Record")]
    public bool recordOnlyFirstBounce = true;

    private bool hasBounced = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (recordOnlyFirstBounce && hasBounced)
            return;

        bool isGround = ((1 << collision.gameObject.layer) & groundLayer) != 0;

        if (!isGround)
            return;

        ContactPoint contact = collision.contacts[0];
        Vector3 bouncePosition = contact.point;

        if (markerPrefab != null)
        {
            Instantiate(
                markerPrefab,
                bouncePosition + Vector3.up * 0.01f,
                Quaternion.identity
            );
        }

        SaveBouncePoint(bouncePosition);

        hasBounced = true;
    }

    private void SaveBouncePoint(Vector3 position)
    {
        string path = Application.persistentDataPath + "/bounce_points.csv";

        if (!File.Exists(path))
        {
            File.WriteAllText(path, "time,x,y,z\n");
        }

        string line =
            $"{Time.time:F3},{position.x:F4},{position.y:F4},{position.z:F4}\n";

        File.AppendAllText(path, line);

        Debug.Log(
            $"Bounce Position Saved: X={position.x:F3}, Y={position.y:F3}, Z={position.z:F3}\nPath: {path}"
        );
    }
}