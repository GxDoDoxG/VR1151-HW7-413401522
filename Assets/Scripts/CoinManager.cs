using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public GameObject goldPrefab, silverPrefab, copperPrefab;

    public float interval = 1f;
    public float speed = 3f;
    [Range(0, 1)] public float goldRate = 0.1f;
    [Range(0, 1)] public float silverRate = 0.3f;

    public float minX = -7f, maxX = 7f, spawnY = 8f;
    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < interval) return;
        timer = 0f;

        float r = Random.value;
        GameObject prefab = r < goldRate ? goldPrefab
                          : r < goldRate + silverRate ? silverPrefab
                          : copperPrefab;

        Vector3 pos = new Vector3(Random.Range(minX, maxX), spawnY, 0f);
        GameObject item = Instantiate(prefab, pos, prefab.transform.rotation);
        item.GetComponent<CoinController>().speed = speed;
    }
}