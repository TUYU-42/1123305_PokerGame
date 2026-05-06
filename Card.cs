namespace PokerGame
{
    /// <summary>
    /// 花色
    /// </summary>
    public enum Suit
    {
        Spade,   // 黑桃 ♠
        Heart,   // 紅心 ♥
        Diamond, // 方塊 ♦
        Club     // 梅花 ♣
    }

    /// <summary>
    /// 一張撲克牌
    /// </summary>
    public class Card
    {
        /// <summary>點數 1~13 (1=A, 11=J, 12=Q, 13=K)</summary>
        public int Rank { get; }

        /// <summary>花色</summary>
        public Suit Suit { get; }

        public Card(int rank, Suit suit)
        {
            Rank = rank;
            Suit = suit;
        }

        /// <summary>取得花色符號</summary>
        public string SuitSymbol => Suit switch
        {
            Suit.Spade => "♠",
            Suit.Heart => "♥",
            Suit.Diamond => "♦",
            Suit.Club => "♣",
            _ => "?"
        };

        /// <summary>取得點數字串 (A, 2-10, J, Q, K)</summary>
        public string RankText => Rank switch
        {
            1 => "A",
            11 => "J",
            12 => "Q",
            13 => "K",
            _ => Rank.ToString()
        };

        /// <summary>是否為紅色花色</summary>
        public bool IsRed => Suit == Suit.Heart || Suit == Suit.Diamond;

        public override string ToString() => $"{RankText}{SuitSymbol}";
    }
}
