using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using System.Drawing;
using System.Windows.Forms;
using EtkinlikBiletOtomasyonu.DataAccess;

namespace EtkinlikBiletOtomasyonu;

public partial class MainForm : XtraForm
{
    private PanelControl mainPanel = null!;
    private SimpleButton btnEvents = null!;
    private SimpleButton btnVenues = null!;
    private SimpleButton btnTickets = null!;
    private TextEdit txtSearch = null!;
    private GridControl gridMain = null!;

    public MainForm()
    {
        InitializeComponent();
        SetupCustomLayout();
    }

    private void SetupCustomLayout()
    {
        this.Text = "Etkinlik Bilet Satýþ ve Rezervasyon Otomasyonu";
        this.Size = new Size(1000, 600);

        TableLayoutPanel tableLayout = new TableLayoutPanel();
        tableLayout.Dock = DockStyle.Fill;
        tableLayout.RowCount = 2;
        tableLayout.ColumnCount = 1;
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        PanelControl topPanel = new PanelControl();
        topPanel.Dock = DockStyle.Fill;

        btnEvents = new SimpleButton();
        btnEvents.Text = "Etkinlikler";
        btnEvents.Location = new Point(12, 15);
        btnEvents.Size = new Size(100, 30);
        btnEvents.Click += BtnEvents_Click;

        btnVenues = new SimpleButton();
        btnVenues.Text = "Mekanlar";
        btnVenues.Location = new Point(120, 15);
        btnVenues.Size = new Size(100, 30);
        btnVenues.Click += BtnVenues_Click;

        btnTickets = new SimpleButton();
        btnTickets.Text = "Biletlerim";
        btnTickets.Location = new Point(228, 15);
        btnTickets.Size = new Size(100, 30);

        txtSearch = new TextEdit();
        txtSearch.Location = new Point(340, 17);
        txtSearch.Size = new Size(200, 24);

        topPanel.Controls.Add(btnEvents);
        topPanel.Controls.Add(btnVenues);
        topPanel.Controls.Add(btnTickets);
        topPanel.Controls.Add(txtSearch);

        mainPanel = new PanelControl();
        mainPanel.Dock = DockStyle.Fill;

        gridMain = new GridControl();
        gridMain.Dock = DockStyle.Fill;
        mainPanel.Controls.Add(gridMain);

        tableLayout.Controls.Add(topPanel, 0, 0);
        tableLayout.Controls.Add(mainPanel, 0, 1);

        this.Controls.Add(tableLayout);
    }

    private async void BtnEvents_Click(object? sender, EventArgs e)
    {
        using var context = new AppDbContext();
        var repo = new Repository<Entities.Event>(context);
        var data = await repo.GetAllAsync();
        gridMain.DataSource = data;
    }

    private async void BtnVenues_Click(object? sender, EventArgs e)
    {
        using var context = new AppDbContext();
        var repo = new Repository<Entities.Venue>(context);
        var data = await repo.GetAllAsync();
        gridMain.DataSource = data;
    }
}
