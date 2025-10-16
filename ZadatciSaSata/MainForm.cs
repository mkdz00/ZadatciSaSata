using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace ZadatciSaSata
{
    public class MainForm:Form
    {
        TextBox ime = new TextBox();
        TextBox lozinka = new TextBox();
        Button PrijavaButton = new Button();
        Label Ime = new Label();
        Label Lozinka = new Label();
        public MainForm() 
        {
            ime.Location = new System.Drawing.Point(20, 20);
            ime.Size = new System.Drawing.Size(200, 20);

            Ime.Text = "Korisnicko ime:";
            Ime.Location= new System.Drawing.Point(20, 5);

            lozinka.Location = new System.Drawing.Point(20, 60);
            lozinka.Size = new System.Drawing.Size(200, 20);

            Lozinka.Text = "Lozinka:";
            Lozinka.Location = new System.Drawing.Point(20, 45);

            PrijavaButton.Text = "Prijava";
            PrijavaButton.Location = new System.Drawing.Point(80, 100);

            this.Controls.Add(PrijavaButton);
            this.Controls.Add(ime);
            this.Controls.Add(lozinka);
            this.Controls.Add(Ime);
            this.Controls.Add(Lozinka);

            PrijavaButton.Click += PrijavaButton_Click;
        }

        private void PrijavaButton_Click(object sender, EventArgs e) 
        {
            string korisnickoime = ime.Text;
            string lozinkaa = lozinka.Text;

            if (lozinkaa == "1234" && korisnickoime=="a")
            {
                MessageBox.Show("Uspjesna prijava");
            }
               


        }
    }
}
