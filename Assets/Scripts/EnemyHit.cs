using UnityEngine;

// Dusman saldirilarinin alani (tirpan): oyuncuya hasar verir
public class EnemyHit : MonoBehaviour
{
    public int damage = 15;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hero"))
            collision.GetComponent<HeroPlayer>().Hurt(damage);
    }
}
