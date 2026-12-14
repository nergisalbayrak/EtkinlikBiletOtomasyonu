using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using System.Drawing;
using System.Windows.Forms;
using EtkinlikBiletOtomasyonu.DataAccess;
using EtkinlikBiletOtomasyonu.Entities;
using EtkinlikBiletOtomasyonu.UI.Dialogs;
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
        this.Size = new Size(460, 470);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = Color.FromArgb(241, 245, 249);

        // Üst #0F172A Başlık Şeridi
        var headerPanel = new PanelControl();
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Height = 64;
        headerPanel.BorderStyle = BorderStyles.NoBorder;
        headerPanel.Appearance.BackColor = Color.FromArgb(15, 23, 42);
        headerPanel.Appearance.Options.UseBackColor = true;

        var lblHeader = new LabelControl();
        lblHeader.Text = "Yeni Hesap Oluştur";
        lblHeader.Location = new Point(24, 12);
        lblHeader.Appearance.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        lblHeader.Appearance.ForeColor = Color.White;
        headerPanel.Controls.Add(lblHeader);

        var lblSub = new LabelControl();
        lblSub.Text = "Müşteri bilgilerinizi girerek kaydınızı tamamlayın";
        lblSub.Location = new Point(24, 38);
        lblSub.Appearance.Font = new Font("Segoe UI", 9, FontStyle.Regular);
        lblSub.Appearance.ForeColor = Color.FromArgb(148, 163, 184);
        headerPanel.Controls.Add(lblSub);

        // Beyaz Ana Kart
        var card = new PanelControl();
        card.Location = new Point(24, 84);
        card.Size = new Size(396, 326);
        card.BorderStyle = BorderStyles.Simple;
        card.Padding = new Padding(24);
        card.Appearance.BackColor = Color.White;
        card.Appearance.Options.UseBackColor = true;

        var lblName = new LabelControl();
        lblName.Text = "AD SOYAD";
        lblName.Location = new Point(24, 22);
        lblName.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        lblName.Appearance.ForeColor = Color.FromArgb(71, 85, 105);
        card.Controls.Add(lblName);
        card.Controls.Add(CreateInputBox(24, 42, 348, "Adınız ve soyadınız", false, out txtFullName));

        var lblEmail = new LabelControl();
        lblEmail.Text = "E-POSTA ADRESİ";
        lblEmail.Location = new Point(24, 96);
        lblEmail.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        lblEmail.Appearance.ForeColor = Color.FromArgb(71, 85, 105);
        card.Controls.Add(lblEmail);
        card.Controls.Add(CreateInputBox(24, 116, 348, "ornek@etkinlik.com", false, out txtEmail));

        var lblPass = new LabelControl();
        lblPass.Text = "ŞİFRE";
        lblPass.Location = new Point(24, 170);
        lblPass.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        lblPass.Appearance.ForeColor = Color.FromArgb(71, 85, 105);
        card.Controls.Add(lblPass);
        card.Controls.Add(CreateInputBox(24, 190, 348, "En az 6 karakter", true, out txtPassword));

        btnSave = new SimpleButton();
        btnSave.Text = "Kaydı Tamamla";
        btnSave.Location = new Point(24, 254);
        btnSave.Size = new Size(348, 42);
        btnSave.ButtonStyle = BorderStyles.Flat;
        btnSave.Appearance.BackColor = Color.FromArgb(22, 163, 74); // #16A34A Yeşil
        btnSave.Appearance.ForeColor = Color.White;
        btnSave.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        btnSave.Appearance.Options.UseBackColor = true;
        btnSave.Appearance.Options.UseForeColor = true;
        btnSave.Appearance.Options.UseFont = true;
        btnSave.Cursor = Cursors.Hand;
        btnSave.Click += BtnSave_Click;
        card.Controls.Add(btnSave);

        this.AcceptButton = btnSave;

        this.Controls.Add(card);
        this.Controls.Add(headerPanel);
    }

    private static PanelControl CreateInputBox(int x, int y, int width, string placeholder, bool isPassword, out TextEdit textEdit)
    {
        var box = new PanelControl();
        box.Location = new Point(x, y);
        box.Size = new Size(width, 40);
        box.BorderStyle = BorderStyles.Simple;
        box.Padding = new Padding(10, 4, 10, 4);
        box.Appearance.BackColor = Color.FromArgb(248, 250, 252);
        box.Appearance.BorderColor = Color.FromArgb(203, 213, 225);
        box.Appearance.Options.UseBackColor = true;
        box.Appearance.Options.UseBorderColor = true;

        textEdit = new TextEdit();
        textEdit.Dock = DockStyle.Fill;
        textEdit.Height = 36;
        textEdit.Properties.BorderStyle = BorderStyles.NoBorder;
        textEdit.Properties.NullValuePrompt = placeholder;
        textEdit.Properties.NullValuePromptShowForEmptyValue = true;
        textEdit.Properties.Appearance.BackColor = Color.FromArgb(248, 250, 252);
        textEdit.Properties.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Regular);
        textEdit.Properties.Appearance.ForeColor = Color.FromArgb(15, 23, 42);
        textEdit.Properties.Appearance.Options.UseBackColor = true;
        textEdit.Properties.UseSystemPasswordChar = isPassword;
        box.Controls.Add(textEdit);

        return box;
    }

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        string name = txtFullName.Text.Trim();
        string email = txtEmail.Text.Trim();
        string pass = txtPassword.Text.Trim();

        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
        {
            ModernMessageDialog.ShowWarning("Lütfen tüm alanları doldurun!");
            return;
        }

        using var context = new AppDbContext();
        bool exists = await context.Users.AnyAsync(u => u.Email == email);
        if (exists)
        {
            ModernMessageDialog.ShowError("Bu e-posta adresi zaten kayıtlı!");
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

        ModernMessageDialog.ShowSuccess("Kayıt başarıyla oluşturuldu. Giriş yapabilirsiniz.");
        this.Close();
    }
}
