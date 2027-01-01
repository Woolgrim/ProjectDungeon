using System.Collections.Generic;
using UnityEngine;

public class CardCollectionTest : MonoBehaviour
{
    [SerializeField] private List<CardData> cards = new List<CardData>();

    private void Start()
    {
        Debug.Log($"Card count: {cards.Count}");
        ShowAllCards();
        ShowEnemyCard();
        Debug.Log(CountEnemyCards());
        Debug.Log(CountEnemyCards());
        Debug.Log(CountEnemyCards());
        Debug.Log($"Enemies: {CountCardsByType(CardType.Enemy)}");
        Debug.Log($"Items: {CountCardsByType(CardType.Item)}");
        Debug.Log($"Companions: {CountCardsByType(CardType.Companion)}");
        Debug.Log($"Spells: {CountCardsByType(CardType.Spell)}");
        Debug.Log($"Curses: {CountCardsByType(CardType.Curse)}");
        Debug.Log($"Empty: {CountCardsByType(CardType.Empty)}");
        AddCard(null);
        RemoveCards(2);
    }

    private void ShowAllCards()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i] == null)
            {
                continue;
            }

            Debug.Log($"[{i}] | {cards[i].CardName} | {cards[i].CardType} | Power: {cards[i].CardPower}");
        }
    }

    private void ShowEnemyCard()
    {
        foreach (CardData card in cards)
        {
            if (card == null || card.CardType != CardType.Enemy)
            {
                continue;
            }

            Debug.Log($"Enemy: {card.CardName}");
        }
    }

    private int CountEnemyCards()
    {
        return CountCardsByType(CardType.Enemy);
    }

    public void AddCard(CardData newCard)
    {
        if (newCard == null)
        {
            Debug.LogWarning("Card is null");
            return;
        }

        cards.Add(newCard);
        Debug.Log(cards.Count);
    }

    public void RemoveCards(int index)
    {
        if (index < 0 || index >= cards.Count)
        {
            Debug.LogWarning($"Invalid card index: {index}");
            return;
        }

        cards.RemoveAt(index);
        Debug.Log(cards.Count);
    }

    private int CountCardsByType(CardType type)
    {
        int count = 0;

        foreach (CardData card in cards)
        {

            if (card != null && type == card.CardType)
            {
                count++;
            }
        }

        return count;
    }
}