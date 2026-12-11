using DevExpress.XtraEditors;
using System.Drawing;
using System.Windows.Forms;
using EtkinlikBiletOtomasyonu.DataAccess;
using EtkinlikBiletOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace EtkinlikBiletOtomasyonu.UI;

public partial class RegisterForm : XtraForm
{
    private TextEdit txtFullName = null!;
    private TextEdit txtEmail = null!;
    private TextEdit txtPassword = null!;
    private SimpleButton btnSave = null!;

    public RegisterForm()
    {
        InitializeComponent();
        SetupLayout();
    }

    private void SetupLayout()
    {
        this.Text = "Yeni Müşteri Kaydı";
        this.Size = new Size(400, 320);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        TableLayoutPanel panel = new TableLayoutPanel();
        panel.Dock = DockStyle.Fill;
        panel.RowCount = 5;
        panel.ColumnCount = 2;
        panel.Padding = new Padding(20);

        LabelControl lblTitle = new LabelControl();
        lblTitle.Text = "Müşteri Kayıt Formu";
        lblTitle.Appearance.Font = new Font("Tahoma", 14, FontStyle.Bold);
        panel.Controls.Add(lblTitle, 0, 0);
        panel.SetColumnSpan(lblTitle, 2);

        LabelControl lblName = new LabelControl();
        lblName.Text = "Ad Soyad:";
        panel.Controls.Add(lblName, 0, 1);

        txtFullName = new TextEdit();
        txtFullName.Dock = DockStyle.Fill;
        panel.Controls.Add(txtFullName, 1, 1);

        LabelControl lblEmail = new LabelControl();
        lblEmail.Text = "E-posta:";
        panel.Controls.Add(lblEmail, 0, 2);

        txtEmail = new TextEdit();
        txtEmail.Dock = DockStyle.Fill;
        panel.Controls.Add(txtEmail, 1, 2);

        LabelControl lblPassword = new LabelControl();
        lblPassword.Text = "Şifre:";
        panel.Controls.Add(lblPassword, 0, 3);

        txtPassword = new TextEdit();
        txtPassword.Dock = DockStyle.Fill;
        txtPassword.Properties.PasswordChar = '*';
        panel.Controls.Add(txtPassword, 1, 3);

        btnSave = new SimpleButton();
        btnSave.Text = "Kayıt Ol";
        btnSave.Dock = DockStyle.Fill;
        btnSave.Click += BtnSave_Click;
        panel.Controls.Add(btnSave, 1, 4);

        this.Controls.Add(panel);
    }

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        string name = txtFullName.Text.Trim();
        string email = txtEmail.Text.Trim();
        string pass = txtPassword.Text.Trim();

        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
        {
            XtraMessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var context = new AppDbContext();
        bool exists = await context.Users.AnyAsync(u => u.Email == email);
        if (exists)
        {
            XtraMessageBox.Show("Bu e-posta adresi zaten kayıtlı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var newUser = new User
        {
            Username = name,
            Email = email,
            PasswordHash = pass,
            Role = "Customer",
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(newUser);
        await context.SaveChangesAsync();

        XtraMessageBox.Show("Kayıt başarıyla oluşturuldu. Giriş yapabilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        this.Close();
    }
}
