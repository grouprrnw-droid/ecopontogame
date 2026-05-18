using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicial : MonoBehaviour
{
    public void Jogar()
    {
        // Carrega a primeira fase. Certifique-se de que o nome está igual ao da sua cena!
        SceneManager.LoadScene("nivel 1"); 
    }

    public void SairDoJogo()
    {
        Debug.Log("O jogo fechou!");
        Application.Quit();
    }
}
