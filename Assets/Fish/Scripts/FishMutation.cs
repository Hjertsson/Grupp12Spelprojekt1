using UnityEngine;

public class FishMutation : MonoBehaviour
{
    [SerializeField] GameObject[] enableWhenMutated;
    [SerializeField] GameObject[] disableWhenMutated;
    [SerializeField] int startDay = 2;
    [SerializeField] float chancePerDay = 0.2f;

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
