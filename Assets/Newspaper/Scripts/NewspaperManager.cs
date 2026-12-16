using System;
using UnityEngine;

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
}
