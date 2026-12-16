using UnityEngine;

public class FishMutation : MonoBehaviour
{
    [SerializeField] GameObject[] enableWhenMutated;
    [SerializeField] GameObject[] disableWhenMutated;
    [SerializeField] int startDay = 2;
    [SerializeField] float chancePerDay = 0.15f;
    [SerializeField] int damageBonus = 1;

    void Awake()
    {
        float chance = 0f;
        if(PlayerStatManager.CurrentDay >= startDay)
        {
            int daysMutating = PlayerStatManager.CurrentDay - startDay + 1;
            chance = chancePerDay * daysMutating;
        }
        if(Random.value >= chance)
        {
            return;
        }

        GetComponent<FishController>().AddDamage(damageBonus);
        foreach(GameObject obj in enableWhenMutated)
        {
            obj.SetActive(true);
        }
        foreach(GameObject obj in disableWhenMutated)
        {
            obj.SetActive(false);
        }
    }


}
