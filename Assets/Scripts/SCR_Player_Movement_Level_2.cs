using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
    
public class SCR_Player_Movement_Level_2 : MonoBehaviour
{
    public Rigidbody2D rb;
    public GameObject bulletSource;
    public Vector2 moveInput;
    public float moveSpeed;
    public bool canMove = true;
    public float bulletSpeed;
    public InputAction fireBullet;
    public Animator playerAnim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        fireBullet.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (fireBullet.WasPressedThisFrame())
        {
            GameObject tmp = Instantiate(bulletSource, transform.position + transform.right * 0.5f, transform.rotation);
            tmp.GetComponent<SpriteRenderer>().enabled = true;
            tmp.GetComponent<BoxCollider2D>().enabled = true;
            tmp.transform.SetParent(null);
            tmp.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(bulletSpeed, 0f);
        }
        if (moveInput == Vector2.zero && !playerAnim.GetCurrentAnimatorStateInfo(0).IsName("Player_Idle_Level2"))
        {
            playerAnim.Play("Player_Idle_Level2");
        }
        if (moveInput == Vector2.up && !playerAnim.GetCurrentAnimatorStateInfo(0).IsName("Player_UP_START_Level2") && !playerAnim.GetCurrentAnimatorStateInfo(0).IsName("Player_UP_Level2"))
        {
            playerAnim.Play("Player_UP_START_Level2");
        }
        if (moveInput == Vector2.down && !playerAnim.GetCurrentAnimatorStateInfo(0).IsName("Player_DOWN_START_Level2") && !playerAnim.GetCurrentAnimatorStateInfo(0).IsName("Player_DOWN_Level2"))
        {
            playerAnim.Play("Player_DOWN_START_Level2");
        }
        if (moveInput == Vector2.left && !playerAnim.GetCurrentAnimatorStateInfo(0).IsName("Player_BACK_Level2"))
        {
            playerAnim.Play("Player_BACK_Level2");
        }
    }

    void FixedUpdate()
    {
        if (canMove)
        {
            rb.linearVelocity = moveInput * moveSpeed;
        }
       
        
    }

    public void OnMove(InputValue input)
    {
        moveInput = input.Get<Vector2>();
    }
    
}
