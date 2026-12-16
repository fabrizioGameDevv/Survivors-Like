using System;
using UnityEngine;
using UnityEngine.UI;
using MyGame.Data;

namespace MyGame.UI
{
    public class UpgradeButtonUI : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Text textTitle;

        public void Setup(UpgradeDataSO data, Action<UpgradeDataSO> onClickCallback)
        {
            textTitle.text = data.title;

            // Limpa listeners antigos (boa prática caso use Object Pooling depois)
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClickCallback?.Invoke(data));
        }
    }
}
