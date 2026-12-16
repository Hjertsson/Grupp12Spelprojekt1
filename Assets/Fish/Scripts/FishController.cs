using System.Collections;
using UnityEngine;

public class FishController : MonoBehaviour
{
    [SerializeField]
    private int damage = 0;
    [SerializeField, Range(0f, 1f)]
    float hitChance = 0.25f;
    [HideInInspector]
    public int Health = 0;
    [HideInInspector]
    public int maxHealth = 0;
    PlayerCombatController player;
    [SerializeField]    
    GameObject[] attackAnimations;

    void Awake()
    {
        player = FindAnyObjectByType<PlayerCombatController>();
    }

    public void UpdateHealthText()
    {
        player.UpdateFishHealth(Health, maxHealth);
    }

    public void StartAttack()
    {
        StartCoroutine(Attack());
    }
    public void TakeDamage(int amount)
    {
        Health -= amount;
        UpdateHealthText();
        if (Health <= 0)
        {
            StartCoroutine(Death());
            Debug.Log("FISH DESTROYED");
            return;
        }
        StartCoroutine(Attack());
    }

    IEnumerator Death()
    {
        yield return new WaitForSeconds(1.5f);
        player.FishKilled(this);
        Debug.Log("FISH DEAD");
        Destroy(gameObject);

    }

    public void AddDamage(int amount)
    {
        damage += amount;
    }

    public IEnumerator Attack()
    {

        yield return new WaitForSeconds(1f);

        if(damage == 0)
        {
            player.canAttack = true;
            yield break;
        }

        if(Random.value >= hitChance)
        {
            player.FishMiss();
            player.canAttack = true;
            yield break;
        }

        GameObject animationPrefab = attackAnimations[Random.Range(0, attackAnimations.Length)];
        GameObject effect = Instantiate(animationPrefab);
        Destroy(effect, 0.6f);

        yield return new WaitForSeconds(0.3f);
        player.TakeDamage(damage);
    }
}
