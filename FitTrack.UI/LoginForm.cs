namespace FitTrack.UI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            // Formun başlığını İngilizce yapmayı unutma 
            this.Text = "FitTrack - System Login";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Ödev için basit bir admin girişi yeterli olacaktır
            if (txtUsername.Text == "admin" && txtPassword.Text == "1234")
            {
                MainForm mainForm = new MainForm();
                mainForm.Show(); // Ana formu aç 
                this.Hide();     // Giriş formunu gizle
            }
            else
            {
                // Tüm uyarı mesajları İngilizce olmalı 
                MessageBox.Show("Invalid username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}