using Interfaces;

using UnityEngine;

namespace Enemy {
    public class MeleeEnemyFactory : EnemyFactory {
        [SerializeField] private GameObject meleeEnemyPrefab;

        public override IEnemy GetEnemy() {
            GameObject enemy = Instantiate(meleeEnemyPrefab);
            return enemy.GetComponent<MeleeEnemy>();
        }
    }
}