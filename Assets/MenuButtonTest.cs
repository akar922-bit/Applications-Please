using UnityEngine;
using System.Collections;

public class MenuButtonTest : MonoBehaviour

{
    public GameObject BackMenu;
    public GameObject Game;
    public GameObject Subtitles;
    public GameObject Loading;
    public SubtitleScript subtitleScript;

    public void DisappearButton()
    {
        BackMenu.SetActive(false);
        Loading.SetActive(true);
        StartCoroutine(DelayedAction());
      
    }
    
    IEnumerator DelayedAction()
    {
        yield return new WaitForSeconds(5f);
        Loading.SetActive(false);
        Subtitles.SetActive(true);
        subtitleScript.writeSubtitles();
        Game.SetActive(true); 
    }
}