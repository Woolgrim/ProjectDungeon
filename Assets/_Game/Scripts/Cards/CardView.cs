using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class CardView : MonoBehaviour
{
    [Header("Card Text")]
    [SerializeField] private CardData cardData;
    [SerializeField] private TMP_Text cardNameText;
    [SerializeField] private TMP_Text cardTypeText;
    [SerializeField] private TMP_Text cardPowerText;
    [SerializeField] private TMP_Text cardDescriptionText;
    [SerializeField] private TMP_Text goldValueText;

    [Header("Card Image")]
    [SerializeField] private Image cardArtworkImage;
    [SerializeField] private Image cardBackgroundImage;

    [Header("Card Colors")]
    [SerializeField] private Color enemyColor = new Color(0.65f, 0.00f, 0.05f, 1.00f);
    [SerializeField] private Color itemColor = new Color(0.01f, 0.00f, 0.73f, 1.00f);
    [SerializeField] private Color companionColor = new Color(0.00f, 0.56f, 0.05f, 1.00f);
    [SerializeField] private Color spellColor = new Color(0.58f, 0.08f, 0.59f, 1.00f);
    [SerializeField] private Color curseColor = new Color(0.15f, 0.15f, 0.15f, 1.00f);
    [SerializeField] private Color emptyColor = new Color(0.54f, 0.53f, 0.54f, 1.00f);

    private void Start()
    {
        SetCard(cardData);
    }

    private void ShowCard()
    {
        if (!ValidateUIReferences())
        {
            Debug.LogError("UI references are not set properly.");
            return;
        }

        cardNameText.text = cardData.CardName;
        cardTypeText.text = cardData.CardType.ToString();
        cardPowerText.text = $"Power: {cardData.CardPower}";
        goldValueText.text = $"Gold: {cardData.GoldValue}";
        cardDescriptionText.text = cardData.CardDescription;
        cardArtworkImage.sprite = cardData.CardArtwork;
        UpdateBackgroundColor();
    }

    private bool ValidateUIReferences()
    {
        return cardNameText
            && cardTypeText
            && cardPowerText
            && goldValueText
            && cardDescriptionText
            && cardArtworkImage
            && cardBackgroundImage;
    }

    private void UpdateBackgroundColor()
    {


        switch (cardData.CardType)
        {
            case CardType.Enemy:
                cardBackgroundImage.color = enemyColor;
                break;

            case CardType.Item:
                cardBackgroundImage.color = itemColor;
                break;

            case CardType.Companion:
                cardBackgroundImage.color = companionColor;
                break;
            case CardType.Spell:
                cardBackgroundImage.color = spellColor;
                break;
            case CardType.Curse:
                cardBackgroundImage.color = curseColor;
                break;
            default: 
                cardBackgroundImage.color = emptyColor;
                break;
        }

    }

    public bool IsEnemy()
    {
        return cardData != null && cardData.CardType == CardType.Enemy;
    }

    public void SetCard(CardData newCardData)
    {

        if (newCardData == null)
        {
            Debug.LogError("CardData is null");
            return;
        }

        cardData = newCardData;
        ShowCard();
    }
}
