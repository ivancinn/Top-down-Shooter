using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;


//todo el codigo para manejar los puntos, para volver a jugar y tiene un poco de guardar data
public class LevelManager : MonoBehaviour
{
    public static LevelManager manager;

    public GameObject DeathScreen;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highscoreText;

    public SaveData data;

    public int Score;

    private void Awake()
    {
        manager = this;
        SaveSystem.Initialize();

        data = new SaveData(0);
    }

    public void GameOver()
    {
        DeathScreen.SetActive(true);
        scoreText.text = "Puntos: " + Score.ToString();

        string loadedData = SaveSystem.Load("save");
        if (loadedData != null)
        {
            data = JsonUtility.FromJson<SaveData>(loadedData);
        }

        if (data.highScore < Score)
        {
            data.highScore = Score;
        }

        highscoreText.text = "PuntuacionMaxima: " + data.highScore.ToString();

        string saveData = JsonUtility.ToJson(data);
        SaveSystem.Save("save", saveData);

    }
    
    public void ReplayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void IncreaseScore(int amount)
    {
        Score += amount;
    }
}

[System.Serializable]
public class SaveData
{
    public int highScore;
    
    public SaveData (int _hs)
    {
        highScore = _hs;
    }
}