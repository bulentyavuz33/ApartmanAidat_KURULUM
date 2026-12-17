using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

/// <summary>
/// Kalorimetre / pay ölçer / özel yansıtma: her daireye ayrı ayrı TL girme.
/// </summary>
public class OzelTahakkukDialog : Form
{
    private ComboBox cbKategori = null!;
    private ComboBox cbAy = null!;
    private ComboBox cbYil = null!;
    private DataGridView grid = null!;
    private Label lblToplam = null!;
    private TextBox tAciklama = null!;

    private const int COL_DAIRE = 0;
    private const int COL_SAHIP = 1;
    private const int COL_TUTAR = 2;

    private readonly Dictionary<int, int> _daireRowMap = new();
    private readonly List<Daire> _daireler = new();

    public OzelTahakkukDialog()
    {
        Text = "🔥 Özel Tahakkuk (Pay Ölçer / Kalorimetre)";
        Width = 800; Height = 720;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Tema.Arkaplan;
        Icon = LogoHelper.IkonYukle();

        BuildUI();
        DaireleriYukle();
    }

    private void BuildUI()
    {
        // WinForms Dock: SON eklenen dış kenara yakın; İLK eklenen içeride.
        // Sıra: Fill ÖNCE → Bottom'lar → Top'lar

        // Kontrolleri ÖNCE oluştur
        var pnlBaslik = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.FromArgb(255, 140, 60) };
        pnlBaslik.Controls.Add(new Label
        {
            Text = "🔥  Özel Tahakkuk - Pay Ölçer",
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(20, 10), AutoSize = true
        });
        pnlBaslik.Controls.Add(new Label
        {
            Text = "Her daireye ayrı tutar girin (doğalgaz, su gibi bireysel tüketim için)",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(255, 240, 220),
            Location = new Point(22, 40), AutoSize = true
        });

        var pnlForm = new Panel { Dock = DockStyle.Top, Height = 140, BackColor = Tema.Arkaplan, Padding = new Padding(20, 15, 20, 5) };

        pnlForm.Controls.Add(new Label { Text = "Kategori:", Location = new Point(20, 15), AutoSize = true, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) });
        cbKategori = new ComboBox
        {
            Location = new Point(115, 11),
            Width = 200, Height = 32,
            DropDownStyle = ComboBoxStyle.DropDown,
            Font = new Font("Segoe UI", 11f)
        };
        cbKategori.Items.AddRange(new object[] { "Doğalgaz", "Su", "Elektrik", "Isıtma Payı", "Diğer" });
        cbKategori.SelectedIndex = 0;
        pnlForm.Controls.Add(cbKategori);

        pnlForm.Controls.Add(new Label { Text = "Ay:", Location = new Point(340, 15), AutoSize = true, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) });
        cbAy = new ComboBox { Location = new Point(370, 11), Width = 130, Height = 32, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11f) };
        cbAy.Items.AddRange(new object[] { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" });
        cbAy.SelectedIndex = DateTime.Now.Month - 1;
        pnlForm.Controls.Add(cbAy);

        pnlForm.Controls.Add(new Label { Text = "Yıl:", Location = new Point(520, 15), AutoSize = true, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) });
        cbYil = new ComboBox { Location = new Point(555, 11), Width = 100, Height = 32, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11f) };
        for (int y = DateTime.Now.Year + 1; y >= DateTime.Now.Year - 3; y--) cbYil.Items.Add(y);
        cbYil.SelectedItem = DateTime.Now.Year;
        pnlForm.Controls.Add(cbYil);

        pnlForm.Controls.Add(new Label { Text = "Açıklama:", Location = new Point(20, 58), AutoSize = true, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) });
        tAciklama = new TextBox { Location = new Point(115, 54), Width = 640, Height = 32, Font = new Font("Segoe UI", 10.5f), Text = "" };
        pnlForm.Controls.Add(tAciklama);

        pnlForm.Controls.Add(new Label { Text = "Hızlı:", Location = new Point(20, 101), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Tema.GriYazi });
        var btnTemizle = new Button
        {
            Text = "🔄 Sıfırla",
            Location = new Point(65, 95), Size = new Size(90, 30),
            BackColor = Color.FromArgb(220, 220, 220), FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f)
        };
        btnTemizle.FlatAppearance.BorderSize = 0;
        btnTemizle.Click += (_, _) => TumTutarlariSifirla();
        pnlForm.Controls.Add(btnTemizle);

        var btnCsv = new Button
        {
            Text = "📋 Panodan Yapıştır",
            Location = new Point(160, 95), Size = new Size(160, 30),
            BackColor = Color.FromArgb(220, 220, 220), FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f)
        };
        btnCsv.FlatAppearance.BorderSize = 0;
        btnCsv.Click += (_, _) => PanodanYapistir();
        pnlForm.Controls.Add(btnCsv);

        pnlForm.Controls.Add(new Label
        {
            Text = "(TL sütununa tıklayıp yazın. Enter ile aşağı geçer.)",
            Location = new Point(330, 101), AutoSize = true,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Italic), ForeColor = Tema.GriYazi
        });

        // Buton bandı (alt)
        var pnlBtn = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = Tema.Arkaplan, Padding = new Padding(20, 15, 20, 15) };
        var btnIptal = new Button
        {
            Text = "İptal", DialogResult = DialogResult.Cancel,
            Width = 120, Height = 42,
            Font = new Font("Segoe UI", 10.5f),
            Location = new Point(0, 15)
        };
        var btnKaydet = new Button
        {
            Text = "✓ Tahakkuk Yap",
            Width = 180, Height = 42,
            BackColor = Color.FromArgb(255, 140, 60), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnKaydet.FlatAppearance.BorderSize = 0;
        btnKaydet.Click += (_, _) => TahakkukYap();
        pnlBtn.Resize += (_, _) =>
        {
            btnKaydet.Location = new Point(pnlBtn.Width - 200, 15);
            btnIptal.Location = new Point(pnlBtn.Width - 335, 15);
        };
        pnlBtn.Controls.Add(btnKaydet);
        pnlBtn.Controls.Add(btnIptal);

        // Toplam bandı (buton üstü)
        var pnlToplam = new Panel { Dock = DockStyle.Bottom, Height = 40, BackColor = Color.FromArgb(255, 240, 220) };
        lblToplam = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.FromArgb(180, 90, 20),
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(0, 0, 25, 0),
            Text = "TOPLAM: 0,00 ₺"
        };
        pnlToplam.Controls.Add(lblToplam);

        // Grid
        grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            RowHeadersVisible = false, BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 10.5f),
            ColumnHeadersDefaultCellStyle = { BackColor = Tema.PrimaryLight, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = Tema.PrimaryDark, Padding = new Padding(8, 8, 8, 8) },
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 42,
            RowTemplate = { Height = 32 },
            SelectionMode = DataGridViewSelectionMode.CellSelect,
            EditMode = DataGridViewEditMode.EditOnEnter
        };

        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Daire", Name = "Daire", ReadOnly = true, FillWeight = 20 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sahip / Kiracı", Name = "Sahip", ReadOnly = true, FillWeight = 45 });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Tutar (₺)",
            Name = "Tutar",
            FillWeight = 35,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 250, 235)
            }
        });

        grid.CellValueChanged += (s, e) =>
        {
            if (e.ColumnIndex == COL_TUTAR && e.RowIndex >= 0) HesaplaToplam();
        };
        grid.CellEndEdit += (s, e) => HesaplaToplam();
        grid.KeyDown += Grid_KeyDown;

        var pnlGridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 5, 20, 5), BackColor = Tema.Arkaplan };
        pnlGridWrap.Controls.Add(grid);

        // ==== DOĞRU EKLEME SIRASI ====
        // Fill önce, sonra içten dışa Bottom'lar, sonra içten dışa Top'lar
        Controls.Add(pnlGridWrap);   // 1. Fill (orta)
        Controls.Add(pnlToplam);     // 2. Bottom iç
        Controls.Add(pnlBtn);        // 3. Bottom dış
        Controls.Add(pnlForm);       // 4. Top iç
        Controls.Add(pnlBaslik);     // 5. Top dış

        AcceptButton = btnKaydet;
        CancelButton = btnIptal;
    }

    private void DaireleriYukle()
    {
        _daireler.Clear();
        _daireRowMap.Clear();
        grid.Rows.Clear();

        var daireler = DaireRepo.Hepsi();
        foreach (var d in daireler)
        {
            _daireler.Add(d);
            int rowIdx = grid.Rows.Add($"Daire {d.DaireNo}", d.GoruntulenenAdSoyad, "");
            _daireRowMap[d.Id] = rowIdx;
        }

        if (daireler.Count == 0)
        {
            MessageBox.Show("Henüz daire eklenmemiş.\nÖnce 'Daireler' sekmesinden daire ekleyin.",
                "Daire Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void TumTutarlariSifirla()
    {
        for (int i = 0; i < grid.Rows.Count; i++)
            grid.Rows[i].Cells[COL_TUTAR].Value = "";
        HesaplaToplam();
    }

    private void PanodanYapistir()
    {
        try
        {
            string clipboard = Clipboard.GetText();
            if (string.IsNullOrWhiteSpace(clipboard))
            {
                MessageBox.Show("Panoda veri yok.", "Bilgi"); return;
            }
            var satirlar = clipboard.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            int yerlestirilen = 0;
            for (int i = 0; i < satirlar.Length && i < grid.Rows.Count; i++)
            {
                var s = satirlar[i].Trim().Replace(',', '.');
                if (decimal.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var v))
                {
                    grid.Rows[i].Cells[COL_TUTAR].Value = v.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("tr-TR"));
                    yerlestirilen++;
                }
            }
            HesaplaToplam();
            MessageBox.Show($"✓ {yerlestirilen} tutar yerleştirildi.", "Başarılı");
        }
        catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
    }

    private void Grid_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && grid.CurrentCell != null)
        {
            int r = grid.CurrentCell.RowIndex;
            int c = grid.CurrentCell.ColumnIndex;
            if (c == COL_TUTAR && r < grid.Rows.Count - 1)
            {
                grid.EndEdit();
                grid.CurrentCell = grid.Rows[r + 1].Cells[COL_TUTAR];
                grid.BeginEdit(true);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
    }

    private decimal ParseTutar(object? val)
    {
        if (val == null) return 0;
        var s = val.ToString()?.Trim().Replace(" ", "").Replace(",", ".") ?? "";
        if (string.IsNullOrEmpty(s)) return 0;
        return decimal.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : 0;
    }

    private void HesaplaToplam()
    {
        decimal toplam = 0;
        for (int i = 0; i < grid.Rows.Count; i++)
            toplam += ParseTutar(grid.Rows[i].Cells[COL_TUTAR].Value);
        lblToplam.Text = $"TOPLAM: {toplam:N2} ₺";
    }

    private void TahakkukYap()
    {
        string kategori = cbKategori.Text.Trim();
        if (string.IsNullOrWhiteSpace(kategori))
        { MessageBox.Show("Kategori seçin veya yazın!"); return; }

        int ay = cbAy.SelectedIndex + 1;
        int yil = (int)cbYil.SelectedItem!;
        var ayAd = new[] { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" }[ay - 1];

        string aciklamaEk = tAciklama.Text.Trim();
        string aciklama = $"{kategori} {ayAd} {yil}";
        if (!string.IsNullOrWhiteSpace(aciklamaEk))
            aciklama += $" - {aciklamaEk}";

        var daireTutarlari = new Dictionary<int, decimal>();
        foreach (var d in _daireler)
        {
            int rowIdx = _daireRowMap[d.Id];
            decimal tutar = ParseTutar(grid.Rows[rowIdx].Cells[COL_TUTAR].Value);
            if (tutar > 0) daireTutarlari[d.Id] = tutar;
        }

        if (daireTutarlari.Count == 0)
        {
            MessageBox.Show("Hiçbir daireye tutar girilmedi!", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        decimal toplam = daireTutarlari.Values.Sum();

        var onay =
            $"📋 ÖZEL TAHAKKUK ÖZETİ\n\n" +
            $"  Kategori    : {kategori}\n" +
            $"  Dönem       : {ayAd} {yil}\n" +
            $"  Açıklama    : {aciklama}\n" +
            $"  ────────────────────────────\n" +
            $"  Daire Sayısı: {daireTutarlari.Count}\n" +
            $"  TOPLAM      : {toplam:N2} ₺\n\n" +
            $"Bu tahakkuk yapılsın mı?";

        if (MessageBox.Show(onay, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            var sonOdeme = new DateTime(yil, ay, Math.Min(AyarRepo.SonOdemeGunu, DateTime.DaysInMonth(yil, ay)));
            int eklenen = AidatRepo.TopluOzelTahakkuk(yil, ay, sonOdeme, aciklama, "Ekstra", daireTutarlari);

            if (eklenen == 0)
            {
                MessageBox.Show("Bu tahakkuk zaten yapılmış. Yeni kayıt eklenmedi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    $"✓ Özel tahakkuk başarılı!\n\n  • {eklenen} daireye kayıt eklendi\n  • Toplam: {toplam:N2} ₺",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
