using UnityEngine;

// Arka plan katmani kameranin hareketinin bir kismi kadar kayar
// 1 = kamerayla birlikte (cok uzak), 0 = yerinde, eksi = kameraya yakin
public class Parallax : MonoBehaviour
{
    public Transform cam;
    public float amount = 0.5f;

    void LateUpdate()
    {
        transform.position = new Vector3(cam.position.x * amount, transform.position.y, transform.position.z);
    }
}
