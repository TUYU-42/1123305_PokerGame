using System.Drawing.Drawing2D;

namespace PokerGame
{
    /// <summary>
    /// 撲克牌控制項：以 GDI+ 自繪一張撲克牌，
    /// 並可顯示「保留 (HOLD)」標記。
    /// </summary>
    public class CardControl : Control
    {
        private Card? _card;
        private bool _isHeld;
        private bool _isFaceDown = true;

        public CardControl()
        {
            // 啟用雙重緩衝避免閃爍，並允許透明背景
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            Size = new Size(90, 130);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        /// <summary>當前顯示的牌 (null = 無牌)</summary>
        public Card? Card
        {
            get => _card;
            set
            {
                _card = value;
                _isFaceDown = value == null;
                Invalidate();
            }
        }

        /// <summary>是否被玩家標記為「保留」</summary>
        public bool IsHeld
        {
            get => _isHeld;
            set
            {
                if (_isHeld != value)
                {
                    _isHeld = value;
                    Invalidate();
                }
            }
        }

        /// <summary>是否顯示為背面 (蓋牌)</summary>
        public bool IsFaceDown
        {
            get => _isFaceDown;
            set
            {
                _isFaceDown = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            // 牌的圓角矩形範圍
            var rect = new Rectangle(2, 2, Width - 5, Height - 5);
            using var path = RoundedRect(rect, 8);

            // 陰影
            var shadowRect = new Rectangle(rect.X + 2, rect.Y + 2, rect.Width, rect.Height);
            using (var shadowPath = RoundedRect(shadowRect, 8))
            using (var shadowBrush = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
            {
                g.FillPath(shadowBrush, shadowPath);
            }

            if (_isFaceDown || _card == null)
            {
                DrawBack(g, path, rect);
            }
            else
            {
                DrawFace(g, path, rect, _card);
            }

            // 保留標記
            if (_isHeld && !_isFaceDown)
            {
                DrawHoldMarker(g, rect);
            }
        }

        /// <summary>
        /// 畫牌背面 (蓋牌時)
        /// </summary>
        private static void DrawBack(Graphics g, GraphicsPath path, Rectangle rect)
        {
            using var bgBrush = new LinearGradientBrush(
                rect, Color.FromArgb(30, 60, 130), Color.FromArgb(15, 30, 80),
                LinearGradientMode.ForwardDiagonal);
            g.FillPath(bgBrush, path);

            using var borderPen = new Pen(Color.White, 2f);
            g.DrawPath(borderPen, path);

            // 內部花紋: 對角線網格
            using var linePen = new Pen(Color.FromArgb(80, 255, 255, 255), 1f);
            for (int i = -rect.Height; i < rect.Width; i += 8)
            {
                g.DrawLine(linePen, rect.X + i, rect.Y, rect.X + i + rect.Height, rect.Y + rect.Height);
            }
        }

        /// <summary>
        /// 畫牌正面 (顯示點數與花色)
        /// </summary>
        private static void DrawFace(Graphics g, GraphicsPath path, Rectangle rect, Card card)
        {
            // 白色背景
            using (var bgBrush = new SolidBrush(Color.White))
            {
                g.FillPath(bgBrush, path);
            }
            // 邊框
            using (var borderPen = new Pen(Color.FromArgb(180, 180, 180), 1f))
            {
                g.DrawPath(borderPen, path);
            }

            var color = card.IsRed ? Color.FromArgb(200, 30, 30) : Color.FromArgb(30, 30, 30);

            // 左上角: 點數 + 花色 (小)
            using var smallRankFont = new Font("Arial", 14f, FontStyle.Bold);
            using var smallSuitFont = new Font("Arial", 14f, FontStyle.Regular);
            using var brush = new SolidBrush(color);

            g.DrawString(card.RankText, smallRankFont, brush, rect.X + 4, rect.Y + 2);
            g.DrawString(card.SuitSymbol, smallSuitFont, brush, rect.X + 4, rect.Y + 22);

            // 中央: 大花色符號
            using var bigSuitFont = new Font("Arial", 36f, FontStyle.Regular);
            var suitSize = g.MeasureString(card.SuitSymbol, bigSuitFont);
            g.DrawString(card.SuitSymbol, bigSuitFont, brush,
                rect.X + (rect.Width - suitSize.Width) / 2,
                rect.Y + (rect.Height - suitSize.Height) / 2);

            // 右下角: 倒過來顯示點數+花色
            var state = g.Save();
            g.TranslateTransform(rect.Right - 4, rect.Bottom - 2);
            g.RotateTransform(180);
            g.DrawString(card.RankText, smallRankFont, brush, 0, 0);
            g.DrawString(card.SuitSymbol, smallSuitFont, brush, 0, 20);
            g.Restore(state);
        }

        /// <summary>
        /// 畫「HOLD」保留標記 (黃色橫條於底部)
        /// </summary>
        private static void DrawHoldMarker(Graphics g, Rectangle rect)
        {
            var holdRect = new Rectangle(rect.X, rect.Bottom - 24, rect.Width, 22);
            using var holdBrush = new SolidBrush(Color.FromArgb(230, 255, 200, 0));
            g.FillRectangle(holdBrush, holdRect);

            using var holdFont = new Font("Arial", 11f, FontStyle.Bold);
            using var textBrush = new SolidBrush(Color.Black);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("HOLD", holdFont, textBrush, holdRect, sf);

            // 黃色邊框讓保留更明顯
            using var borderPen = new Pen(Color.FromArgb(255, 200, 0), 3f);
            using var path = RoundedRect(new Rectangle(rect.X + 1, rect.Y + 1, rect.Width - 2, rect.Height - 2), 8);
            g.DrawPath(borderPen, path);
        }

        /// <summary>產生圓角矩形路徑</summary>
        private static GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
