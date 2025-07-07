using TMPro;
using UnityEngine;

public class CardTooltipUI : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI costText;
    public RectTransform background;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        Hide();
    }

    public void Show(string name, string description, int cost, Vector2 screenPosition)
    {
        nameText.text = name;
        descriptionText.text = description;
        costText.text = $"Cost: {cost}.";

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            transform.parent as RectTransform, 
            screenPosition, 
            Camera.main, 
            out Vector2 localPoint);

        transform.localPosition = localPoint;

        canvasGroup.alpha = 1;
    }

    public void Hide()
    {
        canvasGroup.alpha = 0;
        transform.position = new Vector2(9999, 9999);
    }
}
