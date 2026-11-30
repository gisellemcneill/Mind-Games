using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Scriptable Objects/PlayerStats")]
public class PlayerStats : ScriptableObject
{
    public float maxHealth = 100f; //max health 
    public float playerDamage = 20; //damage the player deals
}
