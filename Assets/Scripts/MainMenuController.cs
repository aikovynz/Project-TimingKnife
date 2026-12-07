
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene")]
    public string gameplaySceneName = "GameScene";

    [Header("Panel")]
    public GameObject settingsPanel;
    public GameObject levelPanel;
    public GameObject Credit;

    [Header("Level Buttons")]
    public Button[] levelButtons;

    private const string HIGHEST_LEVEL_KEY = "HighestUnlockedLevel";
    private const string SELECTED_LEVEL_KEY = "SelectedLevel";

    [System.Serializable]
    public class LevelButtonData
    {
        public Button button;
        public Image buttonImage;
        public Sprite lockedSprite;
        public Sprite unlockedSprite;
    }

    public LevelButtonData[] levelButtonData;

    void Start()
    {
        if (!PlayerPrefs.HasKey(HIGHEST_LEVEL_KEY))
        {
            PlayerPrefs.SetInt(HIGHEST_LEVEL_KEY, 1);
            PlayerPrefs.Save();
        }

        UpdateLevelButtons();

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (levelPanel != null)
            levelPanel.SetActive(false);
    }

    // Tombol PLAY
    public void PlayGame()
    {
        int highestLevel = PlayerPrefs.GetInt(HIGHEST_LEVEL_KEY, 1);

        SelectLevel(highestLevel);
    }

    // Tombol SETTING
    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }
    public void OpenCredit()
    {
        if (Credit != null)
            Credit.SetActive(true);
    }

    public void CloseCredit()
    {
        if (Credit != null)
            Credit.SetActive(false);
    }

    // Tombol LEVEL
    public void OpenLevels()
    {
        UpdateLevelButtons();

        if (levelPanel != null)
            levelPanel.SetActive(true);
    }

    public void CloseLevels()
    {
        if (levelPanel != null)
            levelPanel.SetActive(false);
    }

    // Memperbarui status tombol level
    public void UpdateLevelButtons()
    {
        int highestLevel = PlayerPrefs.GetInt(HIGHEST_LEVEL_KEY, 1);

        for (int i = 0; i < levelButtonData.Length; i++)
        {
            int levelNumber = i + 1;
            bool isUnlocked = levelNumber <= highestLevel;

            if (levelButtonData[i].button != null)
                levelButtonData[i].button.interactable = isUnlocked;

            if (levelButtonData[i].buttonImage != null)
            {
                levelButtonData[i].buttonImage.sprite = isUnlocked
                    ? levelButtonData[i].unlockedSprite
                    : levelButtonData[i].lockedSprite;
            }
        }
    }

    // Memilih dan membuka scene sesuai level
    public void SelectLevel(int levelNumber)
{
    int highestLevel = PlayerPrefs.GetInt(HIGHEST_LEVEL_KEY, 1);

    if (levelNumber < 1 || levelNumber > highestLevel)
        return;

    PlayerPrefs.SetInt(SELECTED_LEVEL_KEY, levelNumber);
    PlayerPrefs.Save();

    string sceneName = levelNumber == 1
        ? "GameScene"
        : "GameScene " + (levelNumber - 1);

    SceneManager.LoadScene(sceneName);
}

    // Tombol EXIT
    public void ExitGame()
    {
        Debug.Log("Keluar dari Timing Knife");
        Application.Quit();
    }
}
