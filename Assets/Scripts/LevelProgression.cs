
using UnityEngine;

public class LevelProgression : MonoBehaviour
{
    private const string HIGHEST_LEVEL_KEY = "HighestUnlockedLevel";
    private const string SELECTED_LEVEL_KEY = "SelectedLevel";

    public static int GetSelectedLevel()
    {
        return PlayerPrefs.GetInt(SELECTED_LEVEL_KEY, 1);
    }

    public static int GetHighestUnlockedLevel()
    {
        return PlayerPrefs.GetInt(HIGHEST_LEVEL_KEY, 1);
    }

    public static void ResetProgress()
{
    PlayerPrefs.SetInt("HighestUnlockedLevel", 1);
    PlayerPrefs.SetInt("SelectedLevel", 1);

    PlayerPrefs.Save();

    Debug.Log("Semua progres level berhasil di-reset!");
}

    // Panggil ketika pemain berhasil menyelesaikan level
    public static void CompleteCurrentLevel()
    {
        int currentLevel = GetSelectedLevel();
        int highestLevel = GetHighestUnlockedLevel();

        if (currentLevel >= highestLevel && currentLevel < 10)
        {
            PlayerPrefs.SetInt(
                HIGHEST_LEVEL_KEY,
                currentLevel + 1
            );
        }

        PlayerPrefs.Save();

        Debug.Log("Level selesai! Progres berhasil disimpan.");
    }
}
