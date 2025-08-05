using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ActiveSoundButton : MonoBehaviour
{
    [SerializeField] private GameObject _activeObject;
    [SerializeField] private GameObject _inactiveObject;
    [SerializeField] private Button _button;
    
    private Coroutine _scaleInitCoroutine;
    private UnityAction _onClickCallback;
    public void SetActive(bool active)
    {
        _activeObject.SetActive(active);
        _inactiveObject.SetActive(!active);
    }

    public void OnInit(UnityAction callback, bool initState)
    {
        SetActive(initState);
        _onClickCallback = callback;
        if (_button == null)
        {
            _button = GetComponent<Button>();
            if (_button == null)
            {
                Debug.LogError("[ActiveSoundButton] Button component not found on this GameObject!");
            }
        }
        _button.onClick.AddListener(_onClickCallback);
        _button.onClick.AddListener(() => EffectClick(0.01f));
    }

    private void ScaleTo()
    {
        if (_scaleInitCoroutine != null)
        {
            StopCoroutine(_scaleInitCoroutine);
        }
        _scaleInitCoroutine = StartCoroutine(Utilities.ScaleClickEffect(transform));
    }
    
    private void EffectClick(float timeDelay)
    {
        StartCoroutine(Utilities.DelayThenDo(timeDelay, ScaleTo));
    }
}
