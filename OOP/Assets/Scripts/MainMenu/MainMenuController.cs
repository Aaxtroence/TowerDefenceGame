using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    public RectTransform mainPanel;
    public RectTransform targetTransform;
    public RectTransform transitionPanel;   // Панель перехода
    public GameObject playTab;              // Вкладка Play
    public GameObject infoTab;              // Вкладка Info

    [Header("Buttons")]
    public Button playButton;
    public Button infoButton;
    public Button exitButton;

    [Header("Tween Settings")]
    public float panelTweenDuration = 0.5f;
    public float transitionFadeDuration = 0.5f;

    private string lastClickedTab = null;

    private void Awake()
    {
        playButton.onClick.AddListener(() => OnButtonClicked("Play"));
        infoButton.onClick.AddListener(() => OnButtonClicked("Info"));
        exitButton.onClick.AddListener(OnExitClicked);

        transitionPanel.gameObject.SetActive(false);
        playTab.SetActive(false);
        infoTab.SetActive(false);
    }

    private void OnButtonClicked(string tab)
    {
        if (lastClickedTab == null)
        {
            // Первое нажатие — твин панели
            if (targetTransform != null)
            {
                mainPanel.DOSizeDelta(targetTransform.sizeDelta, panelTweenDuration).SetEase(Ease.OutQuad);
                mainPanel.DOMove(targetTransform.position, panelTweenDuration).SetEase(Ease.OutQuad);
            }

            // Моментально включаем нужную вкладку
            playTab.SetActive(tab == "Play");
            infoTab.SetActive(tab == "Info");

            lastClickedTab = tab;
        }
        else
        {
            // Если нажали на другую кнопку
            if (lastClickedTab != tab)
            {
                StartCoroutine(TransitionToTab(tab));
                lastClickedTab = tab;
            }
        }
    }

    private System.Collections.IEnumerator TransitionToTab(string tab)
    {
        transitionPanel.gameObject.SetActive(true);

        CanvasGroup cg = transitionPanel.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = transitionPanel.gameObject.AddComponent<CanvasGroup>();

        cg.alpha = 0f;
        // Плавно показываем
        cg.DOFade(1f, transitionFadeDuration).SetEase(Ease.Linear);

        // Ждём пока панель полностью появится
        yield return new WaitForSeconds(transitionFadeDuration);

        // Включаем нужную вкладку, выключаем остальные
        playTab.SetActive(tab == "Play");
        infoTab.SetActive(tab == "Info");

        // Плавно скрываем TransitionPanel
        cg.DOFade(0f, transitionFadeDuration).SetEase(Ease.Linear);

        // Ждём пока скрытие завершится и выключаем панель
        yield return new WaitForSeconds(transitionFadeDuration);
        transitionPanel.gameObject.SetActive(false);
    }

    private void OnExitClicked()
    {
        Application.Quit();
    }
}
