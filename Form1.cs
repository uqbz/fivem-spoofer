using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;
using System.IO;
using System.Windows.Forms;

namespace SpooferShark
{
    public partial class SharkSpoofer : Form
    {
        private bool pdasdoasdao;
        private bool _notificationRunning = false;
        private string _queuedNotification = null;
        private string _queuedNotification2 = null;

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        public SharkSpoofer()
        {

            Visible = false;
            InitializeComponent();
            this.Opacity = 0.98;

            this.FormBorderStyle = FormBorderStyle.None;


            // Drag feito com o cu, ele buga caso algum elemento que tenha funcionalidade de interaçao com o mouse (blacks: <3)
            Fundor.MouseDown += Lateral_MouseDown;
            Franklin.MouseDown += Lateral_MouseDown;
            Notificacao.MouseDown += Lateral_MouseDown;
            Stats_notfy.MouseDown += Lateral_MouseDown;
            descri_notfy.MouseDown += Lateral_MouseDown;
            piroquinha.MouseDown += Lateral_MouseDown;
            NameLogo1.MouseDown += Lateral_MouseDown;
            NameLogo2.MouseDown += Lateral_MouseDown;
            User_f.MouseDown += Lateral_MouseDown;
            Password_f.MouseDown += Lateral_MouseDown;
        }

        private void Lateral_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetRoundedRegion(5); // isso deixa as bordas arredondadas (blacks: <3)
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            foreach (Control control in this.Controls)
            {
                if (control is System.Windows.Forms.Label label)
                {
                    label.Invalidate();
                    label.Paint += (s, args) =>
                    {
                        args.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                        args.Graphics.DrawString(label.Text, label.Font, new SolidBrush(label.ForeColor), new PointF(0, 0));
                    };
                }
            }
        }


        protected override void OnResize(System.EventArgs e)
        {
            base.OnResize(e);
            SetRoundedRegion(5);
        }

        private Task ShowNotificationAsync(string name, string description)
        {
            // codigo da notificaçao (blacks: <3)


            var tcs = new TaskCompletionSource<bool>();

            if (_notificationRunning)
            {
                _queuedNotification = name;
                _queuedNotification2 = description;
                return Task.CompletedTask;
            }

            _notificationRunning = true;
            _queuedNotification = null;
            _queuedNotification2 = null;

            Point target = new Point(391, 9);
            int startX = this.ClientSize.Width + 20;
            Notificacao.Location = new Point(startX, target.Y);
            Notificacao.Visible = true;

            Stats_notfy.Text = name;
            descri_notfy.Text = description;

            int fpsInterval = 25;
            int pauseMs = 1200;
            int minStep = 1;
            var timer = new System.Windows.Forms.Timer();
            bool leaving = false;

            timer.Interval = fpsInterval;
            timer.Tick += (s, e) =>
            {
                Point curr = Notificacao.Location;

                if (!leaving)
                {
                    int dx = curr.X - target.X;
                    int step = Math.Max(minStep, dx / 10);
                    int newX = curr.X - step;
                    if (newX <= target.X)
                    {
                        Notificacao.Location = new Point(target.X, curr.Y);
                        leaving = true;
                        timer.Stop();
                        var pauseTimer = new System.Windows.Forms.Timer();
                        pauseTimer.Interval = pauseMs;
                        pauseTimer.Tick += (ps, pe) =>
                        {
                            pauseTimer.Stop();
                            pauseTimer.Dispose();
                            timer.Start();
                        };
                        pauseTimer.Start();
                    }
                    else
                    {
                        Notificacao.Location = new Point(newX, curr.Y);
                    }
                }
                else
                {
                    int endX = this.ClientSize.Width + Notificacao.Width + 20;
                    int dx = endX - curr.X;
                    int fixedSpeed = 30;
                    int easingDivisor = 8;
                    int step = Math.Max(minStep, Math.Min(fixedSpeed, dx / easingDivisor));
                    int newX = curr.X + step;
                    if (newX >= endX)
                    {
                        timer.Stop();
                        timer.Dispose();
                        Notificacao.Location = new Point(endX, curr.Y);
                        Notificacao.Visible = false;

                        _notificationRunning = false;

                        if (!string.IsNullOrEmpty(_queuedNotification))
                        {
                            string next = _queuedNotification;
                            string nextd = _queuedNotification2;
                            _queuedNotification = null;
                            _queuedNotification2 = null;
                            _ = ShowNotificationAsync(next, nextd);
                        }

                        tcs.SetResult(true);
                    }
                    else
                    {
                        Notificacao.Location = new Point(newX, curr.Y);
                    }
                }
            };

            timer.Start();
            return tcs.Task;
        }


        private void SetRoundedRegion(int radius) // codigo de deixar bordas arredondadas (blacks: <3)
        {
            int diameter = radius * 2;
            GraphicsPath path = new GraphicsPath();

            // Top-left
            path.AddArc(0, 0, diameter, diameter, 180, 90);
            // Top-right
            path.AddArc(this.Width - diameter, 0, diameter, diameter, 270, 90);
            // Bottom-right
            path.AddArc(this.Width - diameter, this.Height - diameter, diameter, diameter, 0, 90);
            // Bottom-left
            path.AddArc(0, this.Height - diameter, diameter, diameter, 90, 90);

            path.CloseFigure();
            this.Region = new Region(path);
        }

        private async void Login_botton_Click_1(object sender, EventArgs e)
        {
            // Se for usar pra algo serio troque esses sistema para algo mais seguro (blacks: <3)
            if (Password.Text == "preto")
            {
                await ShowNotificationAsync("Success", "Connection established");
                pdasdoasdao = checkBox1.Checked;

                this.Hide();
                var f2 = new Products();
                f2.CheckBoxValue = pdasdoasdao;
                f2.StartPosition = FormStartPosition.Manual;
                f2.Location = this.Location;
                f2.Size = this.Size;
                f2.WindowState = this.WindowState;
                f2.FormClosed += (s, e) => this.Close();
                f2.Show();
            }
            else
            {
                string errorlog = "start cmd.exe /k \"@echo off && color 4 && mode con: cols=30 lines=5 && echo Invalid username or password!\"";
                var errorlog2 = new ProcessStartInfo("cmd.exe", "/c " + errorlog)
                {
                    CreateNoWindow = false,
                    UseShellExecute = true
                };
            }
        }

        private void SharkSpoofer_Load(object sender, EventArgs e)
        {
            Notificacao.Location = new Point(606, 3);
        }

        private void Username_TextChanged(object sender, EventArgs e)
        {
            // So para zuar o lk cu de apito (blacks: <3)
            if (Username.Text == "lkzinho")
            {
                pdasdoasdao = true;
                Login_botton.BackColor = Color.FromArgb(200, 30, 200);
                NameLogo1.Text = "Satzx";
                NameLogo1.ForeColor = Color.FromArgb(200, 30, 200);
                piroquinha.BackColor = Color.FromArgb(200, 30, 200);
            }
            else
            {
                Login_botton.BackColor = Color.BlueViolet;
                NameLogo1.Text = "Zenix";
                NameLogo1.ForeColor = Color.BlueViolet;
                piroquinha.BackColor = Color.BlueViolet;
            }
        }
    }
}