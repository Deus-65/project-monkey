 using UnityEngine;
using UnityEngine.UI; // Image (Kararma efekti) i�in gerekli
using UnityEngine.SceneManagement; // Sahne y�klemek i�in gerekli
using System.Collections; // Coroutine (zamanlay�c�) i�in gerekli

public class LevelTransitionButton : Interactable
{
    [Header("Ses Ayarları")]
    public AudioClip interactSound;

    [Header("Sahne ve Doğma Noktası")]
    public string nextSceneName = "Level2"; // Yüklenecek sahnenin tam adı
    public SpawnPointID targetSpawnPoint = SpawnPointID.Default;

    [Header("Bölge Kilitleme")]
    public AreaType areaType = AreaType.None;
    [Tooltip("İşaretli DEĞİLSE giriş butonudur (bölge tamamlandıysa kilitlenir). İşaretliyse çıkış butonudur (çıkınca bölgeyi kilitler).")]
    public bool isReturnExit = false;

    [Header("Buton Animasyonu")]
    public Animator buttonAnimator;
    public string pushTriggerName = "Push"; // Buton basılma animasyonunun Trigger adı
    [Tooltip("Animasyonun oynayıp bitmesi için beklenecek süre (saniye)")]
    public float animationWaitTime = 1.0f;

    [Header("Kararma (Fade) Ayarları")]
    public Image fadeImage; // Ekranı kaplayan siyah UI resmi
    [Tooltip("Ekranın tamamen siyah olma süresi (saniye)")]
    public float fadeDuration = 1.5f;

    private bool isTriggered = false; // Butona birden fazla basılmasını engeller

    public override void OnFocus()
    {
        if (isTriggered) return;

        if (PointerPromptManager.Instance != null)
        {
            bool isLocked = !isReturnExit && GameProgress.IsAreaCompleted(areaType);
            PointerPromptManager.Instance.ChangePointerState(
                isLocked
                    ? PointerPromptManager.PointerState.Impossible
                    : PointerPromptManager.PointerState.Possible
            );
        }
    }

    public override void OnLoseFocus()
    {
        if (isTriggered) return;

        if (PointerPromptManager.Instance != null)
            PointerPromptManager.Instance.ChangePointerState(PointerPromptManager.PointerState.Empty);
    }

    public override void OnInteract()
    {
        if (isTriggered) return;

        // Giriş butonuysa ve o bölge zaten tamamlandıysa geçişi engelle
        if (!isReturnExit && GameProgress.IsAreaCompleted(areaType))
        {
            print("Bu bölge zaten tamamlandı ve kilitlendi!");
            return;
        }

        isTriggered = true;
        print("Geçiş butonuna basıldı! Sekans başlıyor...");

        if (interactSound != null)
            AudioSource.PlayClipAtPoint(interactSound, transform.position);

        if (PointerPromptManager.Instance != null)
            PointerPromptManager.Instance.ChangePointerState(PointerPromptManager.PointerState.Empty);

        StartCoroutine(TransitionSequence());
    }

    private IEnumerator TransitionSequence()
    {
        // 1. ADIM: Buton animasyonu atanmışsa oynat ve bekle
        if (buttonAnimator != null)
        {
            buttonAnimator.SetTrigger(pushTriggerName);

            if (animationWaitTime > 0f)
                yield return new WaitForSeconds(animationWaitTime);
        }

        // 2. ADIM: Ekranı yavaşça karart (Fade to Black)
        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);
            Color fadeColor = fadeImage.color;
            fadeColor.a = 0f;
            fadeImage.color = fadeColor;

            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                fadeColor.a = Mathf.Lerp(0f, 1f, timer / fadeDuration);
                fadeImage.color = fadeColor;
                yield return null;
            }

            fadeColor.a = 1f;
            fadeImage.color = fadeColor;
        }

        // Tam siyah ekranda yarım saniye bekle
        yield return new WaitForSeconds(0.5f);

        // 3. ADIM: Çıkışsa (ve görev yapıldıysa) bölgeyi kilitle, doğma noktasını kaydet
        if (isReturnExit)
            GameProgress.TryCompleteArea(areaType);

        GameProgress.NextSpawnPoint = targetSpawnPoint;

        // 4. ADIM: Sonraki sahneyi yükle
        SceneManager.LoadScene(nextSceneName);
    }
}
