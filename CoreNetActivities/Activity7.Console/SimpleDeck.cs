using CSharp.Activity.CardGame;

public class SimpleDeck : CardDeck
{
    private SimpleCard[] cards;

    public SimpleCard[] Cards
    {
        get
        {
            return cards;
        }
    }

    public override void InitializeDeck()
    {
        cards = new SimpleCard[13];
    }
}