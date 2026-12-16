using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Make sure you use TextMeshPro for UI text

public class AttackMenuUI : MonoBehaviour
{
    public List<AttackData> availableAttacks;
    public Transform buttonContainer;
    public Button attackButtonPrefab;
    public PlayerCombatController player;
    public GameObject descriptionPanel;
    public TMP_Text descriptionTitleText;
    public TMP_Text descriptionBodyText;
    
    //så den ändrar animationer för händerna 
    public ButtonChangeHands combatHands;

    private void Start()
    {
        MakeAttackButtons();
    }

    public void MakeAttackButtons()
    {
        if (player.selectedPart == null) return;
        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }
        foreach (AttackData attack in availableAttacks)
        {
            if (attack.AttackableParts.Count > 0)
            {
                bool shouldAdd = false;
                foreach (string pName in attack.AttackableParts)
                {
                    if (player.selectedPart.name.ToLower().Contains(pName.ToLower()))
                    {
                        shouldAdd = true;
                        break;
                    }
                }
                if (!shouldAdd) continue;
            }

            Button newButton = Instantiate(attackButtonPrefab, buttonContainer);

            TMP_Text buttonText = newButton.GetComponentInChildren<TMP_Text>();
            if (buttonText != null)
            {
                // buttonText.text = $"{attack.attackName} ({attack.damage} DMG | {attack.hitChance * 100:0}%)";
                buttonText.text = attack.attackName;
                
                //for ahand animations
                combatHands.switchAnim = attack.handsState;
            }
            AttackData currentAttack = attack;
            newButton.onClick.AddListener(() => OnAttackClicked(currentAttack));
            newButton.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(() => ShowDescription(currentAttack));
        }
    }

    private void ShowDescription(AttackData attack)
    {
        descriptionPanel.SetActive(true);
        descriptionTitleText.text = attack.attackName;
        descriptionBodyText.text = attack.description;
    }

    private void OnAttackClicked(AttackData chosenAttack)
    {
        int dealtDamage = chosenAttack.Attack();
        player.Attack(dealtDamage);
    }
}
