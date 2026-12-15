using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class PlayerCombatController : MonoBehaviour
{
    [SerializeField]
    FishManager fishManager;

    [SerializeField] private GameObject popUp;
    [SerializeField] private GameObject combatCanvas;
    [SerializeField] private GameObject attackMenu;
    [SerializeField] private RectTransform HealthBar;

    [SerializeField] private DamageIndicator2 damageIndicatorPrefab;

    public FishPart selectedPart;
    public bool canAttack = true;
    float initLen = 0;
    private void Start()
    {
        initLen = HealthBar.sizeDelta.y;
        HealthBar.sizeDelta = new Vector2(50, PlayerStatManager.Health / (float)PlayerStatManager.MaxHealth * initLen);
    }

    public void TakeDamage(int amount)
    {
        canAttack = true;
        // enemyDamageIndicator.AttackIndicator(amount);
        var indicator = Instantiate(damageIndicatorPrefab, combatCanvas.transform);
        indicator.Setup(amount, false, true);
        PlayerStatManager.Health -= amount;
        HealthBar.sizeDelta = new Vector2(50, PlayerStatManager.Health / (float)PlayerStatManager.MaxHealth * initLen);
        if (PlayerStatManager.Health <= 0)
        {
            PlayerStatManager.Reset();
            SceneManager.LoadScene("GameOverScene");
            Debug.Log("player died");
            return;
        }
    }

    public void Miss()
    {
        var indicator = Instantiate(damageIndicatorPrefab, attackMenu.transform);
        indicator.Setup(0, true);
    }

    public void AttackIndicator(int damage)
    {
        var indicator = Instantiate(damageIndicatorPrefab, combatCanvas.transform);
        indicator.Setup(damage, false);

    }

    public void FishKilled(FishController fish)
    {
        PlayerStatManager.FishesCaught++;
        popUp.SetActive(true);
        combatCanvas.SetActive(false);
    }

    public void Attack1()
    {
        if (!canAttack) return;
        if (selectedPart)
        {
            selectedPart.Damage(1);
        }
    }

    public void Attack2()
    {
        if (!canAttack) return;
        if (selectedPart)
        {
            if (Random.Range(0, 2) == 0)
            {
                canAttack = false;
                selectedPart.Damage(0);
                Debug.Log("attack failed");
                return;
            }

            selectedPart.Damage(2);
        }
    }

    public void Continue()
    {
        if (PlayerStatManager.CatchFish())
        {
            if (PlayerStatManager.CurrentDay == PlayerStatManager.DayCount)
            {

            }
            else
            {
                Debug.Log("NightScene");
                SceneManager.LoadScene("NightScene");
                return;
            }
        }
        Debug.Log(PlayerStatManager.FishesCaught + " fishes caught");
        fishManager.spawnedFish = null;
        SceneManager.LoadScene("FishingScene");
        Debug.Log("Fish died");

    }

    public void PartSelect(FishPart fishPart)
    {
        if (selectedPart != null)
            selectedPart.DeselectPart();
        attackMenu.SetActive(fishPart != null);
        selectedPart = fishPart;
    }
}
