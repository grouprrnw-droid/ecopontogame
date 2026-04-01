using UnityEngine;
using UnityEngine.SceneManagement;

public class PortaSimples : MonoBehaviour
{
    public string nomeDaProximaFase;
    public int pontuacaoNecessaria; // Quantos pontos precisa para abrir?

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica se quem bateu na porta foi o Player
        if (collision.CompareTag("Player"))
        {
            // Verifica no seu GameController se os pontos já são suficientes
            if (GameController.instance.totalScore >= pontuacaoNecessaria)
            {
                Debug.Log("Passou de fase!");
                SceneManager.LoadScene(nomeDaProximaFase);
            }
            else
            {
                Debug.Log("Você precisa de " + pontuacaoNecessaria + " pontos para passar!");
            }
        }
    }
}