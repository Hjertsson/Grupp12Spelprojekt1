using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class PlayerCombatController : MonoBehaviour
{
    [SerializeField]
    FishManager fishManager;

    [SerializeField]
    GameObject[] bloodSplatters;
    [SerializeField] Image FishHealthFill;
    [SerializeField] private GameObject popUp;
    [SerializeField] private GameObject combatCanvas;
    [SerializeField] private GameObject attackMenu;
    private AttackMenuUI attackMenuUI;
    [SerializeField] private RectTransform HealthBar;

    [SerializeField] private DamageIndicator2 damageIndicatorPrefab;

    [SerializeField, Range(0f, 1f)]
    float escapeChance = 0.5f;
    [SerializeField] TMP_Text HealthItemDescription;

    [SerializeField] TMP_Text fishHealthText;

    public FishPart selectedPart;
    public bool canAttack = true;
    float initLen = 0;
    private void Start()
    {
        attackMenuUI = attackMenu.GetComponent<AttackMenuUI>();
        initLen = HealthBar.sizeDelta.y;
        UpdateaHealthUI();
        UpdateItemText();
    }

    public void TakeDamage(int amount)
    {
        canAttack = true;
        // enemyDamageIndicator.AttackIndicator(amount);
        var indicator = Instantiate(damageIndicatorPrefab, combatCanvas.transform);
        indicator.Setup(amount, false, true);
        PlayerStatManager.Health -= amount;
        UpdateaHealthUI();
        if (PlayerStatManager.Health <= 0)
        {
            PlayerStatManager.Reset();
            SceneManager.LoadScene("GameOverScene");
            return;
        }
    }
    public void Attack(int amount)
    {
        if (!canAttack) return;
        if (selectedPart)
        {
            selectedPart.Damage(amount);
        }
    }

    public void FishMiss()
    {
        var indicator = Instantiate(damageIndicatorPrefab, combatCanvas.transform);
        indicator.Setup(0, true, false, "The fish tried to attack you, but it missed!");
    }

    public void Miss()
    {
        var indicator = Instantiate(damageIndicatorPrefab, attackMenu.transform);
        indicator.Setup(0, true, false);
    }

    public void AttackIndicator(int damage)
    {
        var indicator = Instantiate(damageIndicatorPrefab, combatCanvas.transform);
        indicator.Setup(damage, false);

    }

    void UpdateaHealthUI()
    {
        HealthBar.sizeDelta = new Vector2(50, PlayerStatManager.Health / (float)PlayerStatManager.MaxHealth * initLen);
        UpdateBlood();
        
    }

    public void UpdateFishHealth(int health, int maxHealth)
    {
        if(maxHealth <= 0) return;
        FishHealthFill.fillAmount = Mathf.Max(health, 0) / (float)maxHealth;
    }

    public void UseHealthItem()
    {
        if (!canAttack) return;
        if(PlayerStatManager.HealthItems <= 0) return;
        if(PlayerStatManager.Health >= PlayerStatManager.MaxHealth) return;

        PlayerStatManager.Health = Mathf.Min(PlayerStatManager.Health + PlayerStatManager.HealthItemHeal, PlayerStatManager.MaxHealth);

        PlayerStatManager.HealthItems--;

        UpdateaHealthUI();
        UpdateItemText();
    }

    void UpdateItemText()
    {
        HealthItemDescription.text = "Bandage("+ PlayerStatManager.HealthItems + " left)";
    }

    public void UpdateBlood()
    {
        float healthValue = PlayerStatManager.Health / (float)PlayerStatManager.MaxHealth;
        int count = Mathf.FloorToInt((1f - healthValue) * (bloodSplatters.Length + 1));

        for (int i = 0; i < bloodSplatters.Length; i++)
        {
            bloodSplatters[i].SetActive(i < count);
        }
    }

    public void FishKilled(FishController fish)
    {
        PlayerStatManager.FishesCaught++;
        popUp.SetActive(true);
        combatCanvas.SetActive(false);
    }

    public void Continue()
    {
        if (PlayerStatManager.CatchFish())
        {
            if(PlayerStatManager.CurrentDay > PlayerStatManager.DayCount)
            {
                PlayerStatManager.Reset();
                PlayerStatManager.Save();
                SceneManager.LoadScene("HuvudMeny");
                return;
            }

            SceneManager.LoadScene("NightScene");
            return;
        }

        SceneManager.LoadScene("FishingScene");
    }

    public void Escape()
    {
        if(!canAttack) return;
        canAttack = false;

        if(Random.value < escapeChance)
        {
            fishManager.spawnedFish = null;
            SceneManager.LoadScene("FishingScene");
            return;
        }

        var indicator = Instantiate(damageIndicatorPrefab, combatCanvas.transform);
        indicator.Setup(0, true, false, "You Failed to Escape!");
        fishManager.spawnedFish.StartAttack();
    }

    public void PartSelect(FishPart fishPart)
    {
        if (selectedPart == fishPart) return;
        if (selectedPart != null)
            selectedPart.DeselectPart();
        attackMenu.SetActive(fishPart != null);
        selectedPart = fishPart;
        attackMenuUI.MakeAttackButtons();
    }
}
