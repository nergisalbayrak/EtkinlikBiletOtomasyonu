using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using System.Drawing;
using System.Windows.Forms;
using EtkinlikBiletOtomasyonu.DataAccess;

namespace EtkinlikBiletOtomasyonu.UI;

public partial class MainDashboardForm : FluentDesignForm
{
    private FluentDesignFormContainer panelMainContent = null!;
    private AccordionControl accordionControl = null!;
    private FluentDesignFormControl fluentDesignFormControl = null!;

    public MainDashboardForm()
    {
        InitializeComponent();
        SetupDashboard();
    }

    private void SetupDashboard()
    {
        this.Text = "Etkinlik Bilet Otomasyonu - Ana Dashboard (" + (UserSession.CurrentUser?.Role ?? "Misafir") + ")";
        this.Size = new Size(1100, 700);
        this.StartPosition = FormStartPosition.CenterScreen;

        panelMainContent = new FluentDesignFormContainer();
        panelMainContent.Dock = DockStyle.Fill;
        this.Controls.Add(panelMainContent);

        accordionControl = new AccordionControl();
        accordionControl.Dock = DockStyle.Left;
        accordionControl.Width = 250;
        
        var rootGroup = accordionControl.Elements.Add();
        rootGroup.Text = "Menü";
        rootGroup.Expanded = true;

        string role = UserSession.CurrentUser?.Role ?? "Customer";

        if (role == "Admin")
        {
            AddNavItem(rootGroup, "Dashboard Özeti", ShowSummaryContent);
            AddNavItem(rootGroup, "Etkinlik Yönetimi", ShowEventManagement);
            AddNavItem(rootGroup, "Salon Yönetimi", ShowVenueManagement);
            AddNavItem(rootGroup, "Satılan Biletler", ShowSoldTickets);
        }
        else
        {
            AddNavItem(rootGroup, "Etkinlikler & Bilet Al", ShowCustomerEvents);
            AddNavItem(rootGroup, "Biletlerim & Rezervasyonlarım", ShowCustomerTickets);
        }

        AddNavItem(rootGroup, "Çıkış Yap", (s, e) => {
            UserSession.CurrentUser = null;
            this.Close();
            var login = new LoginForm();
            login.Show();
        });

        this.Controls.Add(accordionControl);

        fluentDesignFormControl = new FluentDesignFormControl();
        this.FluentDesignFormControl = fluentDesignFormControl;
        fluentDesignFormControl.FluentDesignForm = this;
        
        var headerItem = new DevExpress.XtraBars.BarStaticItem();
        headerItem.Caption = "Hoş geldiniz, " + (UserSession.CurrentUser?.Username ?? "Kullanıcı") + " (" + role + ")";
        fluentDesignFormControl.Items.Add(headerItem);

        if (role == "Admin")
        {
            ShowSummaryContent(null, null);
        }
        else
        {
            ShowCustomerEvents(null, null);
        }
    }

    private void AddNavItem(AccordionControlElement parent, string title, EventHandler clickAction)
    {
        var item = new AccordionControlElement(ElementStyle.Item);
        item.Text = title;
        item.Click += (s, e) => clickAction?.Invoke(s, e);
        parent.Elements.Add(item);
    }

    private void ShowSummaryContent(object? sender, EventArgs? e)
    {
        SetContent(new SummaryUserControl());
    }

    private void ShowEventManagement(object? sender, EventArgs? e)
    {
        SetContent(new PlaceholderUserControl("Etkinlik Yönetimi Ekranı (Yakında)"));
    }

    private void ShowVenueManagement(object? sender, EventArgs? e)
    {
        SetContent(new PlaceholderUserControl("Salon Yönetimi Ekranı (Yakında)"));
    }

    private void ShowSoldTickets(object? sender, EventArgs? e)
    {
        SetContent(new PlaceholderUserControl("Satılan Biletler Raporu (Yakında)"));
    }

    private void ShowCustomerEvents(object? sender, EventArgs? e)
    {
        SetContent(new PlaceholderUserControl("Etkinlikler & Bilet Al Ekranı (Yakında)"));
    }

    private void ShowCustomerTickets(object? sender, EventArgs? e)
    {
        SetContent(new PlaceholderUserControl("Biletlerim & Rezervasyonlarım Ekranı (Yakında)"));
    }

    private void SetContent(Control control)
    {
        panelMainContent.Controls.Clear();
        control.Dock = DockStyle.Fill;
        panelMainContent.Controls.Add(control);
    }
}

public class PlaceholderUserControl : XtraUserControl
{
    public PlaceholderUserControl(string message)
    {
        var lbl = new LabelControl();
        lbl.Text = message;
        lbl.Appearance.Font = new Font("Tahoma", 16, FontStyle.Bold);
        lbl.AutoSizeMode = LabelAutoSizeMode.None;
        lbl.Dock = DockStyle.Fill;
        lbl.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lbl.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        this.Controls.Add(lbl);
    }
}

public class SummaryUserControl : XtraUserControl
{
    public SummaryUserControl()
    {
        var panel = new TableLayoutPanel();
        panel.Dock = DockStyle.Fill;
        panel.RowCount = 3;
        panel.ColumnCount = 1;
        panel.Padding = new Padding(30);

        var lblTitle = new LabelControl();
        lblTitle.Text = "Yönetici Dashboard Özeti";
        lblTitle.Appearance.Font = new Font("Tahoma", 18, FontStyle.Bold);
        panel.Controls.Add(lblTitle, 0, 0);

        using var context = new AppDbContext();
        int userCount = context.Users.Count();
        int eventCount = context.Events.Count();
        int ticketCount = context.Tickets.Count();

        var lblStats = new LabelControl();
        lblStats.Text = $"Sistemdeki Toplam Kullanıcı: {userCount}\nToplam Etkinlik: {eventCount}\nSatılan Bilet: {ticketCount}";
        lblStats.Appearance.Font = new Font("Tahoma", 14);
        panel.Controls.Add(lblStats, 0, 1);

        this.Controls.Add(panel);
    }
}
