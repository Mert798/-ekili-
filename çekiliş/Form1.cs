namespace çekiliş
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonKatil_Click(object sender, EventArgs e)
        {
            List<string> katilimcilar = new List<string> { };



            for (int i = 0; i < katilimcilar.Count; i++) ;

            string text = textBoxkatililanlar.Text;


            if (!string.IsNullOrWhiteSpace(text))

            {
                listBoxkatilanlar.Items.Add(text);
                textBoxkatililanlar.Clear();
            }
            else
            {
                MessageBox.Show("Lütfen Geçerli Metin Girin");
           


            }
        }

        private void buttonCek_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            List<string> hediyeler = new List<string> { "Akıllı Saat", "Tablet", "Telefon", "Kasa", "Monitor", "Kulaklık" };



            for (int i = 0; i < hediyeler.Count; i++) 
            {
                listBoxhediyeler.Items.Add(hediyeler[i]);

            int j = random.Next(hediyeler.Count);

                string temp = hediyeler[i];
                hediyeler[i] = hediyeler[j];
                hediyeler[j] = temp;
              
             
            }

        }
    }
}
