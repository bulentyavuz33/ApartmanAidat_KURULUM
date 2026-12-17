using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

public class AyarDialog : Form
{
    private TextBox tAd = null!;
    private NumericUpDown nToplamKat = null!;
    private NumericUpDown nKatBasinaDaire = null!;
    private NumericUpDown nDukkan = null!;
    private ComboBox cbDagitim = null!;
    private NumericUpDown nFaiz = null!;
    private NumericUpDown nSonOdeme = null!;
    private Label lblOzet = null!;
    private Button btnOlustur = null!;

    public AyarDialog()
    {
        Text = "Apartman Ayarları";
        Width = 700;
        Height = 880;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Tema.Arkaplan;
        Icon = LogoHelper.IkonYukle();

        // ÜST: Başlık
        var pnlUst = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Tema.Primary };
        pnlUst.Controls.Add(new Label
        {
            Text = "⚙ Apartman Ayarları",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(25, 0, 0, 0)
        });

        // İÇERİK
        var icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 25, 30, 15), AutoScroll = true };

        int y = 10;

        // BÖLÜM 1: Genel
        icerik.Controls.Add(new Label
        {
            Text = "🏢 GENEL",
            Location = new Point(0, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Tema.GriYazi
        });

        y += 28;
        icerik.Controls.Add(new Label
        {
            Text = "Apartman Adı:",
            Location = new Point(0, y + 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = Tema.KoyuYazi
        });
        tAd = new TextBox
        {
            Location = new Point(180, y + 3),
            Width = 320, Height = 30,
            Font = new Font("Segoe UI", 11f),
            Text = AyarRepo.ApartmanAdi
        };
        icerik.Controls.Add(tAd);

        y += 50;
        // Ayraç
        icerik.Controls.Add(new Panel { Location = new Point(0, y), Size = new Size(550, 1), BackColor = Tema.KenarRenk });

        y += 18;
        // BÖLÜM 2: APARTMAN YAPISI
        icerik.Controls.Add(new Label
        {
            Text = "🏗 APARTMAN YAPISI",
            Location = new Point(0, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Tema.GriYazi
        });

        y += 22;
        icerik.Controls.Add(new Label
        {
            Text = "Bu bilgilere göre aidat hesaplanır. Bilgileri girmemiş\n" +
                   "olsanız bile boş daireler için aidat tahakkuk edilir.",
            Location = new Point(0, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 9f, FontStyle.Italic),
            ForeColor = Tema.GriYazi
        });

        y += 38;
        icerik.Controls.Add(new Label
        {
            Text = "Toplam Kat Sayısı:",
            Location = new Point(0, y + 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = Tema.KoyuYazi
        });
        nToplamKat = new NumericUpDown
        {
            Location = new Point(220, y + 3),
            Width = 100, Height = 30,
            Minimum = 0, Maximum = 50,
            Value = AyarRepo.ToplamKat,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };
        nToplamKat.ValueChanged += (_, _) => OzetiGuncelle();
        icerik.Controls.Add(nToplamKat);
        icerik.Controls.Add(new Label
        {
            Text = "(zemin üstü kat sayısı)",
            Location = new Point(330, y + 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 9f, FontStyle.Italic),
            ForeColor = Tema.GriYazi
        });

        y += 42;
        icerik.Controls.Add(new Label
        {
            Text = "Kat Başına Daire:",
            Location = new Point(0, y + 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = Tema.KoyuYazi
        });
        nKatBasinaDaire = new NumericUpDown
        {
            Location = new Point(220, y + 3),
            Width = 100, Height = 30,
            Minimum = 0, Maximum = 20,
            Value = AyarRepo.KatBasinaDaire,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };
        nKatBasinaDaire.ValueChanged += (_, _) => OzetiGuncelle();
        icerik.Controls.Add(nKatBasinaDaire);
        icerik.Controls.Add(new Label
        {
            Text = "(her katta kaç daire var)",
            Location = new Point(330, y + 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 9f, FontStyle.Italic),
            ForeColor = Tema.GriYazi
        });

        y += 42;
        icerik.Controls.Add(new Label
        {
            Text = "Zemin Dükkan Sayısı:",
            Location = new Point(0, y + 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = Tema.KoyuYazi
        });
        nDukkan = new NumericUpDown
        {
            Location = new Point(220, y + 3),
            Width = 100, Height = 30,
            Minimum = 0, Maximum = 20,
            Value = AyarRepo.ZeminDukkanSayisi,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };
        nDukkan.ValueChanged += (_, _) => OzetiGuncelle();
        icerik.Controls.Add(nDukkan);
        icerik.Controls.Add(new Label
        {
            Text = "(varsa, zemin/giriş katında)",
            Location = new Point(330, y + 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 9f, FontStyle.Italic),
            ForeColor = Tema.GriYazi
        });

        y += 52;
        // ÖZET PANELİ
        var pnlOzet = new Panel
        {
            Location = new Point(0, y),
            Size = new Size(550, 75),
            BackColor = Tema.PrimaryLight,
            Padding = new Padding(15, 12, 15, 12)
        };
        lblOzet = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Tema.PrimaryDark,
            TextAlign = ContentAlignment.MiddleLeft
        };
        pnlOzet.Controls.Add(lblOzet);
        icerik.Controls.Add(pnlOzet);

        y += 90;
        // OTOMATİK OLUŞTUR BUTONU
        btnOlustur = new Button
        {
            Text = "🔨 Boş Daireleri Otomatik Oluştur",
            Location = new Point(0, y),
            Size = new Size(310, 38),
            BackColor = Color.FromArgb(108, 117, 125),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnOlustur.FlatAppearance.BorderSize = 0;
        btnOlustur.Click += OtomatikOlustur;
        icerik.Controls.Add(btnOlustur);
        icerik.Controls.Add(new Label
        {
            Text = "Tanımlı yapıya göre eksik daireleri\nboş olarak oluşturur. Sonra düzenleyebilirsiniz.",
            Location = new Point(0, y + 45),
            AutoSize = true,
            Font = new Font("Segoe UI", 9f, FontStyle.Italic),
            ForeColor = Tema.GriYazi
        });

        y += 95;
        // Ayraç
        icerik.Controls.Add(new Panel { Location = new Point(0, y), Size = new Size(610, 1), BackColor = Tema.KenarRenk });

        y += 18;
        // BÖLÜM 3: FİNANS
        icerik.Controls.Add(new Label
        {
            Text = "💰 FİNANS AYARLARI",
            Location = new Point(0, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Tema.GriYazi
        });

        y += 32;
        // DAĞITIM YÖNTEMİ
        icerik.Controls.Add(new Label
        {
            Text = "Aidat Dağıtım Yöntemi:",
            Location = new Point(0, y + 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = Tema.KoyuYazi
        });
        cbDagitim = new ComboBox
        {
            Location = new Point(220, y + 3),
            Width = 230, Height = 30,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };
        cbDagitim.Items.AddRange(new[] {
            "Eşit (her daireye eşit)",
            "Brüt m² (m² ile orantılı)",
            "Net m² (net m² ile orantılı)",
            "Arsa Payı (arsa payı oranında)"
        });
        // Mevcut ayarı seç
        cbDagitim.SelectedIndex = AyarRepo.DagitimYontemi switch
        {
            "BrutM2" => 1,
            "NetM2" => 2,
            "ArsaPayi" => 3,
            _ => 0
        };
        icerik.Controls.Add(cbDagitim);

        y += 42;
        // GECİKME FAİZİ
        icerik.Controls.Add(new Label
        {
            Text = "Aylık Gecikme Faizi (%):",
            Location = new Point(0, y + 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = Tema.KoyuYazi
        });
        nFaiz = new NumericUpDown
        {
            Location = new Point(220, y + 3),
            Width = 100, Height = 30,
            Minimum = 0, Maximum = 100,
            DecimalPlaces = 2,
            Increment = 0.5M,
            Value = AyarRepo.GecikmeFaizOrani,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };
        icerik.Controls.Add(nFaiz);
        icerik.Controls.Add(new Label
        {
            Text = "(Yasal sınır %5, KMK md.20)",
            Location = new Point(330, y + 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 9f, FontStyle.Italic),
            ForeColor = Tema.GriYazi
        });

        y += 42;
        // SON ÖDEME GÜNÜ
        icerik.Controls.Add(new Label
        {
            Text = "Son Ödeme Günü:",
            Location = new Point(0, y + 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = Tema.KoyuYazi
        });
        nSonOdeme = new NumericUpDown
        {
            Location = new Point(220, y + 3),
            Width = 100, Height = 30,
            Minimum = 1, Maximum = 28,
            Value = AyarRepo.SonOdemeGunu,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };
        icerik.Controls.Add(nSonOdeme);
        icerik.Controls.Add(new Label
        {
            Text = "(ayın kaçında son ödeme)",
            Location = new Point(330, y + 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 9f, FontStyle.Italic),
            ForeColor = Tema.GriYazi
        });

        // ALT: Butonlar
        var pnlBtn = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = Tema.Arkaplan };
        var btnIptal = new Button
        {
            Text = "İptal", DialogResult = DialogResult.Cancel,
            Width = 110, Height = 42, Font = new Font("Segoe UI", 10f),
            Location = new Point(0, 15)
        };
        var btnKaydet = new Button
        {
            Text = "✓ Kaydet", Width = 140, Height = 42,
            BackColor = Tema.Primary, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnKaydet.FlatAppearance.BorderSize = 0;
        btnKaydet.Click += (_, _) => Kaydet();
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

        OzetiGuncelle();
    }

    private void OzetiGuncelle()
    {
        int toplam = (int)(nToplamKat.Value * nKatBasinaDaire.Value + nDukkan.Value);
        int kayitli = DaireRepo.Sayisi();

        if (toplam == 0)
        {
            lblOzet.Text = "   ℹ Yapı bilgisi girilmedi. Aidat hesabı kayıtlı daire sayısına göre yapılacak.\n" +
                          $"   Kayıtlı daire: {kayitli}";
            btnOlustur.Enabled = false;
        }
        else
        {
            lblOzet.Text = $"   📊 Toplam Birim: {toplam} ({nToplamKat.Value} kat × {nKatBasinaDaire.Value} daire" +
                          (nDukkan.Value > 0 ? $" + {nDukkan.Value} dükkan" : "") + ")\n" +
                          $"   Aidat {toplam}'e bölünür. Kayıtlı: {kayitli}, Eksik: {Math.Max(0, toplam - kayitli)}";
            btnOlustur.Enabled = toplam > kayitli;
        }
    }

    private void OtomatikOlustur(object? sender, EventArgs e)
    {
        int toplamKat = (int)nToplamKat.Value;
        int katBasi = (int)nKatBasinaDaire.Value;
        int dukkan = (int)nDukkan.Value;

        if (toplamKat == 0 || katBasi == 0)
        {
            MessageBox.Show("Lütfen önce kat ve daire sayılarını girin.");
            return;
        }

        var mevcutNolar = DaireRepo.Hepsi().Select(d => d.DaireNo).ToHashSet();
        int olusturulan = 0;
        int daireNo = 1;

        // Zemin kat dükkanları
        for (int i = 1; i <= dukkan; i++)
        {
            var no = $"D{i}";
            if (!mevcutNolar.Contains(no))
            {
                DaireRepo.Ekle(new Daire
                {
                    DaireNo = no,
                    Kat = 0,
                    DaireTipi = "Dükkan",
                    SahipAdSoyad = "",
                    Notlar = "Otomatik oluşturuldu"
                });
                olusturulan++;
            }
        }

        // Her kattaki daireler
        for (int kat = 1; kat <= toplamKat; kat++)
        {
            for (int i = 1; i <= katBasi; i++)
            {
                var no = daireNo.ToString();
                if (!mevcutNolar.Contains(no))
                {
                    DaireRepo.Ekle(new Daire
                    {
                        DaireNo = no,
                        Kat = kat,
                        DaireTipi = "",
                        SahipAdSoyad = "",
                        Notlar = "Otomatik oluşturuldu"
                    });
                    olusturulan++;
                }
                daireNo++;
            }
        }

        // Önce ayarları kaydet ki AidatBolmeSayisi doğru olsun
        AyarRepo.ToplamKat = toplamKat;
        AyarRepo.KatBasinaDaire = katBasi;
        AyarRepo.ZeminDukkanSayisi = dukkan;

        MessageBox.Show(
            $"✓ {olusturulan} daire otomatik oluşturuldu.\n\n" +
            $"   • {toplamKat} kat × {katBasi} daire = {toplamKat * katBasi} normal daire\n" +
            (dukkan > 0 ? $"   • {dukkan} dükkan (zemin)\n" : "") +
            $"\nDaireler sekmesinden sahip bilgilerini düzenleyebilirsiniz.",
            "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

        OzetiGuncelle();
    }

    private void Kaydet()
    {
        AyarRepo.ApartmanAdi = tAd.Text.Trim();
        AyarRepo.ToplamKat = (int)nToplamKat.Value;
        AyarRepo.KatBasinaDaire = (int)nKatBasinaDaire.Value;
        AyarRepo.ZeminDukkanSayisi = (int)nDukkan.Value;
        // Finans ayarları
        AyarRepo.DagitimYontemi = cbDagitim.SelectedIndex switch
        {
            1 => "BrutM2",
            2 => "NetM2",
            3 => "ArsaPayi",
            _ => "Esit"
        };
        AyarRepo.GecikmeFaizOrani = nFaiz.Value;
        AyarRepo.SonOdemeGunu = (int)nSonOdeme.Value;
        DialogResult = DialogResult.OK;
        Close();
    }
}
