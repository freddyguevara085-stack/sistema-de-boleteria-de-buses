using System;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class SplashForm : Form
    {
        private readonly Timer splashTimer;

        public SplashForm()
        {
            InitializeComponent();
            splashTimer = new Timer
            {
                Interval = 2500 // 2.5 segundos para mostrar el logo
            };
            splashTimer.Tick += SplashTimer_Tick;
            splashTimer.Start();
        }

        private void SplashTimer_Tick(object sender, EventArgs e)
        {
            splashTimer.Stop();
            ShowLogin();
        }

        private void ShowLogin()
        {
            this.Hide();

            var loginForm = new LoginForm();
            loginForm.FormClosed += (s, args) => this.Close();
            loginForm.Show();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            splashTimer?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
