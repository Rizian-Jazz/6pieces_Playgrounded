using UnityEngine;
using System.Collections;

public class EnemieHealth : EnemieManager
{
    public int EnemyHealth = 100, enemyCurrentHealth, EnemyDamage = 5;
    public float damageCooldown = 0.1f;
    public bool isDead = false;
    EnemieSpawn enemieSpawn;
    PlayerLevel playerLevel;
    
    
    public override void Start()
    {
        base.Start();
        enemyCurrentHealth = EnemyHealth;
        enemieSpawn = FindFirstObjectByType<EnemieSpawn>();
        playerLevel = FindFirstObjectByType<PlayerLevel>();
        if(isSimple)
        {
            EnemyHealth = 100;
            EnemyDamage = 5;
        }
        else
        {
            EnemyHealth = 200;
            EnemyDamage = 10;
        }
    }
    
    public override void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(EnemyDamage);
                Debug.Log("Enemy collided with player! Player takes " + EnemyDamage + " damage.");
            }
        }
        if (collision.gameObject.CompareTag("Enemie"))
        {
            Physics2D.IgnoreCollision(collision.collider, GetComponent<Collider2D>());
        }
    }
    public void TakeDamage(int amount)
    {
        StartCoroutine(Damage(amount));
    }

    IEnumerator Damage(int amount)
    {
        isDead = false;
        enemyCurrentHealth -= amount;
        if (enemyCurrentHealth <= 0)
        {
            isDead = true;
            if (enemieSpawn != null)
            {
                enemieSpawn.currentEnemies -= 1;
            }
            Instantiate(playerLevel.XPOrbPrefab, transform.position, Quaternion.identity);
            Debug.Log("Enemy morreu");
            
            anim.SetBool("IsDead?", true);
            Destroy(gameObject);
            
        }
        yield return new WaitForSeconds(damageCooldown);
    }
}
