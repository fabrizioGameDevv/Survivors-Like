using System.Collections.Generic;
using UnityEngine;

namespace MyGame.Enemies
{
    public class SpawnManager : MonoBehaviour
    {
        // Enemies Config
        private readonly List<Transform> _spawnLocations = new List<Transform>();
        [SerializeField] private List<GameObject> enemyPrefabs;

        // Cooldown Config
        [SerializeField] private float spawnCooldown = 10f;
        private float _cooldownTimer;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            foreach (Transform spawnLoc in transform)
            {
                _spawnLocations.Add(spawnLoc);
            }
        }
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            SpawnEnemies();
        }

        private void SpawnEnemies()
        {
            if (Cooldown())
            {
                foreach (Transform spawnLoc in _spawnLocations)
                {
                    int randomNum = Random.Range(0, enemyPrefabs.Count);
                    GameObject enemy = enemyPrefabs[randomNum];

                    Instantiate(enemy, spawnLoc.position, Quaternion.identity);
                }
            }
        }

        // Returns true once every 'spawnCooldown' seconds, then restarts the timer.
        private bool Cooldown()
        {
            _cooldownTimer -= Time.deltaTime;
            if (_cooldownTimer > 0f) return false;

            _cooldownTimer = spawnCooldown;
            return true;
        }
    }
}
