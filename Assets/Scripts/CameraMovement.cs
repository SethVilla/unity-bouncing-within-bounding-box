using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public Transform target;
    public float distance = 10f;
    public float speed = 10f;
    
    private float angle = 0f;
    
    void LateUpdate()
    {
        if (target == null) return;
        
        angle += speed * Time.deltaTime;
        
        float x = Mathf.Sin(angle) * distance;
        float z = Mathf.Cos(angle) * distance;
        
        Vector3 position = target.position + new Vector3(x, 0, z);
        transform.position = position;
        transform.LookAt(target);
    }
}
