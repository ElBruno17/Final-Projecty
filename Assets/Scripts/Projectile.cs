using UnityEngine;

// Boss'un attigi ruh topu: duz gider, oyuncuya veya yere degince patlar
public class Projectile : MonoBehaviour
{
    public Vector3 direction = Vector3.left;
    public float speed = 8f;
    public int damage = 12;

    public GameObject ball;
    public ParticleSystem explosion;
    public AudioSource explosionSound;

    bool isHit = false;

    void Start()
    {
        Destroy(gameObject, 5f);  // hicbir seye degmezse kendi kendine silinir
    }

    void Update()
    {
        if (isHit == false)
            transform.Translate(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (isHit == true)
            return;

        if (collision.CompareTag("Hero"))
        {
            collision.GetComponent<HeroPlayer>().Hurt(damage);
            Explode();
        }
        else if (collision.CompareTag("Ground"))
        {
            Explode();
        }
    }

    void Explode()
    {
        isHit = true;
        ball.SetActive(false);
        explosion.Play();
        explosionSound.Play();
        Destroy(gameObject, 1f);
    }
}
