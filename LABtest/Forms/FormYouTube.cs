using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LABtest.Forms
{
    public partial class FormYouTube : Form
    {
        public FormYouTube()
        {
            InitializeComponent();

            axWindowsMediaPlayer1.URL = @"D:\LABitem\video\260121_画面遷移テスト.mp4";
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }



    }

}
