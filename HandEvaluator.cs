namespace PokerGame
{
    /// <summary>
    /// 牌型 (由小到大)
    /// </summary>
    public enum HandRank
    {
        HighCard,        // 散牌 (沒有任何牌型)
        OnePair,         // 一對
        TwoPair,         // 兩對
        ThreeOfKind,     // 三條
        Straight,        // 順子
        Flush,           // 同花
        FullHouse,       // 葫蘆
        FourOfKind,      // 四條
        StraightFlush,   // 同花順
        RoyalFlush       // 皇家同花順
    }

    /// <summary>
    /// 牌型判斷與賠率計算
    /// </summary>
    public static class HandEvaluator
    {
        /// <summary>
        /// 判斷五張牌的牌型
        /// </summary>
        public static HandRank Evaluate(IList<Card> hand)
        {
            if (hand == null || hand.Count != 5)
                return HandRank.HighCard;

            bool isFlush = IsFlush(hand);
            bool isStraight = IsStraight(hand, out bool isAceHighStraight);

            // 皇家同花順：同花 + 10-J-Q-K-A 的順子
            if (isFlush && isStraight && isAceHighStraight)
                return HandRank.RoyalFlush;

            // 同花順
            if (isFlush && isStraight)
                return HandRank.StraightFlush;

            // 統計各點數出現次數
            var rankCounts = hand.GroupBy(c => c.Rank)
                                 .Select(g => g.Count())
                                 .OrderByDescending(c => c)
                                 .ToList();

            // 四條: 有一個點數出現4次
            if (rankCounts[0] == 4)
                return HandRank.FourOfKind;

            // 葫蘆: 三條 + 一對
            if (rankCounts[0] == 3 && rankCounts[1] == 2)
                return HandRank.FullHouse;

            // 同花
            if (isFlush)
                return HandRank.Flush;

            // 順子
            if (isStraight)
                return HandRank.Straight;

            // 三條
            if (rankCounts[0] == 3)
                return HandRank.ThreeOfKind;

            // 兩對
            if (rankCounts[0] == 2 && rankCounts[1] == 2)
                return HandRank.TwoPair;

            // 一對
            if (rankCounts[0] == 2)
                return HandRank.OnePair;

            // 散牌
            return HandRank.HighCard;
        }

        /// <summary>
        /// 是否同花 (五張同花色)
        /// </summary>
        private static bool IsFlush(IList<Card> hand)
        {
            return hand.All(c => c.Suit == hand[0].Suit);
        }

        /// <summary>
        /// 是否順子 (五張連續點數)，並回傳是否為 10-J-Q-K-A 高順
        /// </summary>
        private static bool IsStraight(IList<Card> hand, out bool isAceHighStraight)
        {
            isAceHighStraight = false;
            var ranks = hand.Select(c => c.Rank).OrderBy(r => r).ToList();

            // 一般順子: 連續 5 個點數
            bool normalStraight = true;
            for (int i = 1; i < 5; i++)
            {
                if (ranks[i] != ranks[i - 1] + 1)
                {
                    normalStraight = false;
                    break;
                }
            }

            if (normalStraight)
            {
                // 是否為 10-J-Q-K-A (10,11,12,13,1 → 排序後是 1,10,11,12,13 不會走到這)
                // 所以要另外判斷
                return true;
            }

            // 特殊情況 1: A-2-3-4-5 (Ace 當 1 用), ranks 排序後為 [1,2,3,4,5]
            // 已被上面的一般順子涵蓋

            // 特殊情況 2: 10-J-Q-K-A (Ace 當 14 用), ranks 排序後為 [1,10,11,12,13]
            if (ranks[0] == 1 && ranks[1] == 10 && ranks[2] == 11 && ranks[3] == 12 && ranks[4] == 13)
            {
                isAceHighStraight = true;
                return true;
            }

            return false;
        }

        /// <summary>
        /// 取得牌型的中文名稱
        /// </summary>
        public static string GetHandName(HandRank rank) => rank switch
        {
            HandRank.RoyalFlush => "皇家同花順",
            HandRank.StraightFlush => "同花順",
            HandRank.FourOfKind => "四條",
            HandRank.FullHouse => "葫蘆",
            HandRank.Flush => "同花",
            HandRank.Straight => "順子",
            HandRank.ThreeOfKind => "三條",
            HandRank.TwoPair => "兩對",
            HandRank.OnePair => "一對",
            HandRank.HighCard => "散牌",
            _ => "未知"
        };

        /// <summary>
        /// 取得牌型對應的賠率倍數
        /// </summary>
        public static int GetPayoutMultiplier(HandRank rank) => rank switch
        {
            HandRank.RoyalFlush => 250,
            HandRank.StraightFlush => 50,
            HandRank.FourOfKind => 25,
            HandRank.FullHouse => 9,
            HandRank.Flush => 6,
            HandRank.Straight => 4,
            HandRank.ThreeOfKind => 3,
            HandRank.TwoPair => 2,
            HandRank.OnePair => 1,
            HandRank.HighCard => 0,
            _ => 0
        };
    }
}
