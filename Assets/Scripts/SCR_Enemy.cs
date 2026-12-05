using UnityEngine;

public class SCR_Enemy : MonoBehaviour
{
    public float detectionRange;
    public GameObject bulletSource;
    public bool canShoot = true;
    public SCR_Enemy_Wait enemyWait;
    public GameObject ignore;
    public Transform enemyTransform;
    public Transform playerTransform;
    public Animator enemyAnim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (canShoot)
        {
            shoot();
            canShoot = false;
            StartCoroutine(enemyWait.shootCooldown());
        }
    }

    public void shoot()
    {
        GameObject[] obj = GameObject.FindGameObjectsWithTag("Player");
        Vector3 relativePos = enemyTransform.InverseTransformPoint(playerTransform.position);
        if (obj.Length > 0)
        {
            Vector3 target = obj[0].transform.position;
            if (Vector3.Distance(transform.position, target) <= detectionRange)
            {
                if (relativePos.x < 0)
                {
                    if (relativePos.y < 2)
                    {
                        enemyAnim.Play("Enemy_Left");
                    }
                    if (relativePos.y > 2 && relativePos.y < 4)
                    {
                        enemyAnim.Play("Enemy_Left_45");
                    }
                    if (relativePos.y > 4 && (relativePos.x < 1 || relativePos.x > 1))
                    {
                        enemyAnim.Play("Enemy_Left_Up");
                    }
                }
                if (relativePos.x > 0)
                {
                    if (relativePos.y < 2)
                    {
                        enemyAnim.Play("Enemy_Right");
                    }
                    if (relativePos.y > 2 && relativePos.y < 4)
                    {
                        enemyAnim.Play("Enemy_Right_45");
                    }
                    if (relativePos.y > 4 && (relativePos.x < 1 || relativePos.x > 1))
                    {
                        enemyAnim.Play("Enemy_Right_Up");
                    }
                }
                GameObject tmp = Instantiate(bulletSource, bulletSource.transform.position, bulletSource.transform.rotation);
                tmp.transform.SetParent(null);
                tmp.SetActive(true);
            }
        }
    }
}
