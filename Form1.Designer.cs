namespace catatan_kontak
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
            label1 = new Label();
            inpt_name = new TextBox();
            inpt_noHp = new TextBox();
            inpt_email = new TextBox();
            Nama = new Label();
            label2 = new Label();
            label3 = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            btn_tambah = new Button();
            list_kontak = new ListBox();
            btn_hapus = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(270, 9);
            label1.Name = "label1";
            label1.Size = new Size(260, 38);
            label1.TabIndex = 0;
            label1.Text = "CATATAN KONTAK";
            label1.Click += label1_Click;
            // 
            // inpt_name
            // 
            inpt_name.Location = new Point(147, 77);
            inpt_name.Multiline = true;
            inpt_name.Name = "inpt_name";
            inpt_name.Size = new Size(219, 34);
            inpt_name.TabIndex = 1;
            // 
            // inpt_noHp
            // 
            inpt_noHp.Location = new Point(147, 135);
            inpt_noHp.Multiline = true;
            inpt_noHp.Name = "inpt_noHp";
            inpt_noHp.Size = new Size(219, 34);
            inpt_noHp.TabIndex = 2;
            // 
            // inpt_email
            // 
            inpt_email.Location = new Point(147, 193);
            inpt_email.Multiline = true;
            inpt_email.Name = "inpt_email";
            inpt_email.Size = new Size(219, 34);
            inpt_email.TabIndex = 3;
            // 
            // Nama
            // 
            Nama.AutoSize = true;
            Nama.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Nama.Location = new Point(50, 86);
            Nama.Name = "Nama";
            Nama.Size = new Size(64, 25);
            Nama.TabIndex = 4;
            Nama.Text = "Nama";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(50, 144);
            label2.Name = "label2";
            label2.Size = new Size(61, 25);
            label2.TabIndex = 5;
            label2.Text = "NoHp";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(50, 202);
            label3.Name = "label3";
            label3.Size = new Size(61, 25);
            label3.TabIndex = 6;
            label3.Text = "Email";
            // 
            // btn_tambah
            // 
            btn_tambah.BackColor = Color.FromArgb(255, 255, 128);
            btn_tambah.Location = new Point(169, 266);
            btn_tambah.Name = "btn_tambah";
            btn_tambah.Size = new Size(175, 33);
            btn_tambah.TabIndex = 7;
            btn_tambah.Text = "tambah";
            btn_tambah.UseVisualStyleBackColor = false;
            btn_tambah.Click += btn_tambah_Click;
            // 
            // list_kontak
            // 
            list_kontak.FormattingEnabled = true;
            list_kontak.Location = new Point(474, 77);
            list_kontak.Name = "list_kontak";
            list_kontak.Size = new Size(290, 204);
            list_kontak.TabIndex = 8;
            // 
            // btn_hapus
            // 
            btn_hapus.BackColor = Color.Red;
            btn_hapus.ForeColor = SystemColors.ButtonHighlight;
            btn_hapus.Location = new Point(514, 313);
            btn_hapus.Name = "btn_hapus";
            btn_hapus.Size = new Size(175, 33);
            btn_hapus.TabIndex = 9;
            btn_hapus.Text = "Hapus list";
            btn_hapus.UseVisualStyleBackColor = false;
            btn_hapus.Click += btn_hapus_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_hapus);
            Controls.Add(list_kontak);
            Controls.Add(btn_tambah);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Nama);
            Controls.Add(inpt_email);
            Controls.Add(inpt_noHp);
            Controls.Add(inpt_name);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox inpt_name;
        private TextBox inpt_noHp;
        private TextBox inpt_email;
        private Label Nama;
        private Label label2;
        private Label label3;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btn_tambah;
        private ListBox list_kontak;
        private Button btn_hapus;
    }
}
