using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TicTacToe
{
    public partial class Form1 : Form
    {
        int counter;
        bool checker;
        bool onePlayer;
        bool hardMode;
        bool mediumMode;
        Random rng = new Random();
        Button[] cells;

        string playerXName = "Player X";
        string playerOName = "Player O";

        System.Windows.Forms.Timer flashTimer;
        int[] winLine;
        int flashCount;

        static readonly int[][] Lines = new int[][]
        {
            new[] {0, 1, 2}, new[] {3, 4, 5}, new[] {6, 7, 8},
            new[] {0, 3, 6}, new[] {1, 4, 7}, new[] {2, 5, 8},
            new[] {0, 4, 8}, new[] {2, 4, 6}
        };

        //GAME SETUP

        public Form1() // initializes the form, cells, paint events, timer, and starts the mode selection
        {
            InitializeComponent();
            counter = 0;
            checker = false;

            cells = new Button[]
            {
                button1, button2, button3,
                button4, button5, button6,
                button7, button8, button9
            };

            foreach (Button b in cells)
            {
                b.Paint += CellPaint;
            }

            flashTimer = new System.Windows.Forms.Timer();
            flashTimer.Interval = 250;
            flashTimer.Tick += FlashTick;

            ChooseMode();
            UpdateTitle();

            foreach (Button b in mainPanel.Controls)
            {
                b.Click += ButtonClicked;
            }
        }

        private string AskName(string prompt, string defaultName) // shows a dialog to enter a player name and returns it
        {
            Form dialog = new Form();
            dialog.Text = "Enter Name";
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.MinimizeBox = false;
            dialog.MaximizeBox = false;
            dialog.ClientSize = new Size(300, 110);

            Label lbl = new Label() { Text = prompt, Left = 15, Top = 15, Width = 270 };
            TextBox txt = new TextBox() { Text = defaultName, Left = 15, Top = 40, Width = 270, MaxLength = 15 };
            Button ok = new Button() { Text = "OK", Left = 205, Top = 72, Width = 80, DialogResult = DialogResult.OK };

            dialog.Controls.Add(lbl);
            dialog.Controls.Add(txt);
            dialog.Controls.Add(ok);
            dialog.AcceptButton = ok;

            dialog.ShowDialog(this);

            string name = txt.Text.Trim();
            dialog.Dispose();

            return name == "" ? defaultName : name;
        }

        private void ChooseMode() // asks for one/two players, difficulty level, and player names
        {
            DialogResult result = MessageBox.Show(
                "Do you want to play against the computer?\n\n" +
                "Yes = One Player (vs Computer)\n" +
                "No = Two Players",
                "Choose Game Mode",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            onePlayer = (result == DialogResult.Yes);

            if (onePlayer)
            {
                DialogResult level = MessageBox.Show(
                    "Choose the difficulty:\n\n" +
                    "Yes = Hard (the computer plays smart)\n" +
                    "No = Medium (the computer wins/blocks, otherwise random)\n" +
                    "Cancel = Easy (the computer plays randomly)",
                    "Choose Difficulty",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                hardMode = (level == DialogResult.Yes);
                mediumMode = (level == DialogResult.No);

                playerXName = AskName("Enter your name (you play X):", "Player");
                playerOName = hardMode ? "Computer (Hard)" : mediumMode ? "Computer (Medium)" : "Computer (Easy)";
            }
            else
            {
                playerXName = AskName("Player 1, enter your name (X):", "Player 1");
                playerOName = AskName("Player 2, enter your name (O):", "Player 2");
            }
        }

        private void UpdateTitle() // updates the window title with player names and whose turn it is
        {
            string turn = checker ? playerOName : playerXName;
            this.Text = $"{playerXName} (X)  vs  {playerOName} (O)   -   {turn}'s turn";
        }

        private void newGameIsClicked(object sender, EventArgs e) // clears the board and starts a new round
        {
            ResetButtonColors();

            foreach (Button button in mainPanel.Controls)
            {
                button.Text = "";
                button.Enabled = true;
            }
            checker = false;
            UpdateTitle();
        }

        private void ExitIsClicked(object sender, EventArgs e) // closes the game
        {
            Close();
        }

        //GAME LOGIC

        private void ButtonClicked(object sender, EventArgs e) // handles a cell click, places X or O, then checks the result and triggers the computer
        {
            Button b = sender as Button;

            if (b.Text != "")
                return;

            if (onePlayer && checker)
                return;

            b.Text = checker ? "O" : "X";
            checker = !checker;
            UpdateTitle();

            if (CalculationOfGame())
                return;

            if (onePlayer && checker)
            {
                ComputerMove();
            }
        }

        public bool CalculationOfGame() // checks for a winner or draw and returns true if the game ended
        {
            string[] board = cells.Select(c => c.Text).ToArray();

            int[] xLine = GetWinningLine(board, "X");
            if (xLine != null)
            {
                showWinnerToUser(playerXName, playerXcounter, xLine);
                return true;
            }

            int[] oLine = GetWinningLine(board, "O");
            if (oLine != null)
            {
                showWinnerToUser(playerOName, playerOcounter, oLine);
                return true;
            }

            if (isDraw())
            {
                MessageBox.Show("Draw!!");
                disableAllButtons();
                return true;
            }
            return false;
        }

        private int[] GetWinningLine(string[] board, string p) // returns the winning line of the given player or null if none
        {
            foreach (int[] line in Lines)
            {
                if (board[line[0]] == p && board[line[1]] == p && board[line[2]] == p)
                    return line;
            }
            return null;
        }

        private bool Wins(string[] board, string p) // returns true if the given player has a winning line
        {
            return GetWinningLine(board, p) != null;
        }

        public bool isDraw() // returns true if all cells are filled
        {
            foreach (Button button in mainPanel.Controls)
            {
                if (button.Text == "")
                    return false;
            }
            return true;
        }

        public void showWinnerToUser(string winnerName, Label score, int[] line) // announces the winner, updates the score, and ends the round
        {
            StartWinAnimation(line);

            MessageBox.Show($"{winnerName} wins!");

            counter = int.Parse(score.Text);
            counter++;
            score.Text = counter.ToString();

            disableAllButtons();
        }

        public void disableAllButtons() // disables all cells after the game ends
        {
            foreach (Button b in mainPanel.Controls)
            {
                b.Enabled = false;
            }
        }

        private void StartWinAnimation(int[] line) // starts the flashing animation on the winning line
        {
            winLine = line;
            flashCount = 0;
            foreach (Button b in cells)
                b.Invalidate();
            flashTimer.Start();
        }

        private void FlashTick(object sender, EventArgs e) // timer tick that alternates the winning cells colors
        {
            flashCount++;

            Color color = (flashCount % 2 == 0) ? Color.LightGreen : Color.Gold;
            foreach (int i in winLine)
            {
                cells[i].BackColor = color;
            }

            if (flashCount >= 8)
            {
                flashTimer.Stop();
                foreach (int i in winLine)
                {
                    cells[i].BackColor = Color.LightGreen;
                }
            }
        }

        private void CellPaint(object sender, PaintEventArgs e) // draws the red line across the winning cells
        {
            if (winLine == null)
                return;

            Button b = (Button)sender;
            int index = Array.IndexOf(cells, b);
            if (index < 0 || !winLine.Contains(index))
                return;

            int w = b.ClientSize.Width;
            int h = b.ClientSize.Height;

            int step = winLine[1] - winLine[0];

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen pen = new Pen(Color.Red, 8))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                switch (step)
                {
                    case 1: e.Graphics.DrawLine(pen, 0, h / 2, w, h / 2); break;
                    case 3: e.Graphics.DrawLine(pen, w / 2, 0, w / 2, h); break;
                    case 4: e.Graphics.DrawLine(pen, 0, 0, w, h); break;
                    case 2: e.Graphics.DrawLine(pen, w, 0, 0, h); break;
                }
            }
        }

        private void ResetButtonColors() // stops the animation and restores the default cell colors
        {
            flashTimer.Stop();
            winLine = null;
            foreach (Button b in cells)
            {
                b.UseVisualStyleBackColor = true;
                b.Invalidate();
            }
        }

        //COMPUTER MOVE

        private void ComputerMove() // makes the computer play O using the selected difficulty, then checks the result
        {
            int index = hardMode ? GetBestMove() : mediumMode ? GetMediumMove() : GetRandomMove();

            cells[index].Text = "O";
            checker = false;
            UpdateTitle();
            CalculationOfGame();
        }

        //AI / DIFFICULTY LEVELS

        private int GetRandomMove() // easy level: picks a random empty cell
        {
            List<int> empty = new List<int>();
            for (int i = 0; i < 9; i++)
            {
                if (cells[i].Text == "")
                    empty.Add(i);
            }
            return empty[rng.Next(empty.Count)];
        }

        private int GetMediumMove() // medium level: wins if it can, blocks the player if needed, otherwise plays randomly
        {
            string[] board = cells.Select(c => c.Text).ToArray();

            for (int i = 0; i < 9; i++)
            {
                if (board[i] == "")
                {
                    board[i] = "O";
                    bool win = Wins(board, "O");
                    board[i] = "";
                    if (win) return i;
                }
            }

            for (int i = 0; i < 9; i++)
            {
                if (board[i] == "")
                {
                    board[i] = "X";
                    bool threat = Wins(board, "X");
                    board[i] = "";
                    if (threat) return i;
                }
            }

            return GetRandomMove();
        }

        private int GetBestMove() // hard level: tries every empty cell with Minimax and returns the best one
        {
            string[] board = cells.Select(c => c.Text).ToArray();
            int bestScore = int.MinValue;
            int bestIndex = -1;

            for (int i = 0; i < 9; i++)
            {
                if (board[i] == "")
                {
                    board[i] = "O";
                    int score = Minimax(board, false, 0);
                    board[i] = "";

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestIndex = i;
                    }
                }
            }
            return bestIndex;
        }

        private int Minimax(string[] board, bool computersTurn, int depth) // recursively scores the board assuming both players play optimally
        {
            if (Wins(board, "O"))
                return 10 - depth;
            if (Wins(board, "X"))
                return depth - 10;
            if (!board.Contains(""))
                return 0;

            int best = computersTurn ? int.MinValue : int.MaxValue;

            for (int i = 0; i < 9; i++)
            {
                if (board[i] == "")
                {
                    board[i] = computersTurn ? "O" : "X";
                    int score = Minimax(board, !computersTurn, depth + 1);
                    board[i] = "";

                    best = computersTurn ? Math.Max(best, score) : Math.Min(best, score);
                }
            }
            return best;
        }
    }
}