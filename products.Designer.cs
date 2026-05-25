using System.ComponentModel;

namespace SpooferShark
{
    partial class Products
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(Products));
            Lateral = new Panel();
            homef = new RoundedPanel();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            Logo_load = new PictureBox();
            Fundor = new Panel();
            Product_f_2 = new RoundedPanel();
            Funcionakkk2 = new Label();
            LogoFivem2 = new RoundedPanel();
            Expiration2 = new Label();
            Status2 = new Label();
            LoadCleaner = new RoundedPanel();
            HardwareCleaner_tex = new Label();
            Products_text = new Label();
            Filhododono = new Label();
            Notificacao = new RoundedPanel();
            descri_notfy = new Label();
            Stats_notfy = new Label();
            piroquinha = new RoundedPanel();
            Product_f_1 = new RoundedPanel();
            Funcionakkk = new Label();
            Name_Spoofer = new Label();
            Expiration = new Label();
            Status = new Label();
            LogoFivem = new RoundedPanel();
            LoadSpoofer = new RoundedPanel();
            Lateral.SuspendLayout();
            homef.SuspendLayout();
            ((ISupportInitialize)pictureBox2).BeginInit();
            ((ISupportInitialize)pictureBox1).BeginInit();
            ((ISupportInitialize)Logo_load).BeginInit();
            Fundor.SuspendLayout();
            Product_f_2.SuspendLayout();
            Notificacao.SuspendLayout();
            Product_f_1.SuspendLayout();
            SuspendLayout();
            // 
            // Lateral
            // 
            Lateral.BackColor = Color.FromArgb(15, 15, 15);
            Lateral.Controls.Add(homef);
            Lateral.Controls.Add(pictureBox1);
            Lateral.Controls.Add(Logo_load);
            Lateral.Location = new Point(0, 0);
            Lateral.Name = "Lateral";
            Lateral.Size = new Size(80, 370);
            Lateral.TabIndex = 0;
            // 
            // homef
            // 
            homef.BackColor = Color.FromArgb(19, 19, 19);
            homef.BorderRadius = 14;
            homef.Controls.Add(pictureBox2);
            homef.Location = new Point(12, 74);
            homef.Name = "homef";
            homef.Size = new Size(56, 56);
            homef.TabIndex = 21;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.BackgroundImage = Properties.Resources.arquive;
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(18, 19);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(20, 18);
            pictureBox2.TabIndex = 20;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = Properties.Resources.Untitled;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(32, 324);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(16, 14);
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Logo_load
            // 
            Logo_load.BackColor = Color.Transparent;
            Logo_load.BackgroundImage = Properties.Resources.Logo_Zenix;
            Logo_load.BackgroundImageLayout = ImageLayout.Stretch;
            Logo_load.Location = new Point(21, 21);
            Logo_load.Name = "Logo_load";
            Logo_load.Size = new Size(37, 38);
            Logo_load.TabIndex = 14;
            Logo_load.TabStop = false;
            // 
            // Fundor
            // 
            Fundor.Controls.Add(Product_f_2);
            Fundor.Controls.Add(Products_text);
            Fundor.Controls.Add(Filhododono);
            Fundor.Controls.Add(Notificacao);
            Fundor.Controls.Add(Product_f_1);
            Fundor.Controls.Add(Lateral);
            Fundor.Location = new Point(0, 0);
            Fundor.Name = "Fundor";
            Fundor.Size = new Size(600, 370);
            Fundor.TabIndex = 14;
            // 
            // Product_f_2
            // 
            Product_f_2.BackColor = Color.FromArgb(16, 16, 16);
            Product_f_2.BorderRadius = 14;
            Product_f_2.Controls.Add(Funcionakkk2);
            Product_f_2.Controls.Add(LogoFivem2);
            Product_f_2.Controls.Add(Expiration2);
            Product_f_2.Controls.Add(Status2);
            Product_f_2.Controls.Add(LoadCleaner);
            Product_f_2.Controls.Add(HardwareCleaner_tex);
            Product_f_2.Location = new Point(91, 138);
            Product_f_2.Name = "Product_f_2";
            Product_f_2.Size = new Size(500, 90);
            Product_f_2.TabIndex = 18;
            // 
            // Funcionakkk2
            // 
            Funcionakkk2.AutoSize = true;
            Funcionakkk2.BackColor = Color.Transparent;
            Funcionakkk2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Funcionakkk2.ForeColor = Color.BlueViolet;
            Funcionakkk2.Location = new Point(140, 44);
            Funcionakkk2.Name = "Funcionakkk2";
            Funcionakkk2.Size = new Size(69, 20);
            Funcionakkk2.TabIndex = 25;
            Funcionakkk2.Text = "Working";
            // 
            // LogoFivem2
            // 
            LogoFivem2.BackColor = Color.FromArgb(19, 19, 19);
            LogoFivem2.BackgroundImage = Properties.Resources.Fivem_logo;
            LogoFivem2.BackgroundImageLayout = ImageLayout.Stretch;
            LogoFivem2.BorderRadius = 14;
            LogoFivem2.Location = new Point(10, 10);
            LogoFivem2.Name = "LogoFivem2";
            LogoFivem2.Size = new Size(70, 70);
            LogoFivem2.TabIndex = 22;
            // 
            // Expiration2
            // 
            Expiration2.AutoSize = true;
            Expiration2.BackColor = Color.Transparent;
            Expiration2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            Expiration2.ForeColor = Color.Gray;
            Expiration2.Location = new Point(87, 28);
            Expiration2.Name = "Expiration2";
            Expiration2.Size = new Size(83, 20);
            Expiration2.TabIndex = 23;
            Expiration2.Text = "Expiration:";
            // 
            // Status2
            // 
            Status2.AutoSize = true;
            Status2.BackColor = Color.Transparent;
            Status2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            Status2.ForeColor = Color.Gray;
            Status2.Location = new Point(87, 44);
            Status2.Name = "Status2";
            Status2.Size = new Size(54, 20);
            Status2.TabIndex = 24;
            Status2.Text = "Status:";
            // 
            // LoadCleaner
            // 
            LoadCleaner.BackColor = Color.BlueViolet;
            LoadCleaner.BackgroundImage = Properties.Resources.load;
            LoadCleaner.BackgroundImageLayout = ImageLayout.Stretch;
            LoadCleaner.BorderRadius = 14;
            LoadCleaner.Location = new Point(427, 18);
            LoadCleaner.Name = "LoadCleaner";
            LoadCleaner.Size = new Size(55, 55);
            LoadCleaner.TabIndex = 19;
            LoadCleaner.Click += LoadCleaner_Click;
            // 
            // HardwareCleaner_tex
            // 
            HardwareCleaner_tex.AutoSize = true;
            HardwareCleaner_tex.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            HardwareCleaner_tex.ForeColor = SystemColors.ControlLightLight;
            HardwareCleaner_tex.Location = new Point(86, 6);
            HardwareCleaner_tex.Name = "HardwareCleaner_tex";
            HardwareCleaner_tex.Size = new Size(133, 20);
            HardwareCleaner_tex.TabIndex = 18;
            HardwareCleaner_tex.Text = "Hardware Cleaner";
            // 
            // Products_text
            // 
            Products_text.AutoSize = true;
            Products_text.BackColor = Color.Transparent;
            Products_text.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            Products_text.ForeColor = SystemColors.ControlLightLight;
            Products_text.Location = new Point(142, 14);
            Products_text.Name = "Products_text";
            Products_text.Size = new Size(104, 25);
            Products_text.TabIndex = 16;
            Products_text.Text = "> Products";
            // 
            // Filhododono
            // 
            Filhododono.AutoSize = true;
            Filhododono.BackColor = Color.Transparent;
            Filhododono.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            Filhododono.ForeColor = Color.BlueViolet;
            Filhododono.Location = new Point(91, 14);
            Filhododono.Name = "Filhododono";
            Filhododono.Size = new Size(58, 25);
            Filhododono.TabIndex = 18;
            Filhododono.Text = "Zenix";
            // 
            // Notificacao
            // 
            Notificacao.BackColor = Color.FromArgb(20, 20, 20);
            Notificacao.BorderRadius = 7;
            Notificacao.Controls.Add(descri_notfy);
            Notificacao.Controls.Add(Stats_notfy);
            Notificacao.Controls.Add(piroquinha);
            Notificacao.Location = new Point(496, 9);
            Notificacao.Name = "Notificacao";
            Notificacao.Size = new Size(200, 50);
            Notificacao.TabIndex = 15;
            // 
            // descri_notfy
            // 
            descri_notfy.AutoSize = true;
            descri_notfy.BackColor = Color.Transparent;
            descri_notfy.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            descri_notfy.ForeColor = Color.Silver;
            descri_notfy.Location = new Point(15, 26);
            descri_notfy.Name = "descri_notfy";
            descri_notfy.Size = new Size(39, 20);
            descri_notfy.TabIndex = 14;
            descri_notfy.Text = "desc";
            // 
            // Stats_notfy
            // 
            Stats_notfy.AutoSize = true;
            Stats_notfy.BackColor = Color.Transparent;
            Stats_notfy.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Stats_notfy.ForeColor = Color.White;
            Stats_notfy.Location = new Point(15, 6);
            Stats_notfy.Name = "Stats_notfy";
            Stats_notfy.Size = new Size(39, 23);
            Stats_notfy.TabIndex = 13;
            Stats_notfy.Text = "title";
            // 
            // piroquinha
            // 
            piroquinha.BackColor = Color.BlueViolet;
            piroquinha.BorderRadius = 3;
            piroquinha.Location = new Point(0, 10);
            piroquinha.Name = "piroquinha";
            piroquinha.Size = new Size(5, 30);
            piroquinha.TabIndex = 13;
            // 
            // Product_f_1
            // 
            Product_f_1.BackColor = Color.FromArgb(16, 16, 16);
            Product_f_1.BorderRadius = 14;
            Product_f_1.Controls.Add(Funcionakkk);
            Product_f_1.Controls.Add(Name_Spoofer);
            Product_f_1.Controls.Add(Expiration);
            Product_f_1.Controls.Add(Status);
            Product_f_1.Controls.Add(LogoFivem);
            Product_f_1.Controls.Add(LoadSpoofer);
            Product_f_1.Location = new Point(90, 40);
            Product_f_1.Name = "Product_f_1";
            Product_f_1.Size = new Size(500, 90);
            Product_f_1.TabIndex = 14;
            // 
            // Funcionakkk
            // 
            Funcionakkk.AutoSize = true;
            Funcionakkk.BackColor = Color.Transparent;
            Funcionakkk.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Funcionakkk.ForeColor = Color.BlueViolet;
            Funcionakkk.Location = new Point(140, 44);
            Funcionakkk.Name = "Funcionakkk";
            Funcionakkk.Size = new Size(69, 20);
            Funcionakkk.TabIndex = 26;
            Funcionakkk.Text = "Working";
            // 
            // Name_Spoofer
            // 
            Name_Spoofer.AutoSize = true;
            Name_Spoofer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Name_Spoofer.ForeColor = SystemColors.ControlLightLight;
            Name_Spoofer.Location = new Point(86, 6);
            Name_Spoofer.Name = "Name_Spoofer";
            Name_Spoofer.Size = new Size(106, 20);
            Name_Spoofer.TabIndex = 19;
            Name_Spoofer.Text = "Zenix Spoofer";
            // 
            // Expiration
            // 
            Expiration.AutoSize = true;
            Expiration.BackColor = Color.Transparent;
            Expiration.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            Expiration.ForeColor = Color.Gray;
            Expiration.Location = new Point(87, 28);
            Expiration.Name = "Expiration";
            Expiration.Size = new Size(83, 20);
            Expiration.TabIndex = 15;
            Expiration.Text = "Expiration:";
            // 
            // Status
            // 
            Status.AutoSize = true;
            Status.BackColor = Color.Transparent;
            Status.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            Status.ForeColor = Color.Gray;
            Status.Location = new Point(87, 44);
            Status.Name = "Status";
            Status.Size = new Size(54, 20);
            Status.TabIndex = 22;
            Status.Text = "Status:";
            // 
            // LogoFivem
            // 
            LogoFivem.BackColor = Color.FromArgb(19, 19, 19);
            LogoFivem.BackgroundImage = Properties.Resources.Fivem_logo;
            LogoFivem.BackgroundImageLayout = ImageLayout.Stretch;
            LogoFivem.BorderRadius = 14;
            LogoFivem.Location = new Point(10, 10);
            LogoFivem.Name = "LogoFivem";
            LogoFivem.Size = new Size(70, 70);
            LogoFivem.TabIndex = 21;
            // 
            // LoadSpoofer
            // 
            LoadSpoofer.BackColor = Color.BlueViolet;
            LoadSpoofer.BackgroundImage = Properties.Resources.load;
            LoadSpoofer.BackgroundImageLayout = ImageLayout.Stretch;
            LoadSpoofer.BorderRadius = 14;
            LoadSpoofer.Location = new Point(427, 18);
            LoadSpoofer.Name = "LoadSpoofer";
            LoadSpoofer.Size = new Size(55, 55);
            LoadSpoofer.TabIndex = 20;
            LoadSpoofer.Click += LoadSpoofer_Click;
            // 
            // Products
            // 
            BackColor = Color.FromArgb(9, 9, 9);
            ClientSize = new Size(600, 370);
            Controls.Add(Fundor);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(600, 370);
            MdiChildrenMinimizedAnchorBottom = false;
            MinimumSize = new Size(600, 370);
            Name = "Products";
            Text = "Shark Spoofer";
            Load += Products_Load;
            Lateral.ResumeLayout(false);
            homef.ResumeLayout(false);
            ((ISupportInitialize)pictureBox2).EndInit();
            ((ISupportInitialize)pictureBox1).EndInit();
            ((ISupportInitialize)Logo_load).EndInit();
            Fundor.ResumeLayout(false);
            Fundor.PerformLayout();
            Product_f_2.ResumeLayout(false);
            Product_f_2.PerformLayout();
            Notificacao.ResumeLayout(false);
            Notificacao.PerformLayout();
            Product_f_1.ResumeLayout(false);
            Product_f_1.PerformLayout();
            ResumeLayout(false);

        }
        private Panel Lateral;
        private Panel Fundor;
        private PictureBox Logo_load;
        private RoundedPanel Notificacao;
        private Label descri_notfy;
        private Label Stats_notfy;
        private RoundedPanel piroquinha;
        private Label Products_text;
        private Label Filhododono;
        private Label HardwareCleaner_tex;
        private Label Name_Spoofer;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private RoundedPanel LoadCleaner;
        private RoundedPanel LoadSpoofer;
        private RoundedPanel Product_f_1;
        private RoundedPanel Product_f_2;
        private RoundedPanel homef;
        private RoundedPanel LogoFivem2;
        private RoundedPanel LogoFivem;
        private Label Expiration2;
        private Label Expiration;
        private Label Status2;
        private Label Funcionakkk;
        private Label Funcionakkk2;
        private Label Status;
    }
}