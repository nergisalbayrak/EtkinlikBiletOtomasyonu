using DevExpress.XtraEditors;
using System.Drawing;
using System.Windows.Forms;
using EtkinlikBiletOtomasyonu.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace EtkinlikBiletOtomasyonu.UI;

public partial class LoginForm : XtraForm
{
    private TextEdit txtEmail = null!;
    private TextEdit txtPassword = null!;
    private SimpleButton btnLogin = null!;
    private SimpleButton btnRegister = null!;

    public LoginForm()
    {
        InitializeComponent();
        SetupLayout();
    }

    private void SetupLayout()
    {
        this.Text = "Kullanıcı Girişi - Etkinlik Bilet Otomasyonu";
        this.Size = new Size(400, 300);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        TableLayoutPanel panel = new TableLayoutPanel();
        panel.Dock = DockStyle.Fill;
        panel.RowCount = 5;
        panel.ColumnCount = 2;
        panel.Padding = new Padding(20);

        LabelControl lblTitle = new LabelControl();
        lblTitle.Text = "Sisteme Giriş Yapın";
        lblTitle.Appearance.Font = new Font("Tahoma", 14, FontStyle.Bold);
        panel.Controls.Add(lblTitle, 0, 0);
        panel.SetColumnSpan(lblTitle, 2);

        LabelControl lblEmail = new LabelControl();
        lblEmail.Text = "E-posta:";
        panel.Controls.Add(lblEmail, 0, 1);

        txtEmail = new TextEdit();
        txtEmail.Dock = DockStyle.Fill;
        panel.Controls.Add(txtEmail, 1, 1);

        LabelControl lblPassword = new LabelControl();
        lblPassword.Text = "Şifre:";
        panel.Controls.Add(lblPassword, 0, 2);

        txtPassword = new TextEdit();
        txtPassword.Dock = DockStyle.Fill;
        txtPassword.Properties.PasswordChar = '*';
        panel.Controls.Add(txtPassword, 1, 2);

        btnLogin = new SimpleButton();
        btnLogin.Text = "Giriş Yap";
        btnLogin.Dock = DockStyle.Fill;
        btnLogin.Click += BtnLogin_Click;
        panel.Controls.Add(btnLogin, 1, 3);

        btnRegister = new SimpleButton();
        btnRegister.Text = "Kayıt Ol";
        btnRegister.Dock = DockStyle.Fill;
        btnRegister.Click += BtnRegister_Click;
        panel.Controls.Add(btnRegister, 1, 4);

        this.Controls.Add(panel);
    }

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string pass = txtPassword.Text.Trim();

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
        {
            XtraMessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var context = new AppDbContext();
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email && u.PasswordHash == pass);

        if (user != null)
        {
            UserSession.CurrentUser = user;
            this.Hide();
            var mainForm = new MainDashboardForm();
            mainForm.Closed += (s, args) => this.Close();
            mainForm.Show();
        }
        else
        {
            XtraMessageBox.Show("Geçersiz e-posta veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        var regForm = new RegisterForm();
        regForm.ShowDialog();
    }
}
