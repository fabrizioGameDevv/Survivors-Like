using UnityEngine;
using MyGame.Player;

namespace MyGame.Enemies
{
    public class EnemyStats : MonoBehaviour
    {
        public float health;
        public float damage;
        public float xp;

        private GameObject _player;
        private PlayerStats _playerStats;
        private void Start()
        {
            _player = GameObject.FindGameObjectWithTag("Player");
            _playerStats = _player.GetComponent<PlayerStats>();
        }
        public void TakeDamage(float amount)
        {
            health -= amount;
            VerifyDeath();
        }

        private void VerifyDeath()
        {
            if (health <= 0)
            {
                Destroy(gameObject);
                _playerStats.AddXp(xp);
            }
        }
    }
}
