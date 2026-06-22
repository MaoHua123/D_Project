using D_Project.Framework;
using D_Project.Panels;
using UnityEngine;

public class GameEntry : MonoBehaviour
{
    public static bool IsPauseGame;
    
    private void Start()
    {
        UIManager.Instance.ShowPanel<BeginPanel>(E_UILayer.Middle);

        MusicManager.Instance.PlayBGM("BeginAndEndBGM");
    }
    
}
