using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewspaperManager : MonoBehaviour
{
    [SerializeField]
    GameObject[] newspapers;
    void Start()
    {
        int index = PlayerStatManager.CurrentDay - 2;
        index = Mathf.Clamp(index, 0, newspapers.Length - 1);
        newspapers[index].SetActive(true);
    }

    public void WakeUp()
    {
            if(PlayerStatManager.CurrentDay > PlayerStatManager.DayCount)
            {
                PlayerStatManager.Reset();
                PlayerStatManager.Save();
                SceneManager.LoadScene("HuvudMeny");
                return;
            }
            SceneManager.LoadScene("FishingScene");
    }
}
