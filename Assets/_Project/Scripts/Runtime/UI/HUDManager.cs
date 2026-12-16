using UnityEngine;
using UnityEngine.UI;
using MyGame.Player;

namespace MyGame.UI
{
    public class HUDManager : MonoBehaviour
    {
        [SerializeField] private Slider xpBar;

        private GameObject _player;
        private float _xp;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _player = GameObject.FindGameObjectWithTag("Player");
        }

        // Update is called once per frame
        void Update()
        {
            BuildExpBar();
        }

        private void BuildExpBar()
        {
            PlayerStats playerStats = _player.GetComponent<PlayerStats>();
            xpBar.maxValue = playerStats.GetXpToNextLevel();
            xpBar.value = playerStats.exp;
        }
    }
}
