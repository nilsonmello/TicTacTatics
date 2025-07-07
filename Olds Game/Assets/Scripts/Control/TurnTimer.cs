using UnityEngine;
using UnityEngine.UI;

public class TurnTimer : MonoBehaviour
{
    public Image timerFillImage;
    public float maxTime = 10f;

    private float currentTime;
    private bool isRunning = false;
    private System.Action onTimeOver;

    public void StartTimer(System.Action callback)
    {
        currentTime = maxTime;
        isRunning = true;
        onTimeOver = callback;
        timerFillImage.fillAmount = 1f;
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    void Update()
    {
        if (!isRunning) return;

        currentTime -= Time.deltaTime;
        timerFillImage.fillAmount = currentTime / maxTime;

        if (currentTime <= 0f)
        {
            isRunning = false;
            timerFillImage.fillAmount = 0f;
            onTimeOver?.Invoke();
        }
    }
}
