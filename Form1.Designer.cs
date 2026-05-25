namespace SpooferShark
{
    partial class SharkSpoofer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SharkSpoofer));
            NameLogo1 = new Label();
            NameLogo2 = new Label();
            checkBox1 = new CheckBox();
            Fundor = new RoundedPanel();
            Notificacao = new RoundedPanel();
            descri_notfy = new Label();
            Stats_notfy = new Label();
            piroquinha = new RoundedPanel();
            Login_botton = new RoundedButton();
            Password_f = new RoundedPanel();
            Password = new TextBox();
            User_f = new RoundedPanel();
            Username = new TextBox();
            Franklin = new PictureBox();
            Fundor.SuspendLayout();
            Notificacao.SuspendLayout();
            Password_f.SuspendLayout();
            User_f.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Franklin).BeginInit();
            SuspendLayout();
            // 
            // NameLogo1
            // 
            NameLogo1.AutoSize = true;
            NameLogo1.BackColor = Color.Transparent;
            NameLogo1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            NameLogo1.ForeColor = Color.BlueViolet;
            NameLogo1.Location = new Point(41, 17);
            NameLogo1.Name = "NameLogo1";
            NameLogo1.Size = new Size(93, 41);
            NameLogo1.TabIndex = 0;
            NameLogo1.Text = "Zenix";
            // 
            // NameLogo2
            // 
            NameLogo2.AutoSize = true;
            NameLogo2.BackColor = Color.Transparent;
            NameLogo2.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            NameLogo2.ForeColor = SystemColors.ButtonFace;
            NameLogo2.Location = new Point(128, 17);
            NameLogo2.Name = "NameLogo2";
            NameLogo2.Size = new Size(125, 41);
            NameLogo2.TabIndex = 1;
            NameLogo2.Text = "Spoofer";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.Transparent;
            checkBox1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkBox1.ForeColor = Color.Lavender;
            checkBox1.Location = new Point(24, 247);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(131, 24);
            checkBox1.TabIndex = 4;
            checkBox1.Text = "Remember Me";
            checkBox1.UseVisualStyleBackColor = false;
            // 
            // Fundor
            // 
            Fundor.BackColor = Color.FromArgb(9, 9, 9);
            Fundor.BackgroundImageLayout = ImageLayout.Stretch;
            Fundor.BorderRadius = 6;
            Fundor.Controls.Add(Notificacao);
            Fundor.Controls.Add(Login_botton);
            Fundor.Controls.Add(Password_f);
            Fundor.Controls.Add(User_f);
            Fundor.Controls.Add(checkBox1);
            Fundor.Controls.Add(NameLogo1);
            Fundor.Controls.Add(NameLogo2);
            Fundor.Controls.Add(Franklin);
            Fundor.Location = new Point(0, 0);
            Fundor.Name = "Fundor";
            Fundor.Size = new Size(600, 370);
            Fundor.TabIndex = 5;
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
            Notificacao.TabIndex = 12;
            // 
            // descri_notfy
            // 
            descri_notfy.AutoSize = true;
            descri_notfy.BackColor = Color.Transparent;
            descri_notfy.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            descri_notfy.ForeColor = Color.Silver;
            descri_notfy.Location = new Point(15, 25);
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
            // Login_botton
            // 
            Login_botton.BackColor = Color.BlueViolet;
            Login_botton.BorderRadius = 14;
            Login_botton.FlatAppearance.BorderSize = 0;
            Login_botton.FlatStyle = FlatStyle.Flat;
            Login_botton.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Login_botton.Location = new Point(24, 299);
            Login_botton.Name = "Login_botton";
            Login_botton.Size = new Size(250, 46);
            Login_botton.TabIndex = 10;
            Login_botton.Text = "Login";
            Login_botton.UseVisualStyleBackColor = false;
            Login_botton.Click += Login_botton_Click_1;
            // 
            // Password_f
            // 
            Password_f.BackColor = Color.FromArgb(20, 20, 20);
            Password_f.BorderRadius = 14;
            Password_f.Controls.Add(Password);
            Password_f.Location = new Point(24, 185);
            Password_f.Name = "Password_f";
            Password_f.Size = new Size(250, 43);
            Password_f.TabIndex = 9;
            // 
            // Password
            // 
            Password.AutoCompleteCustomSource.AddRange(new string[] { "Putanegra" });
            Password.BackColor = Color.FromArgb(20, 20, 20);
            Password.BorderStyle = BorderStyle.None;
            Password.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            Password.ForeColor = Color.WhiteSmoke;
            Password.Location = new Point(12, 13);
            Password.Name = "Password";
            Password.PasswordChar = '*';
            Password.ShortcutsEnabled = false;
            Password.Size = new Size(220, 20);
            Password.TabIndex = 6;
            Password.TabStop = false;
            Password.Text = "preto";
            // 
            // User_f
            // 
            User_f.BackColor = Color.FromArgb(20, 20, 20);
            User_f.BorderRadius = 14;
            User_f.Controls.Add(Username);
            User_f.Location = new Point(24, 134);
            User_f.Name = "User_f";
            User_f.Size = new Size(250, 43);
            User_f.TabIndex = 8;
            // 
            // Username
            // 
            Username.AutoCompleteCustomSource.AddRange(new string[] { "Putanegra" });
            Username.BackColor = Color.FromArgb(20, 20, 20);
            Username.BorderStyle = BorderStyle.None;
            Username.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            Username.ForeColor = Color.WhiteSmoke;
            Username.Location = new Point(10, 12);
            Username.Name = "Username";
            Username.ShortcutsEnabled = false;
            Username.Size = new Size(220, 20);
            Username.TabIndex = 6;
            Username.TabStop = false;
            Username.Text = "makito";
            Username.TextChanged += Username_TextChanged;
            // 
            // Franklin
            // 
            Franklin.BackColor = Color.Transparent;
            Franklin.BackgroundImage = Properties.Resources.fundo1;
            Franklin.BackgroundImageLayout = ImageLayout.Stretch;
            Franklin.Location = new Point(259, 0);
            Franklin.Name = "Franklin";
            Franklin.Size = new Size(342, 370);
            Franklin.TabIndex = 11;
            Franklin.TabStop = false;
            // 
            // SharkSpoofer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(9, 9, 9);
            ClientSize = new Size(600, 370);
            Controls.Add(Fundor);
            ForeColor = Color.Transparent;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            ImeMode = ImeMode.Off;
            MaximumSize = new Size(600, 370);
            MinimumSize = new Size(600, 370);
            Name = "SharkSpoofer";
            Text = "Shark Spoofer";
            Load += SharkSpoofer_Load;
            Fundor.ResumeLayout(false);
            Fundor.PerformLayout();
            Notificacao.ResumeLayout(false);
            Notificacao.PerformLayout();
            Password_f.ResumeLayout(false);
            Password_f.PerformLayout();
            User_f.ResumeLayout(false);
            User_f.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Franklin).EndInit();
            ResumeLayout(false);
        }

        private RoundedPanel Fundor;
        private Label NameLogo1;
        private Label NameLogo2;
        private RoundedButton Login_botton;
        private CheckBox checkBox1;
        private RoundedPanel User_f;
        private RoundedPanel Password_f;
        private TextBox Password;
        private TextBox Username;
        private PictureBox Franklin;
        private RoundedPanel Notificacao;
        private RoundedPanel piroquinha;
        private Label Stats_notfy;
        private Label descri_notfy;
    }
}
