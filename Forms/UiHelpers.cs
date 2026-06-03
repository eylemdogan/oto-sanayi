using System.Drawing;
using System.Windows.Forms;

namespace vrCar.Forms
{
    /// <summary>Ortak UI yardımcıları: renkli butonlar ve tablo stili.</summary>
    public static class UiHelpers
    {
        // Renk paleti
        public static readonly Color Accent = Color.FromArgb(37, 99, 235);   // mavi (birincil)
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);   // kırmızı (sil/iptal)
        public static readonly Color TextDark = Color.FromArgb(31, 41, 55);
        public static readonly Color BorderGray = Color.FromArgb(209, 213, 219);
        public static readonly Color HeaderBg = Color.FromArgb(37, 99, 235);
        public static readonly Color AltRow = Color.FromArgb(247, 249, 252);
        public static readonly Color SelectionBg = Color.FromArgb(219, 234, 254);
        public static readonly Color PanelBg = Color.White;

        public static readonly Font BaseFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);

        private static Button BaseButton(string text)
        {
            var b = new Button
            {
                Text = text,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                AutoEllipsis = false,
                MinimumSize = new Size(96, 36),
                Margin = new Padding(5),
                Padding = new Padding(16, 7, 16, 7),
                FlatStyle = FlatStyle.Flat,
                Font = BaseFont,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        /// <summary>Birincil eylem (mavi): Ekle, Kaydet, Öde, Rezervasyon Yap.</summary>
        public static Button PrimaryButton(string text)
        {
            var b = BaseButton(text);
            b.BackColor = Accent;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            return b;
        }

        /// <summary>İkincil eylem (beyaz, çerçeveli): Güncelle, Yenile, İptal, Hesapla.</summary>
        public static Button SecondaryButton(string text)
        {
            var b = BaseButton(text);
            b.BackColor = Color.White;
            b.ForeColor = TextDark;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = BorderGray;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            return b;
        }

        /// <summary>Yıkıcı eylem (kırmızı): Sil, Rezervasyon İptal.</summary>
        public static Button DangerButton(string text)
        {
            var b = BaseButton(text);
            b.BackColor = Danger;
            b.ForeColor = Color.White;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            return b;
        }

        /// <summary>DataGridView için temiz, okunaklı stil uygular.</summary>
        public static void StyleGrid(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(229, 231, 235);
            g.RowHeadersVisible = false;
            g.AllowUserToResizeRows = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeight = 40;
            g.ColumnHeadersDefaultCellStyle.BackColor = HeaderBg;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            g.DefaultCellStyle.Font = BaseFont;
            g.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            g.DefaultCellStyle.SelectionBackColor = SelectionBg;
            g.DefaultCellStyle.SelectionForeColor = TextDark;
            g.AlternatingRowsDefaultCellStyle.BackColor = AltRow;
            g.RowTemplate.Height = 32;
        }

        /// <summary>Üst araç çubuğu / form paneli için ince alt çizgili beyaz panel.</summary>
        public static void StyleToolbar(Control panel)
        {
            panel.BackColor = PanelBg;
        }
    }
}
