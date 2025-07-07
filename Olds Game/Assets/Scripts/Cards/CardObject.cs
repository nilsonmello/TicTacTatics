using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardObject : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Card cardData;
    private GameManager gameManager;
    private SpriteRenderer spriteRenderer;
    private Vector3 originalPosition;
    private bool isSelected = false;
    public int cost = 0;
    private Coroutine shakeCoroutine;
    private Coroutine scaleCoroutine;
    private Vector3 originalScale;
    private Vector3 hoveredScale;
    private CardTooltipUI tooltipUI;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
        hoveredScale = originalScale * 1.05f;
    }

    public void Init(GameManager manager)
    {
        gameManager = manager;

        if (cardData != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = cardData.icon;
        }

        if (cardData != null)
        {
            cost = cardData.baseCost;
        }

        originalPosition = transform.localPosition;

        tooltipUI = FindObjectOfType<CardTooltipUI>();
    }

    public void PlayCard()
    {
        if (cardData != null && gameManager != null)
        {
            cardData.Activate(gameManager, gameManager.GetCurrentPlayer());
            Destroy(gameObject);
        }
    }

    private void OnMouseDown()
    {
        gameManager.UseCard(this);
    }

    public void SelectVisual()
    {
        if (isSelected) return;
        isSelected = true;
        StopAllCoroutines();
        StartCoroutine(MoveToPosition(originalPosition + Vector3.up * 0.1f));

        if (cardData is JokerCard joker)
        {
            var deck = gameManager.cardDeck;
            var possibleCards = deck.FindAll(c => c != joker);

            if (possibleCards.Count == 0)
            {
                Debug.LogWarning("Nenhuma carta disponível para o coringa.");
                return;
            }

            Card randomCard = possibleCards[Random.Range(0, possibleCards.Count)];

            joker.transformedCard = randomCard;
            cardData = randomCard;
            spriteRenderer.sprite = randomCard.icon;
            cost = randomCard.baseCost;

            Debug.Log($"Coringa transformada em: {randomCard.cardName}");

            gameManager.canActiveCard = this;
            Debug.Log("Carta pronta para uso. Clique novamente para ativar.");
        }
        else
        {
            gameManager.canActiveCard = this;
            Debug.Log("Clique novamente para usar a carta.");
        }
    }

    public void DeselectVisual()
    {
        if (!isSelected) return;
        isSelected = false;

        StartCoroutine(HandleDeselectAfterShake());

        if (cardData is JokerCard joker)
        {
            cardData = joker;
            spriteRenderer.sprite = joker.icon;
            cost = joker.baseCost;

            joker.transformedCard = null;
            gameManager.pendingCardTarget = null;
            Debug.Log("Coringa deselecionada e resetada.");
        }

        gameManager.canActiveCard = null;
    }

    private IEnumerator MoveToPosition(Vector3 targetPos)
    {
        float duration = 0.15f;
        float elapsed = 0f;
        Vector3 start = transform.localPosition;

        while (elapsed < duration)
        {
            transform.localPosition = Vector3.Lerp(start, targetPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = targetPos;
    }

    public void Shake(float duration = 0.2f, float magnitude = 0.05f)
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        Vector3 originalPos = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = originalPos + new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPos;
        shakeCoroutine = null;
    }

    private IEnumerator HandleDeselectAfterShake()
    {
        while (shakeCoroutine != null)
        {
            yield return null;
        }

        yield return StartCoroutine(MoveToPosition(originalPosition));
    }

    private void OnMouseEnter()
    {
        if (scaleCoroutine != null)
            StopCoroutine(scaleCoroutine);
        scaleCoroutine = StartCoroutine(ScaleTo(hoveredScale, 0.15f));

        if (tooltipUI != null && cardData != null)
        {
            tooltipUI.Show(cardData.cardName, cardData.description, cost, Input.mousePosition);
        }
    }

    private void OnMouseExit()
    {
        if (scaleCoroutine != null)
            StopCoroutine(scaleCoroutine);
        scaleCoroutine = StartCoroutine(ScaleTo(originalScale, 0.15f));

        tooltipUI?.Hide();
    }

    private IEnumerator ScaleTo(Vector3 targetScale, float duration)
    {
        Vector3 startScale = transform.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            transform.localScale = Vector3.Lerp(startScale, targetScale, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localScale = targetScale;
        scaleCoroutine = null;
    }

    public void DestroyWithEffect()
    {
        StartCoroutine(DestroyEffectCoroutine());
    }

    private IEnumerator DestroyEffectCoroutine()
    {
        float duration = 0.25f;
        float elapsed = 0f;

        Vector3 startScale = transform.localScale;
        Vector3 endScale = Vector3.zero;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Color startColor = sr.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(startScale, endScale, t);
            sr.color = Color.Lerp(startColor, endColor, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }

    public void PlaySpawnEffect()
    {
        StartCoroutine(SpawnEffectCoroutine());
    }

    private IEnumerator SpawnEffectCoroutine()
    {
        float duration = 0.3f;
        float elapsed = 0f;

        Vector3 startScale = Vector3.zero;
        Vector3 endScale = originalScale;

        Color startColor = spriteRenderer.color;
        Color transparentColor = new Color(startColor.r, startColor.g, startColor.b, 0f);

        spriteRenderer.color = transparentColor;
        transform.localScale = startScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            transform.localScale = Vector3.Lerp(startScale, endScale, t);
            spriteRenderer.color = Color.Lerp(transparentColor, startColor, t);

            yield return null;
        }

        transform.localScale = endScale;
        spriteRenderer.color = startColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (tooltipUI != null && cardData != null)
        {
            tooltipUI.Show(cardData.cardName, cardData.description, cost, Input.mousePosition);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        tooltipUI?.Hide();
    }
}
