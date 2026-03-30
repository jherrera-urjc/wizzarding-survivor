using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class HUDController : MonoBehaviour
{
    public TextMeshProUGUI timerText;

    public Slider healthBar;

    public Image projectileReady;

    public Slider specialAttackBar;

    public TextMeshProUGUI killCountText;

    public static Action<int> OnHealthBarUpdate;
    public static Action<int> OnMaxHealthUpdate;
    public static Action<bool> OnReadyProjectileUpdate;
    public static Action<int> OnSpecialAttackBarUpdate;


    void Start()
    {
    }

    void Update()
    {
        float elapsedTime = GameManager.Instance.GetElapsedTime();
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";

        int kills = GameManager.Instance.GetKillCount();
        killCountText.text = $"x {kills}";

    }

    void OnEnable()
    {
        OnHealthBarUpdate += UpdateHealthBar;
        OnMaxHealthUpdate += UpdateMaxHealth;
        OnReadyProjectileUpdate += UpdateProjectileReadyImage;
        OnSpecialAttackBarUpdate += UpdateSpecialAttackBar;
    }

    void OnDisable()
    {
        OnHealthBarUpdate -= UpdateHealthBar;
        OnMaxHealthUpdate -= UpdateMaxHealth;
        OnReadyProjectileUpdate -= UpdateProjectileReadyImage;
        OnSpecialAttackBarUpdate -= UpdateSpecialAttackBar;
    }

    private void UpdateHealthBar(int value)
    {
        healthBar.value = value;
        if (healthBar != null && healthBar.fillRect != null)
        {
            Image fillImage = healthBar.fillRect.GetComponent<Image>();
            if (fillImage == null)
            {
                Debug.LogError("Null fill image");
            }

            Color color = new Color(56f / 255f, 169f / 255f, 73f / 255f);
            if (value == 1)
            {
                color = Color.red;
            }
            fillImage.color = color;
        }
    }

    private void UpdateProjectileReadyImage(bool isReady)
    {
        Color c = projectileReady.color;
        if (c == null)
        {
            Debug.LogError("Null color");
            return;
        }

        c.a = 1f;
        if (!isReady)
        {
            c.a = 0.5f;
        }

        projectileReady.color = c;
    }

    private void UpdateSpecialAttackBar(int value)
    {
        specialAttackBar.value = value;
    }

    private void UpdateMaxHealth(int value)
    {
        healthBar.maxValue = value;
    }
}
