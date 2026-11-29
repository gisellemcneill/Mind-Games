using UnityEngine;

public class PlayerFight : MonoBehaviour
{
    
    public PlayerStats stats;
    public HealthBar healthBar; //reference to healthBar object

    public GameObject GameOverPanel;
    public GameObject GameWinPanel;

    private float currentHealth; //player current health 

    public bool isFightOver {get; private set;}

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        currentHealth = stats.maxHealth; //update player health
        healthBar.setMaximumHealth(stats.maxHealth); //update UI healthBar
        healthBar.setHealth(currentHealth);// Update UI healthBar
        isFightOver = false;
    }

    //Take Damage
    public void TakeDamage(float amount)
    {

        if (isFightOver)
        {
            return;
        }

        float newHealth = currentHealth - amount; 


        currentHealth = Mathf.Clamp(newHealth, 0, stats.maxHealth);
        healthBar.setHealth(currentHealth);

        if(currentHealth <= 0)
        {
            Lose();
        }

    }

    public void Lose()
    {
        GameOverPanel.SetActive(true);
        isFightOver = true;
    }

    public void Win()
    {
        GameWinPanel.SetActive(true);
        isFightOver = true;      
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            TakeDamage(10);
        }
    }
}
