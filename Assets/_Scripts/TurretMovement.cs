using UnityEngine;

public class TurretMovement : MonoBehaviour
{
    public Projectile projectilePrefab;
    public Transform gunStartPos;
    public float nextFireTime;
    public float fireRate = 3f;
    public float rotSpeed;
    public float Range;

    private GameObject enemyObj;
    private Transform target;
    // Update is called once per frame
    void Update()
    {
        enemyObj = GameObject.FindWithTag("Enemy");

        if (enemyObj != null)
        {
            target = enemyObj.transform;
        }
        else
        {
            target = null;
            return;
        }

        if (target == null) return;

        var direction = target.position - transform.position;
        direction.Normalize();
        var targetAngle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
        var rot = Quaternion.Euler(0, 0, -targetAngle);
        var newRot = Quaternion.Lerp(this.transform.rotation, rot, rotSpeed * Time.deltaTime);
        this.transform.rotation = newRot;
        Vector2 direction2 = (target.position - transform.position).normalized;


        var distance = Mathf.Sqrt(Mathf.Pow(target.position.x - this.transform.position.x, 2));

        if (distance < Range)
        {
            if (Vector3.Dot(this.transform.up, direction2) > 0.99f)
            {
                if (Time.time >= nextFireTime)
                {
                    Shoot();
                    nextFireTime = Time.time + fireRate;
                }
            }
        }
        else
        {
            Debug.Log("enemy not in range");
        }
    }

    private void Shoot()
    {
        Instantiate(projectilePrefab, gunStartPos.position, transform.rotation);
    }
}
