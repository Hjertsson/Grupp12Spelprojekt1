using TMPro;
using UnityEngine;

public class FishPart : MonoBehaviour
{
    [SerializeField]
    string partName;
    [SerializeField]
    public int Health;
    private int maxHealth;
    [SerializeField]
    float dodgeChance;
    [SerializeField]
    bool isCritical; //is part required for the fish to stay living

    FishController controller;
    PlayerCombatController player;
    TMP_Text text;
    void Start()
    {
        maxHealth = Health;
        controller = FindAnyObjectByType<FishController>();
        controller.Health += Health / 2;
        controller.maxHealth += Health / 2;
        controller.UpdateHealthText();
        player = FindAnyObjectByType<PlayerCombatController>();
        text = gameObject.GetComponentInChildren<TMP_Text>();
        text.text = partName + "\n" + Health + "/" + maxHealth;
    }
    public void SelectPart()
    {
        Debug.Log("Selected part: " + partName);
        player.PartSelect(this);
    }
    public void Damage(int damage)
    {
        player.canAttack = false;
        if (Random.value < dodgeChance)
        {
            StartCoroutine(player.Miss());
            return;
        }
        player.AttackIndicator(damage);
        Health -= damage;
        text.text = partName + "\n" + Health + "/" + maxHealth;
        if (Health <= 0)
        {
            if (isCritical)
            {
                damage = 999;
                Debug.Log("Critical part destroyed");
            }
            //for when the parts are actually separate parts on the fish.
            // Destroy(this.part);
            Destroy(gameObject);
            player.PartSelect(null);
        }
        controller.TakeDamage(damage);
    }
}
