using UnityEngine;
using System.Collections;
public class EnemieSpawn : MonoBehaviour
{
    public GameObject enemie1Prefab, enemie2Prefab, EnemieToSpaw;
    public Transform spawnPoint;
    public float spawnCooldown = 2f;
    public int maxEnemies = 100, distanceToSpawn = 10;
    public int currentEnemies = 0;
    public EnemieManager enemieManager;
    public PlayerLevel playerLevel;
    void Start()
    {
        playerLevel = FindFirstObjectByType<PlayerLevel>();
        enemieManager = FindFirstObjectByType<EnemieManager>();

        spawnPoint = GameObject.FindGameObjectWithTag("SpawnPoint").transform; 
        StartCoroutine(Spawn());
        
    }

    
    public IEnumerator Spawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnCooldown);
            if(currentEnemies < maxEnemies)
            {
                EnemieToSpaw = enemie1Prefab;
                if (playerLevel != null && playerLevel.currentLevel >= 10 && enemie2Prefab != null)
                {
                    EnemieToSpaw = enemie2Prefab;
                }
                StartCoroutine(SpawnEnemie(EnemieToSpaw));
            }
        }
    }
    public IEnumerator SpawnEnemie(GameObject prefab)
    {
        while (true)
        {
            if (EnemieToSpaw == enemie2Prefab )
            {
                spawnCooldown = 5f;
            }
            yield return new WaitForSeconds(spawnCooldown);
            if(currentEnemies < maxEnemies)
            {
                float randomX = Random.Range(-10f, 10f);
                float randomY = Random.Range(-10f, 10f);
                Vector2 spawnPosition = new Vector2(randomX, randomY).normalized * distanceToSpawn; 

                if(spawnPosition == Vector2.zero)
                {
                    spawnPosition = new Vector2(1f, 0f) * distanceToSpawn; 
                }

                Vector2 NewspawnPosition = new Vector2(spawnPoint.position.x, spawnPoint.position.y) + spawnPosition;

                Instantiate(prefab, NewspawnPosition, Quaternion.identity);
                currentEnemies++;
            }
        }
    }
   
    
}
