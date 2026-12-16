using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Combat/Attack")]
public class AttackData : ScriptableObject
{
    public string attackName;
    [TextArea] public string description;
    public int damage;
    [Range(0, 1)] public float hitChance;
    [SerializeField, Tooltip("List of parts the attack works on.\nchecks for partial match, so for example \"head\" would also work for a part named \"mutated head\".\nIf empty allows all parts.")]
    public List<string> AttackableParts;

    [Tooltip("determines what sprite the hands will show, t.ex. switchKnife, switchPunch")]public string handsState;

    public int Attack()
    {
        if (hitChance > Random.value)
        {
            return damage;
        }
        return 0;
    }
}