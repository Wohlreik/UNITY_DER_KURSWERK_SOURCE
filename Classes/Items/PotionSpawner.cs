using System.Collections.Generic;

using UnityEngine;

namespace Classes.Items {
    public class PotionSpawner : MonoBehaviour {
        [Header("Settings")]
        [SerializeField] private List<PotionFactory> potionFactories = new();
        [SerializeField] [Range(0, 100)] private int dropProbability; 
        
        private PotionFactory _currentPotionFactory;

        public void SpawnRandomPotionAt(Vector3 spawnPosition) {
            int willDropChance = Random.Range(0, 100);
            if (willDropChance > dropProbability) {
                return;
            }
            PotionFactory potionFactory = potionFactories[Random.Range(0, potionFactories.Count)];
            ItemContainer itemContainer = potionFactory.GetPotion();
            Vector3 direction = new(Random.insideUnitCircle.x, 1F, Random.insideUnitCircle.y);
            direction = direction.normalized * Random.Range(1, 2);
            Vector3 position = new Vector3(spawnPosition.x, 9.8F, spawnPosition.z) + direction;
            itemContainer.SetPosition(position);
        }
    }
}