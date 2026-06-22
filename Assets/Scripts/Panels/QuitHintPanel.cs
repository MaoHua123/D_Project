using D_Project.Framework;

namespace D_Project.Panels
{
    public class QuitHintPanel : BasePanel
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
                case "NoButton":
                    UIManager.Instance.HidePanel<QuitHintPanel>();
                    break;
                case "YesButton":
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();    
#endif
                    break;
            }
        }
    }
}