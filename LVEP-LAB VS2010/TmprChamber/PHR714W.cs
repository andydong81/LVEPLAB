using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using DriverIf;

using NationalInstruments.NI4882;
using NationalInstruments.VisaNS;
using Ivi.Visa.Interop;
using System.IO.Ports;
using System.Net.Sockets;
using System.Threading;
namespace TmprChamber
{
    public class PHR714W : TmprChamberIf
    {
        public structDev m_stDev = new structDev();
        int rsrcManager;
        int instHandle;
        bool bOnline = false;
        private SerialPort _serialPort;
        Socket tcpsock;
        Mutex _mutex = new Mutex();
        public PHR714W(string strAlias)
        {
            m_stDev.m_dev = null;
            Device m_dev;

            string[] strs = strAlias.Split('/');
            if (strs[0].StartsWith("GPIB"))
            {
                int iGPIBCard = Convert.ToInt32(strs[0].TrimStart("GPIB".ToCharArray()));
                if (strs[1] == "")
                    return;
                int addr = Convert.ToInt32(strs[1]);
                m_dev = new Device(iGPIBCard, (byte)addr);
                m_stDev.m_dev = m_dev;

                try
                {
                    m_stDev.Write("*RST\n");
                }
                catch (SystemException ex)
                {
                    m_dev = null;
                    return;
                }
            }
            else if (strs[0].StartsWith("LAN"))
            {
#if false
                m_stDev.m_dev_1 = new MessageBasedSession(strs[1]);
                try
                {
                    m_stDev.m_dev_1.SendEndEnabled = false;
                    m_stDev.m_dev_1.DefaultBufferSize = 1024 * 1024;
                    m_stDev.m_dev_1.Write("*RST\n");
                }
                catch (SystemException ex)
                {
                    return;
                }
#else
                try
                {
                    int status = VISA32.viOpenDefaultRM(out rsrcManager);
                    if (status != VISA32.VI_SUCCESS)
                    {
                        MessageBox.Show("Open Warmbox VISA Resource Manager Error!");
                        return;
                    }
                    status = VISA32.viOpen(rsrcManager, strs[1], VISA32.VI_NULL, 3000, out instHandle);   //instHandle为得到的仪器句柄
                    if (status != VISA32.VI_SUCCESS)
                    {
                        VISA32.viClose(rsrcManager);
                        MessageBox.Show("Open Warmbox Instrument Error!");
                        return;
                    }
                    bOnline = true;
                    //m_stDev.m_dev_2 = new FormattedIO488Class();
                    //Ivi.Visa.Interop.ResourceManager rm = new Ivi.Visa.Interop.ResourceManager();
                    //m_stDev.m_dev_2.IO = (IMessage)rm.Open(strs[1], AccessMode.NO_LOCK, 3000, "");
                    //m_stDev.m_dev_2.IO.SetAttribute(1073676342, 0);
                }
                catch
                {
                    return;
                }
#endif
            }
           else if (strs[0].StartsWith("RS232"))
            {
                int baudRate = Convert.ToInt32(strs[2]);
                _serialPort = new SerialPort(strs[1], baudRate, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
                _serialPort.Parity = System.IO.Ports.Parity.None;
                _serialPort.ReadTimeout = 1000;
                _serialPort.WriteTimeout = 1000;
                //if (strs[1] == "")
                //    return;
                //int addr = Convert.ToInt32(strs[1]);
                if (!_serialPort.IsOpen)
                {
                    try
                    {
                        _serialPort.Open();
                        
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("无法打开串口: {ex.Message}");
                        return;
                    }
                }

                
            }
        }

        public bool Online()
        {
            return true;
        }

        public void Close()
        {
        }

        public string Initialize()
        {
            try
            {
                //m_stDev.Write("*IDN?\n");
                //m_stDev.Read("");
                //byte[] buf = new byte[] { 0, 0, 0, 0, 0, 6, 1, 3, 0x00, 0x41, 0, 1 };

                //int retCnt;
                //VISA32.viWrite(instHandle, buf, buf.Length, out retCnt);
                //byte[] rxbuf = new byte[1024];
                //VISA32.viRead(instHandle, rxbuf, rxbuf.Length, out retCnt);
                //byte[] buf1 = new byte[2];
                //buf1[0] = rxbuf[10];
                //buf1[1] = rxbuf[9];

                //short val = BitConverter.ToInt16(buf1, 0);
                //double tmpr = Convert.ToDouble(val) / 10.0;
                return "";
            }
            catch
            {
            }

            return "Bonn amplifier initialize failed";
        }

        public string GetMyName()
        {
            return "PHR714W";
        }
        public void TurnOn()
        {
            byte[] buf = new byte[] { 0x02, 0x06, 0x01, 0xb9, 0x00, 0x01, 0x74, 0x39};//{ 0, 0, 0, 0, 0, 6, 1, 6, 0x10, 0x09, 0x01, 2 };
            SerialWrite(buf);
            //int retCnt;
            //VISA32.viWrite(instHandle, buf, buf.Length, out retCnt);
            //byte[] rxbuf = new byte[1024];
            //VISA32.viRead(instHandle, rxbuf, rxbuf.Length, out retCnt);
        }

        public void TurnOff()
        {
            byte[] buf = new byte[] { 0x02, 0x06, 0x01, 0xb9, 0x00, 0x00, 0x74, 0x39 };//{ 0, 0, 0, 0, 0, 6, 1, 6, 0x10, 0x09, 0x00, 2 };
            SerialWrite(buf);
            //int retCnt;
            //VISA32.viWrite(instHandle, buf, buf.Length, out retCnt);
            //byte[] rxbuf = new byte[1024];
            //VISA32.viRead(instHandle, rxbuf, rxbuf.Length, out retCnt);
        }

        public void SetTmpr(double dTmpr)
        {
            byte[] buf = new byte[] { 0x02, 0x06, 0x00, 0x3d, 0x00, 0x01, 0x74, 0x39};//{ 0, 0, 0, 0, 0, 6, 1, 6, 0x1F, 0xA4, 1, 0x90 };
            int int_tmpr = Convert.ToInt32(dTmpr * 10);
            byte[] buf1 = BitConverter.GetBytes(Convert.ToInt16(int_tmpr));

            buf[4] = buf1[1];
            buf[5] = buf1[0];
            SerialWrite(buf);
            //int retCnt;
            //VISA32.viWrite(instHandle, buf, buf.Length, out retCnt);
            //byte[] rxbuf = new byte[1024];
            //VISA32.viRead(instHandle, rxbuf, rxbuf.Length, out retCnt);
            //m_stDev
        }

        public void SetRiseRate(double dRate)
        {
        }

        public void SetFallRate(double dRate)
        {
        }

        public double GetCurTmpr()
        {
            byte[] buf = new byte[] { 0x02, 0x03, 0x00, 0x40, 0x00, 0x01, 0x74, 0x39};//{ 0, 0, 0, 0, 0, 6, 1, 3, 0x00, 0x40, 0, 1 };

            //int retCnt;
            //VISA32.viWrite(instHandle, buf, buf.Length, out retCnt);
            //byte[] rxbuf = new byte[1024];
            //VISA32.viRead(instHandle, rxbuf, rxbuf.Length, out retCnt);
            //byte[] buf1 = new byte[2];
            //buf1[0] = rxbuf[10];
            //buf1[1] = rxbuf[9];

            //short val = BitConverter.ToInt16(buf1, 0);
            //double tmpr = Convert.ToDouble(val) / 10.0;
            var vallist = SerialReadRegisters(buf, (ushort)1);
            var val = vallist[0];
            double tmpr = Convert.ToDouble(val) / 10.0;
            return tmpr;
        }

        public void Write(string strText)
        {
        }

        public string Read(string strText)
        {
            return "Logic Temperature Chamber";
        }

        private void SerialWrite(byte[] writeBytes)
        {
            ushort crc = CalculateCrc(writeBytes, writeBytes.Length - 2);
            writeBytes[writeBytes.Length - 2] = (byte)(crc & 0xFF);        // CRC低8位
            writeBytes[writeBytes.Length - 1] = (byte)(crc >> 8);          // CRC高8位
            _mutex.WaitOne();
            // 清空接收缓冲区并发送请求                  
            _serialPort.DiscardInBuffer();
            _serialPort.Write(writeBytes, 0, writeBytes.Length);
            System.Threading.Thread.Sleep(500);
            _serialPort.Read(writeBytes, 0, writeBytes.Length);
            _mutex.ReleaseMutex();
        }

        // 读取保持寄存器
        private ushort[] SerialReadRegisters(byte[] request, ushort count)
        {
            if (!_serialPort.IsOpen)
            {
                throw new InvalidOperationException("串口未打开");
            }

            //// 计算CRC校验
            ushort crc = CalculateCrc(request, 6);
            request[6] = (byte)(crc & 0xFF);        // CRC低8位
            request[7] = (byte)(crc >> 8);          // CRC高8位
            _mutex.WaitOne();
            // 清空接收缓冲区并发送请求                  
            _serialPort.DiscardInBuffer();
            _serialPort.Write(request, 0, request.Length);

            // 读取响应
            byte[] response = new byte[5 + count * 2];
            System.Threading.Thread.Sleep(500);
            int bytesRead = _serialPort.Read(response, 0, response.Length);
            _mutex.ReleaseMutex();
            // 验证响应长度
            if (bytesRead != 5 + count * 2)
            {
                throw new Exception("响应长度不正确，预期: {5 + count * 2}, 实际: {bytesRead}");
            }

            if (response[2] != count * 2)
            {
                throw new Exception("响应的数据长度不正确");
            }

            // 验证CRC
            ushort receivedCrc = (ushort)((response[response.Length - 1] << 8) | response[response.Length - 2]);
            ushort calculatedCrc = CalculateCrc(response, response.Length - 2);
            if (receivedCrc != calculatedCrc)
            {
                throw new Exception("CRC校验失败");
            }

            // 解析数据
            ushort[] result = new ushort[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = (ushort)((response[3 + i * 2] << 8) | response[4 + i * 2]);
            }

            return result;
        }

        private ushort CalculateCrc(byte[] data, int length)
        {
            ushort crc = 0xFFFF;
            for (int i = 0; i < length; i++)
            {
                crc ^= data[i];
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x0001) != 0)
                    {
                        crc >>= 1;
                        crc ^= 0xA001;
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
            }
            return crc;
        }
    }
}
