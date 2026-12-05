using UnityEngine;

public class SCR_Player_Shot_Boss : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<SCR_Boss_Health>().TakeDamage(10f);
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Game View"))
        {
            Destroy(gameObject);
        }
    }
}
