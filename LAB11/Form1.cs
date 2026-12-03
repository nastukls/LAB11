using System;
using System.Drawing;
using System.Windows.Forms;
  

namespace LAB11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Button button = new Button();
            button.Text = "Сохранить";
            button.Location = new Point(250, 150);
            button.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.Controls.Add(button);
        }
    }
}
