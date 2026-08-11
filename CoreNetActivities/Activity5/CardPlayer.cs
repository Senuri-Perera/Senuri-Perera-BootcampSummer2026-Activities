using System;
using CSharp.Activity.Datastore;
using CSharp.Activity.Profile;

namespace CSharp.Activity.CardGame
{
    /// <summary>
    /// Represents a player who has a hand of cards.
    /// </summary>
    public class CardPlayer : PlayerProfile
    {
        private ArrayStore<ICard> hand;

        /// <summary>
        /// Returns the number of cards currently in the player's hand.
        /// </summary>
        public int CardCount
        {
            get { return hand.Count; }
        }

        /// <summary>
        /// Returns the maximum number of cards the player can have.
        /// </summary>
        public int MaxSize
        {
            get { return hand.Capacity; }
        }

        /// <summary>
        /// Creates a CardPlayer.
        /// </summary>
        /// <param name="name">Player name.</param>
        /// <param name="gender">Player gender.</param>
        /// <param name="birthDate">Player birth date.</param>
        /// <param name="maxSize">Maximum number of cards in the player's hand.</param>
        public CardPlayer(string name, char gender, DateTime birthDate, int maxSize)
            : base(name, gender, birthDate)
        {
            hand = new ArrayStore<ICard>(maxSize);
        }

        /// <summary>
        /// Adds a card to the player's hand.
        /// </summary>
        /// <param name="card">The card to add.</param>
        /// <returns>True if the card was added successfully; false otherwise.</returns>
        public bool AddCard(ICard card)
        {
            if (card == null)
            {
                throw new ArgumentNullException(nameof(card));
            }

            return hand.Add(card) != AbstractArrayStore<ICard>.NOT_IN_STRUCTURE;
        }

        /// <summary>
        /// Removes a card from the player's hand.
        /// </summary>
        /// <param name="card">The card to remove.</param>
        /// <returns>True if the card was removed successfully; false otherwise.</returns>
        public bool RemoveCard(ICard card)
        {
            if (card == null)
            {
                throw new ArgumentNullException(nameof(card));
            }

            if (!hand.Contains(card))
            {
                return false;
            }

            hand.Remove(card);
            return true;
        }

        /// <summary>
        /// Determines whether the player's hand is full.
        /// </summary>
        /// <returns>True if the hand is full; otherwise false.</returns>
        public bool IsFull()
        {
            return hand.IsFull();
        }

        /// <summary>
        /// Returns the card at the specified index without removing it.
        /// </summary>
        /// <param name="index">The index of the card.</param>
        /// <returns>The card at the specified index.</returns>
        public ICard GetCard(int index)
        {
            return hand[index];
        }
    }
}