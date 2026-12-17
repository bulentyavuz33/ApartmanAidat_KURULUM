using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

/// <summary>
/// Bir daire için belge/fotoğraf/sözleşme arşivi dialogu.
/// </summary>
public class DaireBelgelerDialog : Form
{
    private readonly int _daireId;
    private readonly Daire? _daire;

    private TabControl _tab = null!;
    private ListView _lvFoto = null!, _lvSozlesme = null!, _lvBelge = null!;

    public DaireBelgelerDialog(int daireId)
    {
        _daireId = daireId;
        _daire = DaireRepo.Getir(daireId);

        Text = _daire != null
            ? $"📁 Daire Belgeleri - Daire {_daire.DaireNo}"
            : "📁 Daire Belgeleri";
        Width = 880; Height = 640;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Tema.Arkaplan;
        Icon = LogoHelper.IkonYukle();
        MinimizeBox = false;

        BuildUI();
        HepsiniYenidenYukle();
    }

    private void BuildUI()
    {
        var pnlBaslik = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Tema.Primary };
        pnlBaslik.Controls.Add(new Label
        {
            Text = _daire != null
                ? $"📁  Daire {_daire.DaireNo} Belgeleri"
                : "📁  Daire Belgeleri",
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(20, 10), AutoSize = true
        });
        pnlBaslik.Controls.Add(new Label
        {
            Text = _daire != null
                ? $"Sahip / Kiracı: {_daire.GoruntulenenAdSoyad}"
                : "",
            Font = new Font("Segoe UI", 10f),
            ForeColor = Color.FromArgb(200, 220, 255),
            Location = new Point(22, 40), AutoSize = true
        });

        var pnlAlt = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Tema.Arkaplan };
        var btnKapat = new Button
        {
            Text = "Kapat",
            Width = 120, Height = 40,
            Font = new Font("Segoe UI", 10.5f),
            DialogResult = DialogResult.Cancel,
            Location = new Point(0, 10)
        };
        var btnKlasoruAc = new Button
        {
            Text = "📂 Ana Klasörü Aç",
            Width = 180, Height = 40,
            BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Location = new Point(20, 10),
            Cursor = Cursors.Hand
        };
        btnKlasoruAc.FlatAppearance.BorderSize = 0;
        btnKlasoruAc.Click += (_, _) =>
        {
            try
            {
                var klasor = DaireBelgeHelper.DaireKlasoru(_daireId);
                System.Diagnostics.Process.Start("explorer.exe", klasor);
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        };
        pnlAlt.Resize += (_, _) => btnKapat.Location = new Point(pnlAlt.Width - 140, 10);
        pnlAlt.Controls.Add(btnKapat);
        pnlAlt.Controls.Add(btnKlasoruAc);

        _tab = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11f),
            ItemSize = new Size(200, 32),
            SizeMode = TabSizeMode.Fixed
        };

        var sekmeFoto = new TabPage { Text = "  📸 Fotoğraflar  " };
        _lvFoto = SekmeIcerigi(sekmeFoto, DaireBelgeHelper.KATEGORI_FOTOGRAF, "Sakin fotoğrafları",
            "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp|Tüm Dosyalar|*.*");

        var sekmeSozlesme = new TabPage { Text = "  📄 Kira Sözleşmeleri  " };
        _lvSozlesme = SekmeIcerigi(sekmeSozlesme, DaireBelgeHelper.KATEGORI_SOZLESME, "Kira sözleşmeleri (PDF, Word, JPG)",
            "PDF ve Word|*.pdf;*.doc;*.docx;*.jpg;*.jpeg;*.png|Tüm Dosyalar|*.*");

        var sekmeBelge = new TabPage { Text = "  📋 Diğer Belgeler  " };
        _lvBelge = SekmeIcerigi(sekmeBelge, DaireBelgeHelper.KATEGORI_BELGE, "Tapu, kimlik, tutanak vs.",
            "Tüm Dosyalar|*.*");

        _tab.TabPages.AddRange(new[] { sekmeFoto, sekmeSozlesme, sekmeBelge });

        Controls.Add(_tab);
        Controls.Add(pnlAlt);
        Controls.Add(pnlBaslik);

        CancelButton = btnKapat;
    }

    private ListView SekmeIcerigi(TabPage sekme, string kategori, string aciklama, string filter)
    {
        sekme.BackColor = Color.White;

        var pnlUst = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.White, Padding = new Padding(15, 12, 15, 8) };

        pnlUst.Controls.Add(new Label
        {
            Text = aciklama,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
            ForeColor = Tema.GriYazi,
            Location = new Point(15, 44), AutoSize = true
        });

        var btnYukle = new Button
        {
            Text = "⬆  Dosya Yükle",
            Location = new Point(15, 5), Size = new Size(160, 34),
            BackColor = Tema.AlacakliYesil, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnYukle.FlatAppearance.BorderSize = 0;
        btnYukle.Click += (_, _) => DosyaYukle(kategori, filter);
        pnlUst.Controls.Add(btnYukle);

        var btnAc = new Button
        {
            Text = "👁  Aç",
            Location = new Point(180, 5), Size = new Size(90, 34),
            BackColor = Color.FromArgb(23, 162, 184), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnAc.FlatAppearance.BorderSize = 0;
        btnAc.Click += (_, _) => SeciliyiAc(kategori);
        pnlUst.Controls.Add(btnAc);

        var btnSil = new Button
        {
            Text = "🗑  Sil",
            Location = new Point(275, 5), Size = new Size(85, 34),
            BackColor = Tema.BorcluKirmizi, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSil.FlatAppearance.BorderSize = 0;
        btnSil.Click += (_, _) => SeciliyiSil(kategori);
        pnlUst.Controls.Add(btnSil);

        var btnKlasor = new Button
        {
            Text = "📂 Klasörde Göster",
            Location = new Point(365, 5), Size = new Size(160, 34),
            BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f),
            Cursor = Cursors.Hand
        };
        btnKlasor.FlatAppearance.BorderSize = 0;
        btnKlasor.Click += (_, _) => SeciliyiKlasordeGoster(kategori);
        pnlUst.Controls.Add(btnKlasor);

        var lv = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            MultiSelect = false,
            Font = new Font("Segoe UI", 10.5f)
        };
        lv.Columns.Add("", 30);
        lv.Columns.Add("Dosya Adı", 420);
        lv.Columns.Add("Boyut", 100);
        lv.Columns.Add("Tarih", 140);
        lv.DoubleClick += (_, _) => SeciliyiAc(kategori);

        var pnlIcerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15, 0, 15, 15), BackColor = Color.White };
        pnlIcerik.Controls.Add(lv);

        sekme.Controls.Add(pnlIcerik);
        sekme.Controls.Add(pnlUst);

        return lv;
    }

    private ListView GetLv(string kategori) => kategori switch
    {
        DaireBelgeHelper.KATEGORI_FOTOGRAF => _lvFoto,
        DaireBelgeHelper.KATEGORI_SOZLESME => _lvSozlesme,
        _ => _lvBelge
    };

    public void HepsiniYenidenYukle()
    {
        Yukle(DaireBelgeHelper.KATEGORI_FOTOGRAF);
        Yukle(DaireBelgeHelper.KATEGORI_SOZLESME);
        Yukle(DaireBelgeHelper.KATEGORI_BELGE);
    }

    private void Yukle(string kategori)
    {
        var lv = GetLv(kategori);
        lv.Items.Clear();
        var dosyalar = DaireBelgeHelper.DosyalariListele(_daireId, kategori);
        foreach (var f in dosyalar)
        {
            var item = new ListViewItem(DaireBelgeHelper.IkonAl(f.Extension));
            item.SubItems.Add(f.Name);
            item.SubItems.Add(DaireBelgeHelper.BoyutOku(f.Length));
            item.SubItems.Add(f.LastWriteTime.ToString("dd.MM.yyyy HH:mm"));
            item.Tag = f.FullName;
            lv.Items.Add(item);
        }
    }

    private void DosyaYukle(string kategori, string filter)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Yüklenecek dosya(ları) seçin",
            Filter = filter,
            Multiselect = true
        };
        if (ofd.ShowDialog() != DialogResult.OK) return;

        int eklenen = 0, hata = 0;
        foreach (var yol in ofd.FileNames)
        {
            try
            {
                DaireBelgeHelper.DosyaEkle(_daireId, kategori, yol);
                eklenen++;
            }
            catch { hata++; }
        }

        Yukle(kategori);
        MessageBox.Show(
            $"✓ {eklenen} dosya eklendi." + (hata > 0 ? $"\n⚠ {hata} dosya eklenemedi." : ""),
            "Yükleme Tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private string? SeciliDosyaYolu(string kategori)
    {
        var lv = GetLv(kategori);
        if (lv.SelectedItems.Count == 0)
        {
            MessageBox.Show("Lütfen listeden bir dosya seçin.", "Seçim Yok");
            return null;
        }
        return lv.SelectedItems[0].Tag as string;
    }

    private void SeciliyiAc(string kategori)
    {
        var yol = SeciliDosyaYolu(kategori);
        if (yol == null) return;
        try { DaireBelgeHelper.Ac(yol); }
        catch (Exception ex) { MessageBox.Show("Açma hatası: " + ex.Message); }
    }

    private void SeciliyiKlasordeGoster(string kategori)
    {
        var yol = SeciliDosyaYolu(kategori);
        if (yol == null) return;
        DaireBelgeHelper.ExplorerdaGoster(yol);
    }

    private void SeciliyiSil(string kategori)
    {
        var yol = SeciliDosyaYolu(kategori);
        if (yol == null) return;

        var dosyaAdi = Path.GetFileName(yol);
        if (MessageBox.Show(
                $"'{dosyaAdi}' dosyası kalıcı olarak silinsin mi?",
                "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        try
        {
            File.Delete(yol);
            Yukle(kategori);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Silinemedi: " + ex.Message, "Hata");
        }
    }
}
