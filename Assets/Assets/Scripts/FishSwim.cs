using UnityEngine;
using System.Collections;

public class FishSwim : MonoBehaviour
{
    public float lifetime = 10f;

    public GameObject fishModelDisplay;
    public float displayTime = 3f;

    public float wiggleSpeed = 4f;
    public float wiggleAmount = 15f;

    public int scoreValue = 10;
    public string catchMessage = "Fish Caught!";

    private Quaternion startRotation;
    private bool caught = false;
    private Coroutine lifetimeCoroutine;

    private static GameObject currentDisplayedFish;

    void Start()
    {
        startRotation = transform.rotation;
        lifetimeCoroutine = StartCoroutine(LifetimeTimer());
    }

    void Update()
    {
        if (!caught)
        {
            Wiggle();
        }
    }

    void Wiggle()
    {
        float angle = Mathf.Sin(Time.time * wiggleSpeed) * wiggleAmount;

        transform.rotation =
            startRotation *
            Quaternion.Euler(0f, angle, 0f);
    }

    IEnumerator LifetimeTimer()
    {
        yield return new WaitForSeconds(lifetime);

        if (!caught)
        {
            Destroy(gameObject);
        }
    }

    public void CatchFish()
    {
        if (caught) return;

        caught = true;

        if (lifetimeCoroutine != null)
        {
            StopCoroutine(lifetimeCoroutine);
        }

        CatchPopupUI popupUI = FindObjectOfType<CatchPopupUI>();

        if (popupUI != null)
        {
            popupUI.ShowPopup(catchMessage);
        }

        PlayerScore playerScore = FindObjectOfType<PlayerScore>();

        if (playerScore != null)
        {
            playerScore.AddScore(scoreValue);
        }

        StartCoroutine(ShowCaughtFish());
    }

    IEnumerator ShowCaughtFish()
    {
        // Hide previous caught fish display if another fish was caught quickly
        if (currentDisplayedFish != null)
        {
            currentDisplayedFish.SetActive(false);
        }

        currentDisplayedFish = fishModelDisplay;

        if (fishModelDisplay != null)
        {
            fishModelDisplay.SetActive(true);
        }

        yield return new WaitForSeconds(displayTime);

        // Only hide this fish if another catch has not replaced it
        if (currentDisplayedFish == fishModelDisplay)
        {
            if (fishModelDisplay != null)
            {
                fishModelDisplay.SetActive(false);
            }

            currentDisplayedFish = null;
        }

        Destroy(gameObject);
    }

    void OnDestroy()
    {
        // Safety check: prevents stuck fish model
        if (currentDisplayedFish == fishModelDisplay)
        {
            if (fishModelDisplay != null)
            {
                fishModelDisplay.SetActive(false);
            }

            currentDisplayedFish = null;
        }
    }
}