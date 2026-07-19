using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OpenUTAU_Helper
{
    public partial class Form1 : Form
    {
        int _Duration = 0;
        int _Position = 0;
        string _Tone = "";
        string _p1 = "";
        string _p2 = "\n  curves: []\r\nwave_parts: []";

        string GetTone()
        {
            int baseTone = 12*(int.Parse(cbLevel.SelectedItem.ToString()) + 1);
            int toneOffset = cbTone.SelectedIndex;
            _Tone = (baseTone + toneOffset).ToString();
            return _Tone;
        }
        string GetNote(string text)
        {
            string example = File.ReadAllText("note.txt");
            if (text == ",")
            {
                _Position += _Duration/3;
                return "";
            }
            else 
            if(text == ".")
            {
                _Position += _Duration/2;
                return "";
            }

            example = example.Replace("{1}", _Position.ToString());
            example = example.Replace("{2}", _Duration.ToString());
            example = example.Replace("{3}", GetTone());
            example = example.Replace("{4}", text);
            _Position += _Duration;
            return example;
        }
        public Form1()
        {
            InitializeComponent();
            _Duration = int.Parse(txtDuration.Text);
            _Position = _Duration < 1000 ? _Duration : 1500;
            cbTone.Items.AddRange(new object[] { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" });
            cbLevel.Items.AddRange(new object[] {"1", "2", "3", "4", "5", "6", "7", "8", "9"});
            cbTone.SelectedIndex = 0;
            cbLevel.SelectedIndex = 3;
            _p1 = File.ReadAllText("beforenotes.txt");
            _p2 = File.ReadAllText("afternotes.txt");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Position = 0;
            string data = _p1;
            string file = "output.ustx";
            string[] lyrics = rtLyric.Text.Split(' ');

            foreach (var lyric in lyrics)
            {
                data += "\r\n" + GetNote(lyric);
            }
            data += "\r\n" + _p2;
            File.WriteAllText(file,data);

            Process.Start(file);
        }
    }
}
