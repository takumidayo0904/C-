using Microsoft.Web.WebView2.WinForms;
using System;
using System.Windows.Forms;

namespace LABtest.Forms
{
    public partial class FormProduct : Form
    {
        public FormProduct()
        {
            InitializeComponent();
        }

        private async void FormProduct_Load(object sender, EventArgs e)
        {
            // WebView2 初期化
            await webView21.EnsureCoreWebView2Async();

            // 表示したいホームページ
            webView21.Source = new Uri("https://asp05.hotbiz.jp/~hbu0913/schedule.cgi?mode=YoteiIchiran&UID=hbu0913:13&GID=hbu0913:46&date=20230524");
        }
    }
}
