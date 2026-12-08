using UnityEngine;
using UnityEngine.UI;

public class StaminaUI : MonoBehaviour
{
    [Header("UI Referansları")]
    [SerializeField] private Image staminaFillImage; // StaminaFill (Monkey uı full)
    [SerializeField] private CanvasGroup canvasGroup; // Opsiyonel: Tam doluyken gizlemek için

    [Header("Stamina Ayarları")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float smoothSpeed = 10f;
    [SerializeField] private bool hideWhenFull = false; // Tam doluyken gizlensin istersen işaretle

    private float targetFill = 1f;

    private void OnEnable()
    {
        FirstPersonController.OnStaminaChance += UpdateStaminaBar;
    }

    private void OnDisable()
    {
        FirstPersonController.OnStaminaChance -= UpdateStaminaBar;
    }

    private void Start()
    {
        if (staminaFillImage != null)
            staminaFillImage.fillAmount = 1f;
    }

    private void Update()
    {
        if (staminaFillImage == null) return;

        staminaFillImage.fillAmount = Mathf.Lerp(staminaFillImage.fillAmount, targetFill, Time.deltaTime * smoothSpeed);

        if (hideWhenFull && canvasGroup != null)
        {
            float targetAlpha = (targetFill >= 0.99f) ? 0f : 1f;
            canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, targetAlpha, Time.deltaTime * 4f);
        }
    }

    private void UpdateStaminaBar(float currentStamina)
    {
        targetFill = Mathf.Clamp01(currentStamina / maxStamina);
    }
}