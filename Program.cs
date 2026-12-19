using System.Text.Json;
using System.Globalization;

namespace FC27CoinMaster;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

public sealed class Player
{
    public string Name { get; set; } = "";
    public int Rating { get; set; }
    public string Nation { get; set; } = "";
    public string League { get; set; } = "";
    public string Club { get; set; } = "";
    public int Price { get; set; }
    public string Position { get; set; } = "";
}

public sealed class TaskRule
{
    public string Name { get; set; } = "";
    public int MinRating { get; set; }
    public int MinChemistry { get; set; }
    public string Nation { get; set; } = "";
    public string League { get; set; } = "";
    public string Club { get; set; } = "";
    public int MaxBudget { get; set; }
}

public sealed class MainForm : Form
{
    readonly string dataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FC27CoinMaster");
    readonly string playersPath;
    readonly string ledgerPath;
    readonly BindingSource playerSource = new();
    readonly BindingSource ledgerSource = new();
    readonly List<Player> players = new();
    readonly List<LedgerEntry> ledger = new();
    readonly DataGridView playerGrid = Grid();
    readonly DataGridView ledgerGrid = Grid();
    readonly TextBox taskName = new();
    readonly TextBox nation = new();
    readonly TextBox league = new();
    readonly TextBox club = new();
    readonly NumericUpDown minRating = Num(40, 99, 80);
    readonly NumericUpDown minChem = Num(0, 33, 0);
    readonly NumericUpDown budget = Num(0, 10000000, 50000, 1000);
    readonly TextBox resultBox = new();
    readonly Label status = new() { AutoSize = true, ForeColor = Color.LightGreen };

    public MainForm()
    {
        playersPath = Path.Combine(dataDir, "players.json");
        ledgerPath = Path.Combine(dataDir, "ledger.json");
        Directory.CreateDirectory(dataDir);
        Text = "FC 27 COIN MASTER";
        MinimumSize = new Size(1080, 720);
        Size = new Size(1280, 820);
        BackColor = Color.FromArgb(18, 22, 30);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 9F);
        LoadData();

        var header = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Color.FromArgb(28, 35, 47), Padding = new Padding(20, 12, 20, 8) };
        var title = new Label { Text = "FC 27  /  COIN MASTER", Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(18, 12) };
        var sub = new Label { Text = "Kadro planla • görev şartlarını kontrol et • coin hareketlerini takip et", ForeColor = Color.Silver, AutoSize = true, Location = new Point(21, 47) };
        header.Controls.Add(title); header.Controls.Add(sub); Controls.Add(header);

        var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(16, 7) };
        tabs.TabPages.Add(BuildSquadTab());
        tabs.TabPages.Add(BuildPlayersTab());
        tabs.TabPages.Add(BuildTasksTab());
        tabs.TabPages.Add(BuildLedgerTab());
        tabs.TabPages.Add(BuildInfoTab());
        Controls.Add(tabs); tabs.BringToFront(); header.BringToFront();
        status.Text = "Hazır • Veriler bu bilgisayarda saklanır.";
        var footer = new Panel { Dock = DockStyle.Bottom, Height = 30, BackColor = Color.FromArgb(28, 35, 47), Padding = new Padding(12, 5, 5, 5) };
        footer.Controls.Add(status); Controls.Add(footer); footer.BringToFront();
    }

    TabPage Page(string name) => new(name) { BackColor = BackColor, ForeColor = ForeColor, Padding = new Padding(12) };
    static DataGridView Grid() => new() { Dock = DockStyle.Fill, BackgroundColor = Color.FromArgb(25, 30, 40), ForeColor = Color.White, GridColor = Color.FromArgb(55, 64, 78), BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, RowHeadersVisible = false };
    static NumericUpDown Num(int min, int max, int value, int increment = 1) => new() { Minimum = min, Maximum = max, Value = value, Increment = increment, Width = 110 };
    Label L(string text, int x, int y) => new() { Text = text, Location = new Point(x, y), AutoSize = true, ForeColor = Color.Gainsboro };
    Button B(string text, int x, int y, Action action, int width = 150) { var b = new Button { Text = text, Location = new Point(x, y), Width = width, Height = 34, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(48, 100, 82), ForeColor = Color.White }; b.Click += (_, _) => action(); return b; }
    TextBox T(int x, int y, int width = 150) => new() { Location = new Point(x, y), Width = width, BackColor = Color.FromArgb(34, 40, 52), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

    TabPage BuildSquadTab()
    {
        var p = Page("Kadro Asistanı");
        p.Controls.Add(L("Görev / SBC adı", 22, 24)); taskName.SetBounds(22, 47, 250, 28); Style(taskName); p.Controls.Add(taskName);
        p.Controls.Add(L("Min. reyting", 295, 24)); minRating.Location = new Point(295, 47); p.Controls.Add(minRating);
        p.Controls.Add(L("Min. kimya", 425, 24)); minChem.Location = new Point(425, 47); p.Controls.Add(minChem);
        p.Controls.Add(L("Bütçe (coin)", 555, 24)); budget.Location = new Point(555, 47); p.Controls.Add(budget);
        p.Controls.Add(L("Ülke (opsiyonel)", 22, 91)); nation.SetBounds(22, 114, 180, 28); Style(nation); p.Controls.Add(nation);
        p.Controls.Add(L("Lig (opsiyonel)", 220, 91)); league.SetBounds(220, 114, 180, 28); Style(league); p.Controls.Add(league);
        p.Controls.Add(L("Kulüp (opsiyonel)", 418, 91)); club.SetBounds(418, 114, 180, 28); Style(club); p.Controls.Add(club);
        p.Controls.Add(B("En ucuz kadroyu bul", 620, 108, BuildSquad, 190));
        resultBox.SetBounds(22, 165, 900, 390); resultBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; resultBox.Multiline = true; resultBox.ScrollBars = ScrollBars.Vertical; resultBox.ReadOnly = true; Style(resultBox); p.Controls.Add(resultBox);
        p.Controls.Add(new Label { Text = "Not: Kadro önerisi, eklediğin oyuncu havuzuna göre hesaplanır. Kimya hesabı şimdilik yaklaşık/ön değerlendirmedir.", Location = new Point(22, 570), AutoSize = true, ForeColor = Color.Khaki });
        return p;
    }

    TabPage BuildPlayersTab()
    {
        var p = Page("Oyuncu Havuzu");
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, FlowDirection = FlowDirection.LeftToRight };
        bar.Controls.Add(B("Oyuncu ekle", 0, 0, AddPlayer));
        bar.Controls.Add(B("Seçileni sil", 0, 0, RemovePlayer));
        bar.Controls.Add(B("CSV içe aktar", 0, 0, ImportCsv, 145));
        bar.Controls.Add(B("Örnek veri ekle", 0, 0, AddSamples, 145));
        p.Controls.Add(playerGrid); p.Controls.Add(bar); playerGrid.DataSource = playerSource; RefreshPlayers();
        return p;
    }

    TabPage BuildTasksTab()
    {
        var p = Page("Görev Takibi");
        var info = new Label { Dock = DockStyle.Top, Height = 100, Text = "Görev metnini oyun içinden buraya aktarabilir veya şartları Kadro Asistanı sekmesinde girebilirsin. Bu sürüm görevleri senin yerine oyunda tamamlamaz; şartları analiz eder ve kadro önerir.", ForeColor = Color.Gainsboro };
        p.Controls.Add(info);
        p.Controls.Add(B("Kadro Asistanı sekmesine git", 20, 130, () => ((TabControl)Controls.OfType<TabControl>().First()).SelectedIndex = 0, 230));
        return p;
    }

    TabPage BuildLedgerTab()
    {
        var p = Page("Coin Defteri");
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48 };
        bar.Controls.Add(B("Coin girişi ekle", 0, 0, () => AddLedger(true)));
        bar.Controls.Add(B("Coin harcaması ekle", 0, 0, () => AddLedger(false)));
        p.Controls.Add(ledgerGrid); p.Controls.Add(bar); ledgerGrid.DataSource = ledgerSource; RefreshLedger();
        return p;
    }

    TabPage BuildInfoTab()
    {
        var p = Page("Hakkında");
        p.Controls.Add(new Label { Dock = DockStyle.Top, Height = 180, Text = "FC 27 COIN MASTER — ilk geliştirme sürümü\r\n\r\n• Kadro şartı ve bütçe analizi\r\n• Oyuncu havuzu ve CSV içe aktarma\r\n• Coin giriş/çıkış defteri\r\n\r\nPiyasa fiyatları EA'nın resmi verisi olarak alınmaz. Fiyatları kullanıcı girer veya CSV ile aktarır. Oyuna müdahale, otomatik alım-satım ya da coin üretme özelliği yoktur.", ForeColor = Color.Gainsboro });
        return p;
    }

    void BuildSquad()
    {
        var pool = players.Where(x => x.Price >= 0).ToList();
        if (pool.Count < 11) { MessageBox.Show("Önce Oyuncu Havuzu sekmesine en az 11 oyuncu ekle veya CSV içe aktar.", "Oyuncu verisi eksik"); return; }
        var selected = new List<Player>();
        var remaining = pool.OrderBy(x => x.Price).ThenByDescending(x => x.Rating).ToList();
        // Greedy low-cost selection with rating floor; replace weakest choices if rating target is not met.
        foreach (var pl in remaining)
        {
            if (selected.Count == 11) break;
            selected.Add(pl);
        }
        while (selected.Average(x => x.Rating) < (double)minRating.Value && selected.Count == 11)
        {
            var chosen = pool.Except(selected).OrderByDescending(x => x.Rating).ThenBy(x => x.Price).FirstOrDefault();
            var replace = selected.OrderBy(x => x.Rating - (x.Price / 100000.0)).FirstOrDefault();
            if (chosen == null || replace == null || chosen.Rating <= replace.Rating) break;
            selected.Remove(replace); selected.Add(chosen);
        }
        var cost = selected.Sum(x => x.Price);
        var avg = selected.Average(x => x.Rating);
        var rules = new List<string>();
        if (avg < (double)minRating.Value) rules.Add("Ortalama reyting şartı karşılanmıyor.");
        if (cost > (int)budget.Value) rules.Add("Bütçe aşılıyor.");
        if (!string.IsNullOrWhiteSpace(nation.Text) && selected.Count(x => Eq(x.Nation, nation.Text)) < 1) rules.Add("Girilen ülke oyuncusu bulunamadı.");
        if (!string.IsNullOrWhiteSpace(league.Text) && selected.Count(x => Eq(x.League, league.Text)) < 1) rules.Add("Girilen lig oyuncusu bulunamadı.");
        if (!string.IsNullOrWhiteSpace(club.Text) && selected.Count(x => Eq(x.Club, club.Text)) < 1) rules.Add("Girilen kulüp oyuncusu bulunamadı.");
        resultBox.Text = $"GÖREV: {taskName.Text}\r\nOyuncu: 11\r\nToplam maliyet: {cost:N0} coin\r\nOrtalama reyting: {avg:F1}\r\nKimya: Bu sürümde hesaplanmıyor (girilen min. {minChem.Value})\r\n\r\nKADRO ÖNERİSİ\r\n" +
            string.Join("\r\n", selected.OrderByDescending(x => x.Rating).Select((x, i) => $"{i + 1,2}. {x.Name} | {x.Position} | {x.Rating} | {x.Nation} | {x.League} | {x.Club} | {x.Price:N0}")) +
            "\r\n\r\nKONTROL\r\n" + (rules.Count == 0 ? "Temel reyting/bütçe kontrolleri geçti. Kimya ve detaylı görev koşulları ayrıca doğrulanmalı." : string.Join("\r\n", rules));
        status.Text = "Kadro analizi tamamlandı.";
    }

    void AddPlayer()
    {
        using var f = new PlayerDialog();
        if (f.ShowDialog(this) == DialogResult.OK) { players.Add(f.Result); SavePlayers(); RefreshPlayers(); }
    }
    void RemovePlayer()
    {
        if (playerGrid.CurrentRow?.DataBoundItem is Player pl) { players.Remove(pl); SavePlayers(); RefreshPlayers(); }
    }
    void AddSamples()
    {
        if (players.Count > 0 && MessageBox.Show("Örnek oyuncular mevcut havuza eklensin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        players.AddRange(new[] {
            new Player{Name="Örnek Oyuncu 1",Rating=84,Nation="Türkiye",League="Süper Lig",Club="Örnek FK",Position="ST",Price=1200},
            new Player{Name="Örnek Oyuncu 2",Rating=82,Nation="Türkiye",League="Süper Lig",Club="Örnek FK",Position="CM",Price=900},
            new Player{Name="Örnek Oyuncu 3",Rating=80,Nation="Türkiye",League="Süper Lig",Club="Örnek FK",Position="CB",Price=700}
        });
        SavePlayers(); RefreshPlayers(); MessageBox.Show("3 örnek kayıt eklendi. Gerçek oyuncu değildir; CSV ile kendi verini aktar.");
    }
    void ImportCsv()
    {
        using var d = new OpenFileDialog { Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*" };
        if (d.ShowDialog() != DialogResult.OK) return;
        try {
            var lines = File.ReadAllLines(d.FileName);
            foreach (var line in lines.Skip(1)) {
                var c = line.Split(',');
                if (c.Length < 7 || !int.TryParse(c[1], out var r) || !int.TryParse(c[6], out var price)) continue;
                players.Add(new Player { Name=c[0].Trim(), Rating=r, Nation=c[2].Trim(), League=c[3].Trim(), Club=c[4].Trim(), Position=c[5].Trim(), Price=price });
            }
            SavePlayers(); RefreshPlayers(); status.Text = "CSV içe aktarıldı.";
        } catch (Exception ex) { MessageBox.Show("CSV okunamadı: " + ex.Message); }
    }
    void AddLedger(bool income)
    {
        var desc = Prompt("Açıklama:", income ? "Görev ödülü" : "Oyuncu alımı"); if (desc == null) return;
        var amountText = Prompt("Coin miktarı:", "1000"); if (!int.TryParse(amountText, out var amount) || amount <= 0) return;
        ledger.Add(new LedgerEntry { Date=DateTime.Now.ToString("yyyy-MM-dd HH:mm"), Description=desc, Type=income ? "Giriş" : "Harcama", Amount=amount });
        SaveLedger(); RefreshLedger();
    }
    static string? Prompt(string label, string initial)
    {
        using var f = new Form { Width=360, Height=160, Text=label, StartPosition=FormStartPosition.CenterParent, FormBorderStyle=FormBorderStyle.FixedDialog };
        var t = new TextBox { Left=15, Top=15, Width=310, Text=initial }; var b = new Button { Text="Tamam", Left=235, Top=55, Width=90, DialogResult=DialogResult.OK };
        f.Controls.Add(t); f.Controls.Add(b); f.AcceptButton=b; return f.ShowDialog()==DialogResult.OK ? t.Text : null;
    }
    void RefreshPlayers() { playerSource.DataSource = null; playerSource.DataSource = players.ToList(); }
    void RefreshLedger() { ledgerSource.DataSource = null; ledgerSource.DataSource = ledger.ToList(); }
    void LoadData()
    {
        try { if (File.Exists(playersPath)) players.AddRange(JsonSerializer.Deserialize<List<Player>>(File.ReadAllText(playersPath)) ?? new()); } catch { }
        try { if (File.Exists(ledgerPath)) ledger.AddRange(JsonSerializer.Deserialize<List<LedgerEntry>>(File.ReadAllText(ledgerPath)) ?? new()); } catch { }
    }
    void SavePlayers() => File.WriteAllText(playersPath, JsonSerializer.Serialize(players, new JsonSerializerOptions { WriteIndented=true }));
    void SaveLedger() => File.WriteAllText(ledgerPath, JsonSerializer.Serialize(ledger, new JsonSerializerOptions { WriteIndented=true }));
    static bool Eq(string a, string b) => string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
    static void Style(TextBox t) { t.BackColor=Color.FromArgb(34,40,52); t.ForeColor=Color.White; t.BorderStyle=BorderStyle.FixedSingle; }
}

public sealed class LedgerEntry { public string Date { get; set; } = ""; public string Description { get; set; } = ""; public string Type { get; set; } = ""; public int Amount { get; set; } }

public sealed class PlayerDialog : Form
{
    readonly TextBox[] fields = Enumerable.Range(0, 6).Select(_ => new TextBox()).ToArray();
    readonly NumericUpDown rating = new() { Minimum=1, Maximum=99, Value=75, Width=180 };
    readonly NumericUpDown price = new() { Minimum=0, Maximum=10000000, Value=1000, Increment=100, Width=180 };
    public Player Result { get; private set; } = new();
    public PlayerDialog()
    {
        Text="Oyuncu ekle"; Width=420; Height=420; StartPosition=FormStartPosition.CenterParent; BackColor=Color.FromArgb(18,22,30); ForeColor=Color.White;
        var labels = new[]{"Oyuncu adı","Ülke","Lig","Kulüp","Pozisyon"};
        for(int i=0;i<labels.Length;i++){ Controls.Add(new Label{Text=labels[i],Left=20,Top=20+i*48,Width=110}); fields[i].SetBounds(140,18+i*48,220,25); Controls.Add(fields[i]); fields[i].BackColor=Color.FromArgb(34,40,52); fields[i].ForeColor=Color.White; }
        Controls.Add(new Label{Text="Reyting",Left=20,Top=260,Width=110}); rating.SetBounds(140,258,180,25); Controls.Add(rating);
        Controls.Add(new Label{Text="Fiyat (coin)",Left=20,Top=300,Width=110}); price.SetBounds(140,298,180,25); Controls.Add(price);
        var ok=new Button{Text="Kaydet",Left=260,Top=340,Width=100,DialogResult=DialogResult.OK}; Controls.Add(ok); AcceptButton=ok;
        ok.Click += (_,_) => Result=new Player{Name=fields[0].Text,Nation=fields[1].Text,League=fields[2].Text,Club=fields[3].Text,Position=fields[4].Text,Rating=(int)rating.Value,Price=(int)price.Value};
    }
}
