using UnityEngine;

namespace MyGame.Player
{
    public class PlayerWeapon : MonoBehaviour
    {
        [SerializeField] private GameObject basicProjectile;

        // Cooldown Config
        [SerializeField] private float spawnCooldown = 1f;
        private float _cooldownTimer;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            FireBasicProjectile();
        }

        private void FireBasicProjectile()
        {
            if (Cooldown())
            {
                Instantiate(basicProjectile, transform.position, transform.rotation);
            }
        }

        private bool Cooldown()
        {
            _cooldownTimer -= Time.deltaTime;
            if (_cooldownTimer > 0f) return false;

            _cooldownTimer = spawnCooldown;
            return true;
        }
    }
}
