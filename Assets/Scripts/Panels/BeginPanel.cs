using D_Project.Framework;
using Framework.EventBus;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace D_Project.Panels
{
    public class BeginPanel : BasePanel
    {
        private void Start()
        {
            UIManager.AddCustomEventListener(GetControl<Button>("BeginButton"), EventTriggerType.PointerEnter, (data) =>
            {
                print("谢谢你玩我的游戏");
            });
            
            EventBus.Instance.AddEventListener<float>(E_EventType.E_SceneLoadChange, ChangeScene);
        }

        public override void ShowMe()
        {
        
        }

        public override void HideMe()
        {
        
        }

        private void OnDestroy()
        {
            EventBus.Instance.RemoveEventListener<float>(E_EventType.E_SceneLoadChange, ChangeScene);
        }

        protected override void ClickButton(string buttonName)
        {
            base.ClickButton(buttonName);

            switch (buttonName)
            {
                case "BeginButton":
                    SceneLoadManager.Instance.LoadSceneAsync("GameScene", null);
                    UIManager.Instance.HidePanel<BeginPanel>();
                    UIManager.Instance.ShowPanel<HUDPanel>(E_UILayer.Bottom);
                    MusicManager.Instance.StopBGM();
                    MusicManager.Instance.PlayBGM("GameBGM");
                    break;
                case "SettingButton":
                    UIManager.Instance.ShowPanel<SettingPanel>(E_UILayer.Top);
                    break;
                case "QuitButton":
                    UIManager.Instance.ShowPanel<QuitHintPanel>(E_UILayer.Top);
                    break;
            }
        }

        private void ChangeScene(float progress)
        {
            Debug.Log("场景加载的进度" + progress);
        }
    }
}