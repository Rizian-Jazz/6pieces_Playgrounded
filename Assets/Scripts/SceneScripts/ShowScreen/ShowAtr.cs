using UnityEngine;
using TMPro;
public class ShowAtr : MonoBehaviour
{
    public TextMeshProUGUI textMeshProUGUI;
    public bool isVel;
    public bool isDmg;
    public PlayerMovement playerMovement;
    public HomingShots homingShots;
    void Start()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();
        homingShots = FindFirstObjectByType<HomingShots>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isVel)
        {
            textMeshProUGUI.text = playerMovement.moveSpeed.ToString("F2");
        }
        if (isDmg)
        {
            textMeshProUGUI.text = homingShots.bulletDamage.ToString("F2");
        }
    }
}
