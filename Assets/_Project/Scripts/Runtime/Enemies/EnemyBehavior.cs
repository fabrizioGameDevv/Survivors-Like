using System;
using UnityEngine;
using MyGame.Player;

namespace MyGame.Enemies
{
    public class EnemyBehavior : MonoBehaviour
    { 
        private float _damage;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            _damage = GetComponent<EnemyStats>().damage;
        }

        // Update is called once per frame
        private void Update()
        {
            Debug.Log("Teste");
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                other.GetComponent<PlayerStats>().TakeDamage(_damage);
            }
        }
    }
}
