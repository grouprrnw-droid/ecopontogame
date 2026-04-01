using UnityEngine;
using UnityEngine.SceneManagement;

public class next_levelpoint : MonoBehaviour
{
    public string lvlName;
    
    // NOVA VARIÁVEL: Quantos pontos (ou lixos) o jogador precisa para a porta abrir?
    public int pontuacaoNecessaria; 

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Verifica se quem bateu na porta foi o Player
        if(collision.gameObject.tag == "Player")
        {
            // O Player tem a pontuação mínima exigida?
            if (GameController.instance.totalScore >= pontuacaoNecessaria)
            {
                // Se sim, passa de fase!
                SceneManager.LoadScene(lvlName);
            }
            else
            {
                // Se não, avisa no console do Unity e a porta não abre
                Debug.Log("A porta está trancada! Você precisa de " + pontuacaoNecessaria + " pontos.");
            }
        }
    }
}