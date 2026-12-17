using UnityEngine;

[CreateAssetMenu(fileName = "PlayerQuotaManager", menuName = "Scriptable Objects/PlayerQuotaManager")]
public class PlayerStatManager
{
    public static int FishesCaught = 0;
    public static int MaxHealth = 10;
    public static int Health = MaxHealth;
    public static int QuotaGoal = 2;
    public static int CurrentDay = 1;
    public static int DayCount = 5;
    public static bool ExplosionSeen = false;

    public static int HealthItems = 2;
    public const int HealthItemsLimit = 2;
    public const int HealthItemHeal = 4;

    public static readonly int[] BottlesPerDay = {2, 2, 1, 1, 2};
    public static int BottlesFoundToday = 0;
    public static int MessagesRead = 0;

    public static bool CatchFish()
    {
        if (FishesCaught >= QuotaGoal)
        {
            CurrentDay++;
            FishesCaught = 0;
            QuotaGoal += 1;
            BottlesFoundToday = 0;
            HealthItems = HealthItemsLimit;
            Debug.Log("Quota Reached");
            Save();
            return true;
        }
        return false;
    }

    public static void Save()
    {
        PlayerPrefs.SetInt("CurrentDay", CurrentDay);
        PlayerPrefs.Save();
    }
    public static void Load()
    {
        CurrentDay = PlayerPrefs.GetInt("CurrentDay", 1);
        HealthItems = HealthItemsLimit;
        MessagesRead = 0;
        for(int i = 0; i < CurrentDay - 1; i++) MessagesRead += BottlesPerDay[i];
        BottlesFoundToday = 0;
        QuotaGoal = CurrentDay + 1;
    }

    public static void Reset()
    {
        FishesCaught = 0;
        Health = 10;
        QuotaGoal = 2;
        CurrentDay = 1;
        DayCount = 5;
        BottlesFoundToday = 0;
        MessagesRead = 0;
        ExplosionSeen = false;
        HealthItems = HealthItemsLimit;
    }
}
