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
    [SerializeField]
    GameObject[] hideWhenDestroyed;
    [SerializeField]
    GameObject[] showWhenDestroyed;
    [SerializeField]
    GameObject[] hideWhenDamaged;
    [SerializeField]
    GameObject[] showWhenDamaged;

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
        if (Random.value < dodgeChance || damage == 0)
        {
            StartCoroutine(player.Miss());
            controller.TakeDamage(0);
            return;
        }
        player.AttackIndicator(damage);
        Health -= damage;
        text.text = partName + "\n" + Health + "/" + maxHealth;

        if (Health > 0 && Health <= maxHealth / 2)
        {
            foreach (GameObject obj in hideWhenDamaged)
            {
                obj.SetActive(false);
            }
            foreach (GameObject obj in showWhenDamaged)
            {
                obj.SetActive(true);
            }
        }


        if (Health <= 0)
        {
            if (isCritical)
            {
                damage = 999;
                Debug.Log("Critical part destroyed");
            }

            foreach (GameObject part in hideWhenDestroyed)
            {
                part.SetActive(false);
            }
            foreach (GameObject part in showWhenDestroyed)
            {
                part.SetActive(true);
            }

            Destroy(gameObject);
            player.PartSelect(null);
        }
        controller.TakeDamage(damage);
    }
}
