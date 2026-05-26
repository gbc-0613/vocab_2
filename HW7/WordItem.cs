using System;
using System.Linq;

namespace HW7
{
    public class WordItem
    {
        public string Word { get; set; }
        public string Phonogram { get; set; }
        public string SoundPath { get; set; }
        public string Explain { get; set; }

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="str">單行的單字資料</param>
        public WordItem(string str)
        {
            string[] strLists = str.Split('\t');
            if (strLists.Length >= 3)
            {
                Word = strLists[0];
                Phonogram = strLists[1];
                SoundPath = strLists[2];
                Explain = string.Join(Environment.NewLine, strLists.Skip(3));
            }
        }

        /// <summary>
        /// 將 WordItem 物件轉換為字串，格式為 "Word\tPhonogram\tSoundPath\tExplain"
        /// </summary>
        /// <returns>字串，格式為 "Word\tPhonogram\tSoundPath\tExplain"</returns>
        public string ToLineString()
        {
            string strExplain = (Explain ?? string.Empty).Replace(Environment.NewLine, "\t");
            return $"{Word}\t{Phonogram}\t{SoundPath}\t{strExplain}";
        }

        /// <summary>
        /// 覆寫 ToString() 可將物件自動轉換為字串
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return Word;
        }
    }
}
