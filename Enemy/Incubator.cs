using System.Collections.Generic;

using Classes.Items;

using UnityEngine;

namespace Enemy {
    public class Incubator : MonoBehaviour {
        [Header("Settings")]
        [SerializeField] private List<EnemyFactory> enemyFactories = new();
        [SerializeField] private Player.PlayerLogic player;
        [SerializeField] private float spawnRate = 8F;

        [Header("References")]
        [SerializeField] private PotionSpawner spawner;
        
        [HideInInspector] public bool isSpawning = true;

        private EnemyFactory _factory;
        private BloodSpritesPool _bloodSpritesPool;
        
        private Vector3 _enemyPosition;
        private float _timer;
        private float _healthBoost;

        private void Start() {
            _bloodSpritesPool = GetComponent<BloodSpritesPool>();
        }

        private void Update() {
            _timer += Time.deltaTime;
            if (isSpawning && _timer >= spawnRate) {
                _timer = 0F;
                SpawnRandomEnemy();
            }
        }

        private void LateUpdate() {
            if (player.CurrentLevel + 1 % 4 == 0) {
                _healthBoost += 15;
            }
        }
        
        private Vector3 SetPosition() {
            Vector3 direction = new(Random.insideUnitCircle.x, 1F, Random.insideUnitCircle.y);
            direction = direction.normalized * Random.Range(1, 3);
            Vector3 position = gameObject.transform.position + direction;
            position.y = 10F;
            return position;
        }
        
        private void SpawnRandomEnemy() {
            _factory = enemyFactories[Random.Range(0, enemyFactories.Count)];
            Interfaces.IEnemy enemy = _factory.GetEnemy();
            enemy.PlayerInstance = player;
            enemy.HealthSystem.CurrentHealth = enemy.HealthSystem.MaximumHealth + _healthBoost;
            _enemyPosition = SetPosition();
            enemy.PositionAndRotation(_enemyPosition, Quaternion.identity);
            Classes.Systems.EnemyHealthSystem enemyHealth = enemy.HealthSystem;
            enemyHealth.deathPositionSpawned.AddListener(_bloodSpritesPool.CreateBloodSprite);
            enemyHealth.deathPositionSpawned.AddListener(spawner.SpawnRandomPotionAt);
        }
    }
}