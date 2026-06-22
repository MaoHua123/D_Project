using System;
using D_Project.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace D_Project.Panels
{
    public class SettingPanel : BasePanel
    {
        [Header("音量滑块")]
        public Slider BGMSlider;
        public Slider SoundSlider;

        public override void ShowMe()
        {
            Time.timeScale = 0;
            GameEntry.IsPauseGame = true;
            
            if (BGMSlider != null)
            {
                BGMSlider.value = MusicManager.Instance.bgmValue;
            }
            if (SoundSlider != null)
            {
                SoundSlider.value = MusicManager.Instance.soundValue;
            }
        }

        public override void HideMe()
        {
            Time.timeScale = 1;
            GameEntry.IsPauseGame = false;
        }

        protected override void ClickButton(string buttonName)
        {
            base.ClickButton(buttonName);

            switch (buttonName)
            {
                case "CloseButton":
                    UIManager.Instance.HidePanel<SettingPanel>();
                    break;
            }
        }

        protected override void SliderValueChange(string sliderName, float value)
        {
            base.SliderValueChange(sliderName, value);

            switch (sliderName)
            {
                case "BGMSlider":
                    MusicManager.Instance.ChangeBGMValue(value);
                    break;
                case "SoundSlider":
                    MusicManager.Instance.ChangeSoundValue(value);
                    break;
            }
        }
    }
}