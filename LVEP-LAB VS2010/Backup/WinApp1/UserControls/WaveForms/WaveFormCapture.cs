using System;
using System.Collections.Generic;
using System.Text;
using LFILAB.Devices;
using System.Windows.Forms;
using DriverIf;
using System.IO;

namespace LFILAB.WaveForms
{
    public class WaveFormCapture
    {
        public bool bResult = false;
        public WaveFormCapture(MainForm mf, TreeView tv, string saveFileName)
        {
            GlobalCfgForm gcf = new GlobalCfgForm(mf, tv);
            gcf.LoadGlobalCfg();
            string oscTmpl = gcf.GetOscilloscopeTmpl();

            OcsilloscopeForm of = mf.GetOscilloscopeForm();
            of.LoadOcsilloscope(oscTmpl);
            structComm stComm = new structComm();
            of.GetCommParms(ref stComm);
            MonitorIf monIf = Drivers.LoadMonitorDriver(ref stComm);
            if (monIf != null)
            {
                byte[] data = null;
                if (monIf.GetMyName().StartsWith("RTO"))
                {
                    monIf.Write("SYST:DISP:UPD ON");
                    monIf.Write("HCOP:DEST 'MMEM'");
                    monIf.Write("HCOP:DEV:INV ON");  // !!
                    monIf.Write("HCOP:DEV:LANG PNG");
                    monIf.Write("MMEM:NAME 'C:\\Temp\\Print.png'");
                    monIf.Write("HCOP:IMMediate");
                    while (true)
                    {
                        System.Threading.Thread.Sleep(1000);
                        monIf.Write("*OPC?");
                        string strResult = monIf.Read("");
                        if (strResult.StartsWith("1"))
                            break;
                    }

                    monIf.Write("MMEM:DATA? 'C:\\Temp\\Print.png'");
                    data = monIf.ReadByteArray();
                }
                else if (monIf.GetMyName().StartsWith("RTM"))
                {
                    //monIf.Write( "MMEM:CDIR \"/USB_FRONT\"" );
                    //monIf.Write( "MMEM:MDIR \"/USB_FRONT/PIX\"" );
                    //monIf.Write( "MMEM:CDIR \"/USB_FRONT/PIX/\"");

                    //monIf.Write("SYST:DISP:UPD ON");
                    monIf.Write( "HCOP:LANG PNG" );
                    monIf.Write("HCOP:DEST \"MMEM\"");
                    monIf.Write("HCOP:COL:SCH INV");
                    monIf.Write( "MMEM:CAT? \"*.PNG\"" );
                    string result = monIf.Read("" );
                    if( result.Contains( "ABCDE.PNG" ))
                    {
                        monIf.Write("MMEM:DEL \"ABCDE.PNG\"");
                    }
                    monIf.Write("MMEM:NAME \"ABCDE\"");
                    monIf.Write("HCOP:IMM");

                    while (true)
                    {
                        System.Threading.Thread.Sleep(1000);
                        monIf.Write("*OPC?");
                        string strResult = monIf.Read("");
                        if (strResult.StartsWith("1"))
                            break;
                    }

                    monIf.Write("MMEM:DATA? \"ABCDE.PNG\"");
                    data = monIf.ReadByteArray();
                }
                else if (monIf.GetMyName().StartsWith("RTA"))  // 应该跟RTM的一样
                {
                }

                if (data != null && data.Length > 0)
                {
                    int iNum = (data[1] - 0x30) + 2;
                    FileStream fs = new FileStream(saveFileName, FileMode.Create, FileAccess.Write);
                    fs.Write(data, iNum, data.Length - iNum);
                    fs.Close();
                    bResult = true;
                }
            }
        }

        public bool GetResult()
        {
            return bResult;
        }
    }
}
