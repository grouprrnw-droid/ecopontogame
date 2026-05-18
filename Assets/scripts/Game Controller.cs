using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [Header("Sistema de Pontuação")]
    public int totalScore;
    public Text scoreTexte;

    [Header("Painéis de UI")]
    public GameObject gameOver;
    public GameObject painelPausa; 
    private bool jogoPausado = false;

    [Header("Configurações de Áudio")]
    public AudioSource somMorte;
    public AudioSource somEsmagar;
    public AudioSource somColeta;
    public AudioSource somPlataforma;
    public AudioSource somTrampolim;
    public AudioSource somVentilador;
    public AudioSource somVitoria;

    public static GameController instance;

    void Start()
    {
        instance = this;
        Time.timeScale = 1f; 
    }

    void Update()
    {
        // Atalho para pausar (Esc)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (jogoPausado) Continuar();
            else Pausar();
        }

        // Atalho para reiniciar (Enter ou R) - Só funciona na tela de Game Over
        if (gameOver != null && gameOver.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.R))
            {
                RestarGAme();
            }
        }
    }

    public void UpdateScoreTexte()
    {
        if (scoreTexte != null)
        {
            scoreTexte.text = totalScore.ToString();
        }
    }

    // --- FUNÇÕES DE SOM ---

    public void ShowGameOver()
    {
        if(somMorte != null) somMorte.Play();
        gameOver.SetActive(true);
    }

    public void TocarSomEsmagar()
    {
        if(somEsmagar != null) somEsmagar.Play();
    }

    public void TocarSomColeta()
    {
        if(somColeta != null) somColeta.Play();
    }

    public void TocarSomPlataforma()
    {
        if(somPlataforma != null) somPlataforma.Play();
    }

    public void TocarSomTrampolim()
    {
        if(somTrampolim != null) somTrampolim.Play();
    }

    public void TocarSomVentilador()
    {
        if(somVentilador != null) somVentilador.Play();
    }

    public void TocarSomVitoria()
    {
        if(somVitoria != null) somVitoria.Play();
    }
    
    // --- FUNÇÕES DE SISTEMA ---

    public void RestarGAme()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Pausar()
    {
        if(painelPausa != null)
        {
            painelPausa.SetActive(true);
            Time.timeScale = 0f;
            jogoPausado = true;
        }
    }

    public void Continuar()
    {
        if(painelPausa != null)
        {
            painelPausa.SetActive(false);
            Time.timeScale = 1f;
            jogoPausado = false;
        }
    }

    public void SairDoJogo()
    {
        Application.Quit();
        Debug.Log("O jogo foi fechado.");
    }
}