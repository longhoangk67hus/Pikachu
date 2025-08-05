using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvasGamePlay : UICanvas
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _hintCountText;
    [SerializeField] private TextMeshProUGUI _shuffleCountText;
    [SerializeField] private Button _hintButton;
    [SerializeField] private Button _shuffleButton;

    [Header("Time Bar UI Settings")] 
    [SerializeField] private TimeBar _timeBar;

    public override void Setup()
    {
        base.Setup();
        UpdateScore(0);
    }

    #region Hint

    private void UpdateHintCount(int currentCount, int maxCount)
    {
        // Deactivate or reactivate the hint button
        if (_hintButton != null)
        {
            _hintButton.interactable = (currentCount > 0); // Nếu currentCount > 0 thì nút sẽ tương tác được
        }
        else
        {
            Debug.LogWarning("[CanvasGamePlay] Hint Button reference is null. Please assign it in the Inspector.");
        }
    }

    public void OnHintButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnHintButtonClicked();
            UpdateHintCount(GameManager.Instance.GetCurrentHintCount, GameManager.Instance.GetMaxHintCount);
        }
        else
        {
            Debug.LogWarning("[CanvasGamePlay] Match2 instance is null. Cannot request hint.");
        }
    }
    #endregion

    #region Shuffle

    private void UpdateShuffleCount(int currentCount, int maxCount)
    {
        // Vô hiệu hóa hoặc kích hoạt lại nút gợi ý
        if (_shuffleButton != null)
        {
            _shuffleButton.interactable = (currentCount > 0); // Nếu currentCount > 0 thì nút sẽ tương tác được
        }
        else
        {
            Debug.LogWarning("[CanvasGamePlay] Hint Button reference is null. Please assign it in the Inspector.");
        }
    }
    public void OnShuffleButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnShuffleButtonClicked();
            UpdateShuffleCount(GameManager.Instance.GetCurrentShuffleCount, GameManager.Instance.GetMaxShuffleCount);
        }
        else
        {
            Debug.LogWarning("[CanvasGamePlay] Match2 instance is null. Cannot shuffle board.");
        }
    }

    #endregion
    
    #region TimeBar
    public void UpdateTimeBar(float currentTime, float maxTime)
    {
        // if in settings, do not update time bar
        if (UIManager.Instance != null && UIManager.Instance.IsUIOpened<CanvasSettings>())
        {
            return; // Do not update time bar if settings are open
        }
        if (_timeBar != null)
        {
            _timeBar.SetTime(currentTime);
        }
        else
        {
            Debug.LogWarning("[CanvasGamePlay] TimeBar reference not set in Inspector!");
        }
    }

    public void SetTimeBarMaxTime(float maxTime)
    {
        if (_timeBar != null)
        {
            _timeBar.SetMaxTime(maxTime);
        }
    }
    public void PauseGamePlay()
    {
        if (_timeBar != null) { _timeBar.Resume(); }
        // Disable input while paused
        GameManager.Instance.OnDisableInput();
    }
    public void ResumeGamePlay()
    {
        if (_timeBar != null) { _timeBar.Resume(); }
        // Enable input if needed
        GameManager.Instance.OnEnableInput();
    }
    #endregion

    #region Score
    public void UpdateScore(int score)
    {
        _scoreText.text = score.ToString();
    }
    #endregion
    public void SettingsButton()
    {
        UIManager.Instance.OpenUI<CanvasSettings>().SetState(this);
        if (_timeBar != null) { _timeBar.Pause();}
        // Disable input while settings are open
        PauseGamePlay();
    }
}
