using UnityEngine;

[CreateAssetMenu(fileName = "BossStats", menuName = "Boss Stats/Boss Stats Script")]
public class BossStats : ScriptableObject
{
    public float maxHealth = 100f; //max health 
    public float phase2Start = .66f; //Percentage where phase two begins
    public float phase3Start = .33f; //Percentage where phase 3 begins
    public float timeOut = 90f; //in seconds
    public float enrageSpeed = .7f; // speed up attacks
    public float enrageDamage = 1.5f; //boost damage during enrage
    public float enrageStart = .2f; //WHen enrage state starts
    public float enrageRecoverHealth = .7f; //percentage of health that gets recovered
    public float counterAttackBonusDamage = 15f; // bonus damage added to reg damage when counter is hit
    public float counterBuffer = 1f; //amount of seconds before boss recovers
    public int[] comboLengthPerPhase; // array that will store the number of keys per phase
    public int[] mashCountPerPhase; // array that will store the number of keys per phase
    public int[] memoryLengthPerPhase; // array that will store the number of keys per phase
    public AttackStats[] attacks; 
}

[System.Serializable]
public class AttackStats
{
    public string attackName; //name of attack
    public float telegraphTime; //warning for player in seconds
    public float inputWindow; //time player has to counter        
    public float coolDown; //time for attack to reload
    public float damage; //amout of damage the attack will do
    public float perfectWindow; //if input is entered in this window player gets to apply counterAttackBonusDamage
}
