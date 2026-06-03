using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarUI : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private Image fillImage;

    private void OnEnable()
    {
        if (!playerHealth || !fillImage)
        {
            Debug.LogError("Missing references (playerHealth or fillImage).", this);
            return;
        }

        playerHealth.OnHealthChanged += OnHealthChanged;
        OnHealthChanged(playerHealth.currentHealth, playerHealth.maxHealth);
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= OnHealthChanged;
    }

    private void OnHealthChanged(float current, float max)
    {
        fillImage.fillAmount = (max <= 0f) ? 0f : current / max;
    }
}
