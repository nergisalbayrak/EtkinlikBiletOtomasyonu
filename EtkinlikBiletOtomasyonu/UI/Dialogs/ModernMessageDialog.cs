using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using System.Drawing;
using System.Windows.Forms;

namespace EtkinlikBiletOtomasyonu.UI.Dialogs;

public enum ModernDialogType
{
    Success,
    Error,
    Warning,
    Confirm,
    Info
}

public class ModernMessageDialog : XtraForm
{
    private ModernMessageDialog(string title, string message, ModernDialogType type)
    {
        this.Text = title;
        this.Size = new Size(440, 240);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(241, 245, 249);

        Color headerColor = type switch
        {
            ModernDialogType.Success => Color.FromArgb(22, 163, 74),   // #16A34A
            ModernDialogType.Error => Color.FromArgb(220, 38, 38),     // #DC2626
            ModernDialogType.Warning => Color.FromArgb(234, 88, 12),   // #EA580C
            ModernDialogType.Confirm => Color.FromArgb(234, 88, 12),   // #EA580C
            _ => Color.FromArgb(37, 99, 235)                           // #2563EB
        };

        // Üst Renkli Başlık Şeridi
        var headerPanel = new PanelControl();
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Height = 46;
        headerPanel.BorderStyle = BorderStyles.NoBorder;
        headerPanel.Appearance.BackColor = headerColor;
        headerPanel.Appearance.Options.UseBackColor = true;

        var lblHeader = new LabelControl();
        lblHeader.Text = title;
        lblHeader.Appearance.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
        lblHeader.Appearance.ForeColor = Color.White;
        lblHeader.Location = new Point(18, 12);
        headerPanel.Controls.Add(lblHeader);

        // Orta Bilgi Kutucuğu
        var msgCard = new PanelControl();
        msgCard.Location = new Point(18, 60);
        msgCard.Size = new Size(388, 92);
        msgCard.BorderStyle = BorderStyles.Simple;
        msgCard.Appearance.BackColor = Color.White;
        msgCard.Appearance.Options.UseBackColor = true;

        var lblMessage = new LabelControl();
        lblMessage.Text = message;
        lblMessage.AutoSizeMode = LabelAutoSizeMode.None;
        lblMessage.Dock = DockStyle.Fill;
        lblMessage.Padding = new Padding(14, 10, 14, 10);
        lblMessage.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Regular);
        lblMessage.Appearance.ForeColor = Color.FromArgb(30, 41, 59);
        lblMessage.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblMessage.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        msgCard.Controls.Add(lblMessage);

        this.Controls.Add(msgCard);
        this.Controls.Add(headerPanel);

        // Alt Butonlar
        if (type == ModernDialogType.Confirm)
        {
            var btnConfirm = CreateButton("Evet, Onayla", Color.FromArgb(22, 163, 74), DialogResult.Yes, 152, 164, 132);
            var btnCancel = CreateButton("Vazgeç", Color.FromArgb(100, 116, 139), DialogResult.Cancel, 294, 164, 112);
            this.AcceptButton = btnConfirm;
            this.CancelButton = btnCancel;
            this.Controls.Add(btnConfirm);
            this.Controls.Add(btnCancel);
        }
        else
        {
            var btnOk = CreateButton("Tamam", headerColor, DialogResult.OK, 286, 164, 120);
            this.AcceptButton = btnOk;
            this.CancelButton = btnOk;
            this.Controls.Add(btnOk);
        }
    }

    private static SimpleButton CreateButton(string text, Color backColor, DialogResult result, int x, int y, int width)
    {
        var btn = new SimpleButton();
        btn.Text = text;
        btn.Size = new Size(width, 36);
        btn.Location = new Point(x, y);
        btn.DialogResult = result;
        btn.ButtonStyle = BorderStyles.Flat;
        btn.Appearance.BackColor = backColor;
        btn.Appearance.ForeColor = Color.White;
        btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btn.Appearance.Options.UseBackColor = true;
        btn.Appearance.Options.UseForeColor = true;
        btn.Appearance.Options.UseFont = true;
        btn.Cursor = Cursors.Hand;
        return btn;
    }

    public static void ShowSuccess(string message, string title = "Başarılı")
    {
        using var dlg = new ModernMessageDialog(title, message, ModernDialogType.Success);
        dlg.ShowDialog();
    }

    public static void ShowError(string message, string title = "Hata")
    {
        using var dlg = new ModernMessageDialog(title, message, ModernDialogType.Error);
        dlg.ShowDialog();
    }

    public static void ShowWarning(string message, string title = "Uyarı")
    {
        using var dlg = new ModernMessageDialog(title, message, ModernDialogType.Warning);
        dlg.ShowDialog();
    }

    public static void ShowInfo(string message, string title = "Bilgi")
    {
        using var dlg = new ModernMessageDialog(title, message, ModernDialogType.Info);
        dlg.ShowDialog();
    }

    public static bool ShowConfirm(string message, string title = "Onay")
    {
        using var dlg = new ModernMessageDialog(title, message, ModernDialogType.Confirm);
        return dlg.ShowDialog() == DialogResult.Yes;
    }
}
