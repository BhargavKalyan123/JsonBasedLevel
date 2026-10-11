using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LevelLoaderButton : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI levelIndicatorText;
    private string levelName;

    public void LoadData(int levelNumber,string levelName)
    {
        levelIndicatorText.text = $"Level {levelNumber}";
        this.levelName = levelName;
    }

    public void LoadLevel()
    {
        PlayerPrefs.SetString("LevelToLoad",levelName);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
