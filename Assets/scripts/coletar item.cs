using UnityEngine;

public class nokia : MonoBehaviour
{   
    [Header("Configurações")]
    public int Score = 1; // Quantos pontos esse item vale

    void OnTriggerEnter2D(Collider2D collider)
    {
        
        if(collider.gameObject.CompareTag("Player"))
        {
            
            if (GameController.instance != null)
            {
                GameController.instance.TocarSomColeta();
                
                
                GameController.instance.totalScore += Score;
                
                
                GameController.instance.UpdateScoreTexte();
            }

            
            Destroy(gameObject);
        }
    }
}