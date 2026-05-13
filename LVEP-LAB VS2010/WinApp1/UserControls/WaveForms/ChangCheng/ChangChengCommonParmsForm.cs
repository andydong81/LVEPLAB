using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace LFILAB
{
    public partial class ChangChengCommonParmsForm : Form
    {
        public ChangChengCommonParmsForm(MainForm mf)
        {
            InitializeComponent();

            this.MdiParent = mf;
            LoadBenz();
        }

        public double GetUn()
        {
            return Convert.ToDouble(nudUn.Value);
        }
        public double GetUb()
        {
            return Convert.ToDouble(nudUb.Value);
        }
        public double GetUbmin()
        {
            return Convert.ToDouble( nudUbmin.Value );
        }
        public double GetUbmax()
        {
            return Convert.ToDouble(nudUbmax.Value);
        }
        public double GetTmin()
        {
            return Convert.ToDouble(nudTmin.Value);
        }
        public double GetTmax()
        {
            return Convert.ToDouble(nudTmax.Value);
        }
        public double GetTrt()
        {
            return Convert.ToDouble(nudTrt.Value);
        }
        public void GetTorlarenceFreq(ref double low, ref double high)
        {
            string text = tbFreq.Text;
            text = Utils.TrimStart(text, "±");
            text = Utils.TrimEnd(text, "%");
            low = -Convert.ToDouble(text);
            high = Convert.ToDouble(text);
        }
        public void GetTorlarnceTmpr(ref double low, ref double high)
        {
            string text = tbTmpr.Text;
            text = Utils.TrimStart(text, "±");
            text = Utils.TrimEnd(text, "°C");
            low = -Convert.ToDouble(text);
            high = Convert.ToDouble(text);
        }
        public void GetTorlaranceHumidity( ref double low, ref double high)
        {
            string text = tbHumidity.Text;
            text = Utils.TrimStart(text, "±");
            text = Utils.TrimEnd(text, "%");
            low = -Convert.ToDouble(text);
            high = Convert.ToDouble(text);
        }
        public void GetTorlaranceTime(ref double low, ref double high)
        {
            string text = tbTime.Text;
            string[] strs = text.Split('～');
            string text1 = Utils.TrimEnd(strs[0], "%");
            string text2 = Utils.TrimEnd(strs[1], "%");
            low = Convert.ToDouble(text1);
            high = Convert.ToDouble(text2);
        }
        public void GetTorlaranceVoltage( ref double low, ref double high)
        {
            string text = tbVoltage.Text;
            text = Utils.TrimStart(text, "±");
            text = Utils.TrimEnd(text, "%");
            low = -Convert.ToDouble(text);
            high = Convert.ToDouble(text);
        }
        public void GetTorlaranceCurrent( ref double low, ref double high)
        {
            string text = tbCurrent.Text;
            text = Utils.TrimStart(text, "±");
            text = Utils.TrimEnd(text, "%");
            low = -Convert.ToDouble(text);
            high = Convert.ToDouble(text);
        }

        public string GetBenzCommonParmsFileName()
        {
            return MainForm.strStandardTestBaseDir + "\\" + MainForm.strBenzTestStandardName
                              + "\\" + MainForm.strBenzCommonParmsName + MainForm.strBenzCommonParmsSuffix;
        }

        public void Save()
        {
            string fileName = GetBenzCommonParmsFileName();
            StreamWriter sw = new StreamWriter(fileName, false, Encoding.Unicode);
            sw.WriteLine("UN=" + nudUn.Value.ToString());
            sw.WriteLine("UB=" + nudUb.Value.ToString());
            sw.WriteLine("UBmin=" + nudUbmin.Value.ToString());
            sw.WriteLine("UBmax=" + nudUbmax.Value.ToString());
            sw.WriteLine("Tmax=" + nudTmax.Value.ToString());
            sw.WriteLine("Tmin=" + nudTmin.Value.ToString());
            sw.WriteLine("Trt=" + nudTrt.Value.ToString());
            sw.WriteLine("Freq=" + tbFreq.Text);
            sw.WriteLine("Tempr=" + tbTmpr.Text);
            sw.WriteLine("Humidity=" + tbHumidity.Text);
            sw.WriteLine("Time=" + tbTime.Text);
            sw.WriteLine("Voltage=" + tbVoltage.Text);
            sw.WriteLine("Current=" + tbCurrent.Text);
            sw.Close();
        }

        public void LoadBenz()
        {
            string fileName = GetBenzCommonParmsFileName();
            if (!File.Exists(fileName))
                return;

            StreamReader sr = new StreamReader(fileName);
            string text = sr.ReadLine();
            while (text != null)
            {
                string[] strs = text.Split('=');
                switch (strs[0])
                {
                    case "UN":
                        nudUn.Value = Convert.ToDecimal(strs[1]);
                        break;
                    case "UB":
                        nudUb.Value = Convert.ToDecimal(strs[1]);
                        break;
                    case "UBmin":
                        nudUbmin.Value = Convert.ToDecimal(strs[1]);
                        break;
                    case "UBmax":
                        nudUbmax.Value = Convert.ToDecimal(strs[1]);
                        break;
                    case "Tmax":
                        nudTmax.Value = Convert.ToDecimal(strs[1]);
                        break;
                    case "Tmin":
                        nudTmin.Value = Convert.ToDecimal(strs[1]);
                        break;
                    case "Trt":
                        nudTrt.Value = Convert.ToDecimal(strs[1]);
                        break;
                    case "Freq":
                        tbFreq.Text = strs[1];
                        break;
                    case "Tempr":
                        tbTmpr.Text = strs[1];
                        break;
                    case "Humidity":
                        tbHumidity.Text = strs[1];
                        break;
                    case "Time":
                        tbTime.Text = strs[1];
                        break;
                    case "Voltage":
                        tbVoltage.Text = strs[1];
                        break;
                    case "Current":
                        tbCurrent.Text = strs[1];
                        break;
                    default:
                        break;
                }
                text = sr.ReadLine();
            }
            sr.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }
    }
}
