namespace EsaldiaBatu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Esaldia esaldia = new Esaldia();
        private void btnHitz1_Click(object sender, EventArgs e)
        {
            esaldia.setEsaldia1(txtHitza.Text);
            btnHitz1.Enabled = false;
            btnHitz2.Enabled = true;
        }
        private void btnHitz2_Click(object sender, EventArgs e)
        {
            esaldia.setEsaldia2(txtHitza.Text);
            btnHitz2.Enabled = false;
            btnHitz3.Enabled = true;
        }
        private void btnHitz3_Click(object sender, EventArgs e)
        {
            esaldia.setEsaldia3(txtHitza.Text);
            btnHitz3.Enabled = false;
            btnHitz4.Enabled = true;
        }
        private void btnHitz4_Click(object sender, EventArgs e)
        {
            esaldia.setEsaldia4(txtHitza.Text);
            btnHitz4.Enabled = false;
            btnHitz5.Enabled = true;
        }
        private void btnHitz5_Click(object sender, EventArgs e)
        {
            esaldia.setEsaldia5(txtHitza.Text);
            btnHitz5.Enabled = false;
            btnHitz6.Enabled = true;
        }
        private void btnHitz6_Click(object sender, EventArgs e)
        {
            esaldia.setEsaldia6(txtHitza.Text);
            btnHitz6.Enabled = false;
        }
        private void btnLotu_Click(object sender, EventArgs e)
        {
        }
    }
    internal class Esaldia
    {
        public String Hitz1 { get; set;}
        public String Hitz2 { get; set;}
        public String Hitz3 { get; set;}
        public String Hitz4 { get; set;}
        public String Hitz5 { get; set;}
        public String Hitz6 { get; set;}
        public Esaldia()
        {
            this.Hitz1 = "";
            this.Hitz2 = "";
            this.Hitz3 = "";
            this.Hitz4 = "";
            this.Hitz5 = "";
            this.Hitz6 = "";
        }
        public void setEsaldia1(string hitz1)
        {
            this.Hitz1 = hitz1;
        }
        public void setEsaldia2(string hitz2)
        {
            this.Hitz3 = hitz2;
        }
        public void setEsaldia3(string hitz3)
        {
            this.Hitz3 = hitz3;
        }
        public void setEsaldia4(string hitz4)
        {
            this.Hitz4 = hitz4;
        }
        public void setEsaldia5(string hitz5)
        {
            this.Hitz5 = hitz5;
        }
        public void setEsaldia6(string hitz6)
        {
            this.Hitz6 = hitz6;
        }
        public String Lotu()
        {
            return Hitz1 + " " + Hitz2 + " " + Hitz3 + " " + Hitz4 + " " + Hitz5 + " " + Hitz6;
        }
    }
}
