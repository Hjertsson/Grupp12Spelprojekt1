using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCombatController : MonoBehaviour
{
    [SerializeField]
    FishManager fishManager;

    [SerializeField] private GameObject popUp;
    [SerializeField] private GameObject attackMenu;


    //För DamageIndicators, ta bort om ni vill göra något annat :)
    [SerializeField] private DamageIndicator playerAttackIndicator;
    [SerializeField] private DamageIndicator enemyDamageIndicator;

    FishPart selectedPart;

    public void TakeDamage(int amount)
    {
        enemyDamageIndicator.AttackIndicator(amount);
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
        playerAttackIndicator.MissedIndicator();
    }

    public void AttackIndicator(int damage)
    {
        playerAttackIndicator.AttackIndicator(damage);

    }

    public void FishKilled(FishController fish)
    {
        PlayerStatManager.FishesCaught++;
        popUp.SetActive(true);
        attackMenu.SetActive(false);
    }

    public void Attack1()
    {
        if (selectedPart)
        {
            selectedPart.Damage(1);
        }
    }

    public void Attack2()
    {
        if (selectedPart)
        {
            if (Random.Range(0, 2) == 0)
            {
                //För DamageIndicators
                playerAttackIndicator.MissedIndicator();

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
