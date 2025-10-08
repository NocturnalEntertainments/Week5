using UnityEngine;

public class PathManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnPos;

    public static PathManager Instance;
    public Transform[] pointsToMoveOn;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        InvokeRepeating("SpawnEnemy", 0, 3f);
    }

    public void SpawnEnemy()
    {
        Instantiate(enemyPrefab, spawnPos.position, spawnPos.rotation);
    }
}
