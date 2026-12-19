using System.Collections;
using UnityEngine;

// Minyon: oyuncuya yurur, yaklasinca vurur
public class Minion : MonoBehaviour
{
    public HeroPlayer heroPlayer;   // Boss dogururken dolduruyor
    public Animator minionAnim;
    public GameObject hitArea;
    public ParticleSystem attackEffect;
    public ParticleSystem hurtEffect;

    public AudioSource minionAudio;
    public AudioClip attackSound, deathSound;

    public float speed = 2.5f;
    public int health = 6;

    bool isAlive = true;
    bool attacking = false;

    void Update()
    {
        if (isAlive == false || attacking == true)
            return;

        if (heroPlayer.isAlive == false)
        {
            minionAnim.SetBool("Walk", false);
            return;
        }

        float distance = heroPlayer.transform.position.x - transform.position.x;

        // resim sola bakiyor, oyuncu sagdaysa ters cevir
        if (distance > 0)
            transform.localScale = new Vector3(-1, 1, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);

        if (Mathf.Abs(distance) > 1.6f)
        {
            minionAnim.SetBool("Walk", true);
            transform.Translate(Vector2.right * Mathf.Sign(distance) * speed * Time.deltaTime);
        }
        else
        {
            StartCoroutine(Attack());
        }
    }

    IEnumerator Attack()
    {
        attacking = true;
        minionAnim.SetBool("Walk", false);
        minionAnim.SetTrigger("Attack");

        yield return new WaitForSeconds(0.4f);
        hitArea.SetActive(true);
        attackEffect.Play();
        minionAudio.PlayOneShot(attackSound);

        yield return new WaitForSeconds(0.2f);
        hitArea.SetActive(false);

        yield return new WaitForSeconds(1.2f);
        attacking = false;
    }

    public void Hurt(int damage)
    {
        if (isAlive == false)
            return;

        health -= damage;
        hurtEffect.Play();

        if (health <= 0)
            Death();
        else if (attacking == false)
            minionAnim.SetTrigger("Hurt");
    }

    public void Death()
    {
        isAlive = false;
        StopAllCoroutines();
        hitArea.SetActive(false);
        GetComponent<Collider2D>().enabled = false;
        minionAnim.SetBool("Death", true);
        minionAudio.PlayOneShot(deathSound);
        Destroy(gameObject, 1f);
    }
}
