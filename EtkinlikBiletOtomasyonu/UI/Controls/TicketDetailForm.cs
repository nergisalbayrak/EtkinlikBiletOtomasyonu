using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraPrinting;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Windows.Forms;
using EtkinlikBiletOtomasyonu.DataAccess;
using EtkinlikBiletOtomasyonu.UI.Dialogs;
using QRCoder;

namespace EtkinlikBiletOtomasyonu.UI.Controls;

public class TicketDetailForm : XtraForm
{
    private readonly int _ticketId;
    private LabelControl lblEventTitle = null!;
    private LabelControl lblStatusBadge = null!;
    private LabelControl lblValTicketNo = null!;
    private LabelControl lblValSeat = null!;
    private LabelControl lblValVenue = null!;
    private LabelControl lblValDate = null!;
    private LabelControl lblValAttendee = null!;
    private PictureEdit picQr = null!;
    private Bitmap? _qrBitmap;

    public TicketDetailForm(int ticketId)
    {
        _ticketId = ticketId;
        this.Text = "Bilet Detayı ve QR Kod";
        this.Size = new Size(480, 640);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(241, 245, 249);
        InitializeComponent();
        LoadTicketDetails();
    }

    private void InitializeComponent()
    {
        var mainLayout = new TableLayoutPanel();
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.ColumnCount = 1;
        mainLayout.RowCount = 4;
        mainLayout.Padding = new Padding(16);
        mainLayout.BackColor = Color.FromArgb(241, 245, 249);
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 210F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

        // 1. Üst Başlık Kartı (#1E293B)
        var headerCard = new PanelControl();
        headerCard.Dock = DockStyle.Fill;
        headerCard.Margin = new Padding(0, 0, 0, 10);
        headerCard.BorderStyle = BorderStyles.NoBorder;
        headerCard.Appearance.BackColor = Color.FromArgb(30, 41, 59);
        headerCard.Appearance.Options.UseBackColor = true;

        lblEventTitle = new LabelControl();
        lblEventTitle.Text = "Etkinlik";
        lblEventTitle.AutoSizeMode = LabelAutoSizeMode.None;
        lblEventTitle.Location = new Point(16, 14);
        lblEventTitle.Size = new Size(295, 38);
        lblEventTitle.Appearance.Font = new Font("Segoe UI", 12.5f, FontStyle.Bold);
        lblEventTitle.Appearance.ForeColor = Color.White;
        lblEventTitle.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblEventTitle.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
        headerCard.Controls.Add(lblEventTitle);

        lblStatusBadge = new LabelControl();
        lblStatusBadge.Text = "DURUM";
        lblStatusBadge.AutoSizeMode = LabelAutoSizeMode.None;
        lblStatusBadge.Size = new Size(96, 28);
        lblStatusBadge.Location = new Point(322, 19);
        lblStatusBadge.Appearance.BackColor = Color.FromArgb(22, 163, 74);
        lblStatusBadge.Appearance.ForeColor = Color.White;
        lblStatusBadge.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblStatusBadge.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lblStatusBadge.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblStatusBadge.Appearance.Options.UseBackColor = true;
        lblStatusBadge.Appearance.Options.UseForeColor = true;
        lblStatusBadge.Appearance.Options.UseFont = true;
        headerCard.Controls.Add(lblStatusBadge);

        mainLayout.Controls.Add(headerCard, 0, 0);

        // 2. Bilgi Kutucukları (2 Sütun TableLayoutPanel)
        var infoGrid = new TableLayoutPanel();
        infoGrid.Dock = DockStyle.Fill;
        infoGrid.ColumnCount = 2;
        infoGrid.RowCount = 3;
        infoGrid.Margin = new Padding(0, 0, 0, 10);
        infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        infoGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        infoGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        infoGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));

        infoGrid.Controls.Add(CreateInfoBox("BİLET NO", out lblValTicketNo), 0, 0);
        infoGrid.Controls.Add(CreateInfoBox("KOLTUK", out lblValSeat), 1, 0);
        infoGrid.Controls.Add(CreateInfoBox("MEKAN", out lblValVenue), 0, 1);
        infoGrid.Controls.Add(CreateInfoBox("TARİH & SAAT", out lblValDate), 1, 1);

        var attendeeBox = CreateInfoBox("KATILIMCI", out lblValAttendee);
        infoGrid.Controls.Add(attendeeBox, 0, 2);
        infoGrid.SetColumnSpan(attendeeBox, 2);

        mainLayout.Controls.Add(infoGrid, 0, 1);

        // 3. Alt QR Alanı (Beyaz çerçeveli kart içinde ortalanmış PictureEdit)
        var qrCard = new PanelControl();
        qrCard.Dock = DockStyle.Fill;
        qrCard.Margin = new Padding(4, 0, 4, 10);
        qrCard.Padding = new Padding(12);
        qrCard.BorderStyle = BorderStyles.Simple;
        qrCard.Appearance.BackColor = Color.White;
        qrCard.Appearance.Options.UseBackColor = true;

        picQr = new PictureEdit();
        picQr.Dock = DockStyle.Fill;
        picQr.Properties.SizeMode = PictureSizeMode.Squeeze;
        picQr.Properties.ShowMenu = false;
        picQr.Properties.ReadOnly = true;
        picQr.Properties.BorderStyle = BorderStyles.NoBorder;
        picQr.Properties.Appearance.BackColor = Color.White;
        picQr.Properties.Appearance.Options.UseBackColor = true;
        qrCard.Controls.Add(picQr);

        mainLayout.Controls.Add(qrCard, 0, 2);

        // 4. Alt Aksiyon Çubuğu (Bileti PDF İndir + Kapat)
        var bottomBar = new TableLayoutPanel();
        bottomBar.Dock = DockStyle.Fill;
        bottomBar.ColumnCount = 2;
        bottomBar.RowCount = 1;
        bottomBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        bottomBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));

        var btnPdf = new SimpleButton();
        btnPdf.Text = "Bileti PDF İndir";
        btnPdf.Dock = DockStyle.Fill;
        btnPdf.Margin = new Padding(4, 4, 6, 0);
        btnPdf.ButtonStyle = BorderStyles.Flat;
        btnPdf.Appearance.BackColor = Color.FromArgb(220, 38, 38);
        btnPdf.Appearance.ForeColor = Color.White;
        btnPdf.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btnPdf.Appearance.Options.UseBackColor = true;
        btnPdf.Appearance.Options.UseForeColor = true;
        btnPdf.Appearance.Options.UseFont = true;
        btnPdf.Cursor = Cursors.Hand;
        btnPdf.Click += BtnPdf_Click;

        var btnClose = new SimpleButton();
        btnClose.Text = "Kapat";
        btnClose.Dock = DockStyle.Fill;
        btnClose.Margin = new Padding(6, 4, 4, 0);
        btnClose.ButtonStyle = BorderStyles.Flat;
        btnClose.Appearance.BackColor = Color.FromArgb(30, 41, 59);
        btnClose.Appearance.ForeColor = Color.White;
        btnClose.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btnClose.Appearance.Options.UseBackColor = true;
        btnClose.Appearance.Options.UseForeColor = true;
        btnClose.Appearance.Options.UseFont = true;
        btnClose.Cursor = Cursors.Hand;
        btnClose.Click += (s, e) => this.Close();

        bottomBar.Controls.Add(btnPdf, 0, 0);
        bottomBar.Controls.Add(btnClose, 1, 0);

        mainLayout.Controls.Add(bottomBar, 0, 3);

        this.Controls.Add(mainLayout);
    }

    private static PanelControl CreateInfoBox(string labelText, out LabelControl valueLabel)
    {
        var box = new PanelControl();
        box.Dock = DockStyle.Fill;
        box.Margin = new Padding(4);
        box.BorderStyle = BorderStyles.Simple;
        box.Appearance.BackColor = Color.White;
        box.Appearance.Options.UseBackColor = true;

        var lblCaption = new LabelControl();
        lblCaption.Text = labelText;
        lblCaption.Location = new Point(12, 8);
        lblCaption.Appearance.Font = new Font("Segoe UI", 8, FontStyle.Bold);
        lblCaption.Appearance.ForeColor = Color.FromArgb(100, 116, 139);
        box.Controls.Add(lblCaption);

        valueLabel = new LabelControl();
        valueLabel.Text = "-";
        valueLabel.AutoSizeMode = LabelAutoSizeMode.None;
        valueLabel.Location = new Point(12, 26);
        valueLabel.Size = new Size(180, 24);
        valueLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        valueLabel.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        valueLabel.Appearance.ForeColor = Color.FromArgb(30, 41, 59);
        valueLabel.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
        box.Controls.Add(valueLabel);

        return box;
    }

    private void LoadTicketDetails()
    {
        using var context = new AppDbContext();
        var ticket = context.Tickets
            .Include(t => t.Event)
            .ThenInclude(e => e!.Venue)
            .Include(t => t.User)
            .FirstOrDefault(t => t.Id == _ticketId);

        if (ticket == null)
        {
            lblEventTitle.Text = "Bilet Bulunamadı";
            lblStatusBadge.Text = "HATA";
            lblStatusBadge.Appearance.BackColor = Color.FromArgb(220, 38, 38);
            return;
        }

        lblEventTitle.Text = ticket.Event?.Title ?? "-";
        lblStatusBadge.Text = ticket.Status;

        if (ticket.Status == "Satıldı" || ticket.Status == "Active")
        {
            lblStatusBadge.Appearance.BackColor = Color.FromArgb(22, 163, 74);
        }
        else if (ticket.Status == "Rezerve")
        {
            lblStatusBadge.Appearance.BackColor = Color.FromArgb(234, 88, 12);
        }
        else
        {
            lblStatusBadge.Appearance.BackColor = Color.FromArgb(220, 38, 38);
        }

        lblValTicketNo.Text = $"#{ticket.Id}";
        lblValSeat.Text = ticket.SeatNumber;
        lblValVenue.Text = ticket.Event?.Venue?.Name ?? "-";
        lblValDate.Text = ticket.Event != null ? ticket.Event.EventDate.ToString("dd.MM.yyyy HH:mm") : "-";
        lblValAttendee.Text = ticket.User?.Username ?? "-";

        string qrText = $"TICKET-ID:{ticket.Id}|EVENT:{ticket.Event?.Title}|SEAT:{ticket.SeatNumber}|USER:{ticket.User?.Username}";
        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new QRCode(qrCodeData);
        using var bitmap = qrCode.GetGraphic(6);
        _qrBitmap?.Dispose();
        _qrBitmap = new Bitmap(bitmap);
        picQr.Image = _qrBitmap;
    }

    private void BtnPdf_Click(object? sender, EventArgs e)
    {
        if (_qrBitmap == null)
        {
            ModernMessageDialog.ShowWarning("PDF oluşturulacak bilet bilgisi bulunamadı.");
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "PDF Dosyası (*.pdf)|*.pdf",
            FileName = $"Bilet_{_ticketId}.pdf"
        };

        if (sfd.ShowDialog() != DialogResult.OK) return;

        try
        {
            using var ps = new PrintingSystem();
            using var link = new Link(ps);
            link.CreateDetailArea += (s, args) =>
            {
                var g = args.Graph;
                g.BackColor = Color.FromArgb(30, 41, 59);
                g.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                g.DrawString(lblEventTitle.Text, Color.White, new RectangleF(0, 0, 520, 45), DevExpress.XtraPrinting.BorderSide.None);

                g.BackColor = Color.White;
                g.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                g.DrawString($"BİLET NO: {lblValTicketNo.Text}   |   DURUM: {lblStatusBadge.Text}", Color.FromArgb(30, 41, 59), new RectangleF(0, 60, 520, 28), DevExpress.XtraPrinting.BorderSide.None);

                g.Font = new Font("Segoe UI", 10.5f, FontStyle.Regular);
                g.DrawString($"Koltuk: {lblValSeat.Text}", Color.FromArgb(51, 65, 85), new RectangleF(0, 96, 520, 24), DevExpress.XtraPrinting.BorderSide.None);
                g.DrawString($"Mekan: {lblValVenue.Text}", Color.FromArgb(51, 65, 85), new RectangleF(0, 124, 520, 24), DevExpress.XtraPrinting.BorderSide.None);
                g.DrawString($"Tarih & Saat: {lblValDate.Text}", Color.FromArgb(51, 65, 85), new RectangleF(0, 152, 520, 24), DevExpress.XtraPrinting.BorderSide.None);
                g.DrawString($"Katılımcı: {lblValAttendee.Text}", Color.FromArgb(51, 65, 85), new RectangleF(0, 180, 520, 24), DevExpress.XtraPrinting.BorderSide.None);

                g.DrawImage(_qrBitmap, new RectangleF(160, 224, 200, 200), DevExpress.XtraPrinting.BorderSide.All, Color.Transparent);
            };
            link.CreateDocument();
            ps.ExportToPdf(sfd.FileName);

            ModernMessageDialog.ShowSuccess("Biletiniz PDF olarak başarıyla kaydedildi.");
        }
        catch (Exception ex)
        {
            ModernMessageDialog.ShowError("PDF kaydedilirken hata oluştu: " + ex.Message);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _qrBitmap?.Dispose();
        }
        base.Dispose(disposing);
    }
}
