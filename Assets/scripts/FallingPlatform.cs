using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    public float fallingTime;

    private TargetJoint2D target;
    private BoxCollider2D boxColl;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = GetComponent<TargetJoint2D>();
        boxColl = GetComponent<BoxCollider2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            Invoke("Falling", fallingTime);
        }
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        // Se a plataforma tocar na camada 6 (provavelmente seu "fim do mapa") ela se destrói
        if (collider.gameObject.layer == 6)
        {
            Destroy(gameObject);
        }
    }

    void Falling()
    {
        // Toca o som de plataforma caindo através do Game Controller
        if (GameController.instance != null)
        {
            GameController.instance.TocarSomPlataforma();
        }

        target.enabled = false;
        boxColl.isTrigger = true;
    }
}