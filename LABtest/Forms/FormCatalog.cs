using Microsoft.Web.WebView2.WinForms;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LABtest.Forms
{
    public partial class FormCatalog : Form
    {
        public FormCatalog()
        {
            InitializeComponent();
            LoadCatalog();
        }

        // カタログ読み込み
        private void LoadCatalog()
        {
            string baseDir = @"D:\LABitem\Catalog";

            if (!Directory.Exists(baseDir)) return;

            foreach (var imgPath in Directory.GetFiles(baseDir, "*.png"))
            {
                string pdfPath = Path.ChangeExtension(imgPath, ".pdf");
                if (!File.Exists(pdfPath)) continue;

                PictureBox pb = new PictureBox
                {
                    Image = Image.FromFile(imgPath),
                    Size = new Size(120, 160),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BorderStyle = BorderStyle.FixedSingle,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(10),
                    Tag = pdfPath
                };

                pb.Click += PictureBox_Click;
                flowLayoutPanel1.Controls.Add(pb);
            }
        }

        // 画像クリック → PDF表示
        private async void PictureBox_Click(object sender, EventArgs e)
        {
            var pb = sender as PictureBox;
            if (pb?.Tag == null) return;

            await webViewPdf.EnsureCoreWebView2Async();
            webViewPdf.Source = new Uri(pb.Tag.ToString());
        }

        private void FormCatalog_Load(object sender, EventArgs e)
        {

        }
    }
}
