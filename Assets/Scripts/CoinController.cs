using UnityEngine;

public class CoinController : MonoBehaviour
{
    public int value = 10;
    public float speed = 3f;
    public float destroyY = -6f;

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);
        if (transform.position.y < destroyY) Destroy(gameObject);
    }
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        other.GetComponent<PlayerController>().Catch(value);
        Destroy(gameObject);
    }
}