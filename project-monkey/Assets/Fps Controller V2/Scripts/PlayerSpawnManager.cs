using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    [Header("Ekipman Senkronizasyonu")]
    [Tooltip("Oyuncunun elindeki su tabancasi objesi. Alindiysa diğer sahnelerde otomatik aktif olur.")]
    public GameObject waterGunObject;

    private void Start()
    {
        MoveToTargetSpawnPoint();

        if (waterGunObject != null)
            waterGunObject.SetActive(GameProgress.HasWaterGun);
    }

    private void MoveToTargetSpawnPoint()
    {
        SpawnPoint[] spawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);

        foreach (SpawnPoint sp in spawnPoints)
        {
            if (sp.spawnID == GameProgress.NextSpawnPoint)
            {
                CharacterController cc = GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;

                transform.position = sp.transform.position;
                
                transform.rotation = Quaternion.Euler(0f, sp.transform.eulerAngles.y, 0f);

                Physics.SyncTransforms();

                if (cc != null) cc.enabled = true;
                break;
            }
        }
    }
}