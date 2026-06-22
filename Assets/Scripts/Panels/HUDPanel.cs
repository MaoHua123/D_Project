using System;
using D_Progect.Player;
using D_Project.Framework;
using Framework.EventBus;
using TMPro;
using UnityEngine;

namespace D_Project.Panels
{
    public class HUDPanel : BasePanel
    {
        [Header("血量UI")]
        public TextMeshProUGUI hpText;
        
        private void Start()
        {
            EventBus.Instance.AddEventListener<PlayerController>(E_EventType.E_PlayerHpChange, HpTextChange);
        }

        public override void ShowMe()
        {
            
        }

        public override void HideMe()
        {
            
        }

        protected override void ClickButton(string buttonName)
        {
            base.ClickButton(buttonName);

            switch (buttonName)
            {
                case "SettingButton":
                    UIManager.Instance.ShowPanel<SettingPanel>(E_UILayer.System);
                    break;
            }
        }

        private void OnDestroy()
        {
            EventBus.Instance.RemoveEventListener<PlayerController>(E_EventType.E_PlayerHpChange, HpTextChange);
        }

        private void HpTextChange(PlayerController playerController)
        {
            int maxHp = playerController.maxHp;
            int currentHp = playerController.CurrentHp;
            
            if (hpText != null)
            {
                hpText.text = $"血量：{currentHp}/{maxHp}";
            }
        }
    }
}