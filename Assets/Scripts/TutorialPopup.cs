using UnityEngine;
using System.Collections;

public class TutorialSequence : MonoBehaviour
{
    [Header("Tutorial Images")]
    [SerializeField] CanvasGroup[] tutorialImages;
    [SerializeField] float fadeDuration = 0.5f;

    [Header("Cursor Control")]
    [SerializeField] ShowCursor showCursor;
    [Header("Gameplay UI")]
    [SerializeField] GameObject gameplayUI;

    [SerializeField] GameObject tutorialPanel;

    int currentImage = 0;
    bool isFading = false;
    public bool tutorialActive = true;

    void Start()
    {
        // Set up tutorial images
        for (int i = 0; i < tutorialImages.Length; i++)
        {
            tutorialImages[i].alpha = (i == 0) ? 1 : 0;
            tutorialImages[i].interactable = (i == 0);
            tutorialImages[i].blocksRaycasts = (i == 0);
        }

        // Show cursor and disable player controls
        if (showCursor != null)
        {
            showCursor.ShowMouse();
        }
        if (gameplayUI != null)
        {
            gameplayUI.SetActive(false);
        }

        // Pause game
        Time.timeScale = 0f;
    }

    public void NextTutorial()
    {
        if (isFading)
            return;

        // If we're on the last image, finish the tutorial
        if (currentImage >= tutorialImages.Length - 1)
        {
            FinishTutorial();
            return;
        }

        StartCoroutine(ChangeImage());
    }

    IEnumerator ChangeImage()
    {
        isFading = true;

        CanvasGroup current = tutorialImages[currentImage];
        CanvasGroup next = tutorialImages[currentImage + 1];

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            float alpha = Mathf.Clamp01(timer / fadeDuration);

            current.alpha = 1f - alpha;
            next.alpha = alpha;

            yield return null;
        }

        current.alpha = 0f;
        current.interactable = false;
        current.blocksRaycasts = false;

        next.alpha = 1f;
        next.interactable = true;
        next.blocksRaycasts = true;

        currentImage++;
        isFading = false;
    }

    public void FinishTutorial()
    {
        if (gameplayUI != null)
        {
            gameplayUI.SetActive(true);
        }

        // Resume game
        Time.timeScale = 1f;
        tutorialActive = false;

        // Hide cursor and restore player controls
        if (showCursor != null)
        {
            showCursor.HideMouse();
        }

        // Hide the entire tutorial panel
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(false);
        }
    }
}