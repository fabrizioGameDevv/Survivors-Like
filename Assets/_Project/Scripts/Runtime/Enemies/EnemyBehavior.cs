using System;
using UnityEngine;
using MyGame.Player;

namespace MyGame.Enemies
{
    public class EnemyBehavior : MonoBehaviour
    { 
        private float _speed = 1f;
        private GameObject _player;

        private float _damage;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            _player = GameObject.FindGameObjectWithTag("Player");
            _damage = GetComponent<EnemyStats>().damage;
        }

        // Update is called once per frame
        private void Update()
        {
            FollowPlayer();
        }

        private void FollowPlayer()
        {
            transform.position = Vector3.MoveTowards(transform.position, _player.transform.position, _speed * Time.deltaTime);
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
