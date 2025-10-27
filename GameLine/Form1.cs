using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
//using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameLine
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Inital();
        }
        public int a = 0;
        Label firstIcon = null;
        Label secondIcon = null;
        public Random random = new Random();
        public List<string> icons = new List<string>()
        {
            "p","p","z","z",",",",","@","@",
            "P","P","Z","Z","A","A","w","w"
        };

        /// <summary>
        /// 初始化游戏界面
        /// </summary>
        public void Inital()
        {
            //foreach (Control control in tableLayoutPanel1.Controls)
            //{
            //    int randomNum = random.Next(icons.Count);
            //    if (control is Label label)
            //    {
            //        label.Text = icons[randomNum];
            //        label.ForeColor = label.BackColor;
            //        icons.RemoveAt(randomNum);
            //    }
            //}
            //和上面等效，在这里测试下仓库功能
            foreach (var item in tableLayoutPanel1.Controls.OfType<Label>())
            {
                int randomNum = random.Next(icons.Count);
                item.Text = icons[randomNum];
                item.ForeColor = item.BackColor;
                icons.RemoveAt(randomNum);

            }
        }


        private void label1_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled == true)
            {
                return;
            }
            Label clickLabel = sender as Label;
            if (clickLabel != null)
            {
                if (clickLabel.ForeColor == Color.Black)
                    return;

                if (firstIcon == null)
                {
                    firstIcon = clickLabel;
                    firstIcon.ForeColor = Color.Black;
                    return;
                }


                secondIcon = clickLabel;
                secondIcon.ForeColor = Color.Black;

                GetGameSuccess();

                if (firstIcon.Text == secondIcon.Text)
                {
                    firstIcon = null;
                    secondIcon = null;
                    return;
                }

                timer1.Start();
            }

        }

        public void GetGameSuccess()
        {
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                if (control is Label label)
                {
                    if (label.ForeColor == label.BackColor)
                    {
                        return;
                    }
                }
            }
            MessageBox.Show("你是最帅的", "成功");
            this.Close();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            firstIcon.ForeColor = firstIcon.BackColor;
            secondIcon.ForeColor = secondIcon.BackColor;

            firstIcon = null;
            secondIcon = null;
        }
    }
}
