using UnityEngine;

public class ContextualPromptsController : MonoBehaviour
{
    [Header("Referanslar")]
    [SerializeField] private FirstPersonController playerController;
    [SerializeField] private GameObject waterGunInHand; // Karakterin elindeki kapalı/açık su tabancası objesi

    [Header("Tuş Satırları")]
    [SerializeField] private GameObject interactRow;
    [SerializeField] private GameObject climbRow;
    [SerializeField] private GameObject dropRow;
    [SerializeField] private GameObject diveRow;
    [SerializeField] private GameObject shootRow;

    private void Update()
    {
        // 1. Etkileşim tuşu: Sadece etkileşime girilebilir bir objeye bakarken göster
        if (interactRow != null && PointerPromptManager.Instance != null)
        {
            bool canInteractNow = PointerPromptManager.Instance.CurrentState == PointerPromptManager.PointerState.Possible;
            SetRowActive(interactRow, canInteractNow);
        }

        // 2. Kenara asılma tuşları (Tırman / Bırak)
        if (playerController != null)
        {
            bool hanging = playerController.IsHanging;
            SetRowActive(climbRow, hanging);
            SetRowActive(dropRow, hanging);

            // 3. Havada atılma (Dive) tuşu
            SetRowActive(diveRow, playerController.CanDiveNow);
        }

        // 4. Su tabancası ateş etme tuşu
        if (shootRow != null && waterGunInHand != null)
        {
            SetRowActive(shootRow, waterGunInHand.activeInHierarchy);
        }
    }

    private void SetRowActive(GameObject row, bool shouldBeActive)
    {
        if (row != null && row.activeSelf != shouldBeActive)
        {
            row.SetActive(shouldBeActive);
        }
    }
}