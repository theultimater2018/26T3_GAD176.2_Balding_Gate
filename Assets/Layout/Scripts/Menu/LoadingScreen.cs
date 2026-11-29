using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    public Button playGame;
    public Button quitGame;
    public CanvasGroup LoadingScreenAlpha;
    private Coroutine fadeCoroutine;

    public string TargetScene;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (LoadingScreenAlpha != null)
        {
            LoadingScreenAlpha.alpha = 0;
            LoadingScreenAlpha.blocksRaycasts = false;
            LoadingScreenAlpha.interactable = false;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void PlayGame()
    {
        Debug.Log("Playing");
        if (fadeCoroutine == null)
        {
            fadeCoroutine = StartCoroutine(FadeLoadingScreen());
        }
    }

    public void PauseGame()
    {
        Debug.Log("Quiting");
        Application.Quit();
    }

    public void OnEnable()
    {
        playGame.onClick.AddListener(PlayGame);
        quitGame.onClick.AddListener(PauseGame);
    }

    public void OnDisable()
    {
        playGame.onClick.RemoveListener(PlayGame);
        quitGame.onClick.RemoveListener(PauseGame);
    }

    public IEnumerator FadeLoadingScreen()
    {

        LoadingScreenAlpha.blocksRaycasts = true;
        LoadingScreenAlpha.interactable = true;

        while (LoadingScreenAlpha.alpha < 1)
        {
            LoadingScreenAlpha.alpha = Mathf.MoveTowards(LoadingScreenAlpha.alpha, 1, Time.deltaTime * 2);
            yield return null;
        }
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(TargetScene);

        fadeCoroutine = null;
    }
}