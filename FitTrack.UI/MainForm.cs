using FitTrack.Business;
using FitTrack.Data;

namespace FitTrack.UI
{
    public partial class MainForm : Form
    {
        private readonly MemberManager _manager = new MemberManager();

        public MainForm()
        {
            InitializeComponent();
            RefreshData();
        }

        public void RefreshData()
        {
            // 1. Tabloyu Yenile
            dgvMembers.DataSource = null;
            dgvMembers.DataSource = _manager.GetMemberList();

            // 2. Dashboard Kartlarını Güncelle
            // Not: Tasarımdaki labellara bu isimleri (lblTotalCount vb.) verdiğinden emin ol kanka
            lblTotalCount.Text = _manager.GetTotalMemberCount().ToString();
            lblActiveCount.Text = _manager.GetActiveMemberCount().ToString();
            lblRecentMember.Text = _manager.GetLastMemberName();
        }

        private void btnAddMember_Click(object sender, EventArgs e)
        {
            // Yeni üye ekleme formunu aç
            AddMemberForm addForm = new AddMemberForm(this);
            addForm.ShowDialog();
        }

        // --- Tasarımcı Tarafından Oluşturulan Boş Metotlar (Hata vermemesi için kalsın) ---
        private void dgvMembers_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void MainForm_Load(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}