using System;
using System.Collections.Generic;
using UnityEngine;

// Циклічна колода: 6 карт, 4 в руці + 2 у черзі.
public class CardSystem : MonoBehaviour
{
    public const int HandSize = 4;

    public List<CardData> deck = new List<CardData>();   // 6 карт, задаються в Inspector

    readonly CardData[] hand = new CardData[HandSize];
    readonly Queue<CardData> queue = new Queue<CardData>();

    public event Action OnChanged;

    void Awake()
    {
        if (deck.Count < HandSize + 1)
        {
            Debug.LogError("Колода має містити щонайменше 5 карт (рекомендовано 6).", this);
            return;
        }

        var list = new List<CardData>(deck);
        for (int i = list.Count - 1; i > 0; i--)     // перемішування
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
        for (int i = 0; i < HandSize; i++) hand[i] = list[i];
        for (int i = HandSize; i < list.Count; i++) queue.Enqueue(list[i]);
    }

    public CardData GetHand(int index) => hand[index];
    public CardData NextCard => queue.Count > 0 ? queue.Peek() : null;

    // Використана карта йде в кінець черги, на її місце — перша з черги
    public void Play(int index)
    {
        CardData used = hand[index];
        hand[index] = queue.Dequeue();
        queue.Enqueue(used);
        OnChanged?.Invoke();
    }
}
