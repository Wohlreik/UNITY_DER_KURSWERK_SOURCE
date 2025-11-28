using UnityEngine;

namespace Enemy {
    public abstract class EnemyFactory : MonoBehaviour {
        public abstract Interfaces.IEnemy GetEnemy();
    }
}