using UnityEngine;
using System.Collections;
public class Loot : MonoBehaviour
{
    SpawnLoot spawnLoot;
    public bool isLootCollected = false;

    void Start()
    {
        spawnLoot = FindFirstObjectByType<SpawnLoot>();
    }

    void Update()
    {
        if (spawnLoot.Spawned)
        {
            StartCoroutine(DestroyLoot());
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isLootCollected = true;
            Destroy(gameObject);
        }
    }
    public IEnumerator DestroyLoot()
    {
        yield return new WaitForSeconds(10f);
        Destroy(gameObject);
    }

    
}
