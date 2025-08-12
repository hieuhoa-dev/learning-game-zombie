
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private int currentEnergy;
    [SerializeField] private int energyThreshold = 3;
    [SerializeField] private GameObject boss;
    [SerializeField] private GameObject enemySpawner;
    private bool bossCalled = false;

    [SerializeField] private Image energyBar;
    [SerializeField] private Image HpBossBar;
    [SerializeField] private GameObject energyBarUI;
    [SerializeField] private GameObject HpBossBarUI;
    [SerializeField] private GameObject BossEnemy;
    [SerializeField] private GameObject Red;
    //private BossEnemy BossEnemy1;

    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject gameOverMenu;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject winMenu;

    [SerializeField] private AudioManager audioManager;
    [SerializeField] private CinemachineCamera cam;


    private float zoom;
    private float zoomMultiplier = 4f;
    private float minZoom = 5f;
    private float maxZoom = 10f;
    private float velocity = 0f;
    private float smoothTime = 0.25f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentEnergy = 0;
        boss.SetActive(false);
        UpdateEnergyBar();
        HideHpBoss();
        MainMenu();
        Red.SetActive(false);
        audioManager.StopAudioGame();
        zoom = cam.Lens.OrthographicSize;
        cam.Lens.OrthographicSize = 5f;

    }


    public void ZoomOut()
    {
        StartCoroutine(ZoomOutCoroutine());
    }

    private IEnumerator ZoomOutCoroutine()
    {
        // Tăng giá trị zoom để phóng ra (zoom out)
        zoom += 0.2f * zoomMultiplier;
        zoom = Mathf.Clamp(zoom, minZoom, maxZoom);

        // Trong khi hiệu ứng zoom chưa đạt tới giá trị mục tiêu, tiếp tục cập nhật
        while (Mathf.Abs(cam.Lens.OrthographicSize - zoom) > 0.01f)
        {
            float currentZoom = cam.Lens.OrthographicSize;
            cam.Lens.OrthographicSize = Mathf.SmoothDamp(
                currentZoom,
                zoom,
                ref velocity,
                smoothTime);

            // Chờ đến frame kế tiếp
            yield return null;
        }

        // Đảm bảo giá trị zoom cuối cùng đạt đúng giá trị target
        cam.Lens.OrthographicSize = zoom;
    }

    // Update is called once per frame
    void Update()
    {
        //BossEnemy1 = FindAnyObjectByType<BossEnemy>();
        UpdateEnergyHpBoss();
    }
    public void AddEnergy()
    {
        if (bossCalled) return;
        currentEnergy++;
        UpdateEnergyBar();
        if (currentEnergy == energyThreshold)
        {
            CallBoss();
        }
    }

    public void CallBoss()
    {
        bossCalled = true;
        boss.SetActive(true);

        enemySpawner.SetActive(false);
        energyBarUI.SetActive(false);
        HpBossBarUI.SetActive(true);
        Red.SetActive(true);

        audioManager.PlayBossAudio();

        ZoomOut();

    }

    private void UpdateEnergyBar()
    {
        if ((energyBar != null))
        {
            float fillAmount = Mathf.Clamp01((float)currentEnergy / (float)energyThreshold);
            energyBar.fillAmount = fillAmount;
        }

    }
    private void UpdateEnergyHpBoss()
    {
        if (BossEnemy == null)
            return;
        HpBossBar.fillAmount = BossEnemy.GetComponent<BossEnemy>().HpBarBoss;
        //if (BossEnemy1 == null) 
        //    return;
        //HpBossBar.fillAmount = BossEnemy1.HpBarBoss;
    }

    public void HideHpBoss()
    {
        HpBossBarUI.SetActive(false);
    }

    public void MainMenu()
    {
        mainMenu.SetActive(true);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(false);
        Time.timeScale = 0f;
    }

    public void GameOverMenu()
    {
        mainMenu.SetActive(false);
        gameOverMenu.SetActive(true);
        pauseMenu.SetActive(false);
        winMenu.SetActive(false);
        Time.timeScale = 0f;
    }

    public void PauseMenu()
    {
        mainMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(true);
        winMenu.SetActive(false);
        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        mainMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(false);
        winMenu.SetActive(false);
        Time.timeScale = 1f;
        audioManager.PlayDefautAudio();
    }

    public void ResumeGame()
    {
        mainMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(false);
        winMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void WinGame()
    {
        mainMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(false);
        winMenu.SetActive(true);
        Time.timeScale = 0f;
    }

}
