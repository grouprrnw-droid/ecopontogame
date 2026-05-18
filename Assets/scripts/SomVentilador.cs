using UnityEngine;

public class SomVentilador : MonoBehaviour
{
    // Usamos Enter para o som tocar UMA VEZ quando o player entra no vento
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            if (GameController.instance != null)
            {
                GameController.instance.TocarSomVentilador();
            }
        }
    }
}