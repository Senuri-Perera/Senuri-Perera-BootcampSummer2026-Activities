namespace CSharp.Activity.CardGame
{
    public class SimpleCard : ICard
    {
        public int CardAttribute { get; set; }

        public SimpleCard(int cardAttribute)
        {
            CardAttribute = cardAttribute;
        }

        public string GetCardAttribute()
        {
            return CardAttribute.ToString();
        }
    }
}