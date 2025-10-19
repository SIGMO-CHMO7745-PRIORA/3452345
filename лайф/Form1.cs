using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace лайф
{
    public partial class Form1 : Form
    {
        private const int Width = 100;
        private const int Height = 50;
        private const int CellSize = 10;

        Graphics g;
        Pen pen;
        Brush AliveBrush, DeadBrush;

        private int[,] lastField = new int[Width + 2, Height + 2];
        private int[,] currentField = new int[Width + 2, Height + 2];

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.Width = Width * CellSize + Width;
            pictureBox1.Width = Height * CellSize + Height;

            pictureBox1.Image = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(pictureBox1.Image);

            pen = new Pen(Color.Black);
            AliveBrush = new SolidBrush(Color.Aquamarine);
            DeadBrush = new SolidBrush(Color.Black);

            StartGame();
        }

        private void StartGame()
        {
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Stop();

            FillField();
            DrawField();

        }

        private void FillField()
        {
            Random rand = new Random();

            for (int col = 0; col <= Width + 1; col++)
            {
                currentField[col, 0] = 0;
                currentField[col, Height + 1] = 0;
                lastField[col, 0] = 0;
                lastField[col, Height + 1] = 0;
            }

            for (int row = 0; row <= Height + 1; row++)
            {
                currentField[0, row] = 0;
                currentField[Width + 1, row] = 0;
                lastField[0, row] = 0;
                lastField[Width + 1, row] = 0;
            }
            for (int col = 1; col <= Width; col++)
            {
                for (int row = 1; row <= Height; row++)
                {
                    currentField[col, row] = rand.Next(2);

                }
            }

        }
        private void DrawField()
        {
            for (int col = 0; col <= Width + 1; col++)
            {
                for (int row = 0; row <= Height + 1; row++)
                {
                    if (currentField[col, row] == 0)
                    {
                        DrawEmptyCell(col, row);
                    }
                    else
                    {
                        DrawAliveCell(col, row);
                    }


                }
            }

            this.Refresh();
        }
        private void DrawEmptyCell(int col, int row)
        {
            var x = col * CellSize + 1;
            var y = row * CellSize + 1;

            g.DrawRectangle(pen, x, y, CellSize, CellSize);
            g.FillRectangle(DeadBrush, x + 2, y + 2, CellSize - 2, CellSize - 2);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            RefreshField();
            DrawField();
        }

        private void DrawAliveCell(int col, int row)
        {
            var x = col * CellSize + 1;
            var y = row * CellSize + 1;

            g.DrawRectangle(pen, x, y, CellSize, CellSize);
            g.FillRectangle(AliveBrush, x + 2, y + 2, CellSize - 2, CellSize - 2);

        }

        private void RefreshField()
        {
            for (int col = 1; col <= Width; col++)
            {
                for (int row = 1; row <= Height; row++)
                {
                    lastField[col, row] = currentField[col, row];


                }
            }
            RefillField();
        }
        private void RefillField()
        {
            for (int col = 1; col <= Width; col++)
            {
                for (int row = 1; row <= Height; row++)
                {
                    if (lastField[col, row] == 0)
                    {
                        if (GetEmptyCellStatus(col, row))
                        {
                            currentField[col, row] = 1;
                        }
                    }
                    else
                    {
                        if (!GetAliveCellStatus(col, row))
                        {
                            currentField[col, row] = 0;
                        }
                    }




                }
            }
        }
        private bool GetEmptyCellStatus(int col, int row)
        {
            int n = 0;
            for (int i = col - 1; i <= col + 1; i++)
            {
                for (int j = row - 1; j <= row + 1; j++)
                {
                    if (lastField[i, j] == 1)
                    {
                        n++;
                    }
                }
            }
            if (n == 3) return true;
            return false;
        }
        private bool GetAliveCellStatus(int col, int row)
        {
            int n = 0;
            for (int i = col - 1; i <= col + 1; i++)
            {
                for (int j = row - 1; j <= row + 1; j++)
                {
                    if (lastField[i, j] == 1)
                    {
                        n++;
                    }
                }
            }
            n--;
            if (n > 3 || n < 2) return false;
            return true;

        }
    }
}
