using UnityEngine;

// Kamera oyuncuyu sadece sag-sol takip eder
public class CameraFollow : MonoBehaviour
{
    public Transform hero;
    public float limit = 3.5f;
    public float smooth = 4f;

    void LateUpdate()
    {
        float x = Mathf.Clamp(hero.position.x, -limit, limit);
        Vector3 target = new Vector3(x, transform.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, target, smooth * Time.deltaTime);
    }
}
