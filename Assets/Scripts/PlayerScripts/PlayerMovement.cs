using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    bool dashReady=true;
    private bool isGrounded;
    [SerializeField] float drag = 5f;
    [SerializeField] float moveSpeed = 10f;
    Vector2 moveInput;
    Rigidbody2D rb;
    [SerializeField] ContactFilter2D groundFilter;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void OnMove(InputValue value)
    {
        moveInput=value.Get<Vector2>();
    }
    void Move()
    {
        rb.linearVelocityX+=moveInput.x*moveSpeed*Time.deltaTime;
        if (Mathf.Sign(moveInput.x)!=Mathf.Sign(rb.linearVelocityX) || Mathf.Abs(moveInput.x)<0.05)
        {
            rb.linearVelocityX*=1-((drag/10)*Time.deltaTime);
        }
        if (Mathf.Abs(rb.linearVelocityX)<0.05)
        {
            rb.linearVelocityX=0;
        }
    }
    void Update()
    {
        Move();   
    }
    void OnJump()
    {
        Jump();
    }
    void Jump()
    {
        if(isGrounded)
        {
            rb.AddForceY(500);
        }
    }
    void OnDash()
    {
        Dash();
    }
    void Dash()
    {
        if(isGrounded&&dashReady)
        {
            rb.AddForceX(Mathf.Sign(moveInput.x)*500);
            dashReady=false;
            Invoke("ReadyDash",1f);
        }

    }
    void ReadyDash()
    {
        dashReady=true;
    }
    void FixedUpdate()
    {
        isGrounded=rb.IsTouching(groundFilter);
    }
}
