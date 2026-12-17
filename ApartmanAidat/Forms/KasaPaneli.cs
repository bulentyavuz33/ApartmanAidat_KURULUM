using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

public class KasaPaneli : UserControl
{
    private Panel pnlOzet = null!;
    private DataGridView gridHareket = null!;
    private TarihKutusu dpBas = null!, dpBit = null!;
    private CheckBox cbTumZaman = null!;
    private Label lblBakiye = null!;

    public KasaPaneli()
    {
        BackColor = Tema.Arkaplan;
        BuildUI();
        Load += (_, _) => YenidenYukle();
    }

    private void BuildUI()
    {
        // ÜST: Büyük bakiye göstergesi
        var pnlUst = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = Tema.PrimaryDark };

        var lblBaslik = new Label
        {
            Text = "💼 KASA",
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Color.FromArgb(200, 220, 240),
            Location = new Point(30, 18),
            AutoSize = true
        };
        pnlUst.Controls.Add(lblBaslik);

        lblBakiye = new Label
        {
            Text = "Yükleniyor...",
            Font = new Font("Segoe UI", 32f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(30, 38),
            AutoSize = true
        };
        pnlUst.Controls.Add(lblBakiye);

        // Sağda buton
        var btnHareketEkle = new Button
        {
            Text = "➕ Kasa Hareketi Ekle",
            Size = new Size(200, 40),
            BackColor = Tema.Primary,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnHareketEkle.FlatAppearance.BorderSize = 0;
        btnHareketEkle.Click += (_, _) =>
        {
            using var d = new KasaHareketDialog();
            if (d.ShowDialog(this) == DialogResult.OK) YenidenYukle();
        };
        pnlUst.Controls.Add(btnHareketEkle);
        pnlUst.Resize += (_, _) => btnHareketEkle.Location = new Point(pnlUst.Width - 230, 35);
        btnHareketEkle.Location = new Point(1200, 35);

        // ÖZET KARTLARI (4 kart)
        pnlOzet = new Panel { Dock = DockStyle.Top, Height = 120, BackColor = Tema.Arkaplan, Padding = new Padding(25, 15, 25, 5) };

        // FİLTRE ŞERİDİ
        var pnlFiltre = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Tema.Arkaplan, Padding = new Padding(25, 12, 25, 10) };
        pnlFiltre.Controls.Add(new Label
        {
            Text = "🗓 Tarih Aralığı:",
            Location = new Point(25, 18),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
        });

        cbTumZaman = new CheckBox
        {
            Text = "Tüm Zaman",
            Location = new Point(155, 17),
            AutoSize = true,
            Checked = true,
            Font = new Font("Segoe UI", 10f)
        };
        cbTumZaman.CheckedChanged += (_, _) =>
        {
            dpBas.Enabled = !cbTumZaman.Checked;
            dpBit.Enabled = !cbTumZaman.Checked;
            YenidenYukle();
        };
        pnlFiltre.Controls.Add(cbTumZaman);

        pnlFiltre.Controls.Add(new Label
        {
            Text = "Başlangıç:",
            Location = new Point(280, 18),
            AutoSize = true,
            Font = new Font("Segoe UI", 10f)
        });
        dpBas = new TarihKutusu
        {
            Location = new Point(360, 15),
            Width = 160, Height = 30,
            Enabled = false
        };
        dpBas.Value = new DateTime(DateTime.Now.Year, 1, 1);
        dpBas.ValueChanged += (_, _) => YenidenYukle();
        pnlFiltre.Controls.Add(dpBas);

        pnlFiltre.Controls.Add(new Label
        {
            Text = "Bitiş:",
            Location = new Point(535, 18),
            AutoSize = true,
            Font = new Font("Segoe UI", 10f)
        });
        dpBit = new TarihKutusu
        {
            Location = new Point(580, 15),
            Width = 160, Height = 30,
            Enabled = false
        };
        dpBit.Value = new DateTime(DateTime.Now.Year, 12, 31);
        dpBit.ValueChanged += (_, _) => YenidenYukle();
        pnlFiltre.Controls.Add(dpBit);

        // GRID
        gridHareket = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
            RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10f),
            ColumnHeadersDefaultCellStyle = { BackColor = Tema.PrimaryLight, Font = new Font("Segoe UI", 10f, FontStyle.Bold), Padding = new Padding(10, 10, 10, 10) },
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 48,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing,
            RowTemplate = { Height = 32 },
            DefaultCellStyle = { Padding = new Padding(8, 0, 8, 0) }
        };
        gridHareket.CellFormatting += Grid_CellFormatting;

        var gridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 0, 25, 25), BackColor = Tema.Arkaplan };
        gridContainer.Controls.Add(gridHareket);

        Controls.Add(gridContainer);
        Controls.Add(pnlFiltre);
        Controls.Add(pnlOzet);
        Controls.Add(pnlUst);
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var colName = gridHareket.Columns[e.ColumnIndex].Name;

        if (colName == "Tip")
        {
            var tip = e.Value?.ToString();
            if (tip == "Gelir")
            {
                e.CellStyle!.BackColor = Tema.AlacakliYesilAcik;
                e.CellStyle.ForeColor = Tema.AlacakliYesil;
                e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            }
            else if (tip == "Gider")
            {
                e.CellStyle!.BackColor = Tema.BorcluKirmiziAcik;
                e.CellStyle.ForeColor = Tema.BorcluKirmizi;
                e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            }
        }

        if (colName == "Gelir" && e.Value is decimal vGelir && vGelir > 0)
        {
            e.CellStyle!.ForeColor = Tema.AlacakliYesil;
            e.CellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        }
        if (colName == "Gider" && e.Value is decimal vGider && vGider > 0)
        {
            e.CellStyle!.ForeColor = Tema.BorcluKirmizi;
            e.CellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        }
        if (colName == "Bakiye" && e.Value is decimal vBak)
        {
            if (vBak < 0)
            {
                e.CellStyle!.ForeColor = Tema.BorcluKirmizi;
                e.CellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            }
            else
            {
                e.CellStyle!.ForeColor = Tema.AlacakliYesil;
                e.CellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            }
        }
    }

    public void YenidenYukle()
    {
        DateTime? bas = null, bit = null;
        if (!cbTumZaman.Checked)
        {
            bas = dpBas.Value.Date;
            bit = dpBit.Value.Date;
        }

        // ÖZET
        var ozet = KasaRepo.OzetGetir(bas, bit);

        // ANLIK BAKİYE (her zaman tüm zamandan)
        var anlikBakiye = KasaRepo.AnlikBakiye();
        lblBakiye.Text = $"{anlikBakiye:N2} ₺";
        lblBakiye.ForeColor = anlikBakiye >= 0 ? Color.White : Color.FromArgb(255, 200, 200);

        // ÖZET KARTLARI
        pnlOzet.Controls.Clear();
        pnlOzet.Controls.Add(OzetKart(
            "💰 Toplam Gelir",
            $"{ozet.ToplamGelir:N2} ₺",
            $"Tahsilat: {ozet.ToplamTahsilat:N2}\nManuel: {ozet.ManuelGelir:N2}",
            Tema.AlacakliYesil));
        pnlOzet.Controls.Add(OzetKart(
            "💸 Toplam Gider",
            $"{ozet.ToplamGider:N2} ₺",
            $"Masraf: {ozet.ToplamMasraf:N2}\nManuel: {ozet.ManuelGider:N2}",
            Tema.BorcluKirmizi));
        pnlOzet.Controls.Add(OzetKart(
            "📊 Net (Gelir-Gider)",
            $"{(ozet.ToplamGelir - ozet.ToplamGider):N2} ₺",
            cbTumZaman.Checked ? "Tüm zaman" : "Seçili dönem",
            (ozet.ToplamGelir - ozet.ToplamGider) >= 0 ? Tema.AlacakliYesil : Tema.BorcluKirmizi));
        pnlOzet.Controls.Add(OzetKart(
            "⚠ Bekleyen Borç",
            $"{ozet.ToplamBekleyenBorc:N2} ₺",
            $"Toplam Tahakkuk: {ozet.ToplamTahakkuk:N2}",
            Tema.UyariSari));

        pnlOzet.Resize -= OzetYerlestir!;
        pnlOzet.Resize += OzetYerlestir!;
        OzetYerlestir(pnlOzet, EventArgs.Empty);

        // HAREKET DEFTERİ
        var hareketler = KasaRepo.HareketDefteri(bas, bit);
        var tablo = new System.Data.DataTable();
        tablo.Columns.Add("Tarih");
        tablo.Columns.Add("Tip");
        tablo.Columns.Add("Kaynak");
        tablo.Columns.Add("Açıklama");
        tablo.Columns.Add("Gelir", typeof(decimal));
        tablo.Columns.Add("Gider", typeof(decimal));
        tablo.Columns.Add("Bakiye", typeof(decimal));

        foreach (var h in hareketler)
        {
            tablo.Rows.Add(
                h.Tarih.ToString("dd.MM.yyyy"),
                h.Tip,
                h.Kaynak,
                h.Aciklama,
                h.Tip == "Gelir" ? h.Tutar : 0m,
                h.Tip == "Gider" ? h.Tutar : 0m,
                h.Bakiye
            );
        }
        gridHareket.DataSource = tablo;
        gridHareket.Columns["Gelir"]!.DefaultCellStyle.Format = "N2";
        gridHareket.Columns["Gider"]!.DefaultCellStyle.Format = "N2";
        gridHareket.Columns["Bakiye"]!.DefaultCellStyle.Format = "N2";
        gridHareket.Columns["Tarih"]!.FillWeight = 80;
        gridHareket.Columns["Tip"]!.FillWeight = 60;
        gridHareket.Columns["Kaynak"]!.FillWeight = 90;
        gridHareket.Columns["Açıklama"]!.FillWeight = 250;
        gridHareket.Columns["Gelir"]!.FillWeight = 90;
        gridHareket.Columns["Gider"]!.FillWeight = 90;
        gridHareket.Columns["Bakiye"]!.FillWeight = 100;
    }

    private void OzetYerlestir(object sender, EventArgs e)
    {
        if (pnlOzet.Controls.Count != 4) return;
        int aralik = 14;
        int genislik = (pnlOzet.ClientSize.Width - 50 - aralik * 3) / 4;
        int yukseklik = 100;
        for (int i = 0; i < 4; i++)
        {
            var c = pnlOzet.Controls[i];
            c.Location = new Point(25 + i * (genislik + aralik), 10);
            c.Size = new Size(genislik, yukseklik);
        }
    }

    private Panel OzetKart(string baslik, string buyukDeger, string altYazi, Color renk)
    {
        var p = new Panel { BackColor = Tema.KartArkaplan };
        var serit = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = renk };
        p.Controls.Add(serit);
        p.Controls.Add(new Label
        {
            Text = baslik,
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Tema.GriYazi,
            Location = new Point(15, 10),
            AutoSize = true
        });
        p.Controls.Add(new Label
        {
            Text = buyukDeger,
            Font = new Font("Segoe UI", 15f, FontStyle.Bold),
            ForeColor = renk,
            Location = new Point(15, 32),
            AutoSize = true
        });
        p.Controls.Add(new Label
        {
            Text = altYazi,
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Tema.GriYazi,
            Location = new Point(15, 65),
            AutoSize = true
        });
        p.Paint += (s, e) =>
        {
            using var pen = new Pen(Tema.KenarRenk, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
        };
        return p;
    }
}

// ---- Manuel Kasa Hareketi Ekleme Dialog ----
public class KasaHareketDialog : Form
{
    private ComboBox cbTip = null!, cbKategori = null!;
    private TarihKutusu dpTarih = null!;
    private NumericUpDown nTutar = null!;
    private TextBox tAciklama = null!;

    public KasaHareketDialog()
    {
        Text = "Kasa Hareketi Ekle";
        Width = 580;
        Height = 470;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Tema.Arkaplan;
        Icon = LogoHelper.IkonYukle();

        // Başlık
        var pnlUst = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Tema.Primary };
        pnlUst.Controls.Add(new Label
        {
            Text = "💼 Kasa Hareketi Ekle",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(25, 0, 0, 0)
        });

        // İçerik
        var icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 25, 30, 15) };

        int xLbl = 0, xCtrl = 180, y = 15;

        // TİP
        icerik.Controls.Add(new Label { Text = "Hareket Tipi:", Location = new Point(xLbl, y + 6), AutoSize = true, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) });
        cbTip = new ComboBox
        {
            Location = new Point(xCtrl, y + 3), Width = 220, Height = 30,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 11f)
        };
        cbTip.Items.AddRange(new[] { "Gelir", "Gider" });
        cbTip.SelectedIndex = 0;
        cbTip.SelectedIndexChanged += (_, _) => KategorileriDoldur();
        icerik.Controls.Add(cbTip);

        y += 50;
        // KATEGORİ
        icerik.Controls.Add(new Label { Text = "Kategori:", Location = new Point(xLbl, y + 6), AutoSize = true, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) });
        cbKategori = new ComboBox
        {
            Location = new Point(xCtrl, y + 3), Width = 290, Height = 30,
            DropDownStyle = ComboBoxStyle.DropDown,
            Font = new Font("Segoe UI", 11f)
        };
        icerik.Controls.Add(cbKategori);

        y += 50;
        // TARİH
        icerik.Controls.Add(new Label { Text = "Tarih:", Location = new Point(xLbl, y + 6), AutoSize = true, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) });
        dpTarih = new TarihKutusu { Location = new Point(xCtrl, y + 3), Width = 220, Height = 30 };
        dpTarih.Value = DateTime.Today;
        icerik.Controls.Add(dpTarih);

        y += 50;
        // TUTAR
        icerik.Controls.Add(new Label { Text = "Tutar (₺):", Location = new Point(xLbl, y + 6), AutoSize = true, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) });
        nTutar = new NumericUpDown
        {
            Location = new Point(xCtrl, y + 3), Width = 220, Height = 32,
            DecimalPlaces = 2, Minimum = 0.01M, Maximum = 9999999,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold)
        };
        icerik.Controls.Add(nTutar);

        y += 50;
        // AÇIKLAMA
        icerik.Controls.Add(new Label { Text = "Açıklama:", Location = new Point(xLbl, y + 6), AutoSize = true, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) });
        tAciklama = new TextBox
        {
            Location = new Point(xCtrl, y + 3), Width = 340, Height = 55,
            Multiline = true,
            Font = new Font("Segoe UI", 10f)
        };
        icerik.Controls.Add(tAciklama);

        // Butonlar
        var pnlBtn = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = Tema.Arkaplan };
        var btnIptal = new Button { Text = "İptal", DialogResult = DialogResult.Cancel, Width = 110, Height = 42, Font = new Font("Segoe UI", 10f), Location = new Point(0, 15) };
        var btnKaydet = new Button
        {
            Text = "✓ Kaydet", Width = 140, Height = 42,
            BackColor = Tema.AlacakliYesil, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnKaydet.FlatAppearance.BorderSize = 0;
        btnKaydet.Click += Kaydet;
        pnlBtn.Resize += (_, _) =>
        {
            btnKaydet.Location = new Point(pnlBtn.Width - 170, 15);
            btnIptal.Location = new Point(pnlBtn.Width - 300, 15);
        };
        pnlBtn.Controls.Add(btnKaydet);
        pnlBtn.Controls.Add(btnIptal);

        Controls.Add(icerik);
        Controls.Add(pnlBtn);
        Controls.Add(pnlUst);
        AcceptButton = btnKaydet;
        CancelButton = btnIptal;

        KategorileriDoldur();
    }

    private void KategorileriDoldur()
    {
        cbKategori.Items.Clear();
        var liste = cbTip.SelectedItem?.ToString() == "Gelir"
            ? KasaHareket.GelirKategorileri
            : KasaHareket.GiderKategorileri;
        cbKategori.Items.AddRange(liste);
        cbKategori.SelectedIndex = 0;
    }

    private void Kaydet(object? sender, EventArgs e)
    {
        if (nTutar.Value <= 0)
        {
            MessageBox.Show("Tutar 0'dan büyük olmalı!");
            return;
        }
        try
        {
            var h = new KasaHareket
            {
                Tarih = dpTarih.Value.Date,
                Tip = (string)cbTip.SelectedItem!,
                Kategori = cbKategori.Text.Trim(),
                Tutar = nTutar.Value,
                Aciklama = tAciklama.Text.Trim()
            };
            int yeniId = KasaRepo.Ekle(h);
            h.Id = yeniId;

            // Otomatik makbuz sor
            var makbuzSor = MessageBox.Show(
                $"✓ Kasa hareketi kaydedildi.\n\n" +
                $"  Tip: {h.Tip}\n" +
                $"  Tutar: {h.Tutar:N2} ₺\n\n" +
                $"Makbuz PDF'i şimdi açılsın mı?",
                "Makbuz", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (makbuzSor == DialogResult.Yes)
            {
                try { Helpers.KasaMakbuzuOlusturucu.UretVeAc(h); }
                catch (Exception mex) { MessageBox.Show("Makbuz hatası: " + mex.Message); }
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
    }
}
