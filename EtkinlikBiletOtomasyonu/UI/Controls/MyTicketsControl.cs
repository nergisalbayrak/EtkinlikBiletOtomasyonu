using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Windows.Forms;
using EtkinlikBiletOtomasyonu.DataAccess;
using EtkinlikBiletOtomasyonu.UI.Dialogs;

namespace EtkinlikBiletOtomasyonu.UI.Controls;

public class MyTicketsControl : XtraUserControl
{
    private GridControl gridTickets = null!;
    private GridView viewTickets = null!;
    private SimpleButton btnCompletePurchase = null!;
    private SimpleButton btnDetails = null!;
    private SimpleButton btnCancelTicket = null!;

    public MyTicketsControl()
    {
        InitializeComponents();
        LoadTickets();
    }

    private void InitializeComponents()
    {
        this.Size = new Size(980, 680);
        this.Dock = DockStyle.Fill;
        this.Padding = new Padding(20);

        var topPanel = new PanelControl();
        topPanel.Dock = DockStyle.Top;
        topPanel.Width = 940;
        topPanel.Height = 65;
        topPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

        var lblTitle = new LabelControl();
        lblTitle.Text = "Biletlerim ve Rezervasyonlarım";
        lblTitle.Appearance.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        lblTitle.Appearance.ForeColor = Color.FromArgb(30, 41, 59);
        lblTitle.Location = new Point(0, 15);
        topPanel.Controls.Add(lblTitle);

        btnCompletePurchase = new SimpleButton();
        btnCompletePurchase.Text = "Rezervasyonu Satın Al";
        btnCompletePurchase.Size = new Size(185, 40);
        btnCompletePurchase.Location = new Point(topPanel.Width - 635, 10);
        btnCompletePurchase.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCompletePurchase.Appearance.BackColor = Color.FromArgb(22, 163, 74); // #16A34A Yeşil
        btnCompletePurchase.Appearance.ForeColor = Color.White;
        btnCompletePurchase.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnCompletePurchase.Appearance.Options.UseBackColor = true;
        btnCompletePurchase.Appearance.Options.UseForeColor = true;
        btnCompletePurchase.Appearance.Options.UseFont = true;
        btnCompletePurchase.Click += BtnCompletePurchase_Click;
        topPanel.Controls.Add(btnCompletePurchase);

        btnCancelTicket = new SimpleButton();
        btnCancelTicket.Text = "Seçili Bileti İptal Et";
        btnCancelTicket.Size = new Size(190, 40);
        btnCancelTicket.Location = new Point(topPanel.Width - 440, 10);
        btnCancelTicket.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCancelTicket.Appearance.BackColor = Color.FromArgb(220, 38, 38);
        btnCancelTicket.Appearance.ForeColor = Color.White;
        btnCancelTicket.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnCancelTicket.Appearance.Options.UseBackColor = true;
        btnCancelTicket.Appearance.Options.UseForeColor = true;
        btnCancelTicket.Appearance.Options.UseFont = true;
        btnCancelTicket.Click += BtnCancelTicket_Click;
        topPanel.Controls.Add(btnCancelTicket);

        btnDetails = new SimpleButton();
        btnDetails.Text = "Bilet Detayı & QR Kod Göster";
        btnDetails.Size = new Size(230, 40);
        btnDetails.Location = new Point(topPanel.Width - 240, 10);
        btnDetails.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDetails.Appearance.BackColor = Color.FromArgb(37, 99, 235); // #2563EB Mavi
        btnDetails.Appearance.ForeColor = Color.White;
        btnDetails.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnDetails.Appearance.Options.UseBackColor = true;
        btnDetails.Appearance.Options.UseForeColor = true;
        btnDetails.Appearance.Options.UseFont = true;
        btnDetails.Click += BtnDetails_Click;
        topPanel.Controls.Add(btnDetails);

        this.Controls.Add(topPanel);

        gridTickets = new GridControl();
        gridTickets.Dock = DockStyle.Fill;
        viewTickets = new GridView(gridTickets);
        gridTickets.MainView = viewTickets;
        this.Controls.Add(gridTickets);
        gridTickets.BringToFront();
    }

    private void LoadTickets()
    {
        try
        {
            if (UserSession.CurrentUser == null) return;

            using var context = new AppDbContext();
            var list = context.Tickets
                .Include(t => t.Event)
                .ThenInclude(e => e!.Venue)
                .Where(t => t.UserId == UserSession.CurrentUser!.Id)
                .Select(t => new
                {
                    t.Id,
                    Etkinlik = t.Event != null ? t.Event.Title : "-",
                    Mekan = t.Event != null && t.Event.Venue != null ? t.Event.Venue.Name : "-",
                    Tarih = t.Event != null ? t.Event.EventDate : DateTime.MinValue,
                    Koltuk = t.SeatNumber,
                    SatinAlimTarihi = t.PurchaseDate,
                    Durum = t.Status
                })
                .ToList();

            gridTickets.DataSource = list;
            gridTickets.ForceInitialize();
            viewTickets.PopulateColumns();
            if (viewTickets.Columns["Id"] != null)
                viewTickets.Columns["Id"].Visible = false;

            viewTickets.OptionsView.ColumnAutoWidth = true;
            viewTickets.OptionsView.ShowGroupPanel = false;
            viewTickets.OptionsView.EnableAppearanceEvenRow = true;
            viewTickets.RowHeight = 40;
            viewTickets.OptionsFind.AlwaysVisible = true;
            viewTickets.OptionsBehavior.Editable = false;

            viewTickets.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName == "Durum")
                {
                    string status = viewTickets.GetRowCellValue(e.RowHandle, "Durum")?.ToString() ?? "";
                    if (status == "Active" || status == "Satıldı")
                    {
                        e.Appearance.BackColor = Color.FromArgb(220, 252, 231);
                        e.Appearance.ForeColor = Color.FromArgb(22, 101, 52);
                        e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                    }
                    else if (status == "Rezerve")
                    {
                        e.Appearance.BackColor = Color.FromArgb(254, 243, 199);
                        e.Appearance.ForeColor = Color.FromArgb(180, 83, 9);
                        e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                    }
                    else if (status == "İptal")
                    {
                        e.Appearance.BackColor = Color.FromArgb(254, 226, 226);
                        e.Appearance.ForeColor = Color.FromArgb(185, 28, 28);
                        e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                    }
                }
            };
        }
        catch (Exception ex)
        {
            ModernMessageDialog.ShowError("Biletler yüklenirken hata oluştu: " + ex.Message);
        }
    }

    private void BtnCompletePurchase_Click(object? sender, EventArgs e)
    {
        int rowHandle = viewTickets.FocusedRowHandle;
        if (rowHandle < 0)
        {
            ModernMessageDialog.ShowWarning("Lütfen satın almak istediğiniz rezervasyonu seçin.");
            return;
        }

        string currentStatus = viewTickets.GetRowCellValue(rowHandle, "Durum")?.ToString() ?? "";
        if (currentStatus == "Satıldı" || currentStatus == "Active")
        {
            ModernMessageDialog.ShowInfo("Bu bilet zaten satın alınmış.");
            return;
        }
        if (currentStatus == "İptal")
        {
            ModernMessageDialog.ShowInfo("İptal edilmiş bir bilet satın alınamaz.");
            return;
        }

        string seat = viewTickets.GetRowCellValue(rowHandle, "Koltuk")?.ToString() ?? "";
        string eventTitle = viewTickets.GetRowCellValue(rowHandle, "Etkinlik")?.ToString() ?? "";

        if (!ModernMessageDialog.ShowConfirm(
            $"{eventTitle} etkinliğindeki {seat} numaralı rezervasyonu satın almak istediğinize emin misiniz?",
            "Rezervasyon Satın Alma Onayı"))
        {
            return;
        }

        try
        {
            int ticketId = Convert.ToInt32(viewTickets.GetRowCellValue(rowHandle, "Id"));
            using var context = new AppDbContext();
            var ticket = context.Tickets.FirstOrDefault(t => t.Id == ticketId);
            if (ticket == null)
            {
                ModernMessageDialog.ShowError("Bilet bulunamadı.");
                return;
            }

            if (ticket.Status != "Rezerve")
            {
                ModernMessageDialog.ShowInfo("Yalnızca rezerve durumundaki biletler satın alınabilir.");
                return;
            }

            ticket.Status = "Satıldı";
            ticket.PurchaseDate = DateTime.UtcNow;
            context.SaveChanges();

            ModernMessageDialog.ShowSuccess("Rezervasyonunuz başarıyla satın alındı!");
            LoadTickets();
        }
        catch (Exception ex)
        {
            ModernMessageDialog.ShowError("Satın alma işlemi sırasında hata oluştu: " + ex.Message);
        }
    }

    private void BtnDetails_Click(object? sender, EventArgs e)
    {
        int rowHandle = viewTickets.FocusedRowHandle;
        if (rowHandle < 0)
        {
            ModernMessageDialog.ShowWarning("Lütfen detayını görmek istediğiniz bileti seçin.");
            return;
        }

        int ticketId = Convert.ToInt32(viewTickets.GetRowCellValue(rowHandle, "Id"));
        var detailForm = new TicketDetailForm(ticketId);
        detailForm.ShowDialog();
    }

    private void BtnCancelTicket_Click(object? sender, EventArgs e)
    {
        int rowHandle = viewTickets.FocusedRowHandle;
        if (rowHandle < 0)
        {
            ModernMessageDialog.ShowWarning("Lütfen iptal etmek istediğiniz bileti seçin.");
            return;
        }

        string currentStatus = viewTickets.GetRowCellValue(rowHandle, "Durum")?.ToString() ?? "";
        if (currentStatus == "İptal")
        {
            ModernMessageDialog.ShowInfo("Bu bilet zaten iptal edilmiş.");
            return;
        }

        string seat = viewTickets.GetRowCellValue(rowHandle, "Koltuk")?.ToString() ?? "";
        string eventTitle = viewTickets.GetRowCellValue(rowHandle, "Etkinlik")?.ToString() ?? "";

        if (!ModernMessageDialog.ShowConfirm(
            $"{eventTitle} etkinliğindeki {seat} numaralı biletinizi iptal etmek istediğinize emin misiniz?",
            "Bilet İptal Onayı"))
        {
            return;
        }

        try
        {
            int ticketId = Convert.ToInt32(viewTickets.GetRowCellValue(rowHandle, "Id"));
            using var context = new AppDbContext();
            var ticket = context.Tickets.FirstOrDefault(t => t.Id == ticketId);
            if (ticket == null)
            {
                ModernMessageDialog.ShowError("Bilet bulunamadı.");
                return;
            }

            if (ticket.Status == "İptal")
            {
                ModernMessageDialog.ShowInfo("Bu bilet zaten iptal edilmiş.");
                return;
            }

            ticket.Status = "İptal";

            var ev = context.Events.Find(ticket.EventId);
            if (ev != null)
            {
                ev.AvailableSeats++;
            }

            context.SaveChanges();

            ModernMessageDialog.ShowSuccess("Biletiniz başarıyla iptal edildi.");
            LoadTickets();
        }
        catch (Exception ex)
        {
            ModernMessageDialog.ShowError("Bilet iptal edilirken hata oluştu: " + ex.Message);
        }
    }
}
