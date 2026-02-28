

using System;
using UnityEngine;
using UnityEngine.UIElements;

public class movement : MonoBehaviour
{
    
    Rigidbody2D rb;
    float speed = 56;
    float move;
    float smoothMove;
    float previousMove = 0;
    float uselessVelocity;
    bool isDead = false;
    Animator anim;
    SpriteRenderer sr;
    public GameObject blood;
    public GameObject ghost;
    public GameObject gameOverr;
    public AudioSource deathSound;
    Collider2D colliderThing;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        colliderThing = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead == false){
            //gravity increases as you go down
            rb.gravityScale = (-transform.position.y / 10000) + 2;
            speed = (-transform.position.y / 10000) + 50;

            //left right movement
            move = Input.GetAxisRaw("Horizontal");
            smoothMove = Mathf.SmoothDampAngle(previousMove, move, ref uselessVelocity, 0.15f);
            previousMove = smoothMove;
            rb.linearVelocity = new Vector2(smoothMove * speed, rb.linearVelocity.y);
            //rotate player slightly when left and right
            transform.eulerAngles = new Vector3(0,0, smoothMove * 10);
            if (move != 0)
            {
                anim.SetTrigger("siden");
            }
            else
            {
                anim.SetTrigger("straighten");
            }
            if (move < 0)
            {
                transform.localScale = new Vector3(-3,transform.localScale.y, transform.localScale.z);
            }
            else
            {
                transform.localScale = new Vector3(3,transform.localScale.y, transform.localScale.z);
            }
            if (transform.position.x > 115)
            {
                transform.position = new Vector3(115, transform.position.y, transform.position.z);
            }
            else if (transform.position.x < -115)
            {
                transform.position = new Vector3(-115, transform.position.y, transform.position.z);
            }
        }
        //if dead
        else
        {
            rb.linearVelocity = new Vector2(0, 0);
        }
    }
    
    void dodge()
    {
        //move 
    }
    void Death()
    {
        deathSound.Play();
        sr.enabled = false;
        colliderThing.enabled = false;
        blood.SetActive(true);
        ghost.SetActive(true);
        gameOverr.SetActive(true);
        isDead = true;
    }
    void OnCollisionEnter2D(Collision2D col)
    {
        Death();
    }
}
