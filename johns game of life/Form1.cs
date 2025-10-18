using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace johns_game_of_life
{
    public partial class Form1 : Form
    {

        int size;
        int[,] board;
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            size = Convert.ToInt32(textBox1.Text);
            createtextboxes();
            board = new int[size,size];
        }
        private void createtextboxes()
        {
            int x = 20;
            int y = 80;
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    TextBox tb = new TextBox();
                    tb.Width = 50;
                    tb.Font = new Font("Arial", 20);
                    tb.Name = $"tb_{i}_{j}";
                    tb.Text = "0";
                    tb.Location = new Point(x, y);
                    this.Controls.Add(tb);

                    y += 80;
                }

                x = 20;
                y += 50;

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {

                    int ng = calculatenearcells(i,j);
                    int res = decidewhattodo(ng);
                    board[i,j] = res;
                }


            }
            updatetextboxes();
        }

        private void updatetextboxes()
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; i++)
                {
                    this.Controls[$"tb_{i}_{j}"].Text = board[i,j].ToString();
                }
            }
        }

        private int decidewhattodo(int ng)
        {
            if ((ng == 2) || (ng == 3))
            {
                return 1;

            }else
            {
                return 0;
            }
        }

        private int calculatenearcells(int i, int j)
        {
            int sum = 0;
            //left 
            if (j-1 >= 0) 
            
            {
                sum += Convert.ToInt32(this.Controls[$"tb_{i}_{j - 1}"].Text);
            }

            //right
            if (j + 1 < size)

            {
                sum += Convert.ToInt32(this.Controls[$"tb_{i}_{j + 1}"].Text);
            }

            //up
            
            if (i - 1 >= 0)

            {
                sum += Convert.ToInt32(this.Controls[$"tb_{i}_{i - 1}"].Text);
            }

            //down
            if (i + 1 < size)

            {
                sum += Convert.ToInt32(this.Controls[$"tb_{i}_{i + 1}"].Text);
            }

            //up left 
            if ((i - 1 >= 0) & (j - 1 >= 0))

            {
                sum += Convert.ToInt32(this.Controls[$"tb_{i-1}_{j - 1}"].Text);
            }

            //up right
           
            if ((i - 1 >= 0) & (j + 1 < size))

            {
                sum += Convert.ToInt32(this.Controls[$"tb_{i - 1}_{j + 1}"].Text);
            }

            // down right

            if ((i + 1 < size) & (j + 1 < size))

            {
                sum += Convert.ToInt32(this.Controls[$"tb_{i + 1}_{j + 1}"].Text);
            }

            // down left

            if ((i + 1 < size) & (j - 1 >= 0))

            {
                sum += Convert.ToInt32(this.Controls[$"tb_{i + 1}_{j - 1}"].Text);
            }

            return sum;
        }
    }
}
