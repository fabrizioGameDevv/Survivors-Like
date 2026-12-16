using UnityEngine;
using MyGame.Core;
using MyGame.Data;
using MyGame.UI;

namespace MyGame.Player
{
    public class PlayerStats : MonoBehaviour
    {
        private PlayerMovement _playerMovement;

        public float health = 10f;
        public float maxHealth;
        public float baseSpeed = 5f;
        public float currentSpeed = 5f;
        public float exp;
        private float _level;

        // Multipliers
        public float speedMultiplier = 1f;
        public float xpMultiplier = 1f;

        private void Awake()
        {
            _playerMovement =  GetComponent<PlayerMovement>();
        }

        private void Start()
        {
            maxHealth = health;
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
                StartEndGameManager.Instance.GameOver();
            }
        }

        public float GetXpToNextLevel()
        {
            return _level * 10f;
        }

        public void AddXp(float amount)
        {
            exp += amount;
            VerifyLevel();
        }

        private void VerifyLevel()
        {
            float expToNextLevel = GetXpToNextLevel();
            if (exp >= expToNextLevel)
            {
                _level++;
                exp -= expToNextLevel;
                UpgradeStatsManager.Instance.ShowUpgradeStats();
            }
        }

        public void ApplyUpgrade(UpgradeDataSO upgrade)
        {
            switch (upgrade.statType)
            {
                case StatType.Life:
                    ImproveWp();
                    break;
                case StatType.Speed:
                    ImproveSpeed();
                    break;
                case StatType.Damage:
                    Debug.Log("Damage");
                    break;
                case StatType.XpMultiplier:
                    Debug.Log("Xp");
                    break;
            }
        }

        public void ImproveWp()
        {
            maxHealth += 10;
            health = maxHealth;
        }

        public void ImproveSpeed()
        {
            float newSpeedMultiplier = speedMultiplier + 0.01f;
            speedMultiplier = newSpeedMultiplier;
            currentSpeed *= speedMultiplier;

            _playerMovement.SetMoveSpeed(currentSpeed);
        }
    }
}
