using UnityEngine;

namespace MyGame.Data
{
    public enum StatType { Life, Damage, Speed, XpMultiplier}

    [CreateAssetMenu(fileName = "Stat", menuName = "Upgrades/Upgrade Data")]
    public class UpgradeDataSO : ScriptableObject
    {
        public string title;
        [TextArea] public string description;
        public StatType statType;
        public float value;
    }
}
