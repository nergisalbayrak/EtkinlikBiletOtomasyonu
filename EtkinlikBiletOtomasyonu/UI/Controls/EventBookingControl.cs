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

public class EventBookingControl : XtraUserControl
{
    private GridControl gridControl = null!;
    private GridView gridView = null!;
    private PanelControl topPanel = null!;
    private SimpleButton btnAll = null!;
    private SimpleButton btnConcert = null!;
    private SimpleButton btnTheater = null!;
    private SimpleButton btnCinema = null!;
    private SimpleButton btnBookSeat = null!;
    private int? selectedCategoryId = null;

    public EventBookingControl()
    {
        InitializeComponents();
        LoadEvents();
    }

    private void InitializeComponents()
    {
        this.Size = new Size(980, 680);
        this.Dock = DockStyle.Fill;
        this.Padding = new Padding(20);

        topPanel = new PanelControl();
        topPanel.Dock = DockStyle.Top;
        topPanel.Width = 940;
        topPanel.Height = 70;
        topPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

        var lblTitle = new LabelControl();
        lblTitle.Text = "Etkinlikler & Bilet Al";
        lblTitle.Appearance.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        lblTitle.Appearance.ForeColor = Color.FromArgb(30, 41, 59);
        lblTitle.Location = new Point(0, 15);
        topPanel.Controls.Add(lblTitle);

        int btnX = 260;
        btnAll = CreateCategoryButton("Tümü", btnX, 15, (s, e) => { selectedCategoryId = null; LoadEvents(); });
        btnConcert = CreateCategoryButton("Konser", btnX + 90, 15, (s, e) => { selectedCategoryId = 1; LoadEvents(); });
        btnTheater = CreateCategoryButton("Tiyatro", btnX + 180, 15, (s, e) => { selectedCategoryId = 2; LoadEvents(); });
        btnCinema = CreateCategoryButton("Sinema", btnX + 270, 15, (s, e) => { selectedCategoryId = 3; LoadEvents(); });

        topPanel.Controls.AddRange(new Control[] { btnAll, btnConcert, btnTheater, btnCinema });

        btnBookSeat = new SimpleButton();
        btnBookSeat.Text = "Koltuk Seç & Bilet Al";
        btnBookSeat.Size = new Size(180, 40);
        btnBookSeat.Location = new Point(topPanel.Width - 190, 12);
        btnBookSeat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBookSeat.Appearance.BackColor = Color.FromArgb(22, 163, 74);
        btnBookSeat.Appearance.ForeColor = Color.White;
        btnBookSeat.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btnBookSeat.Appearance.Options.UseBackColor = true;
        btnBookSeat.Appearance.Options.UseForeColor = true;
        btnBookSeat.Appearance.Options.UseFont = true;
        btnBookSeat.Click += BtnBookSeat_Click;
        topPanel.Controls.Add(btnBookSeat);

        gridControl = new GridControl();
        gridControl.Dock = DockStyle.Fill;
        gridView = new GridView(gridControl);
        gridControl.MainView = gridView;

        this.Controls.Add(gridControl);
        this.Controls.Add(topPanel);
        gridControl.BringToFront();
    }

    private SimpleButton CreateCategoryButton(string text, int x, int y, EventHandler onClick)
    {
        var btn = new SimpleButton();
        btn.Text = text;
        btn.Size = new Size(80, 35);
        btn.Location = new Point(x, y);
        btn.Appearance.BackColor = Color.FromArgb(241, 245, 249);
        btn.Appearance.ForeColor = Color.FromArgb(51, 65, 85);
        btn.Appearance.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        btn.Appearance.Options.UseBackColor = true;
        btn.Appearance.Options.UseForeColor = true;
        btn.Appearance.Options.UseFont = true;
        btn.Click += onClick;
        return btn;
    }

    private void LoadEvents()
    {
        try
        {
            using var context = new AppDbContext();
            var query = context.Events
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .AsQueryable();

            if (selectedCategoryId.HasValue)
            {
                query = query.Where(e => e.CategoryId == selectedCategoryId.Value);
            }

            var list = query.Select(e => new
            {
                e.Id,
                Etkinlik = e.Title,
                Açıklama = e.Description,
                Kategori = e.Category != null ? e.Category.Name : "-",
                Mekan = e.Venue != null ? e.Venue.Name : "-",
                Tarih = e.EventDate,
                Fiyat = e.Price,
                BoşKoltuk = e.AvailableSeats
            }).ToList();

            gridControl.DataSource = list;
            gridControl.ForceInitialize();
            gridView.PopulateColumns();
            if (gridView.Columns["Id"] != null)
                gridView.Columns["Id"].Visible = false;

            gridView.OptionsView.ColumnAutoWidth = true;
            gridView.OptionsView.ShowGroupPanel = false;
            gridView.OptionsView.EnableAppearanceEvenRow = true;
            gridView.RowHeight = 40;
            gridView.OptionsFind.AlwaysVisible = true;
            gridView.OptionsBehavior.Editable = false;
        }
        catch (Exception ex)
        {
            ModernMessageDialog.ShowError("Etkinlikler yüklenirken hata oluştu: " + ex.Message);
        }
    }

    private void BtnBookSeat_Click(object? sender, EventArgs e)
    {
        int rowHandle = gridView.FocusedRowHandle;
        if (rowHandle < 0)
        {
            ModernMessageDialog.ShowWarning("Lütfen bilet almak istediğiniz etkinliği seçin.");
            return;
        }

        int eventId = Convert.ToInt32(gridView.GetRowCellValue(rowHandle, "Id"));
        var seatForm = new SeatSelectionForm(eventId);
        if (seatForm.ShowDialog() == DialogResult.OK)
        {
            LoadEvents();
        }
    }
}


public class SeatSelectionForm : XtraForm
{
    private int _eventId;
    private string _eventTitle = string.Empty;
    private decimal _eventPrice;
    private TableLayoutPanel centerWrapper = null!;
    private LabelControl lblEventTitle = null!;
    private LabelControl lblEventSub = null!;

    public SeatSelectionForm(int eventId)
    {
        _eventId = eventId;
        this.Text = "Koltuk Seçimi ve Bilet Alımı";
        this.Size = new Size(1060, 720);
        this.MinimumSize = new Size(1040, 700);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(241, 245, 249);
        InitializeComponent();
        LoadSeats();
    }

    private void InitializeComponent()
    {
        var mainLayout = new TableLayoutPanel();
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.RowCount = 3;
        mainLayout.ColumnCount = 1;
        mainLayout.BackColor = Color.FromArgb(241, 245, 249);
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // 1. Üst Başlık Şeridi
        var headerPanel = new PanelControl();
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        headerPanel.Appearance.BackColor = Color.FromArgb(30, 41, 59);
        headerPanel.Appearance.Options.UseBackColor = true;
        headerPanel.Padding = new Padding(20, 12, 20, 10);

        lblEventTitle = new LabelControl();
        lblEventTitle.Text = "Koltuk Seçimi";
        lblEventTitle.Appearance.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        lblEventTitle.Appearance.ForeColor = Color.White;
        lblEventTitle.Location = new Point(20, 12);
        headerPanel.Controls.Add(lblEventTitle);

        lblEventSub = new LabelControl();
        lblEventSub.Text = "Lütfen haritadan boş bir koltuk seçiniz";
        lblEventSub.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        lblEventSub.Appearance.ForeColor = Color.FromArgb(203, 213, 225);
        lblEventSub.Location = new Point(20, 42);
        headerPanel.Controls.Add(lblEventSub);

        mainLayout.Controls.Add(headerPanel, 0, 0);

        // 2. Renk Lejantı
        var legendPanel = new FlowLayoutPanel();
        legendPanel.Dock = DockStyle.Fill;
        legendPanel.BackColor = Color.White;
        legendPanel.Padding = new Padding(20, 10, 20, 8);
        legendPanel.WrapContents = false;

        legendPanel.Controls.Add(CreateLegendItem("Boş Koltuk", Color.FromArgb(22, 163, 74)));
        legendPanel.Controls.Add(CreateLegendItem("Dolu / Satıldı", Color.FromArgb(220, 38, 38)));
        legendPanel.Controls.Add(CreateLegendItem("Rezerve", Color.FromArgb(234, 88, 12)));

        mainLayout.Controls.Add(legendPanel, 0, 1);

        // 3. Kaydırılabilir ve Ortalanmış Koltuk Bloğu Alanı
        var scrollHost = new Panel();
        scrollHost.Dock = DockStyle.Fill;
        scrollHost.AutoScroll = true;
        scrollHost.BackColor = Color.FromArgb(241, 245, 249);
        scrollHost.Padding = new Padding(16, 18, 16, 20);

        centerWrapper = new TableLayoutPanel();
        centerWrapper.Dock = DockStyle.Top;
        centerWrapper.AutoSize = true;
        centerWrapper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        centerWrapper.ColumnCount = 3;
        centerWrapper.RowCount = 1;
        centerWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        centerWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        centerWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        centerWrapper.BackColor = Color.FromArgb(241, 245, 249);

        scrollHost.Controls.Add(centerWrapper);
        mainLayout.Controls.Add(scrollHost, 0, 2);

        this.Controls.Add(mainLayout);
    }

    private Control CreateLegendItem(string text, Color color)
    {
        var itemPanel = new Panel();
        itemPanel.Size = new Size(145, 28);
        itemPanel.Margin = new Padding(0, 0, 16, 0);

        var colorBox = new Panel();
        colorBox.Size = new Size(18, 18);
        colorBox.Location = new Point(0, 5);
        colorBox.BackColor = color;

        var lbl = new LabelControl();
        lbl.Text = text;
        lbl.Location = new Point(26, 5);
        lbl.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lbl.Appearance.ForeColor = Color.FromArgb(51, 65, 85);

        itemPanel.Controls.Add(colorBox);
        itemPanel.Controls.Add(lbl);
        return itemPanel;
    }

    private void LoadSeats()
    {
        try
        {
            using var context = new AppDbContext();
            var ev = context.Events.Include(e => e.Venue).FirstOrDefault(e => e.Id == _eventId);
            if (ev == null || ev.Venue == null) return;

            _eventTitle = ev.Title;
            _eventPrice = ev.Price;
            lblEventTitle.Text = ev.Title;
            lblEventSub.Text = $"{ev.Venue.Name}  •  {ev.EventDate:dd.MM.yyyy HH:mm}  •  Bilet Fiyatı: {ev.Price:N2} ₺  •  Kalan Koltuk: {ev.AvailableSeats}";

            centerWrapper.Controls.Clear();

            int rowCount = ev.Venue.RowCount;
            int colCount = ev.Venue.ColumnCount;
            int leftCount = colCount / 2;
            int totalGridCols = 1 + colCount + 1; // Sıra etiketi + sol koltuklar + 36px koridor + sağ koltuklar
            int aisleColIndex = 1 + leftCount;

            var seatGrid = new TableLayoutPanel();
            seatGrid.AutoSize = true;
            seatGrid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            seatGrid.ColumnCount = totalGridCols;
            seatGrid.RowCount = rowCount + 1; // Row 0 = SAHNE / PERDE
            seatGrid.BackColor = Color.FromArgb(241, 245, 249);
            seatGrid.Margin = new Padding(0);

            // Sütun genişlikleri
            seatGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F)); // Sıra etiketi
            for (int i = 0; i < leftCount; i++)
                seatGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
            seatGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36F)); // 36px koridor boşluğu
            for (int i = leftCount; i < colCount; i++)
                seatGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));

            // Satır yükseklikleri
            seatGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F)); // Sahne şeridi
            for (int r = 0; r < rowCount; r++)
                seatGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

            // Row 0: SAHNE / PERDE şeridi (koltuk bloğuyla aynı genişlikte ortalı)
            var stageBanner = new LabelControl();
            stageBanner.Text = "SAHNE  /  PERDE";
            stageBanner.AutoSizeMode = LabelAutoSizeMode.None;
            stageBanner.Dock = DockStyle.Fill;
            stageBanner.Margin = new Padding(4, 0, 4, 14);
            stageBanner.Appearance.BackColor = Color.FromArgb(51, 65, 85);
            stageBanner.Appearance.ForeColor = Color.White;
            stageBanner.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            stageBanner.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            stageBanner.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            stageBanner.Appearance.Options.UseBackColor = true;
            stageBanner.Appearance.Options.UseForeColor = true;
            stageBanner.Appearance.Options.UseFont = true;
            seatGrid.Controls.Add(stageBanner, 1, 0);
            seatGrid.SetColumnSpan(stageBanner, colCount + 1);

            var existingTickets = context.Tickets
                .Where(t => t.EventId == _eventId && (t.Status == "Satıldı" || t.Status == "Rezerve"))
                .GroupBy(t => t.SeatNumber)
                .ToDictionary(g => g.Key, g => g.First().Status);

            for (int r = 1; r <= rowCount; r++)
            {
                var lblRow = new LabelControl();
                lblRow.Text = $"Sıra {r}";
                lblRow.AutoSizeMode = LabelAutoSizeMode.None;
                lblRow.Dock = DockStyle.Fill;
                lblRow.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                lblRow.Appearance.ForeColor = Color.FromArgb(71, 85, 105);
                lblRow.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                lblRow.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                seatGrid.Controls.Add(lblRow, 0, r);

                for (int c = 1; c <= colCount; c++)
                {
                    int targetCol = (c <= leftCount) ? c : c + 1;
                    if (targetCol == aisleColIndex) targetCol++;

                    string seatNo = $"K-{(r - 1) * colCount + c}";
                    var btnSeat = new SimpleButton();
                    btnSeat.Text = seatNo;
                    btnSeat.Dock = DockStyle.Fill;
                    btnSeat.Margin = new Padding(4);
                    btnSeat.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat;

                    if (existingTickets.TryGetValue(seatNo, out string? status))
                    {
                        Color occupiedColor = (status == "Rezerve")
                            ? Color.FromArgb(234, 88, 12)
                            : Color.FromArgb(220, 38, 38);

                        btnSeat.Appearance.BackColor = occupiedColor;
                        btnSeat.AppearanceDisabled.BackColor = occupiedColor;
                        btnSeat.AppearanceDisabled.ForeColor = Color.White;
                        btnSeat.AppearanceDisabled.Options.UseBackColor = true;
                        btnSeat.AppearanceDisabled.Options.UseForeColor = true;
                        btnSeat.Enabled = false;
                    }
                    else
                    {
                        btnSeat.Appearance.BackColor = Color.FromArgb(22, 163, 74);
                        btnSeat.Cursor = Cursors.Hand;
                        btnSeat.Click += (s, e) => {
                            BookSeat(seatNo);
                        };
                    }

                    btnSeat.Appearance.ForeColor = Color.White;
                    btnSeat.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                    btnSeat.Appearance.Options.UseBackColor = true;
                    btnSeat.Appearance.Options.UseForeColor = true;
                    btnSeat.Appearance.Options.UseFont = true;

                    seatGrid.Controls.Add(btnSeat, targetCol, r);
                }
            }

            centerWrapper.Controls.Add(seatGrid, 1, 0);
        }
        catch (Exception ex)
        {
            ModernMessageDialog.ShowError("Koltuklar yüklenirken hata oluştu: " + ex.Message);
        }
    }

    private void BookSeat(string seatNumber)
    {
        using var actionDialog = new SeatActionDialog(_eventTitle, seatNumber, _eventPrice);
        var result = actionDialog.ShowDialog(this);

        if (result != DialogResult.Yes && result != DialogResult.No) return;

        string status = (result == DialogResult.Yes) ? "Satıldı" : "Rezerve";

        try
        {
            using var context = new AppDbContext();
            int userId = UserSession.CurrentUser?.Id ?? 1;

            var ticket = new Ticket
            {
                EventId = _eventId,
                UserId = userId,
                SeatNumber = seatNumber,
                PurchaseDate = DateTime.UtcNow,
                Status = status
            };

            context.Tickets.Add(ticket);

            var ev = context.Events.Find(_eventId);
            if (ev != null && ev.AvailableSeats > 0)
            {
                ev.AvailableSeats--;
            }

            context.SaveChanges();

            ModernMessageDialog.ShowSuccess($"Bilet başarıyla {status.ToLower()}!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            ModernMessageDialog.ShowError("Bilet oluşturulurken hata oluştu: " + ex.Message);
        }
    }
}

public class SeatActionDialog : XtraForm
{
    public SeatActionDialog(string eventTitle, string seatNumber, decimal price)
    {
        this.Text = "Koltuk İşlemi";
        this.Size = new Size(460, 260);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(241, 245, 249);

        // Üst koyu lacivert başlık şeridi
        var headerPanel = new PanelControl();
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Height = 46;
        headerPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        headerPanel.Appearance.BackColor = Color.FromArgb(30, 41, 59);
        headerPanel.Appearance.Options.UseBackColor = true;

        var lblHeader = new LabelControl();
        lblHeader.Text = "Koltuk İşlemi • Seçili Koltuk";
        lblHeader.Appearance.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
        lblHeader.Appearance.ForeColor = Color.White;
        lblHeader.Location = new Point(18, 12);
        headerPanel.Controls.Add(lblHeader);

        // Orta bilgi kartı
        var infoCard = new PanelControl();
        infoCard.Location = new Point(18, 60);
        infoCard.Size = new Size(408, 96);
        infoCard.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
        infoCard.Appearance.BackColor = Color.White;
        infoCard.Appearance.Options.UseBackColor = true;

        var lblEvent = new LabelControl();
        lblEvent.Text = eventTitle;
        lblEvent.AutoSizeMode = LabelAutoSizeMode.None;
        lblEvent.Size = new Size(380, 26);
        lblEvent.Location = new Point(14, 12);
        lblEvent.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblEvent.Appearance.ForeColor = Color.FromArgb(30, 41, 59);
        lblEvent.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
        infoCard.Controls.Add(lblEvent);

        var lblSeat = new LabelControl();
        lblSeat.Text = $"Koltuk: {seatNumber}";
        lblSeat.Location = new Point(14, 46);
        lblSeat.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        lblSeat.Appearance.ForeColor = Color.FromArgb(37, 99, 235);
        infoCard.Controls.Add(lblSeat);

        var lblPrice = new LabelControl();
        lblPrice.Text = $"Tutar: {price:N2} ₺";
        lblPrice.Location = new Point(220, 46);
        lblPrice.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        lblPrice.Appearance.ForeColor = Color.FromArgb(22, 163, 74);
        infoCard.Controls.Add(lblPrice);

        var lblHint = new LabelControl();
        lblHint.Text = "Lütfen yapmak istediğiniz işlemi seçiniz:";
        lblHint.Location = new Point(14, 70);
        lblHint.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        lblHint.Appearance.ForeColor = Color.FromArgb(100, 116, 139);
        infoCard.Controls.Add(lblHint);

        // Alt 3 renkli buton
        var btnBuy = CreateActionButton("Satın Al", Color.FromArgb(22, 163, 74), DialogResult.Yes, 18, 170, 128);
        var btnReserve = CreateActionButton("Rezerve Et", Color.FromArgb(234, 88, 12), DialogResult.No, 158, 170, 128);
        var btnCancel = CreateActionButton("İptal Et", Color.FromArgb(100, 116, 139), DialogResult.Cancel, 298, 170, 128);

        this.AcceptButton = btnBuy;
        this.CancelButton = btnCancel;

        this.Controls.Add(infoCard);
        this.Controls.Add(btnBuy);
        this.Controls.Add(btnReserve);
        this.Controls.Add(btnCancel);
        this.Controls.Add(headerPanel);
    }

    private static SimpleButton CreateActionButton(string text, Color backColor, DialogResult result, int x, int y, int width)
    {
        var btn = new SimpleButton();
        btn.Text = text;
        btn.Size = new Size(width, 38);
        btn.Location = new Point(x, y);
        btn.DialogResult = result;
        btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat;
        btn.Appearance.BackColor = backColor;
        btn.Appearance.ForeColor = Color.White;
        btn.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btn.Appearance.Options.UseBackColor = true;
        btn.Appearance.Options.UseForeColor = true;
        btn.Appearance.Options.UseFont = true;
        btn.Cursor = Cursors.Hand;
        return btn;
    }
}
