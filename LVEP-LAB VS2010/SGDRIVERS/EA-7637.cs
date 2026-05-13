using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using NationalInstruments.NI4882;
using NationalInstruments.VisaNS;
using System.Data.OleDb;
using System.Data;
//using Ivi.Visa.Interop;
using DriverIf;
using System.IO;
using System.Windows.Forms;
using System.Net.Sockets;
using System.Net;
using System.Threading;

//using Ivi.Visa.Interop;

namespace SGDRV
{
    public class EA_7637 : SgIf
    {
        public structDev m_stDev;

        private int iPortNum;
        private string strIPAddr;
        Socket socketWatch;
        Socket sokConnection;

        public EA_7637(string strAlias)
        {
            string[] strs = strAlias.Split('/');
            if (strs[0].StartsWith("LAN"))
            {
                string[] strs_1 = strs[1].Split(':');
                strIPAddr = strs_1[0];
                iPortNum = Convert.ToInt32(strs_1[1]);

                socketWatch = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                IPAddress address = IPAddress.Parse(strIPAddr);
                IPEndPoint endPoint = new IPEndPoint(address, iPortNum);
                try
                {
                    socketWatch.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                    socketWatch.Bind(endPoint);
                }
                catch (SocketException se)
                {
                    MessageBox.Show("异常：" + se.Message);
                    return;
                }
                socketWatch.Listen(10000);
                sokConnection = socketWatch.Accept();

                byte[] rxbuf = new byte[1000];
                //sokConnection.Receive(rxbuf);
                m_stDev.sokConnection = sokConnection;

                Write("SYST:COMM:ENABle LAN;:SYST:COMM:CONNDevice 31\r\n");
                string reply = Read("");
                if (!reply.StartsWith("ACK"))
                {
                    Read("");
                }
                //MessageBox.Show(reply);
                //Write("OUTPut:POWer14\r\n");
                //reply = Read("");
            }
        }

        public void Write(string str)
        {
            try
            {
                byte[] txbuf = System.Text.Encoding.Default.GetBytes(str);
                sokConnection.Send(txbuf, 0, txbuf.Length, SocketFlags.None);
            }
            catch
            {
            }
        }

        public string Read(string str)
        {
            string result = "";
            try
            {
                byte[] rxbuf = new byte[1000];
                int len = sokConnection.Receive(rxbuf);
                result = System.Text.Encoding.Default.GetString(rxbuf, 0, len);
            }
            catch
            {
            }
            return result;
        }

        public string Initialize()
        {
            return "";
        }
        public string GetMyName()
        {
            return "EA-7637";
        }

        public void SetImpedence(double dR)
        {
        }
        public void SetImpedence_Port2(double dR)
        {
        }

        double dCarrierFrequency = 0;
        public void SetCarrierFrequency(double dFreq) // in Hz
        {
        }
        public void SetCarrierFrequency_Port2(double dFreq) // in Hz
        {
        }

        public void SetPower(double dPower, string strUnit)
        {
        }

        public void SetACPower(double dPower, string strUnit)
        {
        }
        public void SetACPower_Port2(double dPower, string strUnit)
        {
        }

        public void SetPower_Port2(double dPower, string strUnit)
        {
        }

        public void PowerOff()
        {
        }
        public void PowerOff_Port2()
        {
        }

        public void PowerOn()
        {
        }

        public void PowerOn_Port2()
        {
        }

        public void SetDC()
        {
        }

        public void SetNoneModulation()
        {
        }

        public void SetOuterModulatioin()
        {
        }

        public void SetAM(string strShape, double dModuFreq, int iDepth, int iFactor, ArrayList alAnywave)
        {
        }

        public void SetFM(string strShape, double dModuFreq, int iDepth, int iFactor, ArrayList alAnywave)
        {
        }

        public void SetPM(string strShape, double dModuFreq, int iDepth, int iFactor, ArrayList alAnywave)
        {
        }

        public void SetAnywave(ArrayList alAnywave)
        {
        }

        public void ClearNonVolatile(int iPort)
        {
        }

        private double GetSampleRate(double dFreq, int iSampleNum)
        {
            return dFreq * iSampleNum;
        }

        public double SetAnywave(ArrayList alAnywave, double dMax, double dMin, string name)
        {
            return 0;
        }
        public double SetAnywave_Port2(ArrayList alAnywave, double dMax, double dMin, string name)
        {
            return 0;
        }

        private void DownloadData( string name, string str, int iPort )
        {
        }

        private void Copy2NonVolatile(string name, int iPort)
        {
        }

        private void UseArb(string name, int iPort)
        {
        }

        public bool GetCorrectResponse()
        {
            return false;
        }

        public void SetFreqSweep(double dFreq1, double dFreq2, double dTime, bool bLog, string strWaveForm, double dDutyCycle)
        {
        }

        public void StartFreqSweep()
        {
        }

        public void StopFreqSweep()
        {
        }

        public void SetDCOffset(double dVolt)
        {
        }

        public void Close()
        {
        }
        public void SetFileName(string filename)  // Only for Customization
        {
        }
        public bool IsLogic()
        {
            return false;
        }

        //注意：任意波形名称应小写
        public void SetSequence(string strSeqName, 
                                double dSampleRate, ArrayList alAnyWave, ArrayList alNames,
                                ArrayList alWaveName, ArrayList alRepeatTimes, ArrayList alMarkPoints)
        {
        }
        public void SetSequence_Port2(string strSeqName,
                        double dSampleRate, ArrayList alAnyWave, ArrayList alNames,
                        ArrayList alWaveName, ArrayList alRepeatTimes, ArrayList alMarkPoints)
        {
        }
        public void ARBSync()
        {
        }
        public void Clear()
        {
        }
        public void SetDC_Port2()
        {
        }
        public void SetDCOffset_Port2(double dVolt)
        {
        }
        public bool Online()
        {
            if (sokConnection == null)
                return false;
            else
                return true;
        }
        public bool SupportARBSequence()
        {
            return false;
        }
        public void SetCWPulse(double dFactor)
        {
        }
        public void SetPolarity(bool bNormal)
        {
        }
        public void SetPolarity_Port2(bool bNormal)
        {
        }
        public void SetTestID(string text)
        {
        }
        public string Query(string str)
        {
            return "";
        }

        public void SetPulseEdge(int iPort, double dLeading, double dTrail)
        {
        }


        public void SetOffset(double dVolt)
        {
            throw new NotImplementedException();
        }
    }
}
