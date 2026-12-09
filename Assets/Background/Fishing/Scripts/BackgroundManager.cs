using System;
using UnityEngine;

public class BackgroundManager : MonoBehaviour
{

    [SerializeField]
    GameObject[] fishingBackgrounds;

    void Start()
    {
        PlayerStatManager.CurrentDay = 3;
        int index = PlayerStatManager.CurrentDay - 1;
        index = Mathf.Clamp(index, 0, fishingBackgrounds.Length - 1);
        Instantiate(fishingBackgrounds[index]);
    }

}
