using UnityEngine;

public class SCR_Boss_Shot : MonoBehaviour
{
    public Animator bossShotAnim;
    public string animationName;
    public float dmg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bossShotAnim.Play(animationName);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<SCR_Player_Health>().TakeDamage(dmg);
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Game View"))
        {
            Destroy(gameObject);
        }
    }
}
