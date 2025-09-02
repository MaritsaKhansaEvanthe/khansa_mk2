namespace tiket_pembelian_bus
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void btpesan_Click(object sender, EventArgs e)
        {
            double harga = 0, total = 0, diskon = 0;
            int jumlah = 0;

            // Tentukan harga berdasarkan tujuan & kelas
            if (cbtujuan.Text == "Jakarta" && cbkelas.Text == "Ekonomi") harga = 30000;
            else if (cbtujuan.Text == "Jakarta" && cbkelas.Text == "Bisnis") harga = 40000;
            else if (cbtujuan.Text == "Semarang" && cbkelas.Text == "Ekonomi") harga = 40000;
            else if (cbtujuan.Text == "Semarang" && cbkelas.Text == "Bisnis") harga = 50000;
            else if (cbtujuan.Text == "Bandung" && cbkelas.Text == "Ekonomi") harga = 40000;
            else if (cbtujuan.Text == "Bandung" && cbkelas.Text == "Bisnis") harga = 50000;
            else if (cbtujuan.Text == "Yogyakarta" && cbkelas.Text == "Ekonomi") harga = 55000;
            else if (cbtujuan.Text == "Yogyakarta" && cbkelas.Text == "Bisnis") harga = 65000;

            // Ambil jumlah tiket
            int.TryParse(txtjumlah.Text, out jumlah);

            total = harga * jumlah;

            // Diskon jika >= 3 tiket
            if (jumlah >= 3)
            {
                diskon = total * 0.1;
                total -= diskon;
            }

            // Tampilkan hasil di label detail
            nama.Text = txtnama.Text;
            handphone.Text = txthandphone.Text;
            tujuan.Text = cbtujuan.Text;
            kelas.Text = cbkelas.Text;
            jumlahh.Text = txtjumlah.Text;
            tanggal.Text = txttanggal.Text + " - " + cbbulan.Text + " - " + cbtahun.Text;
            jam.Text = cbjam.Text;
            hargaa.Text = harga.ToString("Rp 40");
            diskonn.Text = diskon.ToString("Rp 10%");
            totall.Text = total.ToString("Rp 160");
        }

        private void btclear_Click(object sender, EventArgs e)
        {

            // Kosongkan semua input
            txtnama.Text = "";
            txthandphone.Text = "";
            txtjumlah.Text = "";
            txttanggal.Text = "";
            cbbulan.Text = "";
            cbtahun.Text = "";
            cbjam.Text = "";
            cbtujuan.Text = "";
            cbkelas.Text = "";

            // Kosongkan label hasil
            nama.Text = "-";
            handphone.Text = "-";
            tujuan.Text = "-";
            kelas.Text = "-";
            jumlahh.Text = "-";
            tanggal.Text = "-";
            jam.Text = "-";
            hargaa.Text = "-";
            diskonn.Text = "-";
            totall.Text = "-";

            txtnama.Focus();
        }

        private void btexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
