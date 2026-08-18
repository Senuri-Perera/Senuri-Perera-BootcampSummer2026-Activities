using System;
using System.Collections.Generic;

namespace CSharp.Activity.CardGame
{
    public abstract class CardDeck
    {
        private List<ICard> cards = new List<ICard>();

        public abstract void InitializeDeck();

        public CardDeck()
        {
            InitializeDeck();
        }

        public CardDeck(int number)
        {
            cards = new List<ICard>(number);
            InitializeDeck();
        }

        public ICard GetCard()
        {
            if (cards.Count == 0)
            {
                return null;
            }

            Random random = new Random();
            int index = random.Next(cards.Count);

            ICard card = cards[index];

            cards.RemoveAt(index);

            return card;
        }

        public ICard GetCard(ICard card)
        {
            if (card == null)
            {
                return null;
            }

            int index = cards.IndexOf(card);

            if (index == -1)
            {
                return null;
            }

            ICard foundCard = cards[index];

            cards.RemoveAt(index);

            return foundCard;
        }

        public bool PutCard(ICard card)
        {
            if (card == null)
            {
                throw new ArgumentNullException(nameof(card));
            }

            cards.Add(card);

            return true;
        }

        public int CardCount
        {
            get
            {
                return cards.Count;
            }
        }
    }
}