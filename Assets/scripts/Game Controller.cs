using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameController : MonoBehaviour
{

    public int totalScore;
    public Text scoreTexte;

    public GameObject gameOver;

    public static GameController instance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
    }

    public void UpdateScoreTexte()
    {
        scoreTexte.text = totalScore.ToString();
    }

    public void ShowGameOver()
    {
        gameOver.SetActive(true);
    }
    
    public void RestarGAme(string lvlName)
    {
        SceneManager.LoadScene(lvlName);
    }

}
