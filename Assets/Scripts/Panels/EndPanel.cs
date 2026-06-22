using D_Project.Framework;
using UnityEngine;

namespace D_Project.Panels
{
    public class EndPanel : BasePanel
    {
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
                case "ReplayButton":
                    Time.timeScale = 1;
                    
                    SceneLoadManager.Instance.LoadSceneAsync("StartScene", () =>
                    {
                        UIManager.Instance.HidePanel<EndPanel>();
                        UIManager.Instance.ShowPanel<BeginPanel>(E_UILayer.Middle);
                    });
                    break;
                case "QuitButton":
                    UIManager.Instance.ShowPanel<QuitHintPanel>(E_UILayer.Top);
                    break;
            }
        }
    }
}