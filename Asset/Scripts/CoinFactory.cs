using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Header("Prefab 參考")]
    public GameObject goldCoinPrefab;
    public GameObject silverCoinPrefab;
    public GameObject copperCoinPrefab;

    [Header("生成控制參數")]
    public float spawnInterval = 1.0f;
    public float dropSpeed = 5.0f;
    public float spawnRangeX = 8.0f;
    public float spawnHeightY = 10.0f;

    [Header("生成機率權重 (Rate)")]
    [Range(0f, 100f)] public float goldRate = 10f;
    [Range(0f, 100f)] public float silverRate = 30f;
    [Range(0f, 100f)] public float copperRate = 60f;

    private float timer = 0f;

    void Update()
    {
        if (GameDirector.Instance != null && GameDirector.Instance.isGameOver) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnRandomCoin();
            timer = 0f;
        }
    }

    private void SpawnRandomCoin()
    {
        GameObject selectedPrefab = SelectPrefabByRate();
        if (selectedPrefab == null) return;

        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 spawnPos = new Vector3(randomX, spawnHeightY, 0f);

        GameObject spawnedCoin = Instantiate(selectedPrefab, spawnPos, selectedPrefab.transform.rotation);

        CoinItem itemScript = spawnedCoin.GetComponent<CoinItem>();
        if (itemScript != null)
        {
            itemScript.fallSpeed = dropSpeed;
        }
    }

    private GameObject SelectPrefabByRate()
    {
        float totalWeight = goldRate + silverRate + copperRate;
        if (totalWeight <= 0f) return copperCoinPrefab;

        float randomValue = Random.Range(0f, totalWeight);

        if (randomValue < goldRate)
        {
            return goldCoinPrefab;
        }
        else if (randomValue < goldRate + silverRate)
        {
            return silverCoinPrefab;
        }
        else
        {
            return copperCoinPrefab;
        }
    }
}