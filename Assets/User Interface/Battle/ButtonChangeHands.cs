using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class ButtonChangeHands : MonoBehaviour, IPointerEnterHandler,IPointerClickHandler
{
    private GameObject playerHands;
    private Animator animator;
    [HideInInspector] public string switchAnim;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHands = GameObject.Find("HandsSprite");
        animator = playerHands.GetComponent<Animator>();

    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("OnPointerEnter");
        animator.SetTrigger("switchOut");
        animator.SetTrigger(switchAnim);
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("OnPointerClick");
    }


}
