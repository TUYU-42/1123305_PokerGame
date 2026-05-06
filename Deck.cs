namespace PokerGame
{
    /// <summary>
    /// 一副 52 張的牌堆
    /// </summary>
    public class Deck
    {
        private readonly List<Card> _cards = new();
        private readonly Random _random = new();

        public Deck()
        {
            Reset();
        }

        /// <summary>剩餘張數</summary>
        public int Count => _cards.Count;

        /// <summary>
        /// 重置牌堆: 將 52 張牌全部放回並洗牌
        /// </summary>
        public void Reset()
        {
            _cards.Clear();
            for (int rank = 1; rank <= 13; rank++)
            {
                foreach (Suit suit in Enum.GetValues(typeof(Suit)))
                {
                    _cards.Add(new Card(rank, suit));
                }
            }
            Shuffle();
        }

        /// <summary>
        /// 洗牌 (Fisher-Yates shuffle)
        /// </summary>
        public void Shuffle()
        {
            for (int i = _cards.Count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                (_cards[i], _cards[j]) = (_cards[j], _cards[i]);
            }
        }

        /// <summary>
        /// 從牌堆抽一張牌
        /// </summary>
        public Card Draw()
        {
            if (_cards.Count == 0)
                throw new InvalidOperationException("牌堆已空");

            var card = _cards[0];
            _cards.RemoveAt(0);
            return card;
        }
    }
}
