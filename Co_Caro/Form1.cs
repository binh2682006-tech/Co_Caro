using System;
using System.Windows.Forms;

namespace Co_Caro
{
    public partial class Form1 : Form
    {
        private ChessBoardManager chessBoardManager;

        public Form1()
        {
            InitializeComponent();

            // 👇 Tạo quản lý bàn cờ và vẽ lên panel
            chessBoardManager = new ChessBoardManager(chessBoardPanel, tbPlayerName, pcbMark);
            chessBoardManager.EndedGame += chessBoardManager_EndedGame;
            chessBoardManager.PlayerMarked += chessBoardManager_PlayerMarked;
            prcbCoolDown.Step = cons.COOL_DOWN_STEP;
            prcbCoolDown.Maximum = cons.COOL_DOWN_TIME;
            prcbCoolDown.Value = 0;

            timerCoolDown.Interval = cons.COOL_DOWN_INTERVAL;  


            chessBoardManager.DrawChessBoard();

            timerCoolDown.Start();
        }

        void chessBoardManager_EndedGame(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        void chessBoardManager_PlayerMarked(object sender, EventArgs e)
        {
            timerCoolDown.Start();
            prcbCoolDown.Value = 0;
        }

        private void timerCoolDown_Tick(object sender, EventArgs e)
        {
            prcbCoolDown.PerformStep();
        }
    }
}
