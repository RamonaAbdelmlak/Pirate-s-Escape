using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SCR_Stamina_Bar : MonoBehaviour
{
    public Image staminaBar;
    public float maxStamina = 100f;
    public float currentStamina;
    public bool canRefill = true;
    public SCR_Player_Wait playerWait;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        staminaBar.fillAmount = currentStamina / maxStamina;
        if (maxStamina < currentStamina)
        {
            currentStamina = maxStamina;
        }
        if (currentStamina <= 100)
        {
            RefillBar();
        }
    }
    public void RefillBar()
    {
        if (canRefill)
        {
            currentStamina++;
            StartCoroutine(playerWait.RefillWait());
        }
    }
}
