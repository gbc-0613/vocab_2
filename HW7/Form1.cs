using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace HW7
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// 單字清單
        /// </summary>
        WordCollection _WordList = new WordCollection();

        /// <summary>
        /// Windows Media Player 播放器
        /// </summary>
        dynamic wmp = null;

        string strWordFile = "WordCards.txt";

        /// <summary>
        /// 是否自動播放
        /// </summary>
        bool isPlay = false;

        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 顯示單字
        /// </summary>
        /// <param name="word">單字物件</param>
        private void ShowWord(WordItem word)
        {
            txtWord.Text = word.Word;
            txtPhonogram.Text = word.Phonogram;
            txtExplain.Text = word.Explain;
        }

        /// <summary>
        /// 將單字加入到播放清單
        /// </summary>
        private void UpdateWordList()
        {
            lstWordList.BeginUpdate();
            lstWordList.Items.Clear();
            foreach (WordItem item in this._WordList)
            {
                lstWordList.Items.Add(item);
            }
            lstWordList.EndUpdate();
        }

        private void frmWordCards_Load(object sender, EventArgs e)
        {
            string[] lines;
            strWordFile = Path.Combine(Application.StartupPath, "WordCards.txt");

            if (File.Exists(strWordFile))
            {
                lines = File.ReadAllLines(strWordFile, Encoding.UTF8);
            }
            else
            {
                MessageBox.Show($"找不到單字檔\n{strWordFile}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            try
            {
                Type playerType = Type.GetTypeFromProgID("WMPlayer.OCX");
                if (playerType != null)
                    wmp = Activator.CreateInstance(playerType);
            }
            catch
            {
                wmp = null;
            }

            string logoPath = Path.Combine(Application.StartupPath, "WordCards_Logo.png");
            if (File.Exists(logoPath))
                picLogo.Image = Image.FromFile(logoPath);

            this._WordList.LoadFromStringArray(lines);
            if (this._WordList.Count > 0)
            {
                UpdateWordList();
                lstWordList.SelectedIndex = 0;
                this.ShowWord(_WordList[0]);
                tsslMessage.Text = $"單字數量：{_WordList.Count}";
            }
        }

        /// <summary>
        /// 播放單字音檔
        /// </summary>
        /// <param name="word">單字物件</param>
        public void PlayWord(WordItem word)
        {
            string soundPath = Path.Combine(Application.StartupPath, word.SoundPath ?? string.Empty);

            if (File.Exists(soundPath))
            {
                if (wmp == null)
                {
                    tsslMessage.Text = "找不到 Windows Media Player 播放器";
                    return;
                }

                wmp.URL = soundPath;
                wmp.settings.autoStart = false;
                wmp.settings.mute = false;
                wmp.controls.play();
            }
            else
                tsslMessage.Text = $"找無 {word.SoundPath} 音效檔";
        }

        /// <summary>
        /// 播放目前選取的單字
        /// </summary>
        private void PlaySelectedWord()
        {
            if (lstWordList.SelectedItem != null)
            {
                int idx = lstWordList.SelectedIndex;
                ShowWord(_WordList[idx]);
                PlayWord(_WordList[idx]);
            }
        }

        private void lstWordList_Click(object sender, EventArgs e)
        {
            if (isPlay == true)
                btnAutoPlay.PerformClick();

            if (lstWordList.SelectedItem != null)
                if (lstWordList.SelectedItem.ToString().Length != 0)
                {
                    PlaySelectedWord();
                }
        }

        /// <summary>
        /// 將單字清單的選項移到下一個
        /// </summary>
        private void NextWordList()
        {
            if (lstWordList.Items.Count == 0)
                return;

            lstWordList.Focus();
            if (lstWordList.SelectedIndex + 1 >= lstWordList.Items.Count)
                lstWordList.SelectedIndex = 0;
            else
                lstWordList.SelectedIndex++;

            int itemHeight = lstWordList.GetItemHeight(0);
            if (itemHeight <= 0)
                return;

            int lstRows = lstWordList.Height / itemHeight;
            if (lstRows > 0 && lstWordList.SelectedIndex >= lstRows / 2)
                lstWordList.TopIndex = Math.Max(0, lstWordList.SelectedIndex - lstRows / 2);
        }

        private void timPlayer_Tick(object sender, EventArgs e)
        {
            NextWordList();
            PlaySelectedWord();
        }

        private void btnAutoPlay_Click(object sender, EventArgs e)
        {
            lstWordList.Focus();
            if (isPlay == false)
            {
                btnAutoPlay.Text = "Stop";
                isPlay = true;
                PlaySelectedWord();
                timPlayer.Start();
            }
            else
            {
                btnAutoPlay.Text = "Play";
                isPlay = false;
                timPlayer.Stop();
            }
        }

        private void frmWordCards_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (isPlay == true)
                return;

            switch (e.KeyChar)
            {
                case (char)Keys.Return:
                    NextWordList();
                    PlaySelectedWord();
                    e.Handled = true;
                    break;
                case (char)Keys.Space:
                    if (lstWordList.SelectedIndex >= 0)
                    {
                        PlaySelectedWord();
                    }
                    e.Handled = true;
                    break;
            }
        }

        private void lstWordList_DoubleClick(object sender, EventArgs e)
        {
            lstWordList.Focus();

            int idx = lstWordList.SelectedIndex;
            if (idx < 0)
                return;

            FrmEditWord edit = new FrmEditWord(_WordList[idx]);
            DialogResult result = edit.ShowDialog(this);
            if (result == DialogResult.Yes)
            {
                UpdateWordList();
                lstWordList.SelectedIndex = idx;
                PlaySelectedWord();
                _WordList.SaveToFile(strWordFile);
                tsslMessage.Text = $"單字已儲存：{_WordList[idx].Word}";
            }
        }
    }
}
