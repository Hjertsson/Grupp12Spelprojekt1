using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class FishController : MonoBehaviour
{
    [SerializeField]
    private int damage = 1;
    [SerializeField]
    TMP_Text healthText;
    [HideInInspector]
    public int Health = 0;
    [HideInInspector]
    public int maxHealth = 0;
    PlayerCombatController player;

    void Start()
    {
        player = FindAnyObjectByType<PlayerCombatController>();
    }

    public void UpdateHealthText()
    {
        healthText.text = "Health: " + Health + "/" + maxHealth;
    }

    public void TakeDamage(int amount)
    {
        Health -= amount;
        UpdateHealthText();
        if (Health <= 0)
        {
            player.FishKilled(this);
            Destroy(gameObject);
            Debug.Log("FISH DESTROYED");
            return;
        }
        StartCoroutine(Attack());
    }

    public IEnumerator Attack()
    {
        //do an animation or something
        yield return new WaitForSeconds(1f);
        player.TakeDamage(damage);
    }
}
