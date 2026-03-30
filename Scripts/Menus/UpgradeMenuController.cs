using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;

public class UpgradeMenuController : MonoBehaviour
{
    const int MAX_UPGRADES = 3;
    const int TOTAL_MAX_UPGRADES = MAX_UPGRADES * 3;

    private CanvasGroup canvasGroup;
    private PlayerInput playerInput;

    private int resistanceUpgrades = 0;
    private int movementSpeedUpgrades = 0;
    private int cooldownReductionUpgrades = 0;
    private int totalUpgrades = 0;

    private float upgradeMenuWaitInterval = 0.25f * 60f; 

    private Coroutine showMenuCoroutine;

    public Button resistanceUpgradeButton;
    public Button movementSpeedUpgradeButton;
    public Button cooldownReductionUpgradeButton;


    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.interactable = false;
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Player is null");
            return;
        }
        playerInput = player.GetComponent<PlayerInput>();
        if (playerInput == null)
        {
            Debug.LogError("Player input is null");
            return;
        }

        string currentDifficulty = PlayerPrefs.GetString("DIFFICULTY");
        switch (currentDifficulty)
        {
            case "EASY":
                upgradeMenuWaitInterval = 1f * 60f;
                break;
            case "MEDIUM":
                upgradeMenuWaitInterval = 2f * 60f;
                break;
            case "HARD":
                upgradeMenuWaitInterval = 3f * 60f;
                break;
            default:
                Debug.Log("No matching difficulty");
                break;
        }

        showMenuCoroutine = StartCoroutine(ShowUpgradeMenu());
    }

    private void Activate()
    {
        if ((totalUpgrades) >= TOTAL_MAX_UPGRADES)
        {
            return;
        }
        AudioManager.Instance.music.volume = 0.5f;
        Time.timeScale = 0f;
        canvasGroup.interactable = true;
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        playerInput?.SwitchCurrentActionMap("UI");
    }

    private void Desactivate()
    {
        Time.timeScale = 1f;
        canvasGroup.interactable = false;
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        playerInput.SwitchCurrentActionMap("Player");
    }

    public void OnResistanceUpgradeClick()
    {
        PlayerHealth.OnMaxHealthUpdate?.Invoke();
        Desactivate();
        AudioManager.Instance.PlaySFX(AudioManager.Instance.levelUp);
        AudioManager.Instance.music.volume = 0.8f;
        resistanceUpgrades++;
        if (resistanceUpgrades == MAX_UPGRADES)
        {
            resistanceUpgradeButton.interactable = false;
        }
        totalUpgrades++;
        if (totalUpgrades == TOTAL_MAX_UPGRADES)
        {
            StopCoroutine(showMenuCoroutine);
        }

    }

    public void OnMovementSpeedUpgradeClick()
    {
        PlayerMovement.OnUpgradeMovementSpeed?.Invoke();
        Desactivate();
        AudioManager.Instance.PlaySFX(AudioManager.Instance.levelUp);
        AudioManager.Instance.music.volume = 0.8f;
        movementSpeedUpgrades++;
        if (movementSpeedUpgrades == MAX_UPGRADES)
        {
            movementSpeedUpgradeButton.interactable = false;
        }
        totalUpgrades++;
        if (totalUpgrades == TOTAL_MAX_UPGRADES)
        {
            StopCoroutine(showMenuCoroutine);
        }
    }

    public void OnCooldownReductionUpgradeClick()
    {
        PlayerAttack.OnAttackSpeedUpdate?.Invoke();
        Desactivate();
        AudioManager.Instance.PlaySFX(AudioManager.Instance.levelUp);
        AudioManager.Instance.music.volume = 0.8f;
        cooldownReductionUpgrades++;
        if (cooldownReductionUpgrades == MAX_UPGRADES)
        {
            cooldownReductionUpgradeButton.interactable = false;
        }
        totalUpgrades++;
        if (totalUpgrades == TOTAL_MAX_UPGRADES)
        {
            StopCoroutine(showMenuCoroutine);
        }
    }

    private IEnumerator ShowUpgradeMenu()
    {
        while (true)
        {
            yield return new WaitForSeconds(upgradeMenuWaitInterval);
            Activate();
        }

    }

}
