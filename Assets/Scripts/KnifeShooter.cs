
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class KnifeShooter : MonoBehaviour
{
    [Header("Knife Settings")]
    public GameObject knifePrefab;
    public Transform pinContainer;
    public Transform readyKnife;

    [Header("Audio SFX")]
    public AudioSource sfxKnifeThrow;
    public AudioSource sfxKnifeHitWood;
    public AudioSource gameMusic;
    public AudioSource sfxWin;
    public AudioSource sfxLoseDoubleKnife;
    public AudioSource sfxLoseApple;

    [Header("References")]
    public SpinningLog spinningLog;
    public GameObject loseDoubleKnifePanel;
    public GameObject loseApplePanel;
    public GameObject winPanel;
    public TMP_Text knifeCountText;

    [Header("Level Settings")]
    public int knivesToWin = 8;

    [Header("Movement Settings")]
    public float shootSpeed = 12f;
    public float spawnY = -3.5f;

    [Header("Collision Settings")]
    public float knifeCollisionDeg = 8f;
    public float appleCollisionDeg = 10f;

    private bool isShooting;
    private bool isGameStopped;
    private bool willHitApple;

    private int knivesStuck;

    private readonly List<float> attachedAngles = new List<float>();
    private BadApple[] badApples;

    private float currentShotAngle;
    private Vector3 targetPosition;
    private Vector3 targetLocalPosition;
    private Quaternion targetLocalRotation;

    void Start()
    {
        Time.timeScale = 1f;

        if (loseDoubleKnifePanel != null)
            loseDoubleKnifePanel.SetActive(false);

        if (loseApplePanel != null)
            loseApplePanel.SetActive(false);

        if (winPanel != null)
            winPanel.SetActive(false);

        UpdateUI();
    }

    void Update()
    {
        if (isGameStopped || Time.timeScale == 0f)
            return;

        if (!isShooting && IsTapDetected() && !IsPointerOverUI())
        {
            ShootKnife();
        }

        if (isShooting)
        {
            MoveKnife();
        }
    }

    bool IsTapDetected()
    {
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
            return true;

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            return true;

        return false;
    }

    bool IsPointerOverUI()
    {
        if (EventSystem.current == null)
            return false;

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.isPressed)
        {
            int id = Touchscreen.current.primaryTouch.touchId.ReadValue();
            return EventSystem.current.IsPointerOverGameObject(id);
        }

        return EventSystem.current.IsPointerOverGameObject();
    }

    void ShootKnife()
    {
        if (readyKnife == null || pinContainer == null || spinningLog == null)
        {
            Debug.LogWarning("KnifeShooter: Reference belum lengkap!");
            return;
        }

        if (sfxKnifeThrow != null)
            sfxKnifeThrow.Play();

        float angle = spinningLog.RotationDeg - 90f;
        currentShotAngle = Mathf.Repeat(angle, 360f);

        // Periksa tabrakan dengan pisau lain
        foreach (float oldAngle in attachedAngles)
        {
            if (Mathf.Abs(Mathf.DeltaAngle(currentShotAngle, oldAngle)) < knifeCollisionDeg)
            {
                Lose("Knife Collision!");
                return;
            }
        }

        // Periksa tabrakan dengan apel
        willHitApple = false;

        badApples = FindObjectsByType<BadApple>(FindObjectsSortMode.None);

        if (badApples != null)
        {
            foreach (BadApple apple in badApples)
            {
                if (apple == null)
                    continue;

                if (Mathf.Abs(Mathf.DeltaAngle(currentShotAngle, apple.Angle)) < appleCollisionDeg)
                {
                    willHitApple = true;
                    break;
                }
            }
        }

        float radians = angle * Mathf.Deg2Rad;

        targetLocalPosition = new Vector3(
            Mathf.Cos(radians),
            Mathf.Sin(radians),
            0f
        ) * 1.6f;

        targetLocalRotation = Quaternion.Euler(0f, 0f, angle + 90f);

        targetPosition = pinContainer.TransformPoint(targetLocalPosition);

        isShooting = true;
    }

    void MoveKnife()
    {
        readyKnife.position = Vector3.MoveTowards(
            readyKnife.position,
            targetPosition,
            shootSpeed * Time.deltaTime
        );

        if (Vector3.Distance(readyKnife.position, targetPosition) < 0.01f)
        {
            AttachKnife();
        }
    }

    void AttachKnife()
    {
        readyKnife.SetParent(pinContainer);
        readyKnife.localPosition = targetLocalPosition;
        readyKnife.localRotation = targetLocalRotation;

        if (sfxKnifeHitWood != null)
            sfxKnifeHitWood.Play();

        attachedAngles.Add(currentShotAngle);
        isShooting = false;

        // Kalah jika pisau mengenai apel
        if (willHitApple)
        {
            StartCoroutine(LoseRoutine("Apple Collision!"));
            return;
        }

        knivesStuck++;
        UpdateUI();

        // Menang jika semua pisau sudah menancap
        if (knivesStuck >= knivesToWin)
        {
            StartCoroutine(WinRoutine());
            return;
        }

        // Buat pisau berikutnya
        GameObject nextKnife = Instantiate(
            knifePrefab,
            new Vector3(0f, spawnY, 0f),
            Quaternion.identity
        );

        readyKnife = nextKnife.transform;
    }

    void UpdateUI()
    {
        if (knifeCountText != null)
            knifeCountText.text = knivesStuck + " / " + knivesToWin;
    }

    void StopGameMusic()
    {
        if (gameMusic != null && gameMusic.isPlaying)
        {
            gameMusic.Stop();
        }
    }

    void Lose(string reason)
    {
        isGameStopped = true;
        isShooting = false;

        if (spinningLog != null)
            spinningLog.enabled = false;

        StopGameMusic();

        Time.timeScale = 0f;

        if (reason == "Knife Collision!")
        {
            if (sfxLoseDoubleKnife != null)
                sfxLoseDoubleKnife.Play();

            if (loseDoubleKnifePanel != null)
                loseDoubleKnifePanel.SetActive(true);
        }
        else if (reason == "Apple Collision!")
        {
            if (sfxLoseApple != null)
                sfxLoseApple.Play();

            if (loseApplePanel != null)
                loseApplePanel.SetActive(true);
        }

        Debug.Log("GAME STOPPED - " + reason);
    }

    IEnumerator LoseRoutine(string reason)
    {
        isGameStopped = true;

        if (spinningLog != null)
            spinningLog.enabled = false;

        yield return new WaitForSecondsRealtime(0.5f);

        Lose(reason);
    }

    IEnumerator WinRoutine()
    {
        isGameStopped = true;

        if (spinningLog != null)
            spinningLog.enabled = false;

        yield return new WaitForSecondsRealtime(0.5f);

        StopGameMusic();

        Time.timeScale = 0f;

        if (sfxWin != null)
            sfxWin.Play();

        LevelProgression.CompleteCurrentLevel();

        if (winPanel != null)
            winPanel.SetActive(true);

        Debug.Log("YOU WIN!");
    }

    // Tombol Retry
    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Tombol Next Level
    public void NextLevel()
{
    Time.timeScale = 1f;

    int nextLevel = LevelProgression.GetSelectedLevel() + 1;

    PlayerPrefs.SetInt("SelectedLevel", nextLevel);
    PlayerPrefs.Save();

    string sceneName = "GameScene " + (nextLevel - 1);

    SceneManager.LoadScene(sceneName);
}
    // Tombol Home
    public void Home()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScene");
    }
}
