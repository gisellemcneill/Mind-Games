using System.Collections;
using UnityEngine;


public enum FightState
{
    Intro, 
    Phase1, 
    Phase2,
    Phase3, 
    Defeated
}

public class HakymaBoss : MonoBehaviour
{
    public BossStats stats; //reference to scriptable object

    public HealthBar healthBar; //reference to healthBar object

    private FightState currentState; //current state of boss

    private float currentHealth; //boss current health 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        currentHealth = stats.maxHealth; //update boss health
        healthBar.setMaximumHealth(stats.maxHealth); //update UI healthBar
        healthBar.setHealth(currentHealth);// Update UI healthBar

        //Later it will need to be intro
        currentState = FightState.Phase1; //Set current state
    }

    //Take Damage
    public void TakeDamage(float amount)
    {
        if(currentState == FightState.Defeated)
        {
            return;
        }

        float newHealth = currentHealth - amount; 


        currentHealth = Mathf.Clamp(newHealth, 0, stats.maxHealth);
        healthBar.setHealth(currentHealth);
        CheckPhase();

    }

    //CheckPhase
    public void CheckPhase()
    {
        float healthPercentage = currentHealth / stats.maxHealth;

        if(healthPercentage <= 0)
        {
            ChangeState(FightState.Defeated); 

        }else if (healthPercentage <= 1 && healthPercentage > stats.phase2Start)
        {
            ChangeState(FightState.Phase1);

        }else if (healthPercentage <= stats.phase2Start && healthPercentage > stats.phase3Start)
        {
            ChangeState(FightState.Phase2);

        }else if (healthPercentage <= stats.phase3Start && healthPercentage > 0)
        {
            ChangeState(FightState.Phase3);
        }
        else
        {
            Debug.Log("No state was selected");
        }
    }

    //ChangeState
    public void ChangeState(FightState state)
    {
        if(state == currentState){
            return; 
        }

        currentState = state; 
        Debug.Log("State was changed: " + currentState);

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {
            TakeDamage(10);
        }
    }
}
