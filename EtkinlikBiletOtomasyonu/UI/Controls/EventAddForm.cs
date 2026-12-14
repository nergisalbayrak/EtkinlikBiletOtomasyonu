using DevExpress.XtraEditors;
using System.Drawing;
using System.Windows.Forms;
using EtkinlikBiletOtomasyonu.DataAccess;
using EtkinlikBiletOtomasyonu.Entities;
using EtkinlikBiletOtomasyonu.UI.Dialogs;

namespace EtkinlikBiletOtomasyonu.UI.Controls;

public class EventAddForm : XtraForm
{
    private TextEdit txtTitle = null!;
    private MemoEdit txtDesc = null!;
    private DateEdit dateEdit = null!;
    private TextEdit txtPrice = null!;
    private ComboBoxEdit cmbVenue = null!;
    private ComboBoxEdit cmbCategory = null!;

    public EventAddForm()
    {
        this.Text = "Yeni Etkinlik Ekle";
        this.Size = new Size(400, 450);
        this.StartPosition = FormStartPosition.CenterScreen;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        var panel = new TableLayoutPanel();
        panel.Dock = DockStyle.Fill;
        panel.RowCount = 7;
        panel.ColumnCount = 2;
        panel.Padding = new Padding(20);

        panel.Controls.Add(new LabelControl { Text = "Başlık:" }, 0, 0);
        txtTitle = new TextEdit();
        panel.Controls.Add(txtTitle, 1, 0);

        panel.Controls.Add(new LabelControl { Text = "Açıklama:" }, 0, 1);
        txtDesc = new MemoEdit();
        panel.Controls.Add(txtDesc, 1, 1);

        panel.Controls.Add(new LabelControl { Text = "Tarih:" }, 0, 2);
        dateEdit = new DateEdit();
        panel.Controls.Add(dateEdit, 1, 2);

        panel.Controls.Add(new LabelControl { Text = "Fiyat:" }, 0, 3);
        txtPrice = new TextEdit();
        panel.Controls.Add(txtPrice, 1, 3);

        panel.Controls.Add(new LabelControl { Text = "Mekan:" }, 0, 4);
        cmbVenue = new ComboBoxEdit();
        using (var context = new AppDbContext())
        {
            foreach (var v in context.Venues.ToList())
            {
                cmbVenue.Properties.Items.Add(new AdminComboBoxItem(v.Id, v.Name));
            }
        }
        panel.Controls.Add(cmbVenue, 1, 4);

        panel.Controls.Add(new LabelControl { Text = "Kategori:" }, 0, 5);
        cmbCategory = new ComboBoxEdit();
        using (var context = new AppDbContext())
        {
            foreach (var c in context.Categories.ToList())
            {
                cmbCategory.Properties.Items.Add(new AdminComboBoxItem(c.Id, c.Name));
            }
        }
        panel.Controls.Add(cmbCategory, 1, 5);

        var btnSave = new SimpleButton { Text = "Kaydet" };
        btnSave.Click += BtnSave_Click;
        panel.Controls.Add(btnSave, 1, 6);

        this.Controls.Add(panel);
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTitle.Text))
        {
            ModernMessageDialog.ShowWarning("Lütfen etkinlik başlığını giriniz.");
            return;
        }

        try
        {
            using var context = new AppDbContext();
            var venueItem = cmbVenue.SelectedItem as AdminComboBoxItem;
            var catItem = cmbCategory.SelectedItem as AdminComboBoxItem;

            int venueId = venueItem?.Id ?? context.Venues.First().Id;
            int? catId = catItem?.Id ?? (context.Categories.Any() ? context.Categories.First().Id : (int?)null);

            var venue = context.Venues.Find(venueId);

            var ev = new Event
            {
                Title = txtTitle.Text,
                Description = txtDesc.Text,
                EventDate = dateEdit.DateTime == default ? DateTime.Now.AddDays(7) : dateEdit.DateTime,
                Price = decimal.TryParse(txtPrice.Text, out var p) ? p : 100m,
                VenueId = venueId,
                CategoryId = catId,
                AvailableSeats = venue?.Capacity ?? 40
            };

            context.Events.Add(ev);
            context.SaveChanges();

            ModernMessageDialog.ShowSuccess("Etkinlik başarıyla eklendi.");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            ModernMessageDialog.ShowError("Hata: " + ex.Message);
        }
    }
}

public class AdminComboBoxItem
{
    public int Id { get; set; }
    public string Name { get; set; }

    public AdminComboBoxItem(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString() => Name;
}
