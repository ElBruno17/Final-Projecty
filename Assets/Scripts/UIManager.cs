using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Can barlari, kazandin / kaybettin ekrani ve restart
public class UIManager : MonoBehaviour
{
    public GameObject inGamePanel, endGamePanel;

    public Image heroBar, bossBar;
    public TextMeshProUGUI heroText, bossText;
    public TextMeshProUGUI middleText;   // Phase 2 yazisi
    public TextMeshProUGUI endText;      // You Win / You Lose

    public AudioSource uiAudio;
    public AudioClip winSound, loseSound;

    void Start()
    {
        inGamePanel.SetActive(true);
        endGamePanel.SetActive(false);
        ShowHeroHealth(100);
        ShowBossHealth(100);
        middleText.text = "";
    }

    public void ShowHeroHealth(int health)
    {
        heroBar.fillAmount = health / 100f;
        heroText.text = health.ToString();
    }

    public void ShowBossHealth(int health)
    {
        bossBar.fillAmount = health / 100f;
        bossText.text = health.ToString();
    }

    public void ShowPhaseTwo()
    {
        bossBar.color = new Color(0.95f, 0.25f, 0.2f);
        middleText.text = "Phase 2";
        Invoke("ClearMiddleText", 1.5f);
    }

    void ClearMiddleText()
    {
        middleText.text = "";
    }

    public void ShowWin()
    {
        endText.text = "You Win!";
        uiAudio.PlayOneShot(winSound);
        endText.color = new Color(0.35f, 1f, 0.85f);
        endGamePanel.SetActive(true);
    }

    public void ShowLose()
    {
        endText.text = "You Lose";
        uiAudio.PlayOneShot(loseSound);
        endText.color = new Color(1f, 0.35f, 0.3f);
        endGamePanel.SetActive(true);
    }

    // Restart butonu bunu cagirir
    public void RestartTheGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
