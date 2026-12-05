using UnityEngine;

public class SCR_Boss_Attack : MonoBehaviour
{
    public GameObject ballOne;
    public GameObject ballTwo;
    public GameObject ballThree;
    public GameObject ballFour;
    public GameObject ballFive;
    public bool canLaunch = true;
    public SCR_Boss_Wait bossWait;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (canLaunch)
        {
            LaunchCannonball();
            StartCoroutine(bossWait.LaunchCooldown());
        }
    }
    public void LaunchCannonball()
    {
        GameObject tmp = Instantiate(ballOne, ballOne.transform.position, ballOne.transform.rotation, gameObject.transform);
        GameObject tmp1 = Instantiate(ballTwo, ballTwo.transform.position, ballTwo.transform.rotation, gameObject.transform);
        GameObject tmp2 = Instantiate(ballThree, ballThree.transform.position, ballThree.transform.rotation, gameObject.transform);
        GameObject tmp3 = Instantiate(ballFour, ballFour.transform.position, ballFour.transform.rotation, gameObject.transform);
        GameObject tmp4 = Instantiate(ballFive, ballFive.transform.position, ballFive.transform.rotation, gameObject.transform);
        tmp.SetActive(true);
        tmp1.SetActive(true);
        tmp2.SetActive(true);
        tmp3.SetActive(true);
        tmp4.SetActive(true);
    }
}
