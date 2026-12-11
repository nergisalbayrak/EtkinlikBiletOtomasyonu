using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System.Drawing;
using System.Windows.Forms;
using EtkinlikBiletOtomasyonu.DataAccess;
using EtkinlikBiletOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace EtkinlikBiletOtomasyonu.UI.Controls;

public partial class VenueManagementControl : XtraUserControl
{
    private TextEdit txtVenueName = null!;
    private MemoEdit txtVenueAddress = null!;
    private SpinEdit spnCapacity = null!;
    private SpinEdit spnRowCount = null!;
    private SpinEdit spnColumnCount = null!;
    private SimpleButton btnAdd = null!;
    private SimpleButton btnUpdate = null!;
    private SimpleButton btnDelete = null!;
    private SimpleButton btnClear = null!;
    private GridControl gridVenues = null!;
    private GridView gridViewVenues = null!;
    private int selectedVenueId = 0;

    public VenueManagementControl()
    {
        InitializeComponent();
        SetupLayout();
        LoadVenues();
    }

    private void SetupLayout()
    {
        this.Dock = DockStyle.Fill;

        TableLayoutPanel mainLayout = new TableLayoutPanel();
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.RowCount = 2;
        mainLayout.ColumnCount = 1;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 220F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Top Form Panel
        PanelControl topPanel = new PanelControl();
        topPanel.Dock = DockStyle.Fill;

        TableLayoutPanel formLayout = new TableLayoutPanel();
        formLayout.Dock = DockStyle.Fill;
        formLayout.RowCount = 3;
        formLayout.ColumnCount = 4;
        formLayout.Padding = new Padding(15);
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 75F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));

        // Row 0
        var lblName = new LabelControl { Text = " Salon Adı:\, Anchor = AnchorStyles.Left };
 txtVenueName = new TextEdit { Dock = DockStyle.Fill };

 var lblCapacity = new LabelControl { Text = \Kapasite:\, Anchor = AnchorStyles.Left };
 spnCapacity = new SpinEdit { Dock = DockStyle.Fill };
 spnCapacity.EditValue = 80;

 formLayout.Controls.Add(lblName, 0, 0);
 formLayout.Controls.Add(txtVenueName, 1, 0);
 formLayout.Controls.Add(lblCapacity, 2, 0);
 formLayout.Controls.Add(spnCapacity, 3, 0);

 // Row 1
 var lblAddress = new LabelControl { Text = \Adres:\, Anchor = AnchorStyles.Left };
 txtVenueAddress = new MemoEdit { Dock = DockStyle.Fill };

 TableLayoutPanel innerGridParam = new TableLayoutPanel();
 innerGridParam.Dock = DockStyle.Fill;
 innerGridParam.RowCount = 2;
 innerGridParam.ColumnCount = 2;
 innerGridParam.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
 innerGridParam.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
 innerGridParam.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
 innerGridParam.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

 var lblRows = new LabelControl { Text = \Satır Sayısı:\, Anchor = AnchorStyles.Left };
 spnRowCount = new SpinEdit { Dock = DockStyle.Fill };
 spnRowCount.EditValue = 8;

 var lblCols = new LabelControl { Text = \Sütun Sayısı:\, Anchor = AnchorStyles.Left };
 spnColumnCount = new SpinEdit { Dock = DockStyle.Fill };
 spnColumnCount.EditValue = 10;

 innerGridParam.Controls.Add(lblRows, 0, 0);
 innerGridParam.Controls.Add(spnRowCount, 1, 0);
 innerGridParam.Controls.Add(lblCols, 0, 1);
 innerGridParam.Controls.Add(spnColumnCount, 1, 1);

 formLayout.Controls.Add(lblAddress, 0, 1);
 formLayout.Controls.Add(txtVenueAddress, 1, 1);
 formLayout.Controls.Add(innerGridParam, 2, 1);
 formLayout.SetColumnSpan(innerGridParam, 2);

 // Row 2 Buttons
 FlowLayoutPanel btnPanel = new FlowLayoutPanel();
 btnPanel.Dock = DockStyle.Fill;
 btnPanel.FlowDirection = FlowDirection.LeftToRight;

 btnAdd = new SimpleButton { Text = \Ekle\, Size = new Size(90, 30) };
 btnAdd.Click += BtnAdd_Click;

 btnUpdate = new SimpleButton { Text = \Güncelle\, Size = new Size(90, 30) };
 btnUpdate.Click += BtnUpdate_Click;

 btnDelete = new SimpleButton { Text = \Sil\, Size = new Size(90, 30) };
 btnDelete.Click += BtnDelete_Click;

 btnClear = new SimpleButton { Text = \Temizle\, Size = new Size(90, 30) };
 btnClear.Click += BtnClear_Click;

 btnPanel.Controls.Add(btnAdd);
 btnPanel.Controls.Add(btnUpdate);
 btnPanel.Controls.Add(btnDelete);
 btnPanel.Controls.Add(btnClear);

 formLayout.Controls.Add(btnPanel, 1, 2);
 formLayout.SetColumnSpan(btnPanel, 3);

 topPanel.Controls.Add(formLayout);

 // Bottom Grid Panel
 PanelControl bottomPanel = new PanelControl();
 bottomPanel.Dock = DockStyle.Fill;

 gridVenues = new GridControl();
 gridVenues.Dock = DockStyle.Fill;
 gridViewVenues = new GridView(gridVenues);
 gridVenues.MainView = gridViewVenues;
 gridVenues.ViewCollection.Add(gridViewVenues);
 gridViewVenues.OptionsBehavior.Editable = false;
 gridViewVenues.FocusedRowChanged += GridViewVenues_FocusedRowChanged;

 bottomPanel.Controls.Add(gridVenues);

 mainLayout.Controls.Add(topPanel, 0, 0);
 mainLayout.Controls.Add(bottomPanel, 0, 1);

 this.Controls.Add(mainLayout);
 }

 private async void LoadVenues()
 {
 using var context = new AppDbContext();
 var list = await context.Venues.ToListAsync();
 gridVenues.DataSource = list;
 }

 private void GridViewVenues_FocusedRowChanged(object? sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
 {
 if (gridViewVenues.GetRow(gridViewVenues.FocusedRowHandle) is Venue v)
 {
 selectedVenueId = v.Id;
 txtVenueName.Text = v.Name;
 txtVenueAddress.Text = v.Address;
 spnCapacity.EditValue = v.Capacity;
 spnRowCount.EditValue = v.RowCount;
 spnColumnCount.EditValue = v.ColumnCount;
 }
 }

 private async void BtnAdd_Click(object? sender, EventArgs e)
 {
 if (string.IsNullOrWhiteSpace(txtVenueName.Text))
 {
 XtraMessageBox.Show(\Salon adı boş olamaz!\, \Uyarı\, MessageBoxButtons.OK, MessageBoxIcon.Warning);
 return;
 }

 using var context = new AppDbContext();
 var venue = new Venue
 {
 Name = txtVenueName.Text.Trim(),
 Address = txtVenueAddress.Text.Trim(),
 Capacity = Convert.ToInt32(spnCapacity.EditValue),
 RowCount = Convert.ToInt32(spnRowCount.EditValue),
 ColumnCount = Convert.ToInt32(spnColumnCount.EditValue)
 };

 context.Venues.Add(venue);
 await context.SaveChangesAsync();
 XtraMessageBox.Show(\Salon başarıyla eklendi.\, \Bilgi\, MessageBoxButtons.OK, MessageBoxIcon.Information);
 ClearForm();
 LoadVenues();
 }

 private async void BtnUpdate_Click(object? sender, EventArgs e)
 {
 if (selectedVenueId == 0)
 {
 XtraMessageBox.Show(\Lütfen listeden güncellenecek salonu seçin!\, \Uyarı\, MessageBoxButtons.OK, MessageBoxIcon.Warning);
 return;
 }

 using var context = new AppDbContext();
 var venue = await context.Venues.FindAsync(selectedVenueId);
 if (venue != null)
 {
 venue.Name = txtVenueName.Text.Trim();
 venue.Address = txtVenueAddress.Text.Trim();
 venue.Capacity = Convert.ToInt32(spnCapacity.EditValue);
 venue.RowCount = Convert.ToInt32(spnRowCount.EditValue);
 venue.ColumnCount = Convert.ToInt32(spnColumnCount.EditValue);

 await context.SaveChangesAsync();
 XtraMessageBox.Show(\Salon güncellendi.\, \Bilgi\, MessageBoxButtons.OK, MessageBoxIcon.Information);
 ClearForm();
 LoadVenues();
 }
 }

 private async void BtnDelete_Click(object? sender, EventArgs e)
 {
 if (selectedVenueId == 0)
 {
 XtraMessageBox.Show(\Lütfen silinecek salonu seçin!\, \Uyarı\, MessageBoxButtons.OK, MessageBoxIcon.Warning);
 return;
 }

 if (XtraMessageBox.Show(\Bu salonu silmek istediğinize emin misiniz?\, \Onay\, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
 {
 using var context = new AppDbContext();
 var venue = await context.Venues.FindAsync(selectedVenueId);
 if (venue != null)
 {
 context.Venues.Remove(venue);
 await context.SaveChangesAsync();
 XtraMessageBox.Show(\Salon silindi.\, \Bilgi\, MessageBoxButtons.OK, MessageBoxIcon.Information);
 ClearForm();
 LoadVenues();
 }
 }
 }

 private void BtnClear_Click(object? sender, EventArgs e)
 {
 ClearForm();
 }

 private void ClearForm()
 {
 selectedVenueId = 0;
 txtVenueName.Text = string.Empty;
 txtVenueAddress.Text = string.Empty;
 spnCapacity.EditValue = 80;
 spnRowCount.EditValue = 8;
 spnColumnCount.EditValue = 10;
 gridViewVenues.ClearSelection();
 }
}

