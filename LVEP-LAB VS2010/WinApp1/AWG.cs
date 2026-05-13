using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace LFILAB
{
    public static class AWG
    {
        public static void InitAWG( int viAWG, bool bLowSpeed)
        {
            if (viAWG == 0)
                return;

            Write(viAWG, "*CLS");
            Write(viAWG, "*RST");
            Write(viAWG, "AWGControl:STOP:IMM");
            //Write(viAWG, "OUTPut1:STATE OFF");
            //Write(viAWG, "OUTPut2:STATE OFF");
            Write(viAWG, "AWGControl:CONFigure:CNUMber?");
            Write(viAWG, "AWGControl:CONFigure:SEQuencer:MODE SIN");
#if false
            if (bLowSpeed)
            {
                Write(viAWG, "AWGControl:CHANnel1:FUNCTionality ARB, LOWSPeed");
                Write(viAWG, "AWGControl:CHANnel2:FUNCTionality ARB, LOWSPeed");
            }
            else
            {
                Write(viAWG, "AWGControl:CHANnel1:FUNCTionality ARB, HIGHSPeed");
                Write(viAWG, "AWGControl:CHANnel2:FUNCTionality ARB, HIGHSPeed");
            }
#else
            Write(viAWG, "AWGControl:CHANnel1:FUNCTionality ARB, NONE");
            Write(viAWG, "AWGControl:CHANnel2:FUNCTionality ARB, NONE");
#endif
            Write(viAWG, "AWGControl:CHANnel1:RUNMODE SEQ");
            Write(viAWG, "AWGControl:CHANnel2:RUNMODE SEQ");
            Write(viAWG, "WLIST:WAVeform:DELETE ALL");

            //Write(viAWG, "AWGControl:UPDATEdata");
        }

        public static void SetSampleRate(int viAWG, double dSampleFreq )
        {
            if (viAWG == -1)
                return;

            Write(viAWG, "TIMING1:SAMPLEFReq " + dSampleFreq.ToString());
            Write(viAWG, "TIMING2:SAMPLEFReq " + dSampleFreq.ToString());
        }

        public static void SetSeq(int viAWG, int iCurElement, int waveIdx, int iRepeatNum, int iNextElement)
        {
            Write(viAWG, "SEQuence:CHANnel1:ELEMent" + iCurElement + ":WAVeform \"wave" + waveIdx + "\"");
            Write(viAWG, "SEQuence:CHANnel2:ELEMent" + iCurElement + ":WAVeform \"wave" + waveIdx + "\"");
            Write(viAWG, "SEQuence:CHANnel1:ELEM" + iCurElement + ":REP " + iRepeatNum);
            Write(viAWG, "SEQuence:CHANnel2:ELEM" + iCurElement + ":REP " + iRepeatNum);
            Write(viAWG, "SEQuence:CHANnel1:ELEM" + iCurElement + ":GOTO " + iNextElement);
            Write(viAWG, "SEQuence:CHANnel2:ELEM" + iCurElement + ":GOTO " + iNextElement);
        }

        public static void Download( int viAWG, ArrayList alData, int waveIdx, double dScale)
        {
            if (viAWG == 0)
                return;

            Write(viAWG, "WLIST:WAVeform:NEW 'wave" + waveIdx + "'," + alData.Count.ToString());

            byte[] bytedata = new byte[alData.Count * 6];
            for (int i = 0; i < alData.Count; i++)
            {
                float val = Convert.ToSingle((double)alData[i]);
                byte[] buf = BitConverter.GetBytes(val);
                for (int j = 0; j < buf.Length; j++)
                {
                    bytedata[i * 6 + j] = buf[buf.Length - 1 - j];
                }
                bytedata[i * 6 + 4] = 0;
                bytedata[i * 6 + 5] = 0;
            }

            char[] chardata = new char[bytedata.Length * 2];
            for (int i = 0; i < bytedata.Length; i++)
            {
                string tmp = bytedata[i].ToString("X2");
                char[] tmp_1 = tmp.ToCharArray();
                chardata[i * 2] = tmp_1[0];
                chardata[i * 2 + 1] = tmp_1[1];
            }
            bytedata = new byte[chardata.Length];
            for (int i = 0; i < chardata.Length; i++)
            {
                bytedata[i] = Convert.ToByte(chardata[i]);
            }
            string data = System.Text.Encoding.ASCII.GetString(bytedata);

            int totalbytes = alData.Count * 6;
            int digits = GetDigits(totalbytes);
            string prefix = "WLIS:WAV:DATA \"wave" + waveIdx + "\",0," + alData.Count.ToString() + ",#" + digits.ToString() + totalbytes.ToString();

            data = prefix + data;
            Write(viAWG, data);
        }

        private static int GetDigits(int val)
        {
            if (val < 10)
                return 1;
            else if (val < 100)
                return 2;
            else if (val < 1000)
                return 3;
            else if (val < 10000)
                return 4;
            else if (val < 100000)
                return 5;
            else if (val < 1000000)
                return 6;
            else if (val < 10000000)
                return 7;
            else if (val < 100000000)
                return 8;
            else if (val < 1000000000)
                return 9;
            else if (val < 10000000000)
                return 10;
            else if (val < 100000000000)
                return 11;
            else if (val < 1000000000000)
                return 12;
            else
                return -1;
        }

        public static void CloseAWG(int viHandle)
        {
            VISA32.viClose(viHandle);
        }

        public static void StopAWG(int viHandle)
        {
            if (viHandle == 0)
                return;

            if (viHandle != 0)
            {
                Write(viHandle, "AWGControl:STOP");
            }
        }
        public static int Write(int viHandle, string text)
        {
            if (viHandle == 0)
                return 0;

            byte[] txbuf = System.Text.Encoding.ASCII.GetBytes(text);
            int iRetCnt = 0;
            return VISA32.viWrite(viHandle, txbuf, txbuf.Length, out iRetCnt);
        }

        public static string Read(int viHandle)
        {
            byte[] rxbuf = new byte[10000];
            int iRetCnt;
            if (VISA32.viRead(viHandle, rxbuf, rxbuf.Length, out iRetCnt) == VISA32.VI_SUCCESS)
            {
                string text = System.Text.Encoding.ASCII.GetString(rxbuf, 0, iRetCnt);
                return text;
            }
            else
                return null;
        }

        public static bool Online(int viHanle)
        {
            if (viHanle == 0)
                return true;

            int error = Write(viHanle, "*IDN?");
            if (error != VISA32.VI_SUCCESS)
                return false;
            byte[] rxbuf = new byte[1000];
            int iRetCnt = 0;
            error = VISA32.viRead(viHanle, rxbuf, rxbuf.Length, out iRetCnt);
            if (error != VISA32.VI_SUCCESS)
                return false;
            if (iRetCnt <= 1)
                return false;
            return true;
        }

        public static int LoadAWG(int viHandle, string strAWGAddr)
        {
            if (viHandle == 0)
                return 0;

            try
            {
                AWG.CloseAWG(viHandle);
            }
            catch
            {
            }

            int rsrcManager = 0;
            int error = VISA32.viOpenDefaultRM(out rsrcManager); /*打开VISA资源管理器*/
            //rsrcManager为得到的VISA资源管理器句柄
            if (error != VISA32.VI_SUCCESS) /*如果出错，弹出错误信息对话框，返回*/
            {
                return -1;
            }
            error = VISA32.viOpen(rsrcManager, strAWGAddr, VISA32.VI_NULL, 20000, out viHandle);   //instHandle为得到的仪器句柄
            if (error != VISA32.VI_SUCCESS)
            {
                return -1;
            }

            if (Online(viHandle))
                return viHandle;
            else
                return -1;
        }
    }
}
