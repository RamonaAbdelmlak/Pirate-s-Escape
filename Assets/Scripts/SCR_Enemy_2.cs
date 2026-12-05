using UnityEngine;

public class SCR_Enemy_2 : MonoBehaviour
{
    public float detectionRange = 6f;
    public float speed = 5f;
    public GameObject ignore;
    public Vector3 previousPosition;
    public Vector3 MoveDirection;
    public Animator enemy2Anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        previousPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
        Kamikaze();
        // Vector3 displacement = transform.position - previousPosition;
        // if (displacement.sqrMagnitude > 0.0001f)
        // {
        //     MoveDirection = displacement.normalized;
        // }
        // else
        // {
        //     previousPosition = transform.position;
        // }
        // // if (MoveDirection == Vector3.zero && !enemy2Anim.GetCurrentAnimatorStateInfo(0).IsName("Enemy2_Idle"))
        // if (MoveDirection == Vector3.zero)
        // {
        //     Debug.Log("Idle");
        //     enemy2Anim.Play("Enemy2_Idle");
        // }
        // // if (MoveDirection.x < 0 && MoveDirection.y > 1 && MoveDirection.y < -1 && !enemy2Anim.GetCurrentAnimatorStateInfo(0).IsName("Enemy2_Forward"))
        // if (MoveDirection.x < 0)
        // {
        //     Debug.Log("Forward");
        //     enemy2Anim.Play("Enemy2_Forward");
        // }
        // // if (MoveDirection.y > 1 && !enemy2Anim.GetCurrentAnimatorStateInfo(0).IsName("Enemy2_Up"))
        // if (MoveDirection.y > 1)
        // {
        //     Debug.Log("Up");
        //     enemy2Anim.Play("Enemy2_Up");
        // }
        // // if (MoveDirection.y < -1 && !enemy2Anim.GetCurrentAnimatorStateInfo(0).IsName("Enemy2_Down"))
        // if (MoveDirection.y < -1)
        // {
        //     Debug.Log("Down");
        //     enemy2Anim.Play("Enemy2_Down");
        // }

    }
    public void Kamikaze()
    {
        GameObject[] obj = GameObject.FindGameObjectsWithTag("Player");
        if (obj.Length > 0)
        {
            Vector3 target = obj[0].transform.position;
            if (Vector3.Distance(transform.position, target) <= detectionRange)
            {
                transform.position = Vector3.MoveTowards(transform.position, target, Time.deltaTime * speed);
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<SCR_Player_Health>().TakeDamage(20);
            Destroy(gameObject);
        }
    }
    
}
