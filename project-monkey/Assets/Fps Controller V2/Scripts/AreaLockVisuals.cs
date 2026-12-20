using UnityEngine;

public class AreaLockVisuals : MonoBehaviour
{
    public AreaType areaType;

    [Tooltip("Bölge tamamlandığında AÇILACAK objeler (örn: kapalı kapı, bariyer/duvar).")]
    public GameObject[] objectsToEnableWhenLocked;

    [Tooltip("Bölge tamamlandığında KAPATILACAK objeler (örn: geçiş trigger'ı, açık kapı).")]
    public GameObject[] objectsToDisableWhenLocked;

    private void Start()
    {
        if (!GameProgress.IsAreaCompleted(areaType)) return;

        foreach (GameObject obj in objectsToEnableWhenLocked)
            if (obj != null) obj.SetActive(true);

        foreach (GameObject obj in objectsToDisableWhenLocked)
            if (obj != null) obj.SetActive(false);
    }
}
