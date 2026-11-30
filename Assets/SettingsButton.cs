using UnityEngine;
using System.Collections;

public class SettingButton : MonoBehaviour

{
    public GameObject BackMenu;
    public GameObject SettingsMenu;

    public void OpenSettings()
    {
       
        SettingsMenu.SetActive(true);
      
    }
}