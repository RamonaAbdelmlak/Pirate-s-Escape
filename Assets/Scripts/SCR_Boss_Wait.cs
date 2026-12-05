using UnityEngine;
using System.Collections;
public class SCR_Boss_Wait : MonoBehaviour
{
    public SCR_Boss_Attack bossAttack;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public IEnumerator LaunchCooldown()
    {
        bossAttack.canLaunch = false;
        yield return new WaitForSeconds(5f);
        bossAttack.canLaunch = true;
    }
}
