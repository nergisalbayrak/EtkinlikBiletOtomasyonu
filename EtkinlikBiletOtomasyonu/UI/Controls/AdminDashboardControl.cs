using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Windows.Forms;
using EtkinlikBiletOtomasyonu.DataAccess;
using EtkinlikBiletOtomasyonu.Entities;
using EtkinlikBiletOtomasyonu.UI.Dialogs;

namespace EtkinlikBiletOtomasyonu.UI.Controls;

public class AdminDashboardControl : XtraUserControl
{
    private GridControl gridEvents = null!;
    private GridView viewEvents = null!;
    private SimpleButton btnAddEvent = null!;
    private SimpleButton btnDeleteEvent = null!;
    private LabelControl lblTotalEvents = null!;
    private LabelControl lblSoldTickets = null!;
    private LabelControl lblActiveReservations = null!;
    private LabelControl lblTotalRevenue = null!;

    public AdminDashboardControl()
    {
        InitializeComponents();
        LoadDashboardData();
    }

    private void InitializeComponents()
    {
        this.Dock = DockStyle.Fill;
        this.Padding = new Padding(20);

        var mainLayout = new TableLayoutPanel();
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.RowCount = 3;
        mainLayout.ColumnCount = 1;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 140F)); // KPI Kartları
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));  // Grid (Dock = Fill)
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));  // Butonlar

        // KPI Kartları (TableLayoutPanel - 4 sütun, eşit %25 genişlik, Height = 130)
        var tableCards = new TableLayoutPanel();
        tableCards.Dock = DockStyle.Fill;
        tableCards.RowCount = 1;
        tableCards.ColumnCount = 4;
        tableCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tableCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tableCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tableCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tableCards.Margin = new Padding(0, 0, 0, 10);

        tableCards.Controls.Add(CreateStatCard("Toplam Etkinlik", out lblTotalEvents, Color.FromArgb(37, 99, 235)), 0, 0);       // Mavi #2563EB
        tableCards.Controls.Add(CreateStatCard("Satılan Bilet", out lblSoldTickets, Color.FromArgb(22, 163, 74)), 1, 0);       // Yeşil #16A34A
        tableCards.Controls.Add(CreateStatCard("Aktif Rezervasyon", out lblActiveReservations, Color.FromArgb(234, 88, 12)), 2, 0); // Turuncu #EA580C
        tableCards.Controls.Add(CreateStatCard("Toplam Hasılat", out lblTotalRevenue, Color.FromArgb(124, 58, 237)), 3, 0);     // Mor #7C3AED

        mainLayout.Controls.Add(tableCards, 0, 0);

        // Ortadaki Tablo (Dock = Fill, BringToFront)
        gridEvents = new GridControl();
        gridEvents.Dock = DockStyle.Fill;
        viewEvents = new GridView(gridEvents);
        gridEvents.MainView = viewEvents;
        mainLayout.Controls.Add(gridEvents, 0, 1);
        gridEvents.BringToFront();

        // Alt Buton Paneli
        var bottomPanel = new Panel();
        bottomPanel.Dock = DockStyle.Fill;

        btnAddEvent = new SimpleButton();
        btnAddEvent.Text = "Yeni Etkinlik Ekle";
        btnAddEvent.Size = new Size(180, 40);
        btnAddEvent.Location = new Point(0, 10);
        btnAddEvent.Appearance.BackColor = Color.FromArgb(37, 99, 235);
        btnAddEvent.Appearance.ForeColor = Color.White;
        btnAddEvent.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btnAddEvent.Appearance.Options.UseBackColor = true;
        btnAddEvent.Appearance.Options.UseForeColor = true;
        btnAddEvent.Appearance.Options.UseFont = true;
        btnAddEvent.Click += BtnAddEvent_Click;
        bottomPanel.Controls.Add(btnAddEvent);

        btnDeleteEvent = new SimpleButton();
        btnDeleteEvent.Text = "Seçili Etkinliği Sil";
        btnDeleteEvent.Size = new Size(180, 40);
        btnDeleteEvent.Location = new Point(195, 10);
        btnDeleteEvent.Appearance.BackColor = Color.FromArgb(220, 38, 38);
        btnDeleteEvent.Appearance.ForeColor = Color.White;
        btnDeleteEvent.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btnDeleteEvent.Appearance.Options.UseBackColor = true;
        btnDeleteEvent.Appearance.Options.UseForeColor = true;
        btnDeleteEvent.Appearance.Options.UseFont = true;
        btnDeleteEvent.Click += BtnDeleteEvent_Click;
        bottomPanel.Controls.Add(btnDeleteEvent);

        var btnExportExcel = new SimpleButton();
        btnExportExcel.Text = "Excel'e Aktar";
        btnExportExcel.Size = new Size(160, 40);
        btnExportExcel.Location = new Point(bottomPanel.Width - 335, 10);
        btnExportExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExportExcel.Appearance.BackColor = Color.FromArgb(22, 163, 74);
        btnExportExcel.Appearance.ForeColor = Color.White;
        btnExportExcel.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnExportExcel.Appearance.Options.UseBackColor = true;
        btnExportExcel.Appearance.Options.UseForeColor = true;
        btnExportExcel.Appearance.Options.UseFont = true;
        btnExportExcel.Click += BtnExportExcel_Click;
        bottomPanel.Controls.Add(btnExportExcel);

        var btnExportPdf = new SimpleButton();
        btnExportPdf.Text = "PDF Rapor Al";
        btnExportPdf.Size = new Size(160, 40);
        btnExportPdf.Location = new Point(bottomPanel.Width - 165, 10);
        btnExportPdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExportPdf.Appearance.BackColor = Color.FromArgb(220, 38, 38);
        btnExportPdf.Appearance.ForeColor = Color.White;
        btnExportPdf.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnExportPdf.Appearance.Options.UseBackColor = true;
        btnExportPdf.Appearance.Options.UseForeColor = true;
        btnExportPdf.Appearance.Options.UseFont = true;
        btnExportPdf.Click += BtnExportPdf_Click;
        bottomPanel.Controls.Add(btnExportPdf);

        mainLayout.Controls.Add(bottomPanel, 0, 2);

        this.Controls.Add(mainLayout);
    }

    private PanelControl CreateStatCard(string title, out LabelControl valueLabel, Color backColor)
    {
        var panel = new PanelControl();
        panel.Dock = DockStyle.Fill;
        panel.Appearance.BackColor = backColor;
        panel.Appearance.Options.UseBackColor = true;
        panel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        panel.Margin = new Padding(6);

        var lblTitle = new LabelControl();
        lblTitle.Text = title;
        lblTitle.Appearance.ForeColor = Color.White;
        lblTitle.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblTitle.Location = new Point(15, 15);
        panel.Controls.Add(lblTitle);

        valueLabel = new LabelControl();
        valueLabel.Text = "0";
        valueLabel.Appearance.ForeColor = Color.White;
        valueLabel.Appearance.Font = new Font("Segoe UI", 22, FontStyle.Bold);
        valueLabel.Location = new Point(15, 45);
        panel.Controls.Add(valueLabel);

        return panel;
    }

    private void LoadDashboardData()
    {
        try
        {
            using var context = new AppDbContext();

            int totalEvents = context.Events.Count();
            int totalTickets = context.Tickets.Count(t => t.Status == "Active" || t.Status == "Satıldı");
            int activeRes = context.Tickets.Count(t => t.Status == "Rezerve" || t.Status == "Active");
            decimal totalRevenue = context.Tickets
                .Where(t => t.Status == "Active" || t.Status == "Satıldı")
                .Join(context.Events, t => t.EventId, e => e.Id, (t, e) => e.Price)
                .Sum();

            lblTotalEvents.Text = totalEvents.ToString();
            lblSoldTickets.Text = totalTickets.ToString();
            lblActiveReservations.Text = activeRes.ToString();
            lblTotalRevenue.Text = totalRevenue.ToString("N2") + " ₺";

            var list = context.Events
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .Select(e => new
                {
                    e.Id,
                    e.Title,
                    e.Description,
                    Kategori = e.Category != null ? e.Category.Name : "-",
                    Mekan = e.Venue != null ? e.Venue.Name : "-",
                    Tarih = e.EventDate,
                    Fiyat = e.Price,
                    KalanKoltuk = e.AvailableSeats
                })
                .ToList();

            gridEvents.DataSource = list;
            viewEvents.PopulateColumns();
            if (viewEvents.Columns["Id"] != null)
                viewEvents.Columns["Id"].Visible = false;

            viewEvents.OptionsView.ColumnAutoWidth = true;
            viewEvents.OptionsView.ShowGroupPanel = false;
            viewEvents.OptionsView.EnableAppearanceEvenRow = true;
            viewEvents.RowHeight = 40;
            viewEvents.OptionsFind.AlwaysVisible = true;
            viewEvents.OptionsBehavior.Editable = false;

            viewEvents.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName == "KalanKoltuk")
                {
                    var val = viewEvents.GetRowCellValue(e.RowHandle, "KalanKoltuk");
                    if (val != null && Convert.ToInt32(val) < 5)
                    {
                        e.Appearance.ForeColor = Color.Red;
                        e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                    }
                }
            };
        }
        catch (Exception ex)
        {
            ModernMessageDialog.ShowError("Dashboard verileri yüklenirken hata oluştu: " + ex.Message);
        }
    }

    private void BtnAddEvent_Click(object? sender, EventArgs e)
    {
        var form = new EventAddForm();
        if (form.ShowDialog() == DialogResult.OK)
        {
            LoadDashboardData();
        }
    }

    private void BtnDeleteEvent_Click(object? sender, EventArgs e)
    {
        int rowHandle = viewEvents.FocusedRowHandle;
        if (rowHandle < 0)
        {
            ModernMessageDialog.ShowWarning("Lütfen silinecek etkinliği seçin.");
            return;
        }

        int eventId = Convert.ToInt32(viewEvents.GetRowCellValue(rowHandle, "Id"));
        if (ModernMessageDialog.ShowConfirm("Bu etkinliği silmek istediğinize emin misiniz?", "Etkinlik Silme Onayı"))
        {
            try
            {
                using var context = new AppDbContext();
                var ev = context.Events.Find(eventId);
                if (ev != null)
                {
                    context.Events.Remove(ev);
                    context.SaveChanges();
                    LoadDashboardData();
                    ModernMessageDialog.ShowSuccess("Etkinlik başarıyla silindi.");
                }
            }
            catch (Exception ex)
            {
                ModernMessageDialog.ShowError("Silme sırasında hata oluştu: " + ex.Message);
            }
        }
    }

    private void BtnExportExcel_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"Etkinlik_Raporu_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                viewEvents.ExportToXlsx(sfd.FileName);
                ModernMessageDialog.ShowSuccess("Etkinlik listesi Excel dosyası olarak başarıyla kaydedildi.");
            }
            catch (Exception ex)
            {
                ModernMessageDialog.ShowError("Excel dışa aktarma hatası: " + ex.Message);
            }
        }
    }

    private void BtnExportPdf_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "PDF Dosyası (*.pdf)|*.pdf",
            FileName = $"Etkinlik_Raporu_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                viewEvents.ExportToPdf(sfd.FileName);
                ModernMessageDialog.ShowSuccess("Etkinlik listesi PDF dosyası olarak başarıyla kaydedildi.");
            }
            catch (Exception ex)
            {
                ModernMessageDialog.ShowError("PDF dışa aktarma hatası: " + ex.Message);
            }
        }
    }
}
