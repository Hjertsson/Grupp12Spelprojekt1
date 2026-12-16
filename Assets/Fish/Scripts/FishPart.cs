using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(PolygonCollider2D))]
public class FishPart : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField]
    string partName;
    [SerializeField]
    public int Health;
    private int maxHealth;
    [SerializeField]
    float dodgeChance;
    [SerializeField, Tooltip("is part required for the fish to stay living")]
    bool isCritical;
    [SerializeField]
    GameObject[] hideWhenDestroyed;
    [SerializeField]
    GameObject[] showWhenDestroyed;
    [SerializeField]
    GameObject[] hideWhenDamaged;
    [SerializeField]
    GameObject[] showWhenDamaged;
    [SerializeField]
    Sprite damagedSprite;
    FishController controller;
    PlayerCombatController player;
    SpriteRenderer spriteRenderer;
    [SerializeField]
    Material hoverMaterial;
    Material originalMaterial;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalMaterial = spriteRenderer.material;
        maxHealth = Health;
        controller = FindAnyObjectByType<FishController>();
        controller.Health += Health / 2;
        controller.maxHealth += Health / 2;
        controller.UpdateHealthText();
        player = FindAnyObjectByType<PlayerCombatController>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>())
        {
            renderer.material = hoverMaterial;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (player.selectedPart == this) return;
        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>())
        {
            renderer.material = originalMaterial;
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        SelectPart();
    }

    public void SelectPart()
    {
        Debug.Log("Selected part: " + partName);
        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>())
        {
            renderer.material = hoverMaterial;
        }
        player.PartSelect(this);
    }
    public void DeselectPart()
    {
        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>())
        {
            renderer.material = originalMaterial;
        }
    }
    public void Damage(int damage)
    {
        player.canAttack = false;
        if (Random.value < dodgeChance || damage == 0)
        {
            player.Miss();
            controller.TakeDamage(0);
            return;
        }
        player.AttackIndicator(damage);
        Health -= damage;

        if (Health > 0 && Health <= maxHealth / 2)
        {
            if (damagedSprite != null)
                spriteRenderer.sprite = damagedSprite;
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
            print(hideWhenDestroyed);
            foreach (GameObject part in hideWhenDestroyed)
            {
                part.SetActive(false);
            }
            foreach (GameObject part in showWhenDestroyed)
            {
                part.SetActive(true);
            }

            GetComponent<PolygonCollider2D>().enabled = false;
            enabled = false;
            player.PartSelect(null);
        }
        controller.TakeDamage(damage);
    }

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        Handles.Label(transform.position, partName + "\nHP: " + maxHealth + "\ndodge: " + dodgeChance * 100 + "%");
    }
#endif
}
