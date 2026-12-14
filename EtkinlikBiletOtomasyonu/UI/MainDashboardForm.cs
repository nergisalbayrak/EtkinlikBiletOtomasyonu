using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using System.Drawing;
using System.Windows.Forms;
using EtkinlikBiletOtomasyonu.DataAccess;
using EtkinlikBiletOtomasyonu.UI.Controls;
using EtkinlikBiletOtomasyonu.UI.Dialogs;

namespace EtkinlikBiletOtomasyonu.UI;

public partial class MainDashboardForm : XtraForm
{
    private PanelControl panelMainContent = null!;
    private AccordionControl accordionControl = null!;
    private PanelControl panelTopBar = null!;
    private LabelControl lblUserBadge = null!;

    public MainDashboardForm()
    {
        InitializeComponent();
        SetupDashboard();
    }

    private void SetupDashboard()
    {
        this.Text = "Etkinlik & Bilet Otomasyonu";
        this.Size = new Size(1280, 780);
        this.StartPosition = FormStartPosition.CenterScreen;

        panelTopBar = new PanelControl();
        panelTopBar.Dock = DockStyle.Top;
        panelTopBar.Height = 56;
        panelTopBar.Appearance.BackColor = Color.FromArgb(30, 41, 59);
        panelTopBar.Appearance.Options.UseBackColor = true;
        panelTopBar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

        var lblAppTitle = new LabelControl();
        lblAppTitle.Text = "  ETKİNLİK & BİLET OTOMASYONU";
        lblAppTitle.Appearance.ForeColor = Color.White;
        lblAppTitle.Appearance.Font = new Font("Segoe UI", 13, FontStyle.Bold);
        lblAppTitle.Dock = DockStyle.Left;
        lblAppTitle.AutoSizeMode = LabelAutoSizeMode.None;
        lblAppTitle.Size = new Size(350, 56);
        panelTopBar.Controls.Add(lblAppTitle);

        var user = UserSession.CurrentUser;
        string userName = user?.Username ?? "Kullanıcı";
        string role = user?.Role ?? "Misafir";
        string roleDisplay = role == "Admin" ? "Yönetici" : "Kullanıcı";

        lblUserBadge = new LabelControl();
        lblUserBadge.Text = $"  {userName} ({roleDisplay})  ";
        lblUserBadge.Appearance.BackColor = role == "Admin" ? Color.FromArgb(22, 163, 74) : Color.FromArgb(37, 99, 235);
        lblUserBadge.Appearance.ForeColor = Color.White;
        lblUserBadge.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        lblUserBadge.AutoSizeMode = LabelAutoSizeMode.None;
        lblUserBadge.Size = new Size(220, 32);
        lblUserBadge.Location = new Point(1020, 12);
        lblUserBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        panelTopBar.Controls.Add(lblUserBadge);

        this.Controls.Add(panelTopBar);

        accordionControl = new AccordionControl();
        accordionControl.Dock = DockStyle.Left;
        accordionControl.Width = 260;
        accordionControl.BackColor = Color.FromArgb(24, 34, 52);
        accordionControl.ForeColor = Color.White;
        accordionControl.Appearance.Group.Normal.ForeColor = Color.White;
        accordionControl.Appearance.Group.Hovered.ForeColor = Color.FromArgb(96, 165, 250);
        accordionControl.Appearance.Item.Normal.ForeColor = Color.FromArgb(226, 232, 240);
        accordionControl.Appearance.Item.Hovered.ForeColor = Color.White;
        accordionControl.Appearance.Item.Hovered.BackColor = Color.FromArgb(37, 99, 235);
        accordionControl.Appearance.Item.Pressed.ForeColor = Color.White;
        accordionControl.Appearance.Item.Pressed.BackColor = Color.FromArgb(29, 78, 216);

        var rootGroup = accordionControl.Elements.Add();
        rootGroup.Text = "Ana Menü";
        rootGroup.Expanded = true;

        if (role == "Admin")
        {
            AddNavItem(rootGroup, "Yönetici Özeti", ShowAdminDashboard);
            AddNavItem(rootGroup, "Yeni Etkinlik Ekle", ShowEventAdd);
            AddNavItem(rootGroup, "Tüm Satılan Biletler", ShowSoldTickets);
        }
        else
        {
            AddNavItem(rootGroup, "Etkinlikler & Bilet Al", ShowEventBooking);
            AddNavItem(rootGroup, "Biletlerim & Rezervasyonlarım", ShowMyTickets);
        }

        AddNavItem(rootGroup, "Çıkış Yap", (s, e) => {
            UserSession.CurrentUser = null;
            this.Close();
            var login = new LoginForm();
            login.Show();
        });

        this.Controls.Add(accordionControl);

        panelMainContent = new PanelControl();
        panelMainContent.Dock = DockStyle.Fill;
        panelMainContent.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        this.Controls.Add(panelMainContent);
        panelMainContent.BringToFront();

        if (role == "Admin")
        {
            ShowAdminDashboard(null, null);
        }
        else
        {
            ShowEventBooking(null, null);
        }
    }

    private void AddNavItem(AccordionControlElement parent, string title, EventHandler clickAction)
    {
        var item = new AccordionControlElement(ElementStyle.Item);
        item.Text = title;
        item.Click += (s, e) => clickAction?.Invoke(s, e);
        parent.Elements.Add(item);
    }

    private void ShowAdminDashboard(object? sender, EventArgs? e) => SetContent(new AdminDashboardControl());
    private void ShowEventAdd(object? sender, EventArgs? e) { var f = new EventAddForm(); f.ShowDialog(); }
    private void ShowSoldTickets(object? sender, EventArgs? e) => SetContent(new SoldTicketsControl());
    private void ShowEventBooking(object? sender, EventArgs? e)
    {
        try
        {
            SetContent(new EventBookingControl());
        }
        catch (Exception ex)
        {
            ModernMessageDialog.ShowError("Etkinlikler yüklenirken bir hata oluştu: " + ex.Message);
        }
    }
    private void ShowMyTickets(object? sender, EventArgs? e) => SetContent(new MyTicketsControl());

    private void SetContent(Control control)
    {
        try
        {
            panelMainContent.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelMainContent.Controls.Add(control);
            control.BringToFront();
        }
        catch (Exception ex)
        {
            ModernMessageDialog.ShowError("Sayfa yüklenirken bir hata oluştu: " + ex.Message);
        }
    }
}
