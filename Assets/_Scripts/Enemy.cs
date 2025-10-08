using UnityEngine;
using UnityEngine.UI;
public class Enemy : MonoBehaviour
{
    public float speed;
    public int currentPointIndex;

    public float Health;
    public float MaxHealth;
    public Image healthBar;

    void Start()
    {
        Health = MaxHealth;
    }

    void Update()
    {
        float squaredTime = speed * speed;
        transform.position = Vector3.Lerp(transform.position, PathManager.Instance.pointsToMoveOn[currentPointIndex].position, squaredTime);
        if (Vector3.Distance(transform.position, PathManager.Instance.pointsToMoveOn[currentPointIndex].position) < .1f)
        {
            if (currentPointIndex < PathManager.Instance.pointsToMoveOn.Length - 1)
            {
                currentPointIndex++;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        if (healthBar == null) return;

        healthBar.fillAmount = Health / MaxHealth;

        if (Health <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int Damage)
    {
        Health -= Damage;
    }
}
