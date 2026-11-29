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
    public float counterAttackBonusDamage = 15f; // bonus damage added to reg damage when counter is hit
    public float counterBuffer = 10f; //amount of seconds before boss recovers

    
}
