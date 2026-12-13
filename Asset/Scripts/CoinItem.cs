using UnityEngine;

public class CoinItem : MonoBehaviour
{
    [Header("掉落物設定")]
    public int coinValue = 10;
    public float fallSpeed = 5f;
    public float destroyY = -2f;

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);

        if (transform.position.y <= destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameDirector.Instance != null)
            {
                GameDirector.Instance.AddMoney(coinValue);
            }
            Destroy(gameObject);
        }
    }
}