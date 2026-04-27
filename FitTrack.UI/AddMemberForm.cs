using FitTrack.Business;
using FitTrack.Data;

namespace FitTrack.UI
{
    public partial class AddMemberForm : Form
    {
        private readonly MainForm _mainForm;
        private readonly MemberManager _manager = new MemberManager();

        public AddMemberForm(MainForm mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Basit bir doğrulama: Alanlar boşsa kaydetmesin
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please fill in the required fields (Name and Email).", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Yeni üye nesnesi oluşturma
            var newMember = new Member
            {
                FullName = txtFullName.Text,
                Email = txtEmail.Text,
                MembershipType = txtMembershipType.Text,
                StartDate = DateTime.Now // Kayıt tarihini otomatik ekleyelim
            };

            try
            {
                // Business katmanı üzerinden kayıt
                _manager.AddNewMember(newMember);

                MessageBox.Show("Member saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Ana sayfayı tazele ve formu kapat
                _mainForm.RefreshData();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tasarımcı (Designer) için gereken boş metot kalsın, hata vermesin.
        private void AddMemberForm_Load(object sender, EventArgs e) { }
    }
}