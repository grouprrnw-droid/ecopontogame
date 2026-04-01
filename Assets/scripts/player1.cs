
//using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SocialPlatforms.Impl;

public class player1 : MonoBehaviour
{
    public float Speed;
    private Rigidbody2D rig;

    private Animator anim;
    public float JumpForce;
    
    private bool isGrounded; 
    
    // Nova variável para controlar o pulo duplo!
    private bool canDoubleJump; 

    bool isBlowing;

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
        
        // MOVIMENTAÇÃO CORRIGIDA: Usa a velocidade da física em vez do Transform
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
        // Se o jogador apertar o botão de pulo...
        if(Input.GetButtonDown("Jump")&& !isBlowing)
        {
          
            if(isGrounded == true)
            {
               
                rig.linearVelocity = new Vector2(rig.linearVelocity.x, 0f);
                
               
                rig.AddForce(new Vector2(0f, JumpForce), ForceMode2D.Impulse);
                
                canDoubleJump = true; 
                anim.SetBool("pular", true);
            }
            
          
            else if(canDoubleJump == true)
            {
           
                rig.linearVelocity = new Vector2(rig.linearVelocity.x, 0f);
                
              
                rig.AddForce(new Vector2(0f, JumpForce), ForceMode2D.Impulse);
                
              
                canDoubleJump = false; 
            }
        }
    }
// Mantemos o Enter apenas para a morte (armadilhas)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Spike" || collision.gameObject.tag == "Saw")
        {
            GameController.instance.ShowGameOver();
            Destroy(gameObject);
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