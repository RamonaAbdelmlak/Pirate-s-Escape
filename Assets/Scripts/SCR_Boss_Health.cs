using UnityEngine;
using UnityEngine.UI;
public class SCR_Boss_Health : MonoBehaviour
{
    public float maxHealth = 50;
    public float currentHealth;
    public Image HealthBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        HealthBar.fillAmount = currentHealth / maxHealth;
        Death();
    }
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
    }
    // private void OnTriggerEnter2D(Collider2D collision)
    // {
    //     if (collision.gameObject.CompareTag("Bullet"))
    //     {
    //         TakeDamage(10);
    //     }
    // }
    public void Death()
    {
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Destroy(gameObject);
        }
    }
}
