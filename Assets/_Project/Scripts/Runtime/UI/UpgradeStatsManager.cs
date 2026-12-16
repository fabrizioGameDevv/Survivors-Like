using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MyGame.Data;
using MyGame.Player;

namespace MyGame.UI
{
    public class UpgradeStatsManager : MonoBehaviour
    {
        public static UpgradeStatsManager Instance { get; private set; }

        public GameObject spawnButtons;
        public GameObject levelUpUI;

        private GameObject _player;
        private PlayerStats _playerStats;

        [SerializeField] private UpgradeButtonUI buttonPrefab;
        [SerializeField] private List<UpgradeDataSO> upgrades;

        private void Awake() 
        { 
            if(Instance != null && Instance != this)
            { 
                Destroy(this); 
            }
            else
            { 
                Instance = this;
            }
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _player = GameObject.FindGameObjectWithTag("Player");
            _playerStats = _player.GetComponent<PlayerStats>();
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void ShowUpgradeStats()
        {
            levelUpUI.SetActive(true);
            Time.timeScale = 0;

            foreach (Transform child in spawnButtons.transform)
                Destroy(child.gameObject);

            var drawn = upgrades.OrderBy(_ => Random.value).Take(3);

            foreach (var upgrade in drawn)
            {
                var btn = Instantiate(buttonPrefab, spawnButtons.transform);
                btn.Setup(upgrade, UpgradeSelected);
            }
        }

        private void UpgradeSelected(UpgradeDataSO chosenUpgrade)
        {
            // Função 1: Aplica o stat no player
            _playerStats.ApplyUpgrade(chosenUpgrade);

            // Função 2: Fecha o painel e volta o jogo
            TurnOffUpgradeStatsUI();
        }

        private void AplicarUpgradeNoPlayer(UpgradeDataSO upgrade)
        {
            // Aqui você chama seu PlayerStats passando upgrade.statType e upgrade.valor
            Debug.Log($"");
        }

        private void TurnOffUpgradeStatsUI()
        {
            levelUpUI.SetActive(false);
            Time.timeScale = 1;
        }
    }
}
