using System.Collections;
using UnityEngine;

public class SCR_Player_Wait : MonoBehaviour
{
    public SCR_Player_Movement playerMovement;
    public SCR_Stamina_Bar staminaBar;
    public float refillWaitTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public IEnumerator Dash()
    {
        yield return new WaitForSeconds(0.1f);
        playerMovement.canDash = false;
        yield return new WaitForSeconds(1f);
        playerMovement.canDash = true;
    }
    public IEnumerator pauseMovement()
    {
        playerMovement.canMove = false;
        playerMovement.canDash = false;
        yield return new WaitForSeconds(1f);
        playerMovement.canMove = true;
        playerMovement.canDash = true;
    }
    public IEnumerator RefillWait()
    {
        // yield return new WaitForSeconds(refillWaitTime);
        staminaBar.canRefill = false;
        yield return new WaitForSeconds(refillWaitTime);
        staminaBar.canRefill = true;
    }
}
