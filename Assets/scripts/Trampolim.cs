using UnityEngine;

public class Trampolim : MonoBehaviour
{
    private Animator anim;
    public float jumpForce;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Verifica se quem encostou foi o Player
        if(collision.gameObject.CompareTag("Player"))
        {
            // 1. Toca a animação de pulo (mola descendo/subindo)
            if (anim != null)
            {
                anim.SetTrigger("jump");
            }

            // 2. Avisa o GameController para tocar o som de "boing"
            if (GameController.instance != null)
            {
                GameController.instance.TocarSomTrampolim();
            }

            // 3. Aplica a força de impulso no Rigidbody do Player
            collision.gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
        }
    }
}