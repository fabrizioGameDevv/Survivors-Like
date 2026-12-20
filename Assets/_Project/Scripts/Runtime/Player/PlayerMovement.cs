using UnityEngine;
using UnityEngine.InputSystem;

namespace MyGame.Player
{
    public class PlayerMovement : MonoBehaviour
    {
        public static PlayerMovement Instance;

        private float _moveSpeed;
        private PlayerStats _playerStats;
        public Rigidbody2D rb;

        private Vector2 _moveInput;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            Instance = this;
            rb = GetComponent<Rigidbody2D>();
        }
        void Start()
        {
            _moveSpeed = GetComponent<PlayerStats>().baseSpeed;
        }

        // Update is called once per frame
        void FixedUpdate()
        {
            rb.linearVelocity = _moveSpeed * _moveInput.normalized;
        }

        private void OnMove(InputValue value)
        {
            _moveInput = value.Get<Vector2>();
        }

        public void SetMoveSpeed(float value)
        {
            _moveSpeed = value;
        }
    }
}
