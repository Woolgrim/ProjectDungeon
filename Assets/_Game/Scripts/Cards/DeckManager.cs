using UnityEngine;
using System.Collections.Generic;

public class DeckManager : MonoBehaviour
{


    [Header("Deck configuration")]
    [SerializeField]
    private List<CardData> startingDeck =
        new List<CardData>();

    [Header("Runtime Deck")]
    [SerializeField]
    private List<CardData> drawPile =
        new List<CardData>();
    [SerializeField]
    private List<CardData> discardPile =
        new List<CardData>();

    private void Start()
    {
        InitializeDeck();
    }

    public void InitializeDeck()
    {
        drawPile.Clear();
        discardPile.Clear();

        foreach (CardData card in startingDeck)
        {
            if (card == null)
            {
                continue;
            }

            drawPile.Add(card);
        }

        Debug.Log($"Deck initialized: {drawPile.Count} cards.");
        ShuffleDeck();
    }

    public void ShuffleDeck()
    {
        for (int i = drawPile.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            CardData temp = drawPile[i];
            drawPile[i] = drawPile[randomIndex];
            drawPile[randomIndex] = temp;
        }
    }

    public CardData DrawCard()
    {
        if (drawPile.Count == 0)
        {
            RefillDeck();
        }

        if (drawPile.Count == 0)
        {
            Debug.LogWarning("No cards available in the deck.");
            return null;
        }

        int lastIndex = drawPile.Count - 1;
        CardData drawnCard = drawPile[lastIndex];
        drawPile.RemoveAt(lastIndex);
        return drawnCard;
    }

    public void DiscardCard(CardData card)
    {
        if (card == null)
        {
            Debug.LogWarning("Card is null");
            return;
        }

        discardPile.Add(card);
        Debug.Log($"Card {card.CardName} added to discard pile. Count: {discardPile.Count}");
    }

    private void RefillDeck()
    {
        if (drawPile.Count > 0 || discardPile.Count == 0)
        {
            return;
        }
        drawPile.AddRange(discardPile);
        discardPile.Clear();
        ShuffleDeck();
        Debug.Log("Deck refilled.");
    }
    public int DrawPileCount => drawPile.Count;
    public int DiscardPileCount => discardPile.Count;
    public bool IsDeckEmpty => drawPile.Count == 0;
}
