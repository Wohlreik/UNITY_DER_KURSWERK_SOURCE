using UnityEngine;

namespace Interfaces {
    public interface IEnemy {
        public Vector3 Position { get; }
        public Player.PlayerLogic PlayerInstance { set; }
        public Classes.Systems.EnemyHealthSystem HealthSystem { get; set; }
        
        public void UpdateState();
        public void MoveTo(Vector3 position);
        public void RotateTo(Vector3 rotation);
        public void Attack(bool state);
        public void Death();
        public void BeginStunning();
        public void EndStunning();
        public void Stop(bool state);
        public void Victory(bool state);
        public void PositionAndRotation(Vector3 spawnPosition, Quaternion spawnRotation);
    }
}