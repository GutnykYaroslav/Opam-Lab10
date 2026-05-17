namespace Opam_Lab10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += new EventHandler(Form1_Load);
        }

       
        private void Form1_Load(object? sender, EventArgs e)
        {
            GenerateRandomControls();
            CountControls();
        }

        private void GenerateRandomControls()
        {
            Random rnd = new Random();
            int controlsCount = rnd.Next(5, 15);
            int currentY = 10;

            for (int i = 0; i < controlsCount; i++)
            {
                int type = rnd.Next(3);

              
                Control? newControl = null;

                if (type == 0)
                {
                    newControl = new Button();
                   
                    (newControl as Button)!.Text = "Кнопка " + (i + 1);
                }
                else if (type == 1)
                {
                    newControl = new TextBox();
                    (newControl as TextBox)!.Text = "Текст " + (i + 1);
                }
                else if (type == 2)
                {
                    newControl = new Label();
                    (newControl as Label)!.Text = "Напис " + (i + 1);
                }

                if (newControl != null)
                {
                    newControl.Location = new Point(10, currentY);
                    newControl.Size = new Size(150, 25);
                    newControl.Parent = this;

                    currentY += 35;
                }
            }
        }

        private void CountControls()
        {
            int buttonCount = 0;
            int textBoxCount = 0;
            int labelCount = 0;

            foreach (Control c in this.Controls)
            {
                if (c is Button)
                {
                    buttonCount++;
                }
                else if (c is TextBox)
                {
                    textBoxCount++;
                }
                else if (c is Label)
                {
                    labelCount++;
                }
            }

            string info = $"Всього елементів: {this.Controls.Count}\n\n" +
                          $"Кнопок (Button): {buttonCount}\n" +
                          $"Текстових полів (TextBox): {textBoxCount}\n" +
                          $"Написів (Label): {labelCount}";

            MessageBox.Show(info, "Інформація про типи елементів");
        }
    }
}
