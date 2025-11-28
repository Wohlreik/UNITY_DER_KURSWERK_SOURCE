using UnityEngine;
using UnityEngine.Pool;

public class BloodSpritesPool : MonoBehaviour {
    [Header("Prefabs")]
    [SerializeField] private GameObject bloodSpritePrefab;

    [Header("Settings")]
    [SerializeField] [Range(1, 25)] private int poolSize = 25;
    [SerializeField] [Range(26, 50)] private int maxPoolSize = 50;

    private IObjectPool<GameObject> _bloodSpritePool;

    private void Start() {
        _bloodSpritePool = new ObjectPool<GameObject>(
            CreatePooledItem, OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, true, poolSize, maxPoolSize
        );
    }

    private GameObject CreatePooledItem() {
        GameObject bloodSprite = Instantiate(bloodSpritePrefab);
        return bloodSprite;
    }

    private void OnReturnedToPool(GameObject bloodSprite) {
        bloodSprite.SetActive(false);
    }

    private void OnTakeFromPool(GameObject bloodSprite) {
        bloodSprite.SetActive(true);
    }

    private void OnDestroyPoolObject(GameObject bloodSprite) {
        Destroy(bloodSprite);
    }

    public void CreateBloodSprite(Vector3 position) {
        GameObject bloodSprite = _bloodSpritePool.Get();
        bloodSprite.transform.position = position;
        bloodSprite.transform.rotation = Quaternion.Euler(new Vector3(0F, Random.Range(-180F, 180F), 0F));
    }
}