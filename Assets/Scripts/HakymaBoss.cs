using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public enum AttackState //What State is the boss currently in
{
    Idle, 
    Telegraph,
    Attack, 
    Cooldown
}

public enum AttackResult //What is the result of the player input
{
    InProgress, 
    Success,
    Fail,
    Perfect
}
public enum FightState //What state of the fight health wise is the boss at
{
    Intro, 
    Phase1, 
    Phase2,
    Phase3, 
    Defeated
}

public class HakymaBoss : MonoBehaviour
{
    [Header ("References")]
    public BossStats stats; //reference to scriptable object
    public PlayerStats playerStats;
    public PlayerFight playerFight; //reference to player
    public AudioManager audioManager; //reference to audioManager
    public HealthBar healthBar; //reference to healthBar object
    public HealthBar mashBar;
    public GameObject mashGameBar;
    public Image hakymaImage; //reference to UI image
    public GameObject circle;//Reference to circle that appears
    public GameObject rectangle; //Reference to rectangle that appears
    public GameObject mamaMadTimer; //Refernce to rectangle that acts as a timer
    public GameObject enragedPanel; //Reference to panel that shows when enraged
    public OpeningScene bossScene;

    //[Header ("States")]
    private FightState currentState; //current state of boss health
    private AttackState currentAttackState; //Current state of attack
    private AttackResult currentAttackResult; //Current state of user input

    //[Header ("Boss Stats")]
    private float stateTimer; //used for attackState
    private int currentAttack; 
    private float currentHealth; //boss current health 
    private bool isEnraged; // is boss in enrage mode? 

    [Header ("Text References")]
    public TMP_Text telegraphText; 
    public TMP_Text attackKeyText;
    public TMP_Text attackResultText;
    public TMP_Text chokeText;
    public TMP_Text mamaMadText;
     
    //[Header ("Attack Information")]
    private KeyCode targetKey; //Which key needs to be entered
    private float timeTaken; //Time it takes the player to enter input
    private KeyCode[] comboKeys; //Array of keys 
    private int comboIndex; //Index of current key 
    public Transform[] promptSpots; //array of transforms to mark locations
    private Vector3 startSpot; //reference to where the text starts
    private KeyCode mashKey; //the space bar that needs to be mashed
    private int mashCount; //player input count
    private int mashTarget; //How many times the button needs to be mashed
    public Transform chokeTimerPosition;

    [Header("Bobbing")]
    private Vector2 startPosition;
    [SerializeField] private float bobSpeed;
    [SerializeField] private float bobHeight;

    [Header("Choking")]
    [SerializeField] AudioSource heartbeat;

    [Header("Enrage Settings")]
    [SerializeField] AudioSource music;
    [SerializeField] Image enrageGlow;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        currentHealth = stats.maxHealth; //update boss health
        healthBar.setMaximumHealth(stats.maxHealth); //update UI healthBar
        healthBar.setHealth(currentHealth);// Update UI healthBar

        startSpot = circle.transform.position; //store intiial spot

        audioManager.PlayKnifeSheath(); //play knife sheath sound

        //Later it will need to be intro
        currentState = FightState.Intro; //Set current state

        startPosition = hakymaImage.rectTransform.anchoredPosition;
    }

    //Change Hakyma color and size during fights
    void SetHakymaImage(Color color, float scale)
    {
        hakymaImage.color = color;
        hakymaImage.transform.localScale = new Vector3(scale, scale, 1);
    }

    float getInputWindow()
    {
        float window = stats.attacks[currentAttack].inputWindow;

        if (isEnraged)
        {
            window *= stats.enrageSpeed; //speeds up boss attacks when enraged
        }

        return window;
    }

    float getCoolDown()
    {
        float coolDown = stats.attacks[currentAttack].coolDown;

        if (isEnraged)
        {
            coolDown *= stats.enrageSpeed; //speeds up coolDowns when enraged
        }

        return coolDown;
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

        if(!isEnraged && currentHealth <= stats.enrageStart * stats.maxHealth)
        {
            Enrage();
        }
        CheckPhase();

    }

    public void Enrage()
    {
        audioManager.PlayEnrageScream();
        music.pitch = 1.2f;
        music.volume = .7f;
        isEnraged = true; 
        currentHealth = stats.enrageRecoverHealth * stats.maxHealth;
        healthBar.setHealth(currentHealth);
        enragedPanel.SetActive(true);
        enrageGlow.gameObject.SetActive(true);

        SetHakymaImage(Color.tomato, 1.75f);
    }

    //CheckPhase
    public void CheckPhase()
    {
        float healthPercentage = currentHealth / stats.maxHealth;

        //Check if boss is in enraged mode
        if (isEnraged)
        {
            if(currentHealth <= 0)
            {
                ChangeState(FightState.Defeated);
            }
            else
            {
                ChangeState(FightState.Phase3);
            }
            return;
        }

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
            //Debug.Log("No state was selected");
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
        //Debug.Log("State was changed: " + currentState);

    }

    // Update is called once per frame
    void Update()
    {

        if(Time.timeScale == 0f)
        {
            return;
        }

        hakymaImage.rectTransform.anchoredPosition = startPosition + Vector2.up 
                            * Mathf.Sin(Time.time * bobSpeed) * bobHeight;

        if (isEnraged)
        {
            Color c = enrageGlow.color;
            c.a = .3f + Mathf.Sin(Time.time * 4f) * .15f;
            enrageGlow.color = c;
        }

        if(currentState == FightState.Intro)
        {
            if (bossScene.introSeen)
            {
                ChangeState(FightState.Phase1);
            }
            return;
        }

        //Check if player is dead or boss is dead
        if (playerFight.isFightOver || currentState == FightState.Defeated)
        {
            enrageGlow.gameObject.SetActive(false);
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

            //Set up Telegraph to display
            switch (currentAttack)
            {
                case 0: 
                    SetUpQuickJab();
                    break;
                
                case 1:
                    SetUpCombo();
                    break;
                
                case 2:
                    SetUpChoke();
                    break;
                
                case 3:
                    SetUpMamaMad();
                    break; 
            }


            if (isEnraged)
            {
                SetHakymaImage(Color.yellow, 1.75f);
            }else{
                SetHakymaImage(Color.yellow, 1f);
            }

            currentAttackState = AttackState.Telegraph; //Update state
            stateTimer = stats.attacks[currentAttack].telegraphTime; //How long the telegraph is displayed

        //Check if attackState is Telegraph and if timer is at 0
        }else if(currentAttackState == AttackState.Telegraph && stateTimer <= 0)
        {

            if (isEnraged)
            {
                SetHakymaImage(Color.red, 1.75f);
            }else{
                SetHakymaImage(Color.red, 1.5f);
            }

            currentAttackState = AttackState.Attack;
            stateTimer = getInputWindow(); //how long the player has to respond

        //Check if attackState is Attack and if timer is at 0
        }else if(currentAttackState == AttackState.Attack)
        {

            switch (currentAttack)
            {
                case 0: 
                    StartQuickJab();
                    break;

                case 1: 
                    StartCombo();
                    break;
                
                case 2:
                    StartChoke();
                    break;
                
                case 3:
                    StartMamaMad();
                    break; 
            }

        //Check if attackState is Cooldown and if timer is at 0
        }else if(currentAttackState == AttackState.Cooldown && stateTimer <= 0)
        {
            currentAttackState = AttackState.Idle;
            stateTimer = .5f; //buffer
            attackResultText.gameObject.SetActive(false);
        }
    }

    public void SetUpQuickJab()
    {
        //Pick Input Key 
        targetKey = (KeyCode)Random.Range((int)KeyCode.A, (int)KeyCode.Z + 1);

        //Display Telegraph Text
        telegraphText.text = "Press key to counter";
        telegraphText.gameObject.SetActive(true);

    }

    public void StartQuickJab()
    {
        //Turn on visual UI text and display required key
        telegraphText.gameObject.SetActive(false);
        attackKeyText.gameObject.SetActive(true);
        attackKeyText.text = targetKey.ToString();

        //Turn visual timer on
        circle.SetActive(true);

        //Calulate the amount of time remaining for user input
        float timeRemaining = stateTimer / getInputWindow();

        //scale the UI timer to the time remaining
        circle.transform.localScale = new Vector3(timeRemaining, timeRemaining, 1);

        //Change AttackResult state to in progress at beginning of attack
        currentAttackResult = AttackResult.InProgress;

        //Check for player input every frame
        if (Input.GetKeyDown(targetKey)) //Was it the right input == coutner
        {
            currentAttackResult = AttackResult.Success;
        }
        else if (Input.anyKeyDown && !Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1)) //Wrong input == fail
        {
            currentAttackResult = AttackResult.Fail;
        }
        else if (stateTimer <= 0) //Ran out of time == fail
        {
            currentAttackResult = AttackResult.Fail;
        }
        else //wait for input
        {
            currentAttackResult = AttackResult.InProgress;   
        }

        //If attack result state is not still waiting
        if(currentAttackResult != AttackResult.InProgress) 
        {
            HandleAttackResult();
        } 
    
    }

    public void MovePrompt()
    {
        if(promptSpots.Length == 0)
        {
            return;
        }

        //Pick a new random spot
        Transform newSpot = promptSpots[Random.Range(0, promptSpots.Length)];

        circle.transform.position = newSpot.position;
    }

    public void SetUpCombo()
    {
        //Find the length depending on the stage
        switch(currentState){
            case FightState.Phase1:
                comboKeys = new KeyCode[stats.comboLengthPerPhase[0]];
                break;

            case FightState.Phase2:
                comboKeys = new KeyCode[stats.comboLengthPerPhase[1]];
                break;
            
            case FightState.Phase3:
                comboKeys = new KeyCode[stats.comboLengthPerPhase[2]];
                break;
        }

        //Fill the array with random keys
        for(int i = 0; i < comboKeys.Length; i++)
        {
            comboKeys[i] = (KeyCode)Random.Range((int)KeyCode.A, (int)KeyCode.Z + 1);
        }

        //Set initial index and turn on text
        comboIndex = 0; 
        telegraphText.text = "Enter all keys in combo";
        telegraphText.gameObject.SetActive(true);
    }

    public void StartCombo()
    {
        telegraphText.gameObject.SetActive(false);
        attackKeyText.gameObject.SetActive(true);

        attackKeyText.text = comboKeys[comboIndex].ToString();
        circle.SetActive(true);
            
        //Calulate the amount of time remaining for user input
        float timeRemaining = stateTimer / getInputWindow();

        //scale the UI timer to the time remaining
        circle.transform.localScale = new Vector3(timeRemaining, timeRemaining, 1);

        //Change AttackResult state to in progress at beginning of attack
        currentAttackResult = AttackResult.InProgress;

        //Check for player input every frame
        if (Input.GetKeyDown(comboKeys[comboIndex])) //Was it the right input == coutner
        {

            comboIndex++; //increase index

            //Check if all keys have been hit
            if(comboIndex >= comboKeys.Length)
            {
                currentAttackResult = AttackResult.Success;
            }
            else
            {
                MovePrompt();
                stateTimer = getInputWindow();
            }
        }
        else if (Input.anyKeyDown && !Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1)) //Wrong input == fail
        {

            currentAttackResult = AttackResult.Fail;
            
        }
        else if (stateTimer <= 0) //Ran out of time == fail
        {

            currentAttackResult = AttackResult.Fail;
        }
        else //wait for input
        {
                
            currentAttackResult = AttackResult.InProgress;   
            
        }

        //If attack result state is not still waiting
        if(currentAttackResult != AttackResult.InProgress) 
        {
            HandleAttackResult();
        } 

    }

    public void SetUpChoke()
    {
        //Find the length depending on the stage
        switch(currentState){
            case FightState.Phase1:
                mashTarget = stats.mashCountPerPhase[0];
                break;

            case FightState.Phase2:
                mashTarget = stats.mashCountPerPhase[1];
                break;
            
            case FightState.Phase3:
                mashTarget = stats.mashCountPerPhase[2];
                break;
        }

        heartbeat.pitch = 1f;
        heartbeat.Play();

        mashBar.setMaximumHealth(mashTarget);
        mashBar.setHealth(0);

        mashKey = KeyCode.Space;
        mashCount = 0; 
        telegraphText.text = "She is Choking You!!";
        telegraphText.gameObject.SetActive(true);
    }

    public void StartChoke()
    {
        telegraphText.gameObject.SetActive(false);
        chokeText.gameObject.SetActive(true);
        mashGameBar.gameObject.SetActive(true);
        
        attackKeyText.text = mashKey.ToString();
        circle.SetActive(true);

        circle.transform.position = chokeTimerPosition.position;
            
        //Calulate the amount of time remaining for user input
        float timeRemaining = stateTimer / getInputWindow();

        //scale the UI timer to the time remaining
        circle.transform.localScale = new Vector3(timeRemaining, timeRemaining, 1);

        //Change AttackResult state to in progress at beginning of attack
        currentAttackResult = AttackResult.InProgress;

        //Check for player input every frame
        if (Input.GetKeyDown(mashKey)) //Was it the right input == coutner
        {

            mashCount++; //increase count
            heartbeat.pitch = 1f + ((float) mashCount / mashTarget) * .5f;
            mashBar.setHealth(mashCount);

            //Check if all keys have been hit
            if(mashCount >= mashTarget)
            {
                currentAttackResult = AttackResult.Success;
            }

        }
        else if (stateTimer <= 0) //Ran out of time == fail
        {

            currentAttackResult = AttackResult.Fail;
        }
        else //wait for input
        {
                
            currentAttackResult = AttackResult.InProgress;   
            
        }

        //If attack result state is not still waiting
        if(currentAttackResult != AttackResult.InProgress) 
        {
            mashGameBar.gameObject.SetActive(false);
            chokeText.gameObject.SetActive(false);
            HandleAttackResult();
        } 

    }

    public void SetUpMamaMad()
    {

        KeyCode[] mamaMadKeyPool = {KeyCode.H, KeyCode.A, KeyCode.K, KeyCode.Y,
                                                    KeyCode.M, KeyCode.A}; // Spells out H-A-K-Y-M-A

        //Find the length depending on the stage
        switch(currentState){
            case FightState.Phase1:
                comboKeys = new KeyCode[stats.memoryLengthPerPhase[0]];
                break;

            case FightState.Phase2:
                comboKeys = new KeyCode[stats.memoryLengthPerPhase[1]];
                break;
            
            case FightState.Phase3:
                comboKeys = new KeyCode[stats.memoryLengthPerPhase[2]];
                break;
        }

        //Fill the array with random keys
        for(int i = 0; i < comboKeys.Length; i++)
        {
            comboKeys[i] = mamaMadKeyPool[Random.Range(0, mamaMadKeyPool.Length)];
        }

        //Set initial index and turn on text
        comboIndex = 0; 
        telegraphText.text = "Remember this combo: ";
        telegraphText.gameObject.SetActive(true);

                //Store combo as one string
        string comboString = "";

        //Add all letters in combo to string
        for(int i = 0; i < comboKeys.Length; i++)
        {
            comboString += comboKeys[i].ToString() + " ";
        }

        mamaMadText.text = comboString;
        rectangle.SetActive(true);
        mamaMadText.gameObject.SetActive(true);
    }

    public void StartMamaMad()
    {
        telegraphText.gameObject.SetActive(false);
        mamaMadTimer.gameObject.SetActive(true);

        //Display string to user
        mamaMadText.text = "";

        //Display combo with underscrores to user
        for(int i = 0; i < comboKeys.Length; i++)
        {
            if(i < comboIndex){
                mamaMadText.text += comboKeys[i].ToString() + " ";
            }else{
                mamaMadText.text += "_ ";   
            }
        }

        //Calulate the amount of time remaining for user input
        float timeRemaining = stateTimer / getInputWindow();

        //scale the UI timer to the time remaining (only width not height)
        mamaMadTimer.transform.localScale = new Vector3(timeRemaining, 1, 1);

        //Change AttackResult state to in progress at beginning of attack
        currentAttackResult = AttackResult.InProgress;

        //Check for player input every frame
        if (Input.GetKeyDown(comboKeys[comboIndex])) //Was it the right input == coutner
        {

            comboIndex++; //increase index

            //Check if all keys have been hit
            if(comboIndex >= comboKeys.Length)
            {
                currentAttackResult = AttackResult.Success;
            }
        }
        else if (Input.anyKeyDown && !Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1)) //Wrong input == fail
        {

            currentAttackResult = AttackResult.Fail;
            
        }
        else if (stateTimer <= 0) //Ran out of time == fail
        {

            currentAttackResult = AttackResult.Fail;
        }
        else //wait for input
        {
                
            currentAttackResult = AttackResult.InProgress;   
            
        }

        //If attack result state is not still waiting
        if(currentAttackResult != AttackResult.InProgress) 
        {
            HandleAttackResult();
        } 

    }

    public void HandleAttackResult()
    {

        //Calculate how long it took for user to enter input
        timeTaken = getInputWindow() - stateTimer;

        heartbeat.Stop();

        //See if user input fell within the perfect window frame && that correct key was hit
        if(timeTaken <= stats.attacks[currentAttack].perfectWindow &&
            currentAttackResult == AttackResult.Success)
            {
                currentAttackResult = AttackResult.Perfect;
            }

        //If success == Hakyma take damage
        if (currentAttackResult == AttackResult.Success)
        {
            attackResultText.text = "HIT";
            TakeDamage(playerStats.playerDamage);

        //If perfect == Hakyma takes bonus damage
        }else if (currentAttackResult == AttackResult.Perfect)
        {
            TakeDamage(playerStats.playerDamage + stats.counterAttackBonusDamage);
            attackResultText.gameObject.SetActive(true);
            attackResultText.text = "PERFECT HIT!";
            audioManager.PlayKnifeCounter();
        }



        //if failed == player takes damage
        if(currentAttackResult == AttackResult.Fail){

            if (isEnraged)
            {
                playerFight.TakeDamage(stats.attacks[currentAttack].damage * stats.enrageDamage);
                attackResultText.text = "MISS";
                audioManager.PlayComboKnife();
            }
            else
            {
               playerFight.TakeDamage(stats.attacks[currentAttack].damage);
               attackResultText.text = "MISS";
                audioManager.PlaySingleKnife();
            }
        }

        //Turn off UI elements
        circle.SetActive(false);
        attackKeyText.gameObject.SetActive(false);

        //Set state for Cooldown and update timer
        currentAttackState = AttackState.Cooldown;
        stateTimer = getCoolDown();

        //attackKeyText.transform.position = startSpot;
        circle.transform.position = startSpot;

        //mamaMad cleanup
        mamaMadText.gameObject.SetActive(false);
        mamaMadTimer.gameObject.SetActive(false);
        rectangle.SetActive(false);

        if (isEnraged)
        {
            SetHakymaImage(Color.tomato, 1.75f);
        
        }else{
        SetHakymaImage(Color.white, 1f);
        }
    }
}
