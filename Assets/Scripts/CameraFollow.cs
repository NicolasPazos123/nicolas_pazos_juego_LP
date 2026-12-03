using UnityEngine;

// La camara sigue al personaje en horizontal.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float minX = 0f;
    public float fixedY = 1f;

    void LateUpdate()
    {
        if (target == null) return;
        float x = Mathf.Max(target.position.x, minX);
        transform.position = new Vector3(x, fixedY, -10f);
    }
}
