using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Windows.Forms;
using EtkinlikBiletOtomasyonu.DataAccess;
using EtkinlikBiletOtomasyonu.UI.Dialogs;

namespace EtkinlikBiletOtomasyonu.UI.Controls;

public class SoldTicketsControl : XtraUserControl
{
    private GridControl gridTickets = null!;
    private GridView viewTickets = null!;
    private SimpleButton btnExportExcel = null!;
    private SimpleButton btnExportPdf = null!;

    public SoldTicketsControl()
    {
        InitializeComponents();
        LoadSoldTickets();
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
        topPanel.BorderStyle = BorderStyles.NoBorder;

        var lblTitle = new LabelControl();
        lblTitle.Text = "Tüm Satılan Biletler";
        lblTitle.Appearance.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        lblTitle.Appearance.ForeColor = Color.FromArgb(30, 41, 59);
        lblTitle.Location = new Point(0, 15);
        topPanel.Controls.Add(lblTitle);

        btnExportExcel = CreateExportButton("Excel'e Aktar", Color.FromArgb(22, 163, 74), topPanel.Width - 340);
        btnExportExcel.Click += BtnExportExcel_Click;
        topPanel.Controls.Add(btnExportExcel);

        btnExportPdf = CreateExportButton("PDF Rapor Al", Color.FromArgb(220, 38, 38), topPanel.Width - 165);
        btnExportPdf.Click += BtnExportPdf_Click;
        topPanel.Controls.Add(btnExportPdf);

        this.Controls.Add(topPanel);

        gridTickets = new GridControl();
        gridTickets.Dock = DockStyle.Fill;
        viewTickets = new GridView(gridTickets);
        gridTickets.MainView = viewTickets;
        this.Controls.Add(gridTickets);
        gridTickets.BringToFront();
    }

    private static SimpleButton CreateExportButton(string text, Color backColor, int x)
    {
        var btn = new SimpleButton();
        btn.Text = text;
        btn.Size = new Size(165, 40);
        btn.Location = new Point(x, 10);
        btn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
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

    private void LoadSoldTickets()
    {
        try
        {
            using var context = new AppDbContext();
            var list = context.Tickets
                .Include(t => t.Event)
                .ThenInclude(e => e!.Venue)
                .Include(t => t.User)
                .Select(t => new
                {
                    t.Id,
                    Etkinlik = t.Event != null ? t.Event.Title : "-",
                    Kullanici = t.User != null ? t.User.Username : "-",
                    Email = t.User != null ? t.User.Email : "-",
                    Koltuk = t.SeatNumber,
                    Fiyat = t.Event != null && t.Status != "İptal" ? t.Event.Price : 0m,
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
            viewTickets.OptionsView.ShowFooter = true;
            viewTickets.RowHeight = 40;
            viewTickets.OptionsFind.AlwaysVisible = true;
            viewTickets.OptionsBehavior.Editable = false;

            if (viewTickets.Columns["Etkinlik"] != null)
            {
                viewTickets.Columns["Etkinlik"].SummaryItem.SummaryType = SummaryItemType.Count;
                viewTickets.Columns["Etkinlik"].SummaryItem.DisplayFormat = "Toplam: {0} Bilet";
            }

            if (viewTickets.Columns["Fiyat"] != null)
            {
                viewTickets.Columns["Fiyat"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                viewTickets.Columns["Fiyat"].DisplayFormat.FormatString = "N2";
                viewTickets.Columns["Fiyat"].SummaryItem.SummaryType = SummaryItemType.Sum;
                viewTickets.Columns["Fiyat"].SummaryItem.DisplayFormat = "Toplam Hasılat: {0:N2} ₺";
            }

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
            ModernMessageDialog.ShowError("Satılan biletler yüklenirken hata oluştu: " + ex.Message);
        }
    }

    private void BtnExportExcel_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"Satilan_Biletler_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                viewTickets.ExportToXlsx(sfd.FileName);
                ModernMessageDialog.ShowSuccess("Bilet raporu Excel dosyası olarak başarıyla kaydedildi.");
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
            FileName = $"Satilan_Biletler_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                viewTickets.ExportToPdf(sfd.FileName);
                ModernMessageDialog.ShowSuccess("Bilet raporu PDF dosyası olarak başarıyla kaydedildi.");
            }
            catch (Exception ex)
            {
                ModernMessageDialog.ShowError("PDF dışa aktarma hatası: " + ex.Message);
            }
        }
    }
}
