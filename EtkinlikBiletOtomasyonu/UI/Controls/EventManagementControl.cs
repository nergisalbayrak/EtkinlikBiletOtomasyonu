using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using EtkinlikBiletOtomasyonu.DataAccess;
using EtkinlikBiletOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace EtkinlikBiletOtomasyonu.UI.Controls;

public partial class EventManagementControl : XtraUserControl
{
    private TextEdit txtTitle = null!;
    private MemoEdit txtDescription = null!;
    private LookUpEdit lookCategory = null!;
    private LookUpEdit lookVenue = null!;
    private DateEdit dateEvent = null!;
    private SpinEdit spnPrice = null!;
    private PictureEdit picPoster = null!;
    private SimpleButton btnSelectImage = null!;
    private SimpleButton btnAdd = null!;
    private SimpleButton btnUpdate = null!;
    private SimpleButton btnDelete = null!;
    private SimpleButton btnClear = null!;
    private GridControl gridEvents = null!;
    private GridView gridViewEvents = null!;
    private int selectedEventId = 0;
    private string imagePath = string.Empty;

    public EventManagementControl()
    {
        InitializeComponent();
        SetupLayout();
        LoadLookups();
        LoadEvents();
    }

    private void SetupLayout()
    {
        this.Dock = DockStyle.Fill;

        TableLayoutPanel mainLayout = new TableLayoutPanel();
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.RowCount = 2;
        mainLayout.ColumnCount = 1;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 280F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        PanelControl topPanel = new PanelControl();
        topPanel.Dock = DockStyle.Fill;

        TableLayoutPanel formLayout = new TableLayoutPanel();
        formLayout.Dock = DockStyle.Fill;
        formLayout.RowCount = 5;
        formLayout.ColumnCount = 6;
        formLayout.Padding = new Padding(10);
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));

        var lblTitle = new LabelControl { Text = \"Etkinlik Adi:\", Anchor = AnchorStyles.Left };
        txtTitle = new TextEdit { Dock = DockStyle.Fill };

        var lblCategory = new LabelControl { Text = \"Kategori:\", Anchor = AnchorStyles.Left };
        lookCategory = new LookUpEdit { Dock = DockStyle.Fill };

        formLayout.Controls.Add(lblTitle, 0, 0);
        formLayout.Controls.Add(txtTitle, 1, 0);
        formLayout.Controls.Add(lblCategory, 2, 0);
        formLayout.Controls.Add(lookCategory, 3, 0);

        picPoster = new PictureEdit { Dock = DockStyle.Fill };
        picPoster.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
        formLayout.Controls.Add(picPoster, 4, 0);
        formLayout.SetRowSpan(picPoster, 2);
        formLayout.SetColumnSpan(picPoster, 2);

        var lblDesc = new LabelControl { Text = \"Aciklama:\", Anchor = AnchorStyles.Left };
        txtDescription = new MemoEdit { Dock = DockStyle.Fill };
        formLayout.Controls.Add(lblDesc, 0, 1);
        formLayout.Controls.Add(txtDescription, 1, 1);
        formLayout.SetColumnSpan(txtDescription, 3);

        var lblVenue = new LabelControl { Text = \"Salon:\", Anchor = AnchorStyles.Left };
        lookVenue = new LookUpEdit { Dock = DockStyle.Fill };

        var lblDate = new LabelControl { Text = \"Tarih Saat:\", Anchor = AnchorStyles.Left };
        dateEvent = new DateEdit { Dock = DockStyle.Fill };
        dateEvent.Properties.EditMask = \"g\";
        dateEvent.Properties.DisplayFormat.FormatString = \"dd.MM.yyyy HH:mm\";
        dateEvent.Properties.EditFormat.FormatString = \"dd.MM.yyyy HH:mm\";

        formLayout.Controls.Add(lblVenue, 0, 2);
        formLayout.Controls.Add(lookVenue, 1, 2);
        formLayout.Controls.Add(lblDate, 2, 2);
        formLayout.Controls.Add(dateEvent, 3, 2);

        btnSelectImage = new SimpleButton { Text = \"Afis Sec\", Dock = DockStyle.Fill };
        btnSelectImage.Click += BtnSelectImage_Click;
        formLayout.Controls.Add(btnSelectImage, 4, 2);
        formLayout.SetColumnSpan(btnSelectImage, 2);

        var lblPrice = new LabelControl { Text = \"Bilet Fiyati:\", Anchor = AnchorStyles.Left };
        spnPrice = new SpinEdit { Dock = DockStyle.Fill };
        spnPrice.EditValue = 100.00m;

        formLayout.Controls.Add(lblPrice, 0, 3);
        formLayout.Controls.Add(spnPrice, 1, 3);

        FlowLayoutPanel btnPanel = new FlowLayoutPanel();
        btnPanel.Dock = DockStyle.Fill;
        btnPanel.FlowDirection = FlowDirection.LeftToRight;

        btnAdd = new SimpleButton { Text = \"Ekle\", Size = new Size(85, 30) };
        btnAdd.Click += BtnAdd_Click;

        btnUpdate = new SimpleButton { Text = \"Guncelle\", Size = new Size(85, 30) };
        btnUpdate.Click += BtnUpdate_Click;

        btnDelete = new SimpleButton { Text = \"Sil\", Size = new Size(85, 30) };
        btnDelete.Click += BtnDelete_Click;

        btnClear = new SimpleButton { Text = \"Temizle\", Size = new Size(85, 30) };
        btnClear.Click += BtnClear_Click;

        btnPanel.Controls.Add(btnAdd);
        btnPanel.Controls.Add(btnUpdate);
        btnPanel.Controls.Add(btnDelete);
        btnPanel.Controls.Add(btnClear);

        formLayout.Controls.Add(btnPanel, 1, 4);
        formLayout.SetColumnSpan(btnPanel, 5);

        topPanel.Controls.Add(formLayout);

        PanelControl bottomPanel = new PanelControl();
        bottomPanel.Dock = DockStyle.Fill;

        gridEvents = new GridControl();
        gridEvents.Dock = DockStyle.Fill;
        gridViewEvents = new GridView(gridEvents);
        gridEvents.MainView = gridViewEvents;
        gridEvents.ViewCollection.Add(gridViewEvents);
        gridViewEvents.OptionsBehavior.Editable = false;
        gridViewEvents.FocusedRowChanged += GridViewEvents_FocusedRowChanged;

        bottomPanel.Controls.Add(gridEvents);

        mainLayout.Controls.Add(topPanel, 0, 0);
        mainLayout.Controls.Add(bottomPanel, 0, 1);

        this.Controls.Add(mainLayout);
    }

    private async void LoadLookups()
    {
        using var context = new AppDbContext();
        var categories = await context.Categories.ToListAsync();
        lookCategory.Properties.DataSource = categories;
        lookCategory.Properties.DisplayMember = \"Name\";
        lookCategory.Properties.ValueMember = \"Id\";
        if (categories.Any()) lookCategory.EditValue = categories.First().Id;

        var venues = await context.Venues.ToListAsync();
        lookVenue.Properties.DataSource = venues;
        lookVenue.Properties.DisplayMember = \"Name\";
        lookVenue.Properties.ValueMember = \"Id\";
        if (venues.Any()) lookVenue.EditValue = venues.First().Id;
    }

    private async void LoadEvents()
    {
        using var context = new AppDbContext();
        var events = await context.Events
            .Include(e => e.Category)
            .Include(e => e.Venue)
            .Select(e => new
            {
                e.Id,
                e.Title,
                e.Description,
                CategoryName = e.Category != null ? e.Category.Name : \"-\",
                VenueName = e.Venue != null ? e.Venue.Name : \"-\",
                e.EventDate,
                e.Price,
                e.AvailableSeats
            })
            .ToListAsync();

        gridEvents.DataSource = events;
    }

    private void GridViewEvents_FocusedRowChanged(object? sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
    {
        int rowHandle = gridViewEvents.FocusedRowHandle;
        if (rowHandle >= 0)
        {
            selectedEventId = Convert.ToInt32(gridViewEvents.GetRowCellValue(rowHandle, \"Id\"));
            using var context = new AppDbContext();
            var ev = context.Events.Find(selectedEventId);
            if (ev != null)
            {
                txtTitle.Text = ev.Title;
                txtDescription.Text = ev.Description;
                lookCategory.EditValue = ev.CategoryId;
                lookVenue.EditValue = ev.VenueId;
                dateEvent.EditValue = ev.EventDate;
                spnPrice.EditValue = ev.Price;
            }
        }
    }

    private void BtnSelectImage_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog ofd = new OpenFileDialog();
        ofd.Filter = \"Resim Dosyalari|*.jpg;*.jpeg;*.png;*.bmp\";
        if (ofd.ShowDialog() == DialogResult.OK)
        {
            imagePath = ofd.FileName;
            picPoster.Image = Image.FromFile(imagePath);
        }
    }

    private async void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTitle.Text))
        {
            XtraMessageBox.Show(\"Etkinlik basligi bos olamaz!\", \"Uyari\", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var context = new AppDbContext();
        int venueId = Convert.ToInt32(lookVenue.EditValue);
        var venue = await context.Venues.FindAsync(venueId);
        int capacity = venue != null ? venue.Capacity : 50;

        var ev = new Event
        {
            Title = txtTitle.Text.Trim(),
            Description = txtDescription.Text.Trim(),
            CategoryId = Convert.ToInt32(lookCategory.EditValue),
            VenueId = venueId,
            EventDate = dateEvent.EditValue != null ? Convert.ToDateTime(dateEvent.EditValue) : DateTime.UtcNow.AddDays(1),
            Price = Convert.ToDecimal(spnPrice.EditValue),
            AvailableSeats = capacity
        };

        context.Events.Add(ev);
        await context.SaveChangesAsync();
        XtraMessageBox.Show(\"Etkinlik basariyla eklendi.\", \"Bilgi\", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ClearForm();
        LoadEvents();
    }

    private async void BtnUpdate_Click(object? sender, EventArgs e)
    {
        if (selectedEventId == 0)
        {
            XtraMessageBox.Show(\"Lutfen listeden guncellenecek etkinligi secin!\", \"Uyari\", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var context = new AppDbContext();
        var ev = await context.Events.FindAsync(selectedEventId);
        if (ev != null)
        {
            ev.Title = txtTitle.Text.Trim();
            ev.Description = txtDescription.Text.Trim();
            ev.CategoryId = Convert.ToInt32(lookCategory.EditValue);
            ev.VenueId = Convert.ToInt32(lookVenue.EditValue);
            ev.EventDate = Convert.ToDateTime(dateEvent.EditValue);
            ev.Price = Convert.ToDecimal(spnPrice.EditValue);

            await context.SaveChangesAsync();
            XtraMessageBox.Show(\"Etkinlik guncellendi.\", \"Bilgi\", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadEvents();
        }
    }

    private async void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (selectedEventId == 0)
        {
            XtraMessageBox.Show(\"Lutfen silinecek etkinligi secin!\", \"Uyari\", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (XtraMessageBox.Show(\"Bu etkinligi silmek istediginize emin misiniz?\", \"Onay\", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            using var context = new AppDbContext();
            var ev = await context.Events.FindAsync(selectedEventId);
            if (ev != null)
            {
                context.Events.Remove(ev);
                await context.SaveChangesAsync();
                XtraMessageBox.Show(\"Etkinlik silindi.\", \"Bilgi\", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadEvents();
            }
        }
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        ClearForm();
    }

    private void ClearForm()
    {
        selectedEventId = 0;
        txtTitle.Text = string.Empty;
        txtDescription.Text = string.Empty;
        dateEvent.EditValue = DateTime.Now;
        spnPrice.EditValue = 100.00m;
        picPoster.Image = null;
        imagePath = string.Empty;
        gridViewEvents.ClearSelection();
    }
}
