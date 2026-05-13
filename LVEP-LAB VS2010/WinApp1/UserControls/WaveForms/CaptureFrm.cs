using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NationalInstruments.VisaNS;
using NationalInstruments.NI4882;
using System.Threading;
using System.IO;
using DriverIf;


namespace LFILAB
{
    public partial class CaptureFrm : Form
    {
        MonitorIf m_monIf;
        MainForm m_mf;
        TreeView m_tv;

        public CaptureFrm(MonitorIf monIf, MainForm mf, TreeView tv)
        {
            InitializeComponent();

            m_monIf = monIf;
            m_mf = mf;
            m_tv = tv;
        }

        public CaptureFrm(MonitorIf monIf, MainForm mf, TreeView tv, double timebaseScale, double timebasePosition,
                                                                      double verticalScale, double verticalPosition)
        {
            InitializeComponent();

            m_monIf = monIf;
            m_mf = mf;
            m_tv = tv;

            tbTimebaseScale.Text = timebaseScale.ToString();
            tbTimebasePostion.Text = timebasePosition.ToString();
            tbVerticalScale.Text = verticalScale.ToString();
            tbVerticalPostion.Text = verticalPosition.ToString();
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PNG|*.png";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                byte[] data = null;

                if (m_monIf.GetMyName().StartsWith("RTO"))
                {
                    m_monIf.Write("SYST:DISP:UPD ON");
                    m_monIf.Write("HCOP:DEST 'MMEM'");
                    m_monIf.Write("HCOP:DEV:INV ON");  // !!
                    m_monIf.Write("HCOP:DEV:LANG PNG");
                    m_monIf.Write("MMEM:NAME 'C:\\Temp\\Print.png'");
                    m_monIf.Write("HCOP:IMMediate");
                    while (true)
                    {
                        System.Threading.Thread.Sleep(1000);
                        m_monIf.Write("*OPC?");
                        string strResult = m_monIf.Read("");
                        if (strResult.StartsWith("1"))
                            break;
                    }

                    m_monIf.Write("MMEM:DATA? 'C:\\Temp\\Print.png'");
                    data = m_monIf.ReadByteArray();
                }
                else if (m_monIf.GetMyName().StartsWith("RTM"))
                {
                    //monIf.Write( "MMEM:CDIR \"/USB_FRONT\"" );
                    //monIf.Write( "MMEM:MDIR \"/USB_FRONT/PIX\"" );
                    //monIf.Write( "MMEM:CDIR \"/USB_FRONT/PIX/\"");

                    //monIf.Write("SYST:DISP:UPD ON");
                    m_monIf.Write("HCOP:LANG PNG");
                    m_monIf.Write("HCOP:DEST \"MMEM\"");
                    m_monIf.Write("HCOP:COL:SCH INV");
                    m_monIf.Write("MMEM:CAT? \"*.PNG\"");
                    string result = m_monIf.Read("");
                    if (result.Contains("ABCDE.PNG"))
                    {
                        m_monIf.Write("MMEM:DEL \"ABCDE.PNG\"");
                    }
                    m_monIf.Write("MMEM:NAME \"ABCDE\"");
                    m_monIf.Write("HCOP:IMM");

                    while (true)
                    {
                        System.Threading.Thread.Sleep(1000);
                        m_monIf.Write("*OPC?");
                        string strResult = m_monIf.Read("");
                        if (strResult.StartsWith("1"))
                            break;
                    }

                    m_monIf.Write("MMEM:DATA? \"ABCDE.PNG\"");
                    data = m_monIf.ReadByteArray();
                }
                else if (m_monIf.GetMyName().StartsWith("RTA"))  // 应该跟RTM的一样
                {
                }

                if (data != null && data.Length > 0)
                {
                    int iNum = (data[1] - 0x30) + 2;
                    FileStream fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write);
                    fs.Write(data, iNum, data.Length - iNum);
                    fs.Close();
                }
            }

        }
        public void Stop()
        {
            m_monIf.Write("STOP");
        }
        public void Run()
        {
            m_monIf.Write("RUN");
        }
        public void cursorRest()
        {
            m_monIf.Write("TIMebase:POSition 0");
        }
        public void ZoomOpen()
        {
            m_monIf.Write("TIMebase:ZOOM:STATe ON");
        }
        public void ZoomClose()
        {
            m_monIf.Write("TIMebase:ZOOM:STATe OFF");

        }
        private void btnZoom_Click(object sender, EventArgs e)
        {
            ZoomOpen();
            m_monIf.Write("TIMebase:ZOOM:SCALe " + tbZoomScale.Text);
            // Osc.Write($"TIMebase:ZOOM:TIME {tbZoomTime .Text }");
            m_monIf.Write("TIMebase:ZOOM:POSition " + tbZoomPostion.Text);
        }

        private void tbnTrigWave_Click(object sender, EventArgs e)
        {
            m_monIf.Write("TIMebase:SCALe " + tbTimebaseScale.Text);//s/div
            m_monIf.Write("CHANnel" + cmbLevelChanel.Text + ":SCALe " + tbVerticalScale.Text);//v/div


            m_monIf.Write("TIMebase:POSition " + tbTimebasePostion.Text);
            m_monIf.Write("CHANnel" + cmbLevelChanel.Text + ":POSition " + tbVerticalPostion.Text);

            m_monIf.Write("TRIGger:A:SOURce " + cmbSource.Text);//Sets the trigger source for the selected A trigger type //trigger输入源
            m_monIf.Write("TRIGger:A:TYPE " + cmbTriggerType.Text);//Sets the trigger typer.
            m_monIf.Write("TRIGger:A:MODE " + cmbTrigmode.Text);
            if (rdbTrigerSingel.Checked)
            {
                TrigerSingle();
            }
            m_monIf.Write("TRIGger:A:EDGE:SLOPe " + cmbEDGEslope.Text);//Sets the slope for the edge trigger
            m_monIf.Write("TRIGger:A:LEVel" + cmbLevelChanel.Text + " " + tbLevelVol.Text);//Sets the trigger threshold voltage for edge, width, and timeout trigger.
            //Run();
        }
        public void TrigerSingle()
        {
            m_monIf.Write("SINGle");//SINGle/RUNSingle
        }
        private void btnZoomClose_Click(object sender, EventArgs e)
        {
            ZoomClose();
        }

        private void btnAcquireStae_Click(object sender, EventArgs e)
        {
            m_monIf.Write("ACQuire:STATe?");
            string str = m_monIf.Read("");
            MessageBox.Show(str);
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            m_monIf.Write("TIMebase:SCALe " + tbTimebaseScale.Text);//s/div
            m_monIf.Write("CHANnel" + cmbLevelChanel.Text + ":SCALe " + tbVerticalScale.Text);//v/div


            m_monIf.Write("TIMebase:POSition " + tbTimebasePostion.Text);
            m_monIf.Write("CHANnel" + cmbLevelChanel.Text + ":POSition " + tbVerticalPostion.Text);
        }

        private void btnShowWave_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "PNG|*.png";
            if (openFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                int max = Math.Min( openFileDialog1.FileNames.Length, 2 );
                pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
                pictureBox1.BackgroundImage = Image.FromFile( openFileDialog1.FileNames[0] );
                if (max > 1)
                {
                    pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
                    pictureBox2.BackgroundImage = Image.FromFile(openFileDialog1.FileNames[1]);
                }
            }
        }

        private void displayToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
        }

        private void pictureBox2_MouseDown(object sender, MouseEventArgs e)
        {
        }
        public void TurnOnDate()
        {
            m_monIf.Write("DISPlay:DTIMe ON");
        }
        public void TurnOFFDate()
        {
            m_monIf.Write("DISPlay:DTIMe OFF");
        }

        bool bdate = false;
        private void btnONOFFdate_Click(object sender, EventArgs e)
        {
            if (bdate == false)
            {
                TurnOnDate();
                bdate = true;
            }
            else
            {
                TurnOFFDate();
                bdate = false;
            }
        }
        public void openAutoMeasurement()
        {
            m_monIf.Write("MEASurement" + cmbLevelChanel.Text + ":AON");
        }
        public void CloseAutoMeasurement()
        {
            m_monIf.Write("MEASurement" + cmbLevelChanel.Text + ":AOFF");
        }
        public void openNormMeasurement()
        {
            m_monIf.Write("MEASurement" + cmbLevelChanel.Text + " ON");
        }
        public void CloseNormMeasurement()
        {
            m_monIf.Write("MEASurement" + cmbLevelChanel.Text + " OFF");
        }
        public void NormTestTpye()
        {
            m_monIf.Write("MEASurement" + cmbLevelChanel.Text + ":MAIN " + cmbMeasTpye.Text);
        }
        public string NormTestResult()
        {
            m_monIf.Write("MEASurement" + cmbLevelChanel.Text + ":ARESult?");
            return m_monIf.Read("");
        }
        public string AquireNormMeasurement()
        {
            string result = string.Empty;
            int flag = 0;
            while (!((result.Length > 0) && (result != "Read Failed")))
            {
                flag++;
                result = NormTestResult();
                if (flag > 10)
                {
                    MessageBox.Show("没有测量到值！！！");
                    break;
                }

            }
            return result;
        }
        public string AquireAutoMeasurement()
        {
            string result = string.Empty;
            int flag = 0;
            while (!((result.Length > 0) && (result != "Read Failed")))
            {
                flag++;
                m_monIf.Write("MEASurement" + cmbLevelChanel.Text + ":ARESult?");
                result = m_monIf.Read("");
                if (flag > 10)
                {
                    MessageBox.Show("没有测量到值！！！");
                    break;
                }

            }
            return result;
        }
        // AquireAutoMeasurement(ref result);
        public bool result()
        {
            openNormMeasurement();
            string res = AquireNormMeasurement();
            CloseNormMeasurement();
            string[] strlist = res.Split(",".ToCharArray());
            string strVPN = strlist[2];
            double vpn = Convert.ToDouble(strVPN);
            decimal vpn1 = Convert.ToDecimal(vpn);
            decimal vpn2 = Math.Abs(vpn1);
            if (vpn2 < 300)
            {
                return true;
            }
            return false;
        }

        private void btnCaptureA1_Click(object sender, EventArgs e)
        {
            if (result() == false)
            {
                tbnTrigWave_Click(sender, e);
            }
        }
    }
}

