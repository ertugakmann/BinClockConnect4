using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Connect4
{
    public partial class FrmConnect4 : Form
    {
        private const int ROWS = 6;
        private const int COLS = 7;
        private Color[,] boardColors = new Color[ROWS, COLS];
        private Label[,] labelGrid = new Label[ROWS, COLS];
        private bool currentPlayerIsRed = true;

        public FrmConnect4()
        {
            InitializeComponent();
            btncol0.Click += (s, e) => DoGo(0);
            btncol1.Click += (s, e) => DoGo(1);
            btncol2.Click += (s, e) => DoGo(2);
            btncol3.Click += (s, e) => DoGo(3);
            btncol4.Click += (s, e) => DoGo(4);
            btncol5.Click += (s, e) => DoGo(5);
            btncol6.Click += (s, e) => DoGo(6);
        }

        private void ResetBoard()
        {
            for (int r = 0; r < ROWS; r++)
            {
                for (int c = 0; c < COLS; c++)
                {
                    boardColors[r, c] = Color.Green;
                    if (labelGrid[r, c] != null)
                        labelGrid[r, c].BackColor = Color.Green;
                }
            }

            currentPlayerIsRed = true;
            btncol0.Enabled = btncol1.Enabled = btncol2.Enabled =
                btncol3.Enabled = btncol4.Enabled = btncol5.Enabled = btncol6.Enabled = true;
        }

        private void DoGo(int col)
        {
            int placeRow = -1;
            for (int r = ROWS - 1; r >= 0; r--)
            {
                if (boardColors[r, col] == Color.Green)
                {
                    placeRow = r;
                    break;
                }
            }

            if (placeRow == -1)
            {
                MessageBox.Show("That column is full. Choose another column.", "Column Full", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Color playerColor = currentPlayerIsRed ? Color.Red : Color.Yellow;
            boardColors[placeRow, col] = playerColor;
            labelGrid[placeRow, col].BackColor = playerColor;

            if (CheckWinFromCell(placeRow, col, playerColor))
            {
                string winner = currentPlayerIsRed ? "Player 1 (Red)" : "Player 2 (Yellow)";
                MessageBox.Show($"{winner} wins!", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btncol0.Enabled = btncol1.Enabled = btncol2.Enabled =
                    btncol3.Enabled = btncol4.Enabled = btncol5.Enabled = btncol6.Enabled = false;
                return;
            }

            bool draw = true;
            for (int r = 0; r < ROWS && draw; r++)
                for (int c = 0; c < COLS; c++)
                    if (boardColors[r, c] == Color.Green) { draw = false; break; }

            if (draw)
            {
                MessageBox.Show("It's a draw!", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btncol0.Enabled = btncol1.Enabled = btncol2.Enabled =
                    btncol3.Enabled = btncol4.Enabled = btncol5.Enabled = btncol6.Enabled = false;
                return;
            }

            currentPlayerIsRed = !currentPlayerIsRed;

            bool columnFull = boardColors[0, col] != Color.Green;
            switch (col)
            {
                case 0: btncol0.Enabled = !columnFull; break;
                case 1: btncol1.Enabled = !columnFull; break;
                case 2: btncol2.Enabled = !columnFull; break;
                case 3: btncol3.Enabled = !columnFull; break;
                case 4: btncol4.Enabled = !columnFull; break;
                case 5: btncol5.Enabled = !columnFull; break;
                case 6: btncol6.Enabled = !columnFull; break;
            }
        }

        private bool CheckWinFromCell(int r, int c, Color color)
        {
            if (CountInDirection(r, c, 0, 1, color) >= 4) return true;
            if (CountInDirection(r, c, -1, 0, color) >= 4) return true;
            if (CountInDirection(r, c, -1, 1, color) >= 4) return true;
            if (CountInDirection(r, c, -1, -1, color) >= 4) return true;
            return false;
        }

        private int CountInDirection(int startR, int startC, int dR, int dC, Color color)
        {
            int count = 1;
            int r = startR + dR;
            int c = startC + dC;
            while (ValidCell(r, c) && boardColors[r, c] == color)
            {
                count++;
                r += dR; c += dC;
            }

            r = startR - dR;
            c = startC - dC;
            while (ValidCell(r, c) && boardColors[r, c] == color)
            {
                count++;
                r -= dR; c -= dC;
            }

            return count;
        }

        private bool ValidCell(int r, int c)
        {
            return r >= 0 && r < ROWS && c >= 0 && c < COLS;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetBoard();
        }

        private void btncol0_Click(object sender, EventArgs e) => DoGo(0);
        private void btncol1_Click(object sender, EventArgs e) => DoGo(1);
        private void btncol2_Click(object sender, EventArgs e) => DoGo(2);
        private void btncol3_Click(object sender, EventArgs e) => DoGo(3);
        private void btncol4_Click(object sender, EventArgs e) => DoGo(4);
        private void btncol5_Click(object sender, EventArgs e) => DoGo(5);
        private void btncol6_Click(object sender, EventArgs e) => DoGo(6);

        private void FrmConnect4_Load(object sender, EventArgs e)
        {
            for (int r = 0; r < ROWS; r++)
            {
                for (int c = 0; c < COLS; c++)
                {
                    string lblName = $"lbl{r}{c}";
                    var ctl = this.Controls.Find(lblName, true).FirstOrDefault();
                    if (ctl == null)
                        throw new Exception($"Label '{lblName}' not found. Make sure labels are named lbl{r}{c}.");

                    labelGrid[r, c] = ctl as Label;
                    labelGrid[r, c].AutoSize = false;
                    labelGrid[r, c].Text = string.Empty;
                    labelGrid[r, c].BackColor = Color.Green;
                    labelGrid[r, c].BorderStyle = BorderStyle.FixedSingle;
                }
            }
            ResetBoard();
        }
    }
}
