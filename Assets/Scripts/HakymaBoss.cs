using UnityEngine;

public enum AttackState
{
    Idle, 
    Telegraph,
    Attack, 
    Cooldown
}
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

    public PlayerFight playerFight; //reference to player

    public HealthBar healthBar; //reference to healthBar object

    private FightState currentState; //current state of boss

    private AttackState currentAttackState; 
    public float stateTimer;
    private int currentAttack; 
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

        if(state == FightState.Defeated) //is boss dead
        {
            playerFight.Win();
        }

        currentState = state; 
        Debug.Log("State was changed: " + currentState);

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.D)) //USED FOR TESTING
        {
            TakeDamage(10);
        }

        //Check if player is dead or boss is dead
        if (playerFight.isFightOver || currentState == FightState.Defeated)
        {
            return;
        }

        stateTimer -= Time.deltaTime; //Update timer


        //Check if attackState is idle and if timer is at 0
        if(currentAttackState == AttackState.Idle && stateTimer <= 0)
        {
            //Check what phase the boss is in fighting
            switch (currentState)
            {
                case FightState.Phase1:
                    currentAttack = Random.Range(0, 2); //attack 1 & 2
                    break;
                
                case FightState.Phase2:
                    currentAttack = Random.Range(0, 3); //attack 1, 2 & 3
                    break;
                
                case FightState.Phase3:
                    currentAttack = Random.Range(0, 4); //attack 1, 2, 3 & 4
                    break;

            }
            
            currentAttackState = AttackState.Telegraph; //Update state
            stateTimer = stats.attacks[currentAttack].telegraphTime; //How long the telegraph is displayed
            Debug.Log("AttackState = " + currentAttackState + " , timer: " + stateTimer + " ,current attack: " + stats.attacks[currentAttack].attackName);

        //Check if attackState is Telegraph and if timer is at 0
        }else if(currentAttackState == AttackState.Telegraph && stateTimer <= 0)
        {
            currentAttackState = AttackState.Attack;
            stateTimer = stats.attacks[currentAttack].inputWindow; //how long the player has to respond
            Debug.Log("AttackState = " + currentAttackState + " , timer: " + stateTimer);

        //Check if attackState is Attack and if timer is at 0
        }else if(currentAttackState == AttackState.Attack && stateTimer <= 0)
        {

            Debug.Log("Hit");
            playerFight.TakeDamage(stats.attacks[currentAttack].damage);
            currentAttackState = AttackState.Cooldown;
            stateTimer = stats.attacks[currentAttack].coolDown;
            Debug.Log("AttackState = " + currentAttackState + " , timer: " + stateTimer);

        //Check if attackState is Cooldown and if timer is at 0
        }else if(currentAttackState == AttackState.Cooldown && stateTimer <= 0)
        {
            currentAttackState = AttackState.Idle;
            stateTimer = .5f; //buffer
            Debug.Log("AttackState = " + currentAttackState + " , timer: " + stateTimer);
        }
    }
}
