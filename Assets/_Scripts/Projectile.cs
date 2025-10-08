using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float projLifeTime = 5f;
    public float speed = 10f;

    private GameObject target;

    private void Start()
    {
        Destroy(gameObject, projLifeTime);
    }
    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        target = GameObject.FindWithTag("Enemy");
        Enemy targetEnemyScript = target.GetComponent<Enemy>();

        var distance = Mathf.Sqrt(Mathf.Pow(target.transform.position.x - this.transform.position.x, 2) + Mathf.Pow(target.transform.position.y - this.transform.position.y, 2));
        
        if (distance < 1f)
        {
            targetEnemyScript.TakeDamage(1);
            Destroy(gameObject);
        }
    }
}
