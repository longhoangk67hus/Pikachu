using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class CanvasSettings : UICanvas
{
    [SerializeField] private GameObject[] _buttons;
    [SerializeField] private ActiveSoundButton _backgroundSoundButton;
    private SoundManager _soundManager;
    private bool _isBackgroundSoundActive = true;

    private void Start()
    {
        _backgroundSoundButton.OnInit(SetStateBackgroundSound, _isBackgroundSoundActive);
    }

    public void SetState(UICanvas canvas)
    {
        for (int i = 0; i < _buttons.Length; i++) 
        {
            _buttons[i].gameObject.SetActive(false);
        }
        if (canvas is CanvasMainMenu)
        {
            _buttons[2].gameObject.SetActive(true);
        }
        else if (canvas is CanvasGamePlay)
        {
            _buttons[0].gameObject.SetActive(true);
            _buttons[1].gameObject.SetActive(true);
        }

    }
    public void MainMenuButton()
    {
        UIManager.Instance.CloseAll();
        UIManager.Instance.OpenUI<CanvasMainMenu>();
    }

    public void SetStateBackgroundSound()
    {
        _isBackgroundSoundActive = !_isBackgroundSoundActive;
        _backgroundSoundButton.SetActive(_isBackgroundSoundActive);
        // _soundManager.MuteBackgroundMusic();
    }
   
}
