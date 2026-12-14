using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using System.Drawing;
using System.Windows.Forms;
using EtkinlikBiletOtomasyonu.DataAccess;
using EtkinlikBiletOtomasyonu.UI.Dialogs;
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
        this.Text = "Kullanıcı Girişi - Etkinlik & Bilet Otomasyonu";
        this.Size = new Size(920, 560);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        // Sol Marka Paneli (#0F172A)
        var leftPanel = new PanelControl();
        leftPanel.Dock = DockStyle.Left;
        leftPanel.Width = 360;
        leftPanel.BorderStyle = BorderStyles.NoBorder;
        leftPanel.Appearance.BackColor = Color.FromArgb(15, 23, 42);
        leftPanel.Appearance.Options.UseBackColor = true;
        leftPanel.Padding = new Padding(26);

        var lblBadge = new LabelControl();
        lblBadge.Text = "  ETKİNLİK & BİLET OTOMASYONU  ";
        lblBadge.UseMnemonic = false;
        lblBadge.AutoSizeMode = LabelAutoSizeMode.None;
        lblBadge.Size = new Size(250, 28);
        lblBadge.Location = new Point(26, 48);
        lblBadge.Appearance.BackColor = Color.FromArgb(37, 99, 235);
        lblBadge.Appearance.ForeColor = Color.White;
        lblBadge.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        lblBadge.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lblBadge.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblBadge.Appearance.Options.UseBackColor = true;
        lblBadge.Appearance.Options.UseForeColor = true;
        lblBadge.Appearance.Options.UseFont = true;
        leftPanel.Controls.Add(lblBadge);

        var lblBrandTitle = new LabelControl();
        lblBrandTitle.Text = "Biletinizi Anında Seçin ve Yönetin";
        lblBrandTitle.UseMnemonic = false;
        lblBrandTitle.AutoSizeMode = LabelAutoSizeMode.None;
        lblBrandTitle.Size = new Size(308, 76);
        lblBrandTitle.Location = new Point(26, 92);
        lblBrandTitle.Appearance.ForeColor = Color.White;
        lblBrandTitle.Appearance.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        lblBrandTitle.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        leftPanel.Controls.Add(lblBrandTitle);

        // 3 Ayrı Koyu Kart Kutucuğu (#1E293B)
        leftPanel.Controls.Add(CreateFeatureCard("Canlı Koltuk Haritası", "Salon düzenine göre anlık koltuk seçimi", Color.FromArgb(22, 163, 74), 196));
        leftPanel.Controls.Add(CreateFeatureCard("Anlık Rezervasyon & Satın Alma", "Tek tıkla rezerve edin veya satın alın", Color.FromArgb(234, 88, 12), 278));
        leftPanel.Controls.Add(CreateFeatureCard("Dijital QR Bilet Kartı", "Kişiye özel QR kodlu bilet ve PDF", Color.FromArgb(59, 130, 246), 360));

        // Sağ Giriş Alanı (#F1F5F9)
        var rightPanel = new PanelControl();
        rightPanel.Dock = DockStyle.Fill;
        rightPanel.BorderStyle = BorderStyles.NoBorder;
        rightPanel.Appearance.BackColor = Color.FromArgb(241, 245, 249);
        rightPanel.Appearance.Options.UseBackColor = true;

        // Ortalanmış Beyaz Ana Kart (400x410)
        var cardPanel = new PanelControl();
        cardPanel.Size = new Size(400, 410);
        cardPanel.BorderStyle = BorderStyles.Simple;
        cardPanel.Padding = new Padding(32);
        cardPanel.Appearance.BackColor = Color.White;
        cardPanel.Appearance.Options.UseBackColor = true;

        var lblWelcome = new LabelControl();
        lblWelcome.Text = "Hoş Geldiniz";
        lblWelcome.UseMnemonic = false;
        lblWelcome.Location = new Point(32, 28);
        lblWelcome.Appearance.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        lblWelcome.Appearance.ForeColor = Color.FromArgb(15, 23, 42);
        cardPanel.Controls.Add(lblWelcome);

        var lblSub = new LabelControl();
        lblSub.Text = "Devam etmek için hesabınıza giriş yapın";
        lblSub.UseMnemonic = false;
        lblSub.Location = new Point(32, 62);
        lblSub.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        lblSub.Appearance.ForeColor = Color.FromArgb(100, 116, 139);
        cardPanel.Controls.Add(lblSub);

        // E-posta alanı (doğrudan TextEdit)
        var lblEmail = new LabelControl();
        lblEmail.Text = "E-POSTA ADRESİ";
        lblEmail.UseMnemonic = false;
        lblEmail.Location = new Point(32, 102);
        lblEmail.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        lblEmail.Appearance.ForeColor = Color.FromArgb(71, 85, 105);
        cardPanel.Controls.Add(lblEmail);

        txtEmail = CreateDirectInput(32, 122, 336, "ornek@etkinlik.com", false);
        cardPanel.Controls.Add(txtEmail);

        // Şifre alanı (doğrudan TextEdit)
        var lblPassword = new LabelControl();
        lblPassword.Text = "ŞİFRE";
        lblPassword.UseMnemonic = false;
        lblPassword.Location = new Point(32, 178);
        lblPassword.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        lblPassword.Appearance.ForeColor = Color.FromArgb(71, 85, 105);
        cardPanel.Controls.Add(lblPassword);

        txtPassword = CreateDirectInput(32, 198, 336, "Şifrenizi giriniz", true);
        cardPanel.Controls.Add(txtPassword);

        // Giriş Yap butonu (#2563EB)
        btnLogin = CreateFullButton("Giriş Yap", Color.FromArgb(37, 99, 235), 32, 262, 336, 42);
        btnLogin.Click += BtnLogin_Click;
        cardPanel.Controls.Add(btnLogin);

        // Yeni Hesap Oluştur butonu (#7C3AED)
        btnRegister = CreateFullButton("Yeni Hesap Oluştur", Color.FromArgb(124, 58, 237), 32, 316, 336, 42);
        btnRegister.Click += BtnRegister_Click;
        cardPanel.Controls.Add(btnRegister);

        this.AcceptButton = btnLogin;

        rightPanel.Controls.Add(cardPanel);
        void CenterCard()
        {
            cardPanel.Location = new Point(
                Math.Max(0, (rightPanel.Width - cardPanel.Width) / 2),
                Math.Max(0, (rightPanel.Height - cardPanel.Height) / 2));
        }
        rightPanel.Resize += (s, e) => CenterCard();
        CenterCard();

        this.Controls.Add(rightPanel);
        this.Controls.Add(leftPanel);
    }

    private static PanelControl CreateFeatureCard(string title, string subtitle, Color accentColor, int y)
    {
        var card = new PanelControl();
        card.Location = new Point(26, y);
        card.Size = new Size(308, 64);
        card.BorderStyle = BorderStyles.NoBorder;
        card.Appearance.BackColor = Color.FromArgb(30, 41, 59);
        card.Appearance.Options.UseBackColor = true;

        var accentBar = new Panel();
        accentBar.Dock = DockStyle.Left;
        accentBar.Width = 5;
        accentBar.BackColor = accentColor;
        card.Controls.Add(accentBar);

        var lblTitle = new LabelControl();
        lblTitle.Text = title;
        lblTitle.UseMnemonic = false;
        lblTitle.Location = new Point(16, 12);
        lblTitle.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        lblTitle.Appearance.ForeColor = Color.White;
        card.Controls.Add(lblTitle);

        var lblSub = new LabelControl();
        lblSub.Text = subtitle;
        lblSub.UseMnemonic = false;
        lblSub.Location = new Point(16, 35);
        lblSub.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        lblSub.Appearance.ForeColor = Color.FromArgb(148, 163, 184);
        card.Controls.Add(lblSub);

        return card;
    }

    private static TextEdit CreateDirectInput(int x, int y, int width, string placeholder, bool isPassword)
    {
        var textEdit = new TextEdit();
        textEdit.Location = new Point(x, y);
        textEdit.Width = width;
        textEdit.Height = 40;
        textEdit.Font = new Font("Segoe UI", 10.5f);
        textEdit.BorderStyle = BorderStyles.Simple;
        textEdit.Properties.AutoHeight = false;
        textEdit.Properties.NullValuePrompt = placeholder;
        textEdit.Properties.NullValuePromptShowForEmptyValue = true;
        textEdit.Properties.Appearance.BackColor = Color.FromArgb(248, 250, 252);
        textEdit.Properties.Appearance.BorderColor = Color.FromArgb(203, 213, 225);
        textEdit.Properties.Appearance.ForeColor = Color.FromArgb(15, 23, 42);
        textEdit.Properties.Appearance.Options.UseBackColor = true;
        textEdit.Properties.Appearance.Options.UseBorderColor = true;
        textEdit.Properties.AppearanceFocused.BorderColor = Color.FromArgb(37, 99, 235);
        textEdit.Properties.AppearanceFocused.Options.UseBorderColor = true;
        textEdit.Properties.UseSystemPasswordChar = isPassword;
        return textEdit;
    }

    private static SimpleButton CreateFullButton(string text, Color backColor, int x, int y, int width, int height)
    {
        var btn = new SimpleButton();
        btn.Text = text;
        btn.Location = new Point(x, y);
        btn.Size = new Size(width, height);
        btn.ButtonStyle = BorderStyles.Flat;
        btn.Appearance.BackColor = backColor;
        btn.Appearance.ForeColor = Color.White;
        btn.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        btn.Appearance.Options.UseBackColor = true;
        btn.Appearance.Options.UseForeColor = true;
        btn.Appearance.Options.UseFont = true;
        btn.Cursor = Cursors.Hand;
        return btn;
    }

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string pass = txtPassword.Text.Trim();

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
        {
            ModernMessageDialog.ShowWarning("Lütfen e-posta ve şifre alanlarını doldurun!");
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
            ModernMessageDialog.ShowError("Geçersiz e-posta veya şifre!");
        }
    }

    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        var regForm = new RegisterForm();
        regForm.ShowDialog(this);
    }
}
