using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Oyuncu: tuslar, hareket, saldiri, blok, can ve olum
public class HeroPlayer : MonoBehaviour
{
    public Animator heroAnim;
    public Rigidbody2D rb;
    public SpriteRenderer heroSprite;
    public UIManager uiManager;

    public GameObject sword;        // kilicin vurdugu alan, normalde kapali
    public GameObject shield;       // blok yaparken gorunen kalkan
    public ParticleSystem slashEffect;
    public ParticleSystem hurtEffect;
    public ParticleSystem blockEffect;

    public AudioSource heroAudio;
    public AudioClip slashSound;    // kilic savurma
    public AudioClip blockSound;    // blokla karsilama
    public AudioClip hurtSound;
    public AudioClip jumpSound;

    public float speed = 6f;
    public float jumpForce = 14f;
    public float arenaLimit = 11f;  // oyuncu bu sinirin disina cikamaz

    public int health = 100;
    public bool isAlive = true;
    public bool blocking = false;
    public bool hasWon = false;     // boss olunce true olur

    bool onGround = true;
    bool attacking = false;
    bool canGetHurt = true;

    void Update()
    {
        if (isAlive == false)
            return;

        heroAnim.SetBool("Run", false);

        // F basili oldugu surece blok
        blocking = Keyboard.current.fKey.isPressed && onGround == true && attacking == false;
        heroAnim.SetBool("Block", blocking);
        shield.SetActive(blocking);

        if (blocking == true)
            return;

        if (Keyboard.current.aKey.isPressed)
            Run(-1);
        else if (Keyboard.current.dKey.isPressed)
            Run(1);

        if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
            Jump();

        if (Keyboard.current.qKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame)
            Attack();
    }

    // direction: -1 sol, 1 sag
    public void Run(int direction)
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

        // arenanin disina cikmasin
        float x = Mathf.Clamp(transform.position.x, -arenaLimit, arenaLimit);
        transform.position = new Vector3(x, transform.position.y, 0);

        // saldiri sirasinda yon degismesin
        if (attacking == false)
            transform.localScale = new Vector3(direction, 1, 1);

        heroAnim.SetBool("Run", true);
    }

    public void Jump()
    {
        if (onGround == false)
            return;

        onGround = false;
        heroAnim.SetBool("OnGround", false);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        heroAudio.PlayOneShot(jumpSound);
    }

    public void Attack()
    {
        if (attacking == false)
            StartCoroutine(SwingSword());
    }

    IEnumerator SwingSword()
    {
        attacking = true;
        heroAnim.SetTrigger("Attack");
        heroAudio.PlayOneShot(slashSound);

        yield return new WaitForSeconds(0.15f);  // kilic kalkiyor
        sword.SetActive(true);
        slashEffect.Play();

        yield return new WaitForSeconds(0.15f);  // kilic vuruyor
        sword.SetActive(false);

        yield return new WaitForSeconds(0.1f);
        attacking = false;
    }

    public void Hurt(int damage)
    {
        if (isAlive == false || canGetHurt == false || hasWon == true)
            return;

        if (blocking == true)
        {
            damage = damage / 4;   // blok hasarin cogunu keser
            blockEffect.Play();
            heroAudio.PlayOneShot(blockSound);
        }
        else
        {
            heroAnim.SetTrigger("Hurt");
            hurtEffect.Play();
            heroAudio.PlayOneShot(hurtSound);
        }

        health = Mathf.Clamp(health - damage, 0, 100);
        uiManager.ShowHeroHealth(health);

        if (health <= 0)
            Death();
        else
            StartCoroutine(WaitAfterHurt());
    }

    // hasar aldiktan sonra kisa bir sure tekrar hasar almaz
    IEnumerator WaitAfterHurt()
    {
        canGetHurt = false;
        heroSprite.color = new Color(1f, 1f, 1f, 0.5f);
        yield return new WaitForSeconds(0.7f);
        heroSprite.color = Color.white;
        canGetHurt = true;
    }

    public void Death()
    {
        isAlive = false;
        StopAllCoroutines();
        sword.SetActive(false);
        shield.SetActive(false);
        heroAnim.SetBool("Death", true);
        uiManager.Invoke("ShowLose", 1.5f);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = true;
            heroAnim.SetBool("OnGround", true);
        }
    }
}
