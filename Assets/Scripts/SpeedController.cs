using UnityEngine;
using UnityEngine.UI;

public class SpeedController : MonoBehaviour
{
    [Header("Buttons")]
    public Button pauseButton;
    public Button normalButton;
    public Button fastButton;

    [Header("Indicators")]
    public Image pauseIndicator;
    public Image normalIndicator;
    public Image fastIndicator;

    [Header("Indicator Sprites")]
    public Sprite onSpritePause;
    public Sprite offSpritePause;

    public Sprite onSpriteNormal;
    public Sprite offSpriteNormal;

    public Sprite onSpriteFast;
    public Sprite offSpriteFast;

    private void Start()
    {
        pauseButton.onClick.AddListener(SetPause);
        normalButton.onClick.AddListener(SetNormal);
        fastButton.onClick.AddListener(SetFast);

        SetNormal();
    }

    private void SetPause()
    {
        Time.timeScale = 0f;
        UpdateIndicators("Pause");
    }

    private void SetNormal()
    {
        Time.timeScale = 1f;
        UpdateIndicators("Normal");
    }

    private void SetFast()
    {
        Time.timeScale = 2f;
        UpdateIndicators("Fast");
    }

    private void UpdateIndicators(string active)
    {
        pauseIndicator.sprite  = (active == "Pause")  ? onSpritePause  : offSpritePause;
        normalIndicator.sprite = (active == "Normal") ? onSpriteNormal : offSpriteNormal;
        fastIndicator.sprite   = (active == "Fast")   ? onSpriteFast   : offSpriteFast;
    }
}
