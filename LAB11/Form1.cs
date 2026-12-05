using System;
using System.Drawing;
using System.Windows.Forms;
  

namespace LAB11
{
    public partial class Form1 : Form
    {
        TextBox textBoxNote;
        Label labelStatus;
        public Form1()
        {
            InitializeComponent();

            this.Text = "Мои заметки";
            this.Size = new Size(900, 600);
            this.MinimumSize = new Size(700, 450);

            Panel panelTop = new Panel();
            panelTop.Height = 60;
            panelTop.Dock = DockStyle.Top;
            panelTop.BackColor = Color.LightSteelBlue;

            Label labelTitle = new Label();
            labelTitle.Text = "МОИ ЗАМЕТКИ";
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            labelTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            panelTop.Controls.Add(labelTitle);

            Panel panelBottom = new Panel();
            panelBottom.Height = 30;
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.BackColor = Color.LightGray;

            labelStatus = new Label();
            labelStatus.Text = "Готово";
            labelStatus.Dock = DockStyle.Fill;
            labelStatus.TextAlign = ContentAlignment.MiddleLeft;
            panelBottom.Controls.Add(labelStatus);

            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.SplitterDistance = 200;

            ListBox listBoxNotes = new ListBox();
            listBoxNotes.Dock = DockStyle.Fill;
            listBoxNotes.Items.Add("Покупки");
            listBoxNotes.Items.Add("Учёба");
            listBoxNotes.Items.Add("Идеи");
            split.Panel1.Controls.Add(listBoxNotes);

            TabControl tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            TabPage pageNotes = new TabPage("Заметки");
            TabPage pageAbout = new TabPage("О программе");

            GroupBox groupBox = new GroupBox();
            groupBox.Text = "Текст заметки";
            groupBox.Dock = DockStyle.Fill;
            groupBox.Padding = new Padding(10);

            textBoxNote = new TextBox();
            textBoxNote.Multiline = true;
            textBoxNote.ScrollBars = ScrollBars.Vertical;
            textBoxNote.Dock = DockStyle.Fill;

            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Bottom;
            flow.Height = 45;
            flow.FlowDirection = FlowDirection.LeftToRight;
            Button buttonSave = new Button();
            buttonSave.Text = "Сохранить";
            buttonSave.Size = new Size(100, 30);
            Button buttonClear = new Button();
            buttonClear.Text = "Очистить";
            buttonClear.Size = new Size(100, 30);

            flow.Controls.Add(buttonSave);
            flow.Controls.Add(buttonClear);

            groupBox.Controls.Add(textBoxNote);
            groupBox.Controls.Add(flow);

            pageNotes.Controls.Add(groupBox);

            Label labelAbout = new Label();
            labelAbout.Text = "Приложение для создания заметок";
            labelAbout.Dock = DockStyle.Fill;
            labelAbout.TextAlign = ContentAlignment.MiddleCenter;
            pageAbout.Controls.Add(labelAbout);

            tabControl.TabPages.Add(pageNotes);
            tabControl.TabPages.Add(pageAbout);

            split.Panel2.Controls.Add(tabControl);

            this.Controls.Add(split);
            this.Controls.Add(panelBottom);
            this.Controls.Add(panelTop);

            buttonSave.Click += buttonSave_Click;

            buttonClear.Click += buttonClear_Click;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            labelStatus.Text = "Заметка сохранена";
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxNote.Clear();
            labelStatus.Text = "Поле очищено";
        }
    }
}
