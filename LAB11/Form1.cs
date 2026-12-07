using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB11
{
    public partial class Form1 : Form
    {
        TextBox textBoxNote;
        Label labelStatus;
        ListBox listBoxNotes;

        string noteShopping = "";
        string noteStudy = "";
        string noteIdeas = "";

        public Form1()
        {
            InitializeComponent();

            this.Text = "Мои заметки";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel panelTop = new Panel();
            panelTop.Height = 70;
            panelTop.Dock = DockStyle.Top;
            panelTop.BackColor = Color.LightPink;
            Label labelTitle = new Label();
            labelTitle.Text = "МОИ ЗАМЕТКИ";
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            labelTitle.Font = new Font("Arial", 18, FontStyle.Bold);
            panelTop.Controls.Add(labelTitle);

            Panel panelBottom = new Panel();
            panelBottom.Height = 35;
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.BackColor = Color.LightBlue;
            labelStatus = new Label();
            labelStatus.Text = "Готово";
            labelStatus.Dock = DockStyle.Fill;
            labelStatus.TextAlign = ContentAlignment.MiddleLeft;
            panelBottom.Controls.Add(labelStatus);

            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.Orientation = Orientation.Vertical;
            split.SplitterDistance = 250;

            listBoxNotes = new ListBox();
            listBoxNotes.Dock = DockStyle.Fill;
            listBoxNotes.Items.Add("Покупки");
            listBoxNotes.Items.Add("Учёба");
            listBoxNotes.Items.Add("Идеи");
            listBoxNotes.SelectedIndex = 0;
            listBoxNotes.SelectedIndexChanged += listBoxNotes_SelectedIndexChanged;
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
            flow.Height = 60;
            flow.Padding = new Padding(5);
            flow.WrapContents = false;
            Button buttonSave = new Button();
            buttonSave.Text = "Сохранить";
            buttonSave.AutoSize = true;
            Button buttonClear = new Button();
            buttonClear.Text = "Очистить";
            buttonClear.AutoSize = true;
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

        private void listBoxNotes_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listBoxNotes.SelectedIndex == 0)
            {
                textBoxNote.Text = noteShopping;
                labelStatus.Text = "Открыта заметка: Покупки";
            }

            if (listBoxNotes.SelectedIndex == 1)
            {
                textBoxNote.Text = noteStudy;
                labelStatus.Text = "Открыта заметка: Учёба";
            }

            if (listBoxNotes.SelectedIndex == 2)
            {
                textBoxNote.Text = noteIdeas;
                labelStatus.Text = "Открыта заметка: Идеи";
            }
        }

        private void buttonSave_Click(object? sender, EventArgs e)
        {
            if (listBoxNotes.SelectedIndex == 0)
            {
                noteShopping = textBoxNote.Text;
            }

            if (listBoxNotes.SelectedIndex == 1)
            {
                noteStudy = textBoxNote.Text;
            }

            if (listBoxNotes.SelectedIndex == 2)
            {
                noteIdeas = textBoxNote.Text;
            }

            labelStatus.Text = "Заметка сохранена";
        }

        private void buttonClear_Click(object? sender, EventArgs e)
        {
            textBoxNote.Clear();

            if (listBoxNotes.SelectedIndex == 0)
            {
                noteShopping = "";
            }

            if (listBoxNotes.SelectedIndex == 1)
            {
                noteStudy = "";
            }

            if (listBoxNotes.SelectedIndex == 2)
            {
                noteIdeas = "";
            }

            labelStatus.Text = "Заметка очищена";
        }
    }
}
