using System.Globalization;

namespace PokerGame
{
    /// <summary>
    /// 五張撲克牌 (Video Poker) 主視窗
    /// 流程: 押注 → 發牌 → 點選保留的牌 → 換牌 → 判斷牌型 → 結算
    /// </summary>
    public partial class MainForm : Form
    {
        // ─── 遊戲核心 ───
        private Deck _deck = new();
        private readonly CardControl[] _cardControls = new CardControl[5];
        private readonly Card?[] _hand = new Card?[5];

        // ─── 押注 / 資金 ───
        private long _totalMoney = 1_000_000;   // 總資金
        private long _currentBet = 0;            // 目前已下注金額

        // ─── 遊戲階段 ───
        private GameState _state = GameState.WaitingBet;

        private enum GameState
        {
            WaitingBet,   // 等待玩家押注
            BetPlaced,    // 已押注，等待發牌
            FirstDeal,    // 已發第一輪牌，等待換牌
            HandResolved  // 牌局結束，等待下一局
        }

        public MainForm()
        {
            InitializeComponent();
            InitializeCardControls();
            UpdateUI();
        }

        /// <summary>
        /// 建立五個 CardControl 並加入到牌桌 GroupBox 內
        /// </summary>
        private void InitializeCardControls()
        {
            int cardWidth = 90;
            int cardHeight = 130;
            int spacing = 12;
            int totalWidth = 5 * cardWidth + 4 * spacing;
            int startX = (grpTable.ClientSize.Width - totalWidth) / 2;
            int startY = (grpTable.ClientSize.Height - cardHeight) / 2 + 5;

            for (int i = 0; i < 5; i++)
            {
                int index = i; // closure 用
                var card = new CardControl
                {
                    Location = new Point(startX + i * (cardWidth + spacing), startY),
                    Size = new Size(cardWidth, cardHeight)
                };
                card.Click += (s, e) => OnCardClicked(index);
                grpTable.Controls.Add(card);
                _cardControls[i] = card;
            }
        }

        /// <summary>
        /// 點擊卡片：在「已發牌但還沒換牌」階段，可標記/取消保留
        /// </summary>
        private void OnCardClicked(int index)
        {
            if (_state != GameState.FirstDeal) return;
            _cardControls[index].IsHeld = !_cardControls[index].IsHeld;
        }

        // ───────────────────────────────────────────────
        // 押注按鈕
        // ───────────────────────────────────────────────
        private void btnBet_Click(object? sender, EventArgs e)
        {
            if (_state == GameState.FirstDeal)
            {
                MessageBox.Show("這局還沒結束，請先換牌或判斷牌型。", "無法押注",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!long.TryParse(txtBet.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out long bet)
                || bet <= 0)
            {
                MessageBox.Show("請輸入大於 0 的整數作為押注金額。", "輸入錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (bet > _totalMoney)
            {
                MessageBox.Show($"資金不足！目前剩餘 {_totalMoney:N0}。", "資金不足",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 扣款
            _totalMoney -= bet;
            _currentBet = bet;
            _state = GameState.BetPlaced;

            // 清空上一局
            ClearTable();
            lblResult.Text = $"已押注 {bet:N0}，請按「發牌」開始。";
            lblResult.ForeColor = Color.DarkBlue;

            UpdateUI();
        }

        // ───────────────────────────────────────────────
        // 發牌按鈕
        // ───────────────────────────────────────────────
        private void btnDeal_Click(object? sender, EventArgs e)
        {
            if (_state != GameState.BetPlaced)
            {
                MessageBox.Show("請先押注後再發牌。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _deck = new Deck();
            for (int i = 0; i < 5; i++)
            {
                _hand[i] = _deck.Draw();
                _cardControls[i].Card = _hand[i];
                _cardControls[i].IsFaceDown = false;
                _cardControls[i].IsHeld = false;
            }

            _state = GameState.FirstDeal;
            lblResult.Text = "點選想保留的牌 (HOLD)，再按「換牌」。";
            lblResult.ForeColor = Color.DarkBlue;
            UpdateUI();
        }

        // ───────────────────────────────────────────────
        // 換牌按鈕
        // ───────────────────────────────────────────────
        private void btnReplace_Click(object? sender, EventArgs e)
        {
            if (_state != GameState.FirstDeal)
            {
                MessageBox.Show("目前無法換牌。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 將沒被保留的牌替換為牌堆新抽出來的牌
            for (int i = 0; i < 5; i++)
            {
                if (!_cardControls[i].IsHeld)
                {
                    _hand[i] = _deck.Draw();
                    _cardControls[i].Card = _hand[i];
                }
            }

            // 換完牌後，自動判斷牌型並結算
            ResolveHand();
        }

        // ───────────────────────────────────────────────
        // 判斷牌型按鈕：手動判斷 (不換牌直接看結果)
        // ───────────────────────────────────────────────
        private void btnJudge_Click(object? sender, EventArgs e)
        {
            if (_state != GameState.FirstDeal)
            {
                MessageBox.Show("請先發牌。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            ResolveHand();
        }

        /// <summary>
        /// 結算這一局：判斷牌型、計算獎金、更新總資金
        /// </summary>
        private void ResolveHand()
        {
            var hand = _hand.Where(c => c != null).Cast<Card>().ToList();
            HandRank rank = HandEvaluator.Evaluate(hand);
            int multiplier = HandEvaluator.GetPayoutMultiplier(rank);
            string handName = HandEvaluator.GetHandName(rank);

            long winnings = _currentBet * multiplier;
            _totalMoney += winnings;

            // 取消所有 HOLD 標記
            foreach (var c in _cardControls) c.IsHeld = false;

            // 顯示結果
            if (multiplier > 0)
            {
                lblResult.Text = $"{handName}！中獎 {winnings:N0} ({multiplier}× 賠率)";
                lblResult.ForeColor = Color.FromArgb(0, 130, 0);
            }
            else
            {
                lblResult.Text = $"{handName}，沒有中獎，下注 {_currentBet:N0} 已輸。";
                lblResult.ForeColor = Color.FromArgb(180, 0, 0);
            }

            _currentBet = 0;
            _state = GameState.HandResolved;

            // 若資金已歸零，自動補回少量起始金讓玩家可以繼續玩
            if (_totalMoney <= 0)
            {
                _totalMoney = 1000;
                MessageBox.Show("資金歸零，系統補回 1,000 讓你繼續挑戰！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            UpdateUI();
        }

        /// <summary>
        /// 把牌桌清空 (蓋牌)
        /// </summary>
        private void ClearTable()
        {
            for (int i = 0; i < 5; i++)
            {
                _hand[i] = null;
                _cardControls[i].Card = null;
                _cardControls[i].IsFaceDown = true;
                _cardControls[i].IsHeld = false;
            }
        }

        /// <summary>
        /// 根據遊戲階段啟用/停用按鈕，並更新顯示文字
        /// </summary>
        private void UpdateUI()
        {
            txtTotal.Text = _totalMoney.ToString("N0");

            switch (_state)
            {
                case GameState.WaitingBet:
                case GameState.HandResolved:
                    btnBet.Enabled = true;
                    btnDeal.Enabled = false;
                    btnReplace.Enabled = false;
                    btnJudge.Enabled = false;
                    txtBet.Enabled = true;
                    break;
                case GameState.BetPlaced:
                    btnBet.Enabled = false;
                    btnDeal.Enabled = true;
                    btnReplace.Enabled = false;
                    btnJudge.Enabled = false;
                    txtBet.Enabled = false;
                    break;
                case GameState.FirstDeal:
                    btnBet.Enabled = false;
                    btnDeal.Enabled = false;
                    btnReplace.Enabled = true;
                    btnJudge.Enabled = true;
                    txtBet.Enabled = false;
                    break;
            }
        }

        // ─── 賠率表按鈕 (額外功能) ───
        private void btnPayTable_Click(object? sender, EventArgs e)
        {
            string text =
                "牌型             賠率\n" +
                "─────────────────\n" +
                "皇家同花順      250\n" +
                "同花順           50\n" +
                "四條             25\n" +
                "葫蘆              9\n" +
                "同花              6\n" +
                "順子              4\n" +
                "三條              3\n" +
                "兩對              2\n" +
                "一對              1\n";

            MessageBox.Show(text, "賠率表", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
