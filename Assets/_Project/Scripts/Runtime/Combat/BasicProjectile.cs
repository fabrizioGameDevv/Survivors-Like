using System;
using UnityEngine;
using MyGame.Enemies;

namespace MyGame.Combat
{
    public class BasicProjectile : MonoBehaviour
    {
        [SerializeField] float damage = 5;
        [SerializeField] float speed = 5;

        Transform target;
        Vector2 moveDirection = Vector2.right;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            Destroy(gameObject, 10f);
            if (target == null)
            {
                target = FindNearestEnemy();
            }
        }

        // Update is called once per frame
        void Update()
        {
            FollowNearestEnemy();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                other.gameObject.GetComponent<EnemyStats>().TakeDamage(damage);
                Destroy(gameObject);
            }
        }

        private void FollowNearestEnemy()
        {
            if (target != null)
            {
                moveDirection = ((Vector2)(target.position - transform.position)).normalized;
            }

            // If no enemy exists, keep flying in the last direction
            transform.position += (Vector3)(moveDirection * speed * Time.deltaTime);
        }

        private Transform FindNearestEnemy()
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            Transform nearest = null;
            float nearestDistance = Mathf.Infinity;

            foreach (GameObject enemy in enemies)
            {
                float distance = (enemy.transform.position - transform.position).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = enemy.transform;
                }
            }

            return nearest;
        }
    }
}
