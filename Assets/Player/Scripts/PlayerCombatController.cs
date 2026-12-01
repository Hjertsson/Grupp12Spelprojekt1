using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCombatController : MonoBehaviour
{
    [SerializeField]
    FishManager fishManager;

    [SerializeField] private GameObject popUp;
    [SerializeField] private GameObject attackMenu;

    [SerializeField] private DamageIndicator2 damageIndicatorPrefab;

    FishPart selectedPart;
    public bool canAttack = true;

    public void TakeDamage(int amount)
    {
        canAttack = true;
        // enemyDamageIndicator.AttackIndicator(amount);
        var indicator = Instantiate(damageIndicatorPrefab, attackMenu.transform);
        indicator.Setup(amount, false, true);
        PlayerStatManager.Health -= amount;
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
        canAttack = true;
        var indicator = Instantiate(damageIndicatorPrefab, attackMenu.transform);
        indicator.Setup(0, true);
    }

    public void AttackIndicator(int damage)
    {
        var indicator = Instantiate(damageIndicatorPrefab, attackMenu.transform);
        indicator.Setup(damage, false);

    }

    public void FishKilled(FishController fish)
    {
        PlayerStatManager.FishesCaught++;
        popUp.SetActive(true);
        attackMenu.SetActive(false);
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
                Miss();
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
        selectedPart = fishPart;
    }
}
