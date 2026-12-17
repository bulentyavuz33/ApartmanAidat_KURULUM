using ApartmanAidat.Helpers;

namespace ApartmanAidat.Forms;

/// <summary>
/// Maskeli textbox (dd.mm.yyyy formatında elle yazılabilir) + takvim butonu.
/// DateTimePicker yerine kullanılır, kullanıcı tarihi serbestçe yazabilir.
/// </summary>
public class TarihKutusu : UserControl
{
    private MaskedTextBox txt = null!;
    private Button btnTakvim = null!;

    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public DateTime Value
    {
        get
        {
            if (DateTime.TryParseExact(txt.Text, "dd.MM.yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var d))
                return d;
            return DateTime.Today;
        }
        set
        {
            txt.Text = value.ToString("dd.MM.yyyy");
        }
    }

    public event EventHandler? ValueChanged;

    public TarihKutusu()
    {
        Height = 32;
        Width = 180;

        txt = new MaskedTextBox
        {
            Mask = "00.00.0000",
            Font = new Font("Segoe UI", 10.5f),
            Location = new Point(0, 0),
            Width = 130,
            Height = 28,
            BorderStyle = BorderStyle.FixedSingle,
            Culture = System.Globalization.CultureInfo.InvariantCulture
        };
        txt.Text = DateTime.Today.ToString("ddMMyyyy");
        txt.TextChanged += (s, e) => ValueChanged?.Invoke(this, EventArgs.Empty);

        btnTakvim = new Button
        {
            Text = "📅",
            Location = new Point(132, 0),
            Width = 38,
            Height = 28,
            BackColor = Tema.Primary,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11f),
            Cursor = Cursors.Hand,
            TabStop = false
        };
        btnTakvim.FlatAppearance.BorderSize = 0;
        btnTakvim.Click += (_, _) => TakvimAc();

        Controls.Add(txt);
        Controls.Add(btnTakvim);

        Resize += (_, _) =>
        {
            // İçerideki kontrolleri Width'e göre boyutlandır
            int btnW = 38;
            btnTakvim.Location = new Point(Width - btnW, 0);
            btnTakvim.Width = btnW;
            txt.Width = Width - btnW - 2;
        };
    }

    private void TakvimAc()
    {
        // Küçük bir popup form ile takvim göster
        var popup = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            ShowInTaskbar = false,
            TopMost = true,
            Size = new Size(240, 195),
            BackColor = Color.White
        };
        popup.Paint += (s, e) =>
        {
            using var pen = new Pen(Tema.Primary, 2);
            e.Graphics.DrawRectangle(pen, 0, 0, popup.Width - 1, popup.Height - 1);
        };

        var cal = new MonthCalendar
        {
            Location = new Point(5, 5),
            MaxSelectionCount = 1,
            ShowToday = true,
            SelectionStart = Value,
            SelectionEnd = Value
        };
        cal.DateSelected += (_, e) =>
        {
            Value = e.Start;
            ValueChanged?.Invoke(this, EventArgs.Empty);
            popup.Close();
        };
        popup.Controls.Add(cal);

        // Pozisyonu hesapla (butonun altında aç)
        var p = btnTakvim.PointToScreen(new Point(0, btnTakvim.Height));
        // Ekran dışına taşmasın
        var screen = Screen.FromControl(this).WorkingArea;
        if (p.X + popup.Width > screen.Right) p.X = screen.Right - popup.Width - 5;
        if (p.Y + popup.Height > screen.Bottom) p.Y = btnTakvim.PointToScreen(new Point(0, 0)).Y - popup.Height;
        popup.Location = p;

        popup.Deactivate += (_, _) => popup.Close();
        popup.Show(FindForm());
    }
}
