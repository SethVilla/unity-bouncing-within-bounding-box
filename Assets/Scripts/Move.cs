using UnityEngine;

public class Move : MonoBehaviour
{
    public Vector3 Velocity = Vector3.zero;
    public GameObject BoundingVolume;

    private float smooth = 50.0f;
    public float tumbleSpeed = 90.0f;
    private Vector3 initialScale;
    private float pulseAngle = 0f;
    public float pulseSpeed = 3.0f;
    public float minPulseScale = 0.3f;
    public float maxPulseScale = 2.0f;

    void Start()
    {
        initialScale = transform.localScale;
    }

    void Update()
    {
        Vector3 size = BoundingVolume.transform.localScale / 2.0f;
        Vector3 position = transform.position + Velocity * Time.deltaTime;

        // X axis
        if (position.x < -size.x)
        {
            position.x = -size.x;
            Velocity.x = -Velocity.x;
        }
        else if (position.x > size.x)
        {
            position.x = size.x;
            Velocity.x = -Velocity.x;
        }

        // Y axis
        if (position.y < -size.y)
        {
            position.y = -size.y;
            Velocity.y = -Velocity.y;
        }
        else if (position.y > size.y)
        {
            position.y = size.y;
            Velocity.y = -Velocity.y;
        }

        // Z axis
        if (position.z < -size.z)
        {
            position.z = -size.z;
            Velocity.z = -Velocity.z;
        }
        else if (position.z > size.z)
        {
            position.z = size.z;
            Velocity.z = -Velocity.z;
        }

        transform.position = position;

        Vector3 tumbleAxis = new Vector3(Velocity.y, Velocity.x, Velocity.x + Velocity.y);
        if (tumbleAxis.sqrMagnitude < 1e-4f)
        {
            tumbleAxis = Vector3.up;
        }
        tumbleAxis.Normalize();
        float deltaAngle = tumbleSpeed * Time.deltaTime;
        transform.rotation *= Quaternion.AngleAxis(deltaAngle, tumbleAxis);
        
        pulseAngle += Time.deltaTime * pulseSpeed;
        float normalized = (Mathf.Cos(pulseAngle) + 1.0f) * 0.5f; // 0..1
        float scale = Mathf.Lerp(minPulseScale, maxPulseScale, normalized);
        transform.localScale = initialScale * scale;
    }
}
