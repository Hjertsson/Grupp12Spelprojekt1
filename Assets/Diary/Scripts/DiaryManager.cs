using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class DiaryManager : MonoBehaviour
{
   [SerializeField] TMP_Text diaryText;
   [SerializeField, TextArea(5, 15)] string[] entries;  


    void Start()
    {
        int index = PlayerStatManager.CurrentDay - 1;
        index = Mathf.Clamp(index, 0, entries.Length - 1);
        diaryText.text = entries[index];
    }

}
