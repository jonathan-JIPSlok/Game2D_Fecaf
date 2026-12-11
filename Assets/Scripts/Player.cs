using System.Numerics;
using UnityEngine;

public class Player : MonoBehaviour
{

    public float speed;

    public float jump;

    private float move;
    private bool isOnFloor;
    private bool isMoving;
    private bool buttonJump = false;
    private bool buttonRun = false;

    private AudioSource runSound;
    private AudioSource jumpSound;

    public Rigidbody2D rb;
    public Animator anim;
    public SpriteRenderer sprite;
    public 

    void Start()
    {
        runSound = GameObject.Find("RunSound").GetComponent<AudioSource>();
        jumpSound = GameObject.Find("JumpSound").GetComponent<AudioSource>();
    }

    void Update()
    {
        move = Input.GetAxis("Horizontal"); // Pega as coordenadas do player

        buttonRun = Input.GetKey(KeyCode.LeftShift);

        // Andar e Correr
        if (buttonRun && isOnFloor)
        {
            rb.linearVelocity = new UnityEngine.Vector2(move * speed * 1.3f, rb.linearVelocityY); // faz o player se correr
        } else
        {
            rb.linearVelocity = new UnityEngine.Vector2(move * speed, rb.linearVelocityY); // faz o player se mover
        }

        buttonJump = Input.GetButtonDown("Jump");

        // Pular
        if (buttonJump && isOnFloor && buttonRun)
        {
            rb.AddForce(new UnityEngine.Vector2(rb.linearVelocityX, jump * 1.1f));
            isOnFloor = false;
            jumpSound.Play();
        } else if (buttonJump && isOnFloor) // Faz o player pular
        {
            rb.AddForce(new UnityEngine.Vector2(rb.linearVelocityX, jump));
            isOnFloor = false;
            jumpSound.Play();
        }

        // Verifica se está se movendo
        if (move > 0) // Apertando a tecla D
        {
            isMoving = true;
            sprite.flipX = false; //Vira a imagem/sprite para a direita
        } else if (move < 0 ) // Apertando a tecla A
        {
            isMoving = true;
            sprite.flipX = true; // vira a imagem/sprite para a esquerda
        } else
        {
            isMoving = false; // Parou de se mover
        }

        if (isMoving && !runSound.isPlaying && isOnFloor)
        {
            runSound.Play();
        } else if (!isMoving)
        {
            runSound.Stop();
        }

        anim.SetBool("IsMoving", isMoving);
        anim.SetBool("IsOnFloor", isOnFloor);
    }


    private void OnCollisionEnter2D(Collision2D collision) // Controla o pulo do player só pode pular quando estiver em um objeto com a tag "Ground"
    {
        // Precisa colocar a tag "Gorund" nos objetos que são chão
        if (collision.gameObject.tag == "Ground")
        {
            isOnFloor = true;
        }
    }
}
