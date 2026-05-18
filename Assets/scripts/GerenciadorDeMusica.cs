using UnityEngine;

public class GerenciadorDeMusica : MonoBehaviour
{
    private static GerenciadorDeMusica instancia;

    void Awake()
    {
        // Se já existir uma música tocando, destrói a cópia nova para não tocar duas juntas
        if (instancia != null)
        {
            Destroy(gameObject);
        }
        else
        {
            // Se for a primeira vez, salva essa instância e avisa o Unity para não destruir
            instancia = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}