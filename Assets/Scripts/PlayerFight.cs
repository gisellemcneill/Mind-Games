using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerFight : MonoBehaviour
{
    
    public PlayerStats stats;
    public HealthBar healthBar; //reference to healthBar object

    public GameObject GameOverPanel;
    public GameObject GameWinPanel;

    private float currentHealth; //player current health 

    public bool isFightOver {get; private set;}

    [Header("Damage Flash")]
    [SerializeField] Image damageFlash;
    [SerializeField] float flashDuration;
    [SerializeField] float flashMaxAlpha; //used for transparency
    private float flashTimer;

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

        flashTimer = flashDuration;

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
        isFightOver = true;  
        SceneManager.LoadScene("EndingCutscene");    
    }

    void Update()
    {
        if(flashTimer > 0)
        {
            flashTimer -= Time.deltaTime;

            float alpha = Mathf.Max(0, flashTimer / flashDuration) * flashMaxAlpha;

            Color c = damageFlash.color;
            c.a = alpha;
            damageFlash.color = c;
        }
    }
}
