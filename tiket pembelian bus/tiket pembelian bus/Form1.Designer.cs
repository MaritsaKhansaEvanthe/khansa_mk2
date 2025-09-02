namespace tiket_pembelian_bus
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            cbtahun = new ComboBox();
            cbbulan = new ComboBox();
            cbjam = new ComboBox();
            cbkelas = new ComboBox();
            cbtujuan = new ComboBox();
            txttanggal = new TextBox();
            txthandphone = new TextBox();
            txtnama = new TextBox();
            txtjumlah = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox2 = new GroupBox();
            tahun = new Label();
            bulan = new Label();
            label9 = new Label();
            jumlahh = new Label();
            label23 = new Label();
            totall = new Label();
            diskonn = new Label();
            hargaa = new Label();
            jam = new Label();
            tanggal = new Label();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            kelas = new Label();
            handphone = new Label();
            tujuan = new Label();
            nama = new Label();
            groupBox3 = new GroupBox();
            label10 = new Label();
            label1 = new Label();
            btpesan = new Button();
            btclear = new Button();
            btexit = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbtahun);
            groupBox1.Controls.Add(cbbulan);
            groupBox1.Controls.Add(cbjam);
            groupBox1.Controls.Add(cbkelas);
            groupBox1.Controls.Add(cbtujuan);
            groupBox1.Controls.Add(txttanggal);
            groupBox1.Controls.Add(txthandphone);
            groupBox1.Controls.Add(txtnama);
            groupBox1.Controls.Add(txtjumlah);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 67);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(830, 218);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Pemesanan Tiket";
            // 
            // cbtahun
            // 
            cbtahun.FormattingEnabled = true;
            cbtahun.Items.AddRange(new object[] { "2017", "2018", "2019", "2020", "2021", "2022", "2023", "2024", "2025" });
            cbtahun.Location = new Point(358, 120);
            cbtahun.Name = "cbtahun";
            cbtahun.Size = new Size(77, 33);
            cbtahun.TabIndex = 15;
            cbtahun.SelectedIndexChanged += comboBox5_SelectedIndexChanged;
            // 
            // cbbulan
            // 
            cbbulan.FormattingEnabled = true;
            cbbulan.Items.AddRange(new object[] { "januari", "februari", "maret", "april", "mei", "juni", "juli", "agustus", "september", "oktober", "november ", "desember" });
            cbbulan.Location = new Point(274, 120);
            cbbulan.Name = "cbbulan";
            cbbulan.Size = new Size(73, 33);
            cbbulan.TabIndex = 14;
            // 
            // cbjam
            // 
            cbjam.FormattingEnabled = true;
            cbjam.Items.AddRange(new object[] { "07.00", "08.30", "10.30", "13.00", "14.30", "16.30" });
            cbjam.Location = new Point(202, 168);
            cbjam.Name = "cbjam";
            cbjam.Size = new Size(162, 33);
            cbjam.TabIndex = 13;
            // 
            // cbkelas
            // 
            cbkelas.FormattingEnabled = true;
            cbkelas.Items.AddRange(new object[] { "Ekonomi", "Bisnis" });
            cbkelas.Location = new Point(607, 68);
            cbkelas.Name = "cbkelas";
            cbkelas.Size = new Size(182, 33);
            cbkelas.TabIndex = 12;
            cbkelas.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // cbtujuan
            // 
            cbtujuan.FormattingEnabled = true;
            cbtujuan.Items.AddRange(new object[] { "Jakarta", "Semarang", "Bandung", "Yogyakarta" });
            cbtujuan.Location = new Point(607, 22);
            cbtujuan.Name = "cbtujuan";
            cbtujuan.Size = new Size(182, 33);
            cbtujuan.TabIndex = 11;
            cbtujuan.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // txttanggal
            // 
            txttanggal.Location = new Point(223, 120);
            txttanggal.Name = "txttanggal";
            txttanggal.Size = new Size(41, 31);
            txttanggal.TabIndex = 10;
            txttanggal.TextChanged += textBox4_TextChanged;
            // 
            // txthandphone
            // 
            txthandphone.Location = new Point(202, 76);
            txthandphone.Name = "txthandphone";
            txthandphone.Size = new Size(150, 31);
            txthandphone.TabIndex = 9;
            // 
            // txtnama
            // 
            txtnama.Location = new Point(202, 25);
            txtnama.Name = "txtnama";
            txtnama.Size = new Size(150, 31);
            txtnama.TabIndex = 8;
            txtnama.TextChanged += textBox2_TextChanged;
            // 
            // txtjumlah
            // 
            txtjumlah.Location = new Point(607, 123);
            txtjumlah.Name = "txtjumlah";
            txtjumlah.Size = new Size(150, 31);
            txtjumlah.TabIndex = 7;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(471, 126);
            label8.Name = "label8";
            label8.Size = new Size(109, 25);
            label8.TabIndex = 6;
            label8.Text = "Jumlah Tiket";
            label8.Click += label8_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(471, 71);
            label7.Name = "label7";
            label7.Size = new Size(52, 25);
            label7.TabIndex = 5;
            label7.Text = "Kelas";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(471, 27);
            label6.Name = "label6";
            label6.Size = new Size(64, 25);
            label6.TabIndex = 4;
            label6.Text = "Tujuan";
            label6.Click += label6_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 171);
            label5.Name = "label5";
            label5.Size = new Size(181, 25);
            label5.TabIndex = 3;
            label5.Text = "Jam Pemberangkatan";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 123);
            label4.Name = "label4";
            label4.Size = new Size(211, 25);
            label4.TabIndex = 2;
            label4.Text = "Tanggal Pemberangkatan";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 79);
            label3.Name = "label3";
            label3.Size = new Size(168, 25);
            label3.TabIndex = 1;
            label3.Text = "Nomor Handphone";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 31);
            label2.Name = "label2";
            label2.Size = new Size(134, 25);
            label2.TabIndex = 0;
            label2.Text = "Nama Pemesan";
            label2.Click += label2_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tahun);
            groupBox2.Controls.Add(bulan);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(jumlahh);
            groupBox2.Controls.Add(label23);
            groupBox2.Controls.Add(totall);
            groupBox2.Controls.Add(diskonn);
            groupBox2.Controls.Add(hargaa);
            groupBox2.Controls.Add(jam);
            groupBox2.Controls.Add(tanggal);
            groupBox2.Controls.Add(label17);
            groupBox2.Controls.Add(label16);
            groupBox2.Controls.Add(label15);
            groupBox2.Controls.Add(label14);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(kelas);
            groupBox2.Controls.Add(handphone);
            groupBox2.Controls.Add(tujuan);
            groupBox2.Controls.Add(nama);
            groupBox2.Location = new Point(12, 301);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(420, 272);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Detail Tiket";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // tahun
            // 
            tahun.AutoSize = true;
            tahun.Location = new Point(223, 112);
            tahun.Name = "tahun";
            tahun.Size = new Size(19, 25);
            tahun.TabIndex = 10;
            tahun.Text = "-";
            // 
            // bulan
            // 
            bulan.AutoSize = true;
            bulan.Location = new Point(183, 112);
            bulan.Name = "bulan";
            bulan.Size = new Size(19, 25);
            bulan.TabIndex = 17;
            bulan.Text = "-";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(177, 122);
            label9.Name = "label9";
            label9.Size = new Size(0, 25);
            label9.TabIndex = 16;
            // 
            // jumlahh
            // 
            jumlahh.AutoSize = true;
            jumlahh.Location = new Point(320, 140);
            jumlahh.Name = "jumlahh";
            jumlahh.Size = new Size(19, 25);
            jumlahh.TabIndex = 15;
            jumlahh.Text = "-";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(238, 140);
            label23.Name = "label23";
            label23.Size = new Size(76, 25);
            label23.TabIndex = 14;
            label23.Text = "Jumlah :";
            label23.Click += label23_Click;
            // 
            // totall
            // 
            totall.AutoSize = true;
            totall.Location = new Point(146, 242);
            totall.Name = "totall";
            totall.Size = new Size(19, 25);
            totall.TabIndex = 13;
            totall.Text = "-";
            totall.Click += label22_Click;
            // 
            // diskonn
            // 
            diskonn.AutoSize = true;
            diskonn.Location = new Point(146, 213);
            diskonn.Name = "diskonn";
            diskonn.Size = new Size(19, 25);
            diskonn.TabIndex = 12;
            diskonn.Text = "-";
            diskonn.Click += label21_Click;
            // 
            // hargaa
            // 
            hargaa.AutoSize = true;
            hargaa.Location = new Point(146, 182);
            hargaa.Name = "hargaa";
            hargaa.Size = new Size(19, 25);
            hargaa.TabIndex = 11;
            hargaa.Text = "-";
            hargaa.Click += label20_Click;
            // 
            // jam
            // 
            jam.AutoSize = true;
            jam.Location = new Point(146, 140);
            jam.Name = "jam";
            jam.Size = new Size(19, 25);
            jam.TabIndex = 10;
            jam.Text = "-";
            jam.Click += label19_Click;
            // 
            // tanggal
            // 
            tanggal.AutoSize = true;
            tanggal.Location = new Point(146, 112);
            tanggal.Name = "tanggal";
            tanggal.Size = new Size(19, 25);
            tanggal.TabIndex = 9;
            tanggal.Text = "-";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(7, 242);
            label17.Name = "label17";
            label17.Size = new Size(111, 25);
            label17.TabIndex = 8;
            label17.Text = "Total Bayar : ";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(7, 213);
            label16.Name = "label16";
            label16.Size = new Size(76, 25);
            label16.TabIndex = 7;
            label16.Text = "Diskon :";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(6, 182);
            label15.Name = "label15";
            label15.Size = new Size(111, 25);
            label15.TabIndex = 6;
            label15.Text = "Total Harga :";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(7, 140);
            label14.Name = "label14";
            label14.Size = new Size(52, 25);
            label14.TabIndex = 5;
            label14.Text = "Jam :";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(6, 112);
            label13.Name = "label13";
            label13.Size = new Size(82, 25);
            label13.TabIndex = 4;
            label13.Text = "Tanggal :";
            label13.Click += label13_Click;
            // 
            // kelas
            // 
            kelas.AutoSize = true;
            kelas.Location = new Point(146, 67);
            kelas.Name = "kelas";
            kelas.Size = new Size(36, 25);
            kelas.TabIndex = 3;
            kelas.Text = " / -";
            // 
            // handphone
            // 
            handphone.AutoSize = true;
            handphone.Location = new Point(165, 42);
            handphone.Name = "handphone";
            handphone.Size = new Size(31, 25);
            handphone.TabIndex = 2;
            handphone.Text = "/ -";
            handphone.Click += label11_Click;
            // 
            // tujuan
            // 
            tujuan.AutoSize = true;
            tujuan.Location = new Point(6, 66);
            tujuan.Name = "tujuan";
            tujuan.Size = new Size(19, 25);
            tujuan.TabIndex = 1;
            tujuan.Text = "-";
            // 
            // nama
            // 
            nama.AutoSize = true;
            nama.Location = new Point(6, 36);
            nama.Name = "nama";
            nama.Size = new Size(19, 25);
            nama.TabIndex = 0;
            nama.Text = "-";
            nama.Click += label9_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label10);
            groupBox3.Location = new Point(438, 332);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(404, 75);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Informasi";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(23, 35);
            label10.Name = "label10";
            label10.Size = new Size(365, 25);
            label10.TabIndex = 0;
            label10.Text = "jika pembelian tiket 3 atau lebih diskon 10 %";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Banner", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(338, 24);
            label1.Name = "label1";
            label1.Size = new Size(178, 40);
            label1.TabIndex = 3;
            label1.Text = "POMAJURAYA";
            label1.Click += label1_Click;
            // 
            // btpesan
            // 
            btpesan.Location = new Point(451, 432);
            btpesan.Name = "btpesan";
            btpesan.Size = new Size(112, 34);
            btpesan.TabIndex = 4;
            btpesan.Text = "&PESAN";
            btpesan.UseVisualStyleBackColor = true;
            btpesan.Click += btpesan_Click;
            // 
            // btclear
            // 
            btclear.Location = new Point(592, 434);
            btclear.Name = "btclear";
            btclear.Size = new Size(112, 34);
            btclear.TabIndex = 5;
            btclear.Text = "&CLEAR";
            btclear.UseVisualStyleBackColor = true;
            btclear.Click += btclear_Click;
            // 
            // btexit
            // 
            btexit.Location = new Point(730, 432);
            btexit.Name = "btexit";
            btexit.Size = new Size(112, 34);
            btexit.TabIndex = 6;
            btexit.Text = "&EXIT";
            btexit.UseVisualStyleBackColor = true;
            btexit.Click += btexit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(854, 585);
            Controls.Add(btexit);
            Controls.Add(btclear);
            Controls.Add(btpesan);
            Controls.Add(label1);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label label1;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txttanggal;
        private TextBox txthandphone;
        private TextBox txtnama;
        private TextBox txtjumlah;
        private ComboBox cbkelas;
        private ComboBox cbtujuan;
        private ComboBox cbjam;
        private ComboBox cbtahun;
        private ComboBox cbbulan;
        private Label label23;
        private Label totall;
        private Label diskonn;
        private Label hargaa;
        private Label jam;
        private Label tanggal;
        private Label label17;
        private Label label16;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label kelas;
        private Label handphone;
        private Label tujuan;
        private Label nama;
        private Label jumlahh;
        private Label tahun;
        private Label bulan;
        private Label label9;
        private Label label10;
        private Button btpesan;
        private Button btclear;
        private Button btexit;
    }
}
