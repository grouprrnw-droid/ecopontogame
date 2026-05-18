using UnityEngine;

public class player1 : MonoBehaviour
{
    public float Speed;
    private Rigidbody2D rig;
    private Animator anim;
    public float JumpForce;
    
    private bool isGrounded; 
    private bool canDoubleJump; 
    bool isBlowing;

    [Header("Configurações de Áudio")]
    public AudioSource somDoPulo; 

    void Start()
    {
        rig = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        Move();
        Jump();
    }

    void Move()
    {
        float inputH = Input.GetAxis("Horizontal");
        rig.linearVelocity = new Vector2(inputH * Speed, rig.linearVelocity.y);

        if(inputH > 0f)
        {
            anim.SetBool("andar", true);
            transform.eulerAngles = new Vector3(0f,0f,0f);
        }
        else if(inputH < 0f)
        {
            anim.SetBool("andar", true);
            transform.eulerAngles = new Vector3(0f,180f,0f);
        }
        else if(inputH == 0f)
        {
            anim.SetBool("andar", false);
        }
    }

    void Jump()
    {
        if(Input.GetButtonDown("Jump") && !isBlowing)
        {
            if(isGrounded == true)
            {
                rig.linearVelocity = new Vector2(rig.linearVelocity.x, 0f);
                rig.AddForce(new Vector2(0f, JumpForce), ForceMode2D.Impulse);
                
                if(somDoPulo != null) somDoPulo.Play();

                canDoubleJump = true; 
                anim.SetBool("pular", true);
            }
            else if(canDoubleJump == true)
            {
                rig.linearVelocity = new Vector2(rig.linearVelocity.x, 0f);
                rig.AddForce(new Vector2(0f, JumpForce), ForceMode2D.Impulse);
                
                if(somDoPulo != null) somDoPulo.Play();

                canDoubleJump = false; 
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Se bater em espinhos ou serras
        if(collision.gameObject.CompareTag("Spike") || collision.gameObject.CompareTag("Saw"))
        {
            GameController.instance.ShowGameOver();
            Destroy(gameObject);
        }

        // LÓGICA DO INIMIGO (Pular na cabeça)
        if(collision.gameObject.CompareTag("Enemy"))
        {
            // Verifica se a colisão veio de cima (player caindo no inimigo)
            if(collision.contacts[0].normal.y > 0.5f) 
            {
                // Pulo de resposta ao esmagar
                rig.linearVelocity = new Vector2(rig.linearVelocity.x, 0f);
                rig.AddForce(new Vector2(0f, JumpForce), ForceMode2D.Impulse);

                // Toca o som de esmagar que está no GameController
                GameController.instance.TocarSomEsmagar();
                
                // Destrói o inimigo
                Destroy(collision.gameObject);
            }
            else
            {
                // Se bater de lado ou por baixo, o player morre
                GameController.instance.ShowGameOver();
                Destroy(gameObject);
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            for (int i = 0; i < collision.contactCount; i++)
            {
                if (collision.GetContact(i).normal.y > 0.5f)
                {
                    isGrounded = true;         
                    anim.SetBool("pular", false); 
                    return; 
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    void OnTriggerStay2D(Collider2D collider)
    {
        if(collider.gameObject.layer == 9)
        {
            isBlowing = true;
        }
    }

    void OnTriggerExit2D(Collider2D collider)
    {
        if(collider.gameObject.layer == 9)
        {
            isBlowing = false;
        }
    }
}