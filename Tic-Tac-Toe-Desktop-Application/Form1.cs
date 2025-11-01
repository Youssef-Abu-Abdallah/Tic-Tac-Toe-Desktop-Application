using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Xml.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Toe_Game_Desktop.Properties;

namespace Tic_Tac_Toe_Game_Desktop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        enum enPlayer
        {
            Player1,
            Player2
        }

        enum enWinner
        {
            Player1 ,
            Player2 , 
            Draw ,
            GameInProgress
        }

        struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver ;
            public short PlayCount;

        }

        stGameStatus GameStatus;
        enPlayer PlayerTurn = enPlayer.Player1;

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color Black = Color.FromArgb(255, 0, 0, 0);
            Pen Pen = new Pen(Black);

            Pen.Width = 10;

            Pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            Pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(Pen, 740, 130, 740, 675);
            e.Graphics.DrawLine(Pen, 1010, 130, 1010, 675);
            e.Graphics.DrawLine(Pen, 515, 280, 1255, 280);
            e.Graphics.DrawLine(Pen, 515, 495, 1255, 495);

        }

        public void EndGame()
        {
            lblTurnStatus.Text = "Game Over";
            switch (GameStatus.Winner)
            {

                case enWinner.Player1:
                    lblWinnerStatus.Text = "Player1";
                    break;

                case enWinner.Player2:
                    lblWinnerStatus.Text = "Player2";
                    break;

                default:
                    lblWinnerStatus.Text = "Draw";
                    break;
            }

            MessageBox.Show("GameOver", "GameOver", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DisablePlaying();
        }

        public bool CheckValues(Button btn1 , Button btn2 , Button btn3)
        {
            if (btn1.Tag.ToString()!="?" && btn1.Tag.ToString() == btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString())
            {
                btn1.BackColor = Color.Green;
                btn2.BackColor = Color.Green;
                btn3.BackColor = Color.Green;

                if (btn1.Tag.ToString() == "X")
                {
                    GameStatus.Winner = enWinner.Player1;
                    GameStatus.GameOver = true;

                    return true;
                }
                else
                {
                    GameStatus.Winner = enWinner.Player2;
                    GameStatus.GameOver = true;

                    return true;
                }

            }
            GameStatus.GameOver = false;
            return false;
        }

        public void CheckWinner()
        {
            bool bolEndGame = false;
            //checked rows
            //check Row1
            if (CheckValues(button1, button2, button3))
            {
                bolEndGame = true;
            }


            //check Row2
            if (CheckValues(button4, button5, button6))
            {
                bolEndGame = true;
            }


            //check Row3
            if (CheckValues(button7, button8, button9))
            {
                bolEndGame = true;
            }


            //checked cols
            //check col1
            if (CheckValues(button1, button4, button7))
            {
                bolEndGame = true;
            }


            //check col2
            if (CheckValues(button2, button5, button8))
            {
                bolEndGame = true;
            }


            //check col3
            if (CheckValues(button3, button6, button9))
            {
                bolEndGame = true;
            }


            //check Diagonal

            //check Diagonal1
            if (CheckValues(button1, button5, button9))
            {
                bolEndGame = true;
            }


            //check Diagonal2
            if (CheckValues(button3, button5, button7))
            {
                bolEndGame = true;
            }

            if (bolEndGame)
            {
                GameStatus.GameOver = true;
                EndGame();
            }

        }

        public void ChangeImage(Button btn)
        {
            if (btn.Tag.ToString() == "?")
            {
                switch (PlayerTurn)
                {
                    case enPlayer.Player1:
                        btn.Image = Resources.X;
                        PlayerTurn = enPlayer.Player2;
                        GameStatus.PlayCount++;
                        btn.Tag = "X";
                        lblTurnStatus.Text = "Player 2";
                        CheckWinner();
                        break;
                    case enPlayer.Player2:
                        btn.Image = Resources.O;
                        PlayerTurn = enPlayer.Player1;
                        GameStatus.PlayCount++;
                        btn.Tag = "O";
                        lblTurnStatus.Text = "Player 1";
                        CheckWinner();
                        break;
                }
            }
            else
            {
                MessageBox.Show("Invalid Choice" , "illegal move" , MessageBoxButtons.OK, MessageBoxIcon.Error,MessageBoxDefaultButton.Button1);
            }

            if (GameStatus.PlayCount == 9 && !GameStatus.GameOver)
            {
                GameStatus.Winner = enWinner.Draw;
                GameStatus.GameOver = true;
                EndGame();
            }

        }

            void DisablePlaying()
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;
            button8.Enabled = false;
            button9.Enabled = false;
            btnRestart.BackColor = Color.Green;
        }
        
        private void btnRestart_Click(object sender, EventArgs e)
        {
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;
            button8.Enabled = true;
            button9.Enabled = true;
            btnRestart.BackColor = Color.Transparent;

            button1.BackColor = Color.Transparent;
            button2.BackColor = Color.Transparent;
            button3.BackColor = Color.Transparent;
            button4.BackColor = Color.Transparent;
            button5.BackColor = Color.Transparent;
            button6.BackColor = Color.Transparent;
            button7.BackColor = Color.Transparent;
            button8.BackColor = Color.Transparent;
            button9.BackColor = Color.Transparent;


            button1.Image = Resources.question_mark_96;
            button2.Image = Resources.question_mark_96;
            button3.Image = Resources.question_mark_96;
            button4.Image = Resources.question_mark_96;
            button5.Image = Resources.question_mark_96;
            button6.Image = Resources.question_mark_96;
            button7.Image = Resources.question_mark_96;
            button8.Image = Resources.question_mark_96;
            button9.Image = Resources.question_mark_96;

            button1.Tag = "?";
            button2.Tag = "?";
            button3.Tag = "?";
            button4.Tag = "?";
            button5.Tag = "?";
            button6.Tag = "?";
            button7.Tag = "?";
            button8.Tag = "?";
            button9.Tag = "?";

            lblTurnStatus.Text = "Player 1";
            lblWinnerStatus.Text = "In Progress";

            PlayerTurn = enPlayer.Player1;
            GameStatus.PlayCount = 0;
            GameStatus.Winner = enWinner.GameInProgress;

        }

        private void button_Click(object sender, EventArgs e)
        {
            ChangeImage((Button)sender);
        }


    }


}
