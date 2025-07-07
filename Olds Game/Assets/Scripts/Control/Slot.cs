using UnityEngine;
using System.Collections;

public class Slot : MonoBehaviour
{
    public int row;
    public int column;
    private GameManager gameManager;
    public bool isOccupied = false;
    public GameObject shieldIcon;
    private Coroutine scaleCoroutine;
    private Vector3 originalScale;
    private Coroutine bounceCoroutine;
    private Vector3 originalPosition;

    public void ShowShieldIcon(bool show)
    {
        if (shieldIcon != null)
            shieldIcon.SetActive(show);
    }
    public void Init(GameManager manager, int r, int c)
    {
        gameManager = manager;
        row = r;
        column = c;
        originalScale = transform.localScale;
        originalPosition = transform.localPosition;
    }

    private void OnMouseDown()
    {
        if (!isOccupied && gameManager.CanPlay())
        {
            gameManager.OccupySlot(row, column, this);
        }
        else if (isOccupied && gameManager.HasPendingCard())
        {
            gameManager.OnSlotClickedWhilePendingCard(row, column, this);
        }
    }

    public void SetSymbol(Sprite symbol)
    {
        GetComponent<SpriteRenderer>().sprite = symbol;
        isOccupied = symbol != null;

        if (symbol != null)
        {
            if (bounceCoroutine != null)
                StopCoroutine(bounceCoroutine);

            bounceCoroutine = StartCoroutine(BounceEffect());
        }
    }
    private IEnumerator BounceEffect()
    {
        float duration = 0.4f;
        float elapsed = 0f;
        float jumpHeight = 0.15f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float bounce = Mathf.Sin(t * Mathf.PI) * jumpHeight;

            transform.localPosition = originalPosition + Vector3.up * bounce;

            yield return null;
        }

        transform.localPosition = originalPosition;
        bounceCoroutine = null;
    }

    public void ClearSlot()
    {
        isOccupied = false;
        GetComponent<SpriteRenderer>().sprite = gameManager.clearedSlotSprite;
    }

    private void OnMouseEnter()
    {
        StartScaleEffect(originalScale * 1.1f);
    }

    private void OnMouseExit()
    {
        StartScaleEffect(originalScale);
    }

    private void StartScaleEffect(Vector3 targetScale)
    {
        if (scaleCoroutine != null)
            StopCoroutine(scaleCoroutine);

        scaleCoroutine = StartCoroutine(SmoothScale(targetScale));
    }

    private System.Collections.IEnumerator SmoothScale(Vector3 target)
    {
        float duration = 0.5f;
        float time = 0f;
        Vector3 start = transform.localScale;

        while (time < duration)
        {
            transform.localScale = Vector3.Lerp(start, target, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        transform.localScale = target;
    }
}
