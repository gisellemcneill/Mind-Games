using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    private float maxHealth; //total health
    private float currentHealth; //current health 
    public float height; //of the UI image
    public float width; // of the UI image

    [SerializeField] private RectTransform healthBar; //reference to the healthbar
    
    public void setMaximumHealth(float max)
    {
        maxHealth = max;
    }

    public void setHealth(float Health)
    {
        currentHealth = Mathf.Clamp(Health, 0, maxHealth);

        float newWidth = (currentHealth / maxHealth) * width;

        healthBar.sizeDelta = new Vector2(newWidth, height);
    }
}
