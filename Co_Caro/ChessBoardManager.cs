using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Co_Caro
{
    public class ChessBoardManager 
    {
        private Panel ChessBoard;
        private List<Player> Player;
        private int CurrentPlayer;
        private TextBox playerName;
        private PictureBox playerMark;



        public PictureBox PlayerMark
        {
            get { return playerMark; }
            set { playerMark = value; }
        }
        public TextBox PlayerName
        {
            get { return playerName; }
            set { playerName = value; }
        }
        private List<List<Button>> matrix;
        public List<List<Button>> Matrix
        {
            get { return matrix; }
            set { matrix = value;}
        }

        private event EventHandler playerMarked;
        public event EventHandler PlayerMarked
        {
            add { playerMarked += value; } 
            remove { playerMarked -= value; }
        }

        private event EventHandler endedGame;
        public event EventHandler EndedGame
        {
            add { endedGame += value; }
            remove { endedGame -= value; }
        }

        public ChessBoardManager(Panel chessBoard, TextBox playerName, PictureBox playerMark)
        {
            this.ChessBoard = chessBoard;
            this.playerName = playerName;
            this.playerMark = playerMark;

            this.Player = new List<Player>()
            {
                new Player(
                    "LeoMessi",
                    Image.FromFile(Application.StartupPath + "\\Resources\\o.png"),
                    Image.FromFile(Application.StartupPath + "\\Resources\\messi.jpg")
                ),
                new Player(
                    "Ronaldo",
                    Image.FromFile(Application.StartupPath + "\\Resources\\x.png"),
                    Image.FromFile(Application.StartupPath + "\\Resources\\ronaldo.png")
                )
            };
            CurrentPlayer = 0;
            this.playerName = playerName;
            this.playerMark = playerMark;
            PlayerMark = playerMark;
            ChangePlayer();
        }

        public void DrawChessBoard()
        {
            Matrix = new List<List<Button>>();
            Button oldButton = new Button() { Width = 0, Location = new Point(0, 0) };

            for (int i = 0; i < cons.CHESS_BOARD_HEIGHT; i++)
            {
                Matrix.Add(new List<Button>());
                for (int j = 0; j < cons.CHESS_BOARD_WIDTH; j++)
                {
                    Point pos = new Point(oldButton.Location.X + oldButton.Width, oldButton.Location.Y);
                    Button btn = new Button()
                    {
                        Width = cons.CHESS_WIDTH,
                        Height = cons.CHESS_HEIGHT,
                        Location = new Point(oldButton.Location.X + oldButton.Width, oldButton.Location.Y),
                        BackgroundImageLayout = ImageLayout.Stretch,
                        Tag = i.ToString()
                    };

                    btn.Click += Btn_Click;
                    ChessBoard.Controls.Add(btn);
                    Matrix[i].Add(btn);
                    oldButton = btn;
                }

                oldButton.Location = new Point(0, oldButton.Location.Y + cons.CHESS_HEIGHT);
                oldButton.Width = 0;
            }
        }


        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn.BackgroundImage != null) return;

           

            btn.BackgroundImage = Player[CurrentPlayer].Mark;
            CurrentPlayer = CurrentPlayer == 1 ? 0 : 1;
            ChangePlayer();
            if(isEndGame(btn)) EndGame();

            if (playerMarked != null)
                playerMarked(this, new EventArgs());
        }

        public void EndGame()
        {
            if (endedGame != null)
                endedGame(this, new EventArgs());
        }
        private bool isEndGame(Button btn)
        {
            return isEndHorizontal(btn)||isEndVertical(btn)||isEndPrimary(btn)||isEndSub(btn);
        }

        private Point GetChessPoint (Button btn)
        {
  
            int vertical = Convert.ToInt32(btn.Tag);
            int horizontal = Matrix[vertical].IndexOf(btn);
            Point point = new Point(horizontal,vertical);

            return point;
        }

        private bool isEndHorizontal(Button btn)
        {
            Point point = GetChessPoint(btn);

            int countLeft = 0;
            for(int i = point.X; i>= 0;i--)
            {
                if (Matrix[point.Y][i].BackgroundImage == btn.BackgroundImage) countLeft++;
                else break;
            }
            int countRight = 0;
            for (int i = point.X +1 ; i < cons.CHESS_BOARD_WIDTH; i++)
            {
                if (Matrix[point.Y][i].BackgroundImage == btn.BackgroundImage) countRight++;
                else break;
            }
            return countLeft + countRight >= 5;
        }
        private bool isEndVertical(Button btn)
        {
            Point point = GetChessPoint(btn);

            int countTop = 0;
            for (int i = point.Y; i >= 0; i--)
            {
                if (Matrix[i][point.X].BackgroundImage == btn.BackgroundImage)
                    countTop++;
                else break;
            }
            int countBottom = 0;
            for (int i = point.Y + 1; i < cons.CHESS_BOARD_HEIGHT; i++)
            {
                if (Matrix[i][point.X].BackgroundImage == btn.BackgroundImage) 
                    countBottom++;
                else break;
            }
            return countTop + countBottom >= 5;
        }
        private bool isEndPrimary(Button btn)
        {
            Point point = GetChessPoint(btn);

            int countTop = 0;
            for (int i = 0; i <= point.X; i++)
            {
                if (point.Y - i < 0 || point.X - i < 0) break;
                if (Matrix[point.Y - i][point.X -i].BackgroundImage == btn.BackgroundImage)
                    countTop++;
                else break;
            }
            int countBottom = 0;

            for (int i = 1; i <= cons.CHESS_BOARD_WIDTH - point.X; i++)
            {
                if (i + point.Y >= cons.CHESS_BOARD_HEIGHT || i + point.X >= cons.CHESS_BOARD_WIDTH)
                    break;
                if (Matrix[point.Y +i][point.X+i].BackgroundImage == btn.BackgroundImage)
                    countBottom++;
                else break;
            }
            return countTop + countBottom >= 5;
        }
        private bool isEndSub(Button btn)
        {
            Point point = GetChessPoint(btn);

            int countTop = 0;
            for (int i = 0; i <= point.X; i++)
            {
                if (point.Y - i < 0 || point.X + i > cons.CHESS_BOARD_WIDTH) break;
                if (Matrix[point.Y - i][point.X + i].BackgroundImage == btn.BackgroundImage)
                    countTop++;
                else break;
            }
            int countBottom = 0;

            for (int i = 1; i <= cons.CHESS_BOARD_WIDTH - point.X; i++)
            {
                if (i + point.Y >= cons.CHESS_BOARD_HEIGHT || point.X -i < 0)
                    break;
                if (Matrix[point.Y + i][point.X - i].BackgroundImage == btn.BackgroundImage)
                    countBottom++;
                else break;
            }
            return countTop + countBottom >= 5;
        }


        private void ChangePlayer()
        {
            PlayerName.Text = Player[CurrentPlayer].Name;
            PlayerMark.Image = Player[CurrentPlayer].Avatar;
        }
    }
}
