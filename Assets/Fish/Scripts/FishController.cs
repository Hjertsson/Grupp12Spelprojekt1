using System.Collections;
using UnityEngine;

public class FishController : MonoBehaviour
{
    [SerializeField]
    private int damage = 1;
    [HideInInspector]
    public int Health = 0;
    [HideInInspector]
    public int maxHealth = 0;
    PlayerCombatController player;
    [SerializeField]    
    GameObject[] attackAnimations;

    void Start()
    {
        player = FindAnyObjectByType<PlayerCombatController>();
    }

    public void UpdateHealthText()
    {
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

    public IEnumerator Attack()
    {
        yield return new WaitForSeconds(0.5f);

        GameObject animationPrefab = attackAnimations[Random.Range(0, attackAnimations.Length)];
        GameObject effect = Instantiate(animationPrefab);
        Destroy(effect, 0.6f);
        
    
        yield return new WaitForSeconds(0.3f);
        player.TakeDamage(damage);
    }
}
