using System.Collections;
using UnityEngine;

// Boss: birkac saniyede bir rastgele saldirir, cani bitince 2. faza gecer
public class Boss : MonoBehaviour
{
    public HeroPlayer heroPlayer;
    public UIManager uiManager;
    public Animator bossAnim;
    public SpriteRenderer bossSprite;

    public GameObject projectile;   // prefab: ruh topu
    public GameObject minion;       // prefab: minyon
    public Transform throwPoint;    // topun ciktigi yer
    public GameObject scytheArea;   // tirpanin vurdugu alan

    public ParticleSystem castEffect;
    public ParticleSystem scytheEffect;
    public ParticleSystem hurtEffect;
    public ParticleSystem rageEffect;

    public AudioSource music;       // arka plan muzigi, 1. faz sarkisiyla baslar
    public AudioClip phaseTwoMusic; // 2. faz sarkisi

    public AudioSource bossAudio;
    public AudioClip castSound, scytheSound, roarSound, deathSound;

    public int health = 100;
    public int phase = 1;
    public bool isAlive = true;
    public float speed = 3.5f;
    public float waitTime = 1.8f;   // iki saldiri arasi bekleme

    bool attacking = false;
    bool canGetHurt = true;
    Color normalColor = Color.white;

    void Start()
    {
        // saldirilar oyun bitene kadar doner
        StartCoroutine(AttackLoop());
    }

    // oyuncuya yuru, rastgele bir saldiri sec, bastan basla
    IEnumerator AttackLoop()
    {
        float timer = 0f;
        while (timer < waitTime && heroPlayer.isAlive == true)
        {
            WalkToHero(speed * 0.6f);
            timer += Time.deltaTime;
            yield return null;      // bir sonraki kareyi bekle
        }
        bossAnim.SetBool("Walk", false);

        if (heroPlayer.isAlive == true)
        {
            LookAtHero();
            int attackNumber = Random.Range(0, 4);    // 0, 1, 2 veya 3

            if (attackNumber == 0 || attackNumber == 1)
                yield return StartCoroutine(ThrowBall());
            else if (attackNumber == 2)
                yield return StartCoroutine(ScytheAttack());
            else
                yield return StartCoroutine(CallMinion());

            StartCoroutine(AttackLoop());
        }
    }

    // oyuncu uzaktaysa ona dogru bir adim atar
    void WalkToHero(float walkSpeed)
    {
        LookAtHero();
        float distance = heroPlayer.transform.position.x - transform.position.x;

        if (Mathf.Abs(distance) > 3f)
        {
            bossAnim.SetBool("Walk", true);
            transform.Translate(Vector2.right * Mathf.Sign(distance) * walkSpeed * Time.deltaTime);
        }
        else
        {
            bossAnim.SetBool("Walk", false);
        }
    }

    void LookAtHero()
    {
        // resim sola bakiyor, oyuncu sagdaysa ters cevir
        if (heroPlayer.transform.position.x > transform.position.x)
            transform.localScale = new Vector3(-1, 1, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);
    }

    // 1. saldiri: oyuncuya dogru ruh topu atar (2. fazda 3 tane)
    IEnumerator ThrowBall()
    {
        attacking = true;

        int ballCount = 1;
        if (phase == 2)
            ballCount = 3;

        bossAnim.SetTrigger("Cast");
        castEffect.Play();
        bossAudio.PlayOneShot(castSound);
        yield return new WaitForSeconds(0.5f);

        for (int i = 0; i < ballCount; i++)
        {
            GameObject ball = Instantiate(projectile, throwPoint.position, Quaternion.identity);
            Vector3 way = heroPlayer.transform.position - throwPoint.position;
            ball.GetComponent<Projectile>().direction = way.normalized;
            yield return new WaitForSeconds(0.35f);
        }

        attacking = false;
    }

    // 2. saldiri: oyuncuya yurur ve tirpan sallar
    IEnumerator ScytheAttack()
    {
        float walkTime = 0f;

        while (walkTime < 2.5f && Mathf.Abs(heroPlayer.transform.position.x - transform.position.x) > 3f)
        {
            WalkToHero(speed);
            walkTime += Time.deltaTime;
            yield return null;
        }

        bossAnim.SetBool("Walk", false);
        attacking = true;
        bossAnim.SetTrigger("Attack");
        yield return new WaitForSeconds(0.4f);

        scytheArea.SetActive(true);
        scytheEffect.Play();
        bossAudio.PlayOneShot(scytheSound);
        yield return new WaitForSeconds(0.2f);

        scytheArea.SetActive(false);
        yield return new WaitForSeconds(0.4f);
        attacking = false;
    }

    // 3. saldiri: minyon cagirir, ayni anda en fazla 2 tane olur
    IEnumerator CallMinion()
    {
        if (GameObject.FindGameObjectsWithTag("Minion").Length < 2)
        {
            attacking = true;
            bossAnim.SetTrigger("Cast");
            castEffect.Play();
            bossAudio.PlayOneShot(castSound);
            yield return new WaitForSeconds(0.5f);

            GameObject newMinion = Instantiate(minion, transform.position, Quaternion.identity);
            newMinion.GetComponent<Minion>().heroPlayer = heroPlayer;
            yield return new WaitForSeconds(0.4f);
            attacking = false;
        }
        else
        {
            yield return StartCoroutine(ThrowBall());
        }
    }

    public void Hurt(int damage)
    {
        if (isAlive == false || canGetHurt == false)
            return;

        health = Mathf.Clamp(health - damage, 0, 100);
        uiManager.ShowBossHealth(health);
        hurtEffect.Play();

        bossSprite.color = new Color(1f, 0.4f, 0.4f);
        Invoke("ResetColor", 0.12f);

        if (health <= 0 && phase == 1)
            StartPhaseTwo();
        else if (health <= 0)
            Death();
        else if (attacking == false)
            bossAnim.SetTrigger("Hurt");
    }

    void ResetColor()
    {
        bossSprite.color = normalColor;
    }

    void StopAttack()
    {
        StopAllCoroutines();
        scytheArea.SetActive(false);
        bossAnim.SetBool("Walk", false);
        attacking = false;
    }

    void StartPhaseTwo()
    {
        StopAttack();
        phase = 2;
        canGetHurt = false;
        StartCoroutine(PhaseTwo());
    }

    // golgeye donusur, ofkeli halde geri dogar
    IEnumerator PhaseTwo()
    {
        bossAnim.SetTrigger("Rage");
        yield return new WaitForSeconds(1f);

        normalColor = new Color(1f, 0.55f, 0.55f);
        bossSprite.color = normalColor;
        rageEffect.Play();
        bossAudio.PlayOneShot(roarSound);
        uiManager.ShowPhaseTwo();
        music.clip = phaseTwoMusic; // sarkiyi degistir
        music.Play();
        yield return new WaitForSeconds(1f);

        health = 100;
        uiManager.ShowBossHealth(health);
        speed = 5.5f;
        waitTime = 1f;
        canGetHurt = true;
        StartCoroutine(AttackLoop());
    }

    public void Death()
    {
        isAlive = false;
        heroPlayer.hasWon = true;   // artik hasar almasin
        StopAttack();
        rageEffect.Stop();
        music.Stop();
        bossAudio.PlayOneShot(deathSound);
        bossAnim.SetBool("Death", true);

        // kalan minyonlar da olsun
        foreach (GameObject m in GameObject.FindGameObjectsWithTag("Minion"))
            m.GetComponent<Minion>().Death();

        Invoke("HideBoss", 1f);     // olum animasyonu bitince kaybolsun
        uiManager.Invoke("ShowWin", 1.5f);
    }

    void HideBoss()
    {
        bossSprite.enabled = false;
    }
}
