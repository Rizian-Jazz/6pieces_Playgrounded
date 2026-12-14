using UnityEngine;
using System.Collections;
public class TempBuff : MonoBehaviour
{
    Loot loot;
    PlayerHealth playerHealth;
    PlayerMovement playerMovement;
    HomingShots homingShots;
    public bool isBuffActive = false;

    void Start()
    {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
            playerMovement = FindFirstObjectByType<PlayerMovement>();
            homingShots = FindFirstObjectByType<HomingShots>();
            loot = FindFirstObjectByType<Loot>();
    }

    public void ApplyBuff()
    {
        if (playerHealth != null && playerHealth.currentHealth < 25)
        {
            playerHealth.currentHealth += 20;
            Debug.Log("Cura aplicada!");
        }
        else if (!isBuffActive)
        {
            StartCoroutine(GiveBuff());
        }
    }
    public IEnumerator GiveBuff()
    {
        isBuffActive = true;
       int buffRNG = Random.Range(1, 3); 
    
        while (buffRNG == 1)
        {
            playerMovement.moveSpeed += 2;
            Debug.Log("Buff de velocidade ativado!");
            yield return new WaitForSeconds(10f);
            playerMovement.moveSpeed -= 2;
        }
        while (buffRNG == 2)
        {
            homingShots.bulletSpeed += 5;
            Debug.Log("Buff de dano ativado!");
            yield return new WaitForSeconds(5f);
            homingShots.bulletSpeed -= 5;
        }
        
        isBuffActive = false;
        
    }

}
