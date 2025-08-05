using UnityEngine;
using UnityEngine.UI;

public class TimeBar : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    private bool _isPaused = false;
    public void SetMaxTime(float time)
    {
        _slider.maxValue = time;
        _slider.value = time;    
    }
    public void SetTime(float time)
    {
        _slider.value = time;
    }

    public void Pause()
    {
        _isPaused = true;
        // Disable the slider to pause the time bar
        _slider.interactable = false;
    }
    
    public void Resume()
    {
        _isPaused = false;
        // Enable the slider to resume the time bar
        _slider.interactable = true;
    }
}
