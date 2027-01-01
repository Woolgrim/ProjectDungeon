using UnityEngine;

[CreateAssetMenu(fileName = "NewCard", menuName = "Scriptable Objects/CardData")]
public class CardData : ScriptableObject
{
    [SerializeField] private string cardName;
    [SerializeField] private CardType cardType;
    [SerializeField] private int cardPower;
    [SerializeField] private int goldValue;
    [SerializeField] private string cardDescription;
    [SerializeField] private Sprite cardArtwork;

    public string CardName => cardName;
    public CardType CardType => cardType;
    public int CardPower => cardPower;
    public string CardDescription => cardDescription;
    public int GoldValue => goldValue;
    public Sprite CardArtwork => cardArtwork;
}
