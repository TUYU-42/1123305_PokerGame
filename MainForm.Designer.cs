namespace PokerGame
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        // 控制項宣告
        private GroupBox grpTable = null!;
        private GroupBox grpBet = null!;
        private GroupBox grpFunc = null!;
        private Label lblTotal = null!;
        private TextBox txtTotal = null!;
        private Label lblBetAmount = null!;
        private TextBox txtBet = null!;
        private Button btnBet = null!;
        private Button btnDeal = null!;
        private Button btnReplace = null!;
        private Button btnJudge = null!;
        private Button btnPayTable = null!;
        private Label lblResult = null!;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ─── grpTable 牌桌 ───
            this.grpTable = new GroupBox
            {
                Text = "牌桌",
                Location = new Point(15, 12),
                Size = new Size(720, 220),
                Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold)
            };

            // ─── grpBet 下注區 ───
            this.grpBet = new GroupBox
            {
                Text = "下注",
                Location = new Point(15, 245),
                Size = new Size(720, 75),
                Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold)
            };

            this.lblTotal = new Label
            {
                Text = "總資金",
                Location = new Point(20, 32),
                Size = new Size(60, 25),
                Font = new Font("Microsoft JhengHei UI", 10F),
                TextAlign = ContentAlignment.MiddleLeft
            };

            this.txtTotal = new TextBox
            {
                Location = new Point(85, 30),
                Size = new Size(180, 27),
                Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Right,
                ReadOnly = true,
                BackColor = Color.FromArgb(245, 245, 235),
                Text = "1,000,000"
            };

            this.lblBetAmount = new Label
            {
                Text = "押注金額",
                Location = new Point(285, 32),
                Size = new Size(72, 25),
                Font = new Font("Microsoft JhengHei UI", 10F),
                TextAlign = ContentAlignment.MiddleLeft
            };

            this.txtBet = new TextBox
            {
                Location = new Point(360, 30),
                Size = new Size(150, 27),
                Font = new Font("Microsoft JhengHei UI", 11F),
                TextAlign = HorizontalAlignment.Right,
                Text = "500"
            };

            this.btnBet = new Button
            {
                Text = "押注",
                Location = new Point(530, 28),
                Size = new Size(85, 31),
                Font = new Font("Microsoft JhengHei UI", 10F),
                BackColor = Color.FromArgb(220, 235, 250),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false
            };
            this.btnBet.FlatAppearance.BorderColor = Color.FromArgb(80, 130, 200);
            this.btnBet.Click += this.btnBet_Click;

            this.btnPayTable = new Button
            {
                Text = "賠率表",
                Location = new Point(625, 28),
                Size = new Size(80, 31),
                Font = new Font("Microsoft JhengHei UI", 9F),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = true
            };
            this.btnPayTable.FlatAppearance.BorderColor = Color.FromArgb(150, 150, 150);
            this.btnPayTable.Click += this.btnPayTable_Click;

            this.grpBet.Controls.AddRange(new Control[]
            {
                this.lblTotal, this.txtTotal,
                this.lblBetAmount, this.txtBet,
                this.btnBet, this.btnPayTable
            });

            // ─── grpFunc 功能區 ───
            this.grpFunc = new GroupBox
            {
                Text = "功能",
                Location = new Point(15, 333),
                Size = new Size(720, 75),
                Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold)
            };

            this.btnDeal = new Button
            {
                Text = "發牌",
                Location = new Point(20, 28),
                Size = new Size(85, 31),
                Font = new Font("Microsoft JhengHei UI", 10F),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = true
            };
            this.btnDeal.FlatAppearance.BorderColor = Color.FromArgb(150, 150, 150);
            this.btnDeal.Click += this.btnDeal_Click;

            this.btnReplace = new Button
            {
                Text = "換牌",
                Location = new Point(115, 28),
                Size = new Size(85, 31),
                Font = new Font("Microsoft JhengHei UI", 10F),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = true
            };
            this.btnReplace.FlatAppearance.BorderColor = Color.FromArgb(150, 150, 150);
            this.btnReplace.Click += this.btnReplace_Click;

            this.btnJudge = new Button
            {
                Text = "判斷牌型",
                Location = new Point(210, 28),
                Size = new Size(95, 31),
                Font = new Font("Microsoft JhengHei UI", 10F),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = true
            };
            this.btnJudge.FlatAppearance.BorderColor = Color.FromArgb(150, 150, 150);
            this.btnJudge.Click += this.btnJudge_Click;

            this.lblResult = new Label
            {
                Location = new Point(315, 28),
                Size = new Size(390, 31),
                Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Text = "  歡迎遊玩！請輸入押注金額後按「押注」。"
            };

            this.grpFunc.Controls.AddRange(new Control[]
            {
                this.btnDeal, this.btnReplace, this.btnJudge, this.lblResult
            });

            // ─── MainForm ───
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(750, 425);
            this.Controls.AddRange(new Control[]
            {
                this.grpTable, this.grpBet, this.grpFunc
            });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "五張撲克牌 (Video Poker)";
            this.BackColor = Color.FromArgb(238, 240, 245);
        }
    }
}
