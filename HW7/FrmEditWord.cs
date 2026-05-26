using System;
using System.Windows.Forms;

namespace HW7
{
    public partial class FrmEditWord : Form
    {
        public WordItem Word { get; set; } = null;

        public FrmEditWord(WordItem word)
        {
            InitializeComponent();
            this.Word = word;
            txtWord.Text = word.Word;
            txtPhonogram.Text = word.Phonogram;
            txtSoundPath.Text = word.SoundPath;
            txtExplain.Text = word.Explain;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Word.Word = txtWord.Text;
            Word.Phonogram = txtPhonogram.Text;
            Word.SoundPath = txtSoundPath.Text;
            Word.Explain = txtExplain.Text;
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }
    }
}
