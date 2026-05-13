using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using System.IO.Ports;
//using Ivi.Visa.Interop;
using NationalInstruments.NI4882;
using System.Drawing;
using DriverIf;

namespace LFILAB
{
    public struct structEnvrionment
    {
        public double dTempr;
        public double dHumidity;
        public double dAirPressure;
        public double dDistance;
        public bool bRFOn;
    }

    public struct structReceiver
    {
        public string strName;
        public string strWorkMode;
        public string strFilter;
        public string strCommMode;
        public string strAddr;
    }

    public struct structLimitInfo
    {
        public bool bExist;
        public string fileName;
        public string strName;
        public string strCaption;
        public string strUnit;
        public bool bXLog;
        public bool bYLog;
    }

    public struct structComm
    {
        public bool bExist;
        public bool bGPIB;
        public string strGPIBAddr;
        public bool bLAN;
        public string strLANAddr;
        public bool bSerial;
        public string strComNumber;
        public int iBaudRate;
        public int iDataBits;
        public string strParity;
        public string strStopBit;
        public string strFlowCtrl;
        public bool bLogic;
        public bool bNone;
        public string strDriverName;
        public bool bHighZ;
        public int iInternalPort;
        public SimpleTable stblFactor;
        public double dMinAmpl;
        public double dMaxAmpl;
        public string strAmplUnit;
        public int iResponseTime;
        public string strMode;
        public string strMeasureType;
        public bool bCustom;
        public int iCustomDriverType;
        public bool bUSB;
        public string strUSBVid;
        public string strUSBPid;
        public DataGridView dgvWaitTime;
        public bool bInternalCali;
        public structPowerMeterHost stSensor1;
        public structPowerMeterHost stSensor2;
        public bool bSupportRadar;
        public int iPowerOnDelay;
        public DataGridView dgvAmpBandInfo;
        public bool bUserOscProbeAttn;
        public string strOscProbeUnit;
        public double dOscProbeAttn;
        public double dCurrentRange;
        public string strCoupleMode;
        //public double dCurrentProbeFactor;
        //public double dVoltageProbeFactor;
        public ArrayList alParmNames;
        public ArrayList alParms;
        public structAmp stAmp;
        public structCurrentProbe stCurrentProbe;
        public structVoltageProbe stVoltageProbe;
        public structTmprChamber stTmprChamber;
    }
    
    public struct structAmp
    {
        public SimpleTable stblGainFactor;
        public SimpleTable stblMaxOutputCurrent;
        public string strMaxOutputCurrentUnit;
        public SimpleTable stblMaxOutputVoltage;
        public string strMaxOutputVoltageUnit;
    }

    public struct structCurrentProbe
    {
        public double dScale;
        public SimpleTable stblCorrectionTbl;
        public string strCoupleMode;
    }

    public struct structVoltageProbe
    {
        public double dScale;
        public SimpleTable stblCorrectionTbl;
        public string strCoupleMode;
    }

    public struct structTmprChamber
    {
        public double dStartTmpr;
        public double dStopTmpr;
        public double dRisingRate;
        public double dFallRate;
    }

    public struct structPowerMeterHost
    {
        public double dApertureTime_CW_AM;
        public int iFilterNum_CW_AM;
        public double dApertureTime_PM;
        public int iFilterNum_PM;
        public string strRadarCmd;
        public int iFilterNum_Radar;
    }
    public struct structSwitch
    {
        public bool bExist;
        public structComm stComm;
        public string strSwitchTemplate;
        public string strPathName;
        public string strCommand;
    }

    public struct structLineAttr
    {
        public int iWidth;
        public int iType;
        public Color color;
    }

    public struct structGraphRange
    {
        public bool bAutoRange;
        public double dRefLevel;
        public double dRange;
    }

    public struct structGraphAttr
    {
        public structLineAttr stAttrCurLine;
        public structLineAttr stAttrCaliLine;
        public structLineAttr stAttrLimitLine1;
        public structLineAttr stAttrLimitLine2;
        public structLineAttr stAttrLimitLine3;
    }

    public struct structMarkAttr
    {
        public int iSize;
        public int iShape;
        public Color color;
    }

    public enum enumLanguage
    {
        eEnglish = 0,
        eChinese = 1
    }

    public struct structSignalPath
    {
        public ArrayList alSignalPath;
        public ArrayList alSwitch;
        public ArrayList alSwitchPathName;
    }

    public struct structReceiverParms
    {
        public bool bScan;
        public string strScanTmpl;
        public string strSweepTmpl;
    }

    public struct structFreqAdjust
    {
        public double dStart;
        public double dStop;
        public bool bIncreaseAbs;
        public bool bIncreasePercent;
        public bool bIncreaseOctave;
        public string strIncreaseStep;
        public int iDwellTime;
    }

    public struct structMeasureOptions
    {
        public bool bAmplifierInput;
        public string strAmplifierInputUnit;
        public bool bAmplifierOutput;
        public string strAmplifierOutputUnit;
        public bool bAmplifierFwd;
        public string strAmplifierFwdUnit;
        public bool bAmplifierBwd;
        public string strAmplifierBwdUnit;
        public bool bInjectFwd;
        public string strInjectFwdUnit;
        public bool bInjectBwd;
        public string strInjectBwdUnit;
        public bool bInjectNet;
        public string strInjectNetUnit;
        public bool bCoupleLevel;
        public string strCoupleUnit;

        public string strAmplifierInputAlias;
        public string strAmplifierOutputAlias;
        public string strAmplifierFwdAlias;
        public string strAmplifierBwdAlias;
        public string strInjectFwdAlias;
        public string strInjectBwdAlias;
        public string strInjectNetAlias;
        public string strCoupleAlias;

        public string strMonitor1Alias;
        public string strMonitor2Alias;
        public string strMonitor3Alias;

        public string strReferencePoint;

        public bool bViewMonitor1;
        public bool bViewMonitor2;
        public bool bViewMonitor3;

        public bool bSinglePointMeasure;
    }

    public struct structTestParms
    {
        public bool bCalibration;
        public bool bSubstitutionTest;
        public bool bClosedLoopTest;
        public bool bConsiderSG;
        public bool bConsiderFwPowerLimit;
        public double dFwdPowerMargin;
        public DataGridView dgvFwPowerLimit;
        public string strFwPowerUnit;
        public double dStartFreq;
        public double dStopFreq;
        public string strFreqUnit;
        public double dCheckFreq;
        public ArrayList alFreqList;
        public bool bLimit1;
        public DataGridView dgvLimit1;
        public string strCaliUnit;
        public string strLimit1Title;
        public double dMargin;
        public double dSmallLevel;
        public string strSmallLevelUnit;
        public bool bVerify;
        public double dAdjustLevel;
        public bool bTestLimit;
        public DataGridView dgvTestLimit;
        public string strTestUnit;
        public string strTestLimitTitle;
        public ArrayList alFreqAdjust;
        public ArrayList alSG;
        public ArrayList alSG1;
        public ArrayList alTestSG;
        public ArrayList alTestSG1;
        public string strTestMethod;
        public SimpleTable stblCaliData;
        public SimpleTable stblCaliCorrectionData;
        public string strCaliDataUnit;
        public ArrayList alHardware;
        public structMeasureOptions stMeasureOptions;
        public ArrayList alHints;
        public bool bAutoDecision;
        public ArrayList alPerformances;
        public bool bAutoFinal;
        public bool bFinalMeasure;
        public ArrayList alFinalMeasure;
        public bool bReport;
        public structReportParms stReportParms;
        public double dUpperTorlarance;
        public double dLowerTorlarance;
        public bool bOtherLimit1;
        public DataGridView dgvOtherLimit1;
        public string strOtherLimit1;
        public bool bOtherLimit2;
        public DataGridView dgvOtherLimit2;
        public string strOtherLimit2;
        public bool bLimitXLog;
        public bool bLimitYLog;
        public structTotalRefLevel stTotalRefLevel;
        public bool bDCEnable;
        public double dDCCaliLimit;
        public double dDCTestLimit;
        public double dDCDwellTime;
        public bool bMaxLimit;
        public double dMaxLimit;
        public bool bGD22_2015;
        public bool bCompensateNetwork;
        public bool bCompensateNetworkGPIBEnable;
        public int iCompensateNetworkGPIBAddr;
        public bool bCompensateNetworkVISAEnable;
        public string strCompensateNetworkVISAAddr;
        public ArrayList alCompensateNetworkFreqs;
        public ArrayList alCompensateNetworkAttn;
        public ArrayList alCompensateNetworkCmds;
        public string strEUTInfo;
    }

    public struct structTestParms_DC
    {
        public bool bCalibration;
        public bool bSubstitutionTest;
        public bool bClosedLoopTest;
        public bool bConsiderSG;
        public bool bConsiderFwPowerLimit;
        public double dFwdPowerMargin;
        public double dFwPowerLimit;
        public string strFwPowerUnit;
        public double dStartFreq;
        public double dStopFreq;
        public string strFreqUnit;
        public double dCheckFreq;
        public structHwParms_DC stHwParms;
        public bool bLimit1;
        public double dLimit1;
        public string strCaliUnit;
        public string strLimit1Title;
        public double dMargin;
        public double dSmallLevel;
        public string strSmallLevelUnit;
        public bool bVerify;
        public double dAdjustLevel;
        public bool bTestLimit;
        public double dTestLimit;
        public string strTestUnit;
        public string strTestLimitTitle;
        public string strTestMethod;
        public SimpleTable stblCaliData;
        public SimpleTable stblCaliCorrectionData;
        public string strCaliDataUnit;
        public string strSGTmpl;
        public string strAmpTmpl;
        public string strMonitor1Tmpl;
        public string strMonitor2Tmpl;
        public string strInjectTmpl;
        public string strCoupleTmpl;
        public structMeasureOptions stMeasureOptions;
        public bool bReport;
        public structReportParms stReportParms;
        public double dUpperTorlarance;
        public double dLowerTorlarance;
        public bool bMaxLimit;
        public double dMaxLimit;
        public string strEUTInfo;
    }

    public struct structData
    {
        public double dX;
        public double dY;
    }

    public struct structSGParm
    {
        public double dStartFreq;
        public double dStopFreq;
        public bool bAnywave;
        public bool bCW;
        public string strCWType;  // Sine|Pulse
        public double dCWPulseFactor;
        public string strModuShape;
        public double dModuFreq;
        public double dModuDepth;
        public double dModuFactor;
        public bool bAM;
        public bool bFM;
        public bool bPM;
        public bool bOutterModu;
        public ArrayList alAnywave;
        public string strAnywaveTmpl;
    }

    public struct structPerformance
    {
        public structComm stComm;
        public string strInputUnit;
        public string strOutputUnit;
        public SimpleTable stblFactor;
        public DataGridView dgvLowerLimit;
        public DataGridView dgvUpperLimit;
        public string strLimitUnit;
        public string strDecision;
        public string strUnit;
        public bool bFixedRange;
        public double dRefLevel;
        public double dRange;
        public string strTitle;
        public structPerformanceElement[] stPerformanceElelement;
    }
    //public struct structPerformance
    //{
    //    public string strUnit;
    //    public bool bFixedRange;
    //    public double dRefLevel;
    //    public double dRange;
    //    public string strTitle;
    //    public structPerformanceElement[] stPerformanceElelement;
    //}
    public struct structFinalMeasureParm
    {
        public double dStartFreq;
        public double dStopFreq;
        public int iSpanSteps;
        public int iDwellTime;
    }

    public struct structMonitor
    {
        public structComm stComm;
        public MonitorIf monitor;
        public CLSAnalyzer receiver;
        public SimpleTable stblFactor;
        public double dDCFactor;
        public string strFactorInputUnit;
        public string strFactorOutputUnit;
        public string strFactorName;
        public bool bReceiver;
        public bool bScan;
        public DataGridView dgvScan;
        public DataGridView dgvSweep;
        public bool bOsilloscopeFFT;
        public SimpleTable stblSpanParms;
    }

    public struct structHwParms
    {
        public double dStartFreq;
        public double dStopFreq;
        public structComm stCommSG;
        public SgIf sg;
        public structComm stCommSG1;
        public SgIf sg1;
        public structMonitor stMonitor1;
        public structMonitor stMonitor2;
        public structMonitor stMonitor3;
        public ArrayList alSP1Factors;
        public ArrayList alSP2Factors;
        public ArrayList alSP3Factors;
        public ArrayList alSP4Factors;
        public ArrayList alSP5Factors;
        public ArrayList alSP6Factors;
        public double dAmplifierMaxInput;
        public string strAmplifierMaxInputUnit;
        public SimpleTable stblTranducerFactor;
        public string strTransducerUnit;
        public string strTransducerFactorName;
        public SimpleTable stblTransducer1Factor;
        public string strTransducer1Unit;
        public string strTransducer1FactorName;
        public SimpleTable stblDC_PassThroughFactor;
        public SimpleTable stblDC_ForwardFactor;
        public SimpleTable stblDC_BackwardFactor;
        public SimpleTable stblAmplifierFactor;
        public ArrayList alSwitches;
        public structComm stCommAmp;
        public AmplifierIf ampIf;
    }

    public struct structHwParms_DC
    {
        public structComm stCommSG;
        public SgIf sg;
        public structMonitor stMonitor1;
        public structMonitor stMonitor2;
        public double dAmplifierMaxInput;
        public string strAmplifierMaxInputUnit;
        public double dTranducerDCFactor;
        public string strTransducerUnit;
        public string strTransducerFactorName;
        public double dTransducer1DCFactor;
        public string strTransducer1Unit;
        public string strTransducer1FactorName;
        public double dAmplifierDCFactor;
        public structComm stCommAmp;
        public AmplifierIf ampIf;
    }

    public struct structReportParms
    {
        public bool bEnglish;
        public bool bChinese;
        public bool bHeader;
        public bool bHeaderText;
        public string strHeaderText;
        public string strPicPath;
        public bool bEutInfo;
        public string strEutInfo;
        public bool bPreviewChart;
        public bool bPreviewTable;
        public bool bPreviewMark;
        public bool bFinalMark;
        public bool bFooter;
        public string strFooter;
        public bool bPdf;
        public bool bRtf;
    }

    public struct structLineWaveForm
    {
        public double dUStart;
        public double dUStop;
        public string strTotalTime;
    }

    public struct structPolyLineWaveForm
    {
        public SimpleTable stbl;
    }

    public struct structSineWaveForm
    {
        public bool bPeriod;
        public double dUmax;
        public double dUmin;
        public double dFreq;
        public string strPhase;
        public string strTotalTime;
        public double dPeriods;
    }

    public struct structTriangleWaveForm
    {
        public bool bPeriod;
        public double dUmax;
        public double dUmin;
        public double dFreq;
        public string strPhase;
        public double dPeriods;
        public string strTotalTime;
    }

    public struct structPulseWaveForm
    {
        public bool bPeriod;
        public double dUmax;
        public double dUMin;
        public string strPulseTime;
        public string strFrontTime;
        public string strEndTime;
        public double dPeriods;
        public string strTotalTime;
    }

    public struct structSquareWaveForm
    {
        public bool bPeriod;
        public double dUmax;
        public double dUMin;
        public string strPulseTime;
        public string strFrontTime;
        public string strEndTime;
        public string strRiseTime;
        public string strFallTime;
    }

    public struct structTransientPulseWaveForm
    {
        public bool bPeriods;
        public double dUmax;
        public double dUMin;
        public double dFreq;
        public string strFrontTime;
        public string strTransientTime;
        public double dPeriods;
        public string strTotalTime;
    }

    public struct structExpPulseWaveForm
    {
        public double dUmax;
        public double dUmin;
        public double dUstar;
        public double dRiseTime;
        public double dPulseWidth;
        public double dSignalTime;
        public double dPeriods;
    }

    public struct structExpFallWaveForm
    {
        public double dUmax;
        public double dUmin;
        public bool bFallWidth;
        public double dFallWidth;
        public double dAlpha;
        public double dSignalTime;
        public int iPeriods;
        public double dCutoffPercentage;
        public double dRiseTime;
    }

    public struct structDoubleExpPulseWaveForm
    {
        public double dUmax;
        public double dUmin;
        public double dUstar;
        public double dRiseTime;
        public double dPulseWidth;
        public double dSignalTime;
        public double dPeriods;
        public double dAlphaStart;
        public double dAlphaStep;
        public double dXStart;
    }

    public struct structSuperImposedSineForm
    {
        public double dVpp;
        public double dOffst;
        public double dStartFreq;
        public double dStopFreq;
        public bool bFreqLog;
        public double dTotalTime;
        public bool bFreqWrap;
    }

    public struct structCustomWaveForm
    {
        public string strWaveForm;
        public structLineWaveForm stLineWaveForm;
        public structPolyLineWaveForm stPolyLineWaveForm;
        public structSineWaveForm stSineWaveForm;
        public structTriangleWaveForm stTriangleWaveForm;
        public structPulseWaveForm stPulseWaveForm;
        public structTransientPulseWaveForm stTransientPulseWaveform;
        public structExpPulseWaveForm stExpPulseWaveForm;
        public structExpFallWaveForm stExpFallWaveForm;
        public structDoubleExpPulseWaveForm stDoubleExpPulseWaveForm;
        public structSuperImposedSineForm stSuperImposedSineForm;
        public structSquareWaveForm stSquareWaveForm;
    }

    public struct structRefLevel
    {
        public bool bFixedRange;
        public double dRefLevel;
        public double dRange;
    }

    public struct structTotalRefLevel
    {
        public structRefLevel stSG;
        public structRefLevel stMonitor;
        public structRefLevel stAmplInput;
        public structRefLevel stAmplOutput;
        public structRefLevel stAmplFwd;
        public structRefLevel stAmplBwd;
        public structRefLevel stInjectFwd;
        public structRefLevel stInjectBwd;
        public structRefLevel stInjectNet;
        public structRefLevel stEUTPerf1;
        public structRefLevel stEUTPerf2;
        public structRefLevel stEUTPerf3;
    }

    public struct structTrainsientReport
    {
        public string strDUTOperatingMode;
        public string strDUTID;
        public string strDUTConnectionPin;
        public string strDUTTestPulseStandard;
        public string strDUTTestPulseNumber;
        public SimpleTable stblTestSetupPhoto;
        public SimpleTable stblPulsePicture;
        public string strPerformanceDeviation;
        public SimpleTable stblPerformanceChart; 
    }

    public struct structReportHeader
    {
        public string strProductName;
        public string strTestingLocation;
        public string strStartDate;
        public string strEndDate;
        public string strTempr1;
        public string strTempr2;
        public string strHumidity1;
        public string strHumidity2;
    }

    public struct structSampleInfo
    {
        public string strOperationMode;
        public string strSampleID;
        public string strTestInterfaces;
        public string strRequiredStatus;
    }

    public struct structDeviation
    {
        public string name;
        public string desc;
        public string actualstatus;
        public string picpath;
    }

    public struct structTestResult
    {
        public string strOperationMode;
        public string strSampleID;
        public string strTestInterface;
        public string strWaverForm;
        public string strRequiredStatus;
        public ArrayList alDeviation;
    }

    public struct structDCCaliParms
    {
        public double dTargetLevel;
        public double dStartLevel;
        public double dUpperTorlarance;
        public double dLowerTorlarance;
        public double dProbeScale;
    }

    public struct structPulseCaliParms
    {
        public double dTargetHighLevel;
        public double dTargetLowLevel;
        public double dStartLevel;
        public double dUpperTorlarance;
        public double dLowerTorlarance;
        public double dProbeScale;
        public double dPulseFreq;
        public double dDutyCycle;
    }

    public struct structOscCalParms
    {
        public string strCalTitle;
        public string strTriggerType;
        public string strTriggerMode;
        public string strTriggerSource;
        public double dTriggerLevel;
        public double dTimeRange;
        public double dProbeScale;
        public double dVoltageRange;
        public string strCoupleMode;
        public string strSaveFileName;
        public double dFrontTime;
        public double dEndTime;
    }

    public struct structARBParms
    {
        public double dSampleRate;
        public double dFrontTime;
        public double dEndTime;
        public double dTotalTime;
        public double dVpp;
        public double dLowFreq;
        public double dHighFreq;
        public double dTime;
        public double dDutyCycle;
        public double dDCOffset;
        public double dTd;
        public double dT1;
        public double dT2;
        public double dT3;
        public ArrayList alWaves;
        public ArrayList alWaveNames;
        public ArrayList alPlayWaveNames;
        public ArrayList alPlayWaveRepeatTimes;
        public ArrayList alPlayWaveMarkPoints;
        public ArrayList tempetureList;
        public double dMaxV;
        public double dMinV;
        public bool bMonV;
        public bool bMonI;
        public bool bCapture;
        public bool isRipple;
        public bool isRippleWithCalib;
        public bool isPfs;
        public bool isStartBySelf;
        public bool isQuiescentWithTempr;
        public bool bLog;
        public bool isPulse;
        public bool isDecreWithSin;
        public string strWaveForm;
        public int iTestCycles;
    }



    public struct structPerformanceElement
    {
        public structComm stComm;

        public string strDevType;
        public string strDevice;
        public string strInputUnit;
        public string strOutputUnit;
        public SimpleTable stblFactor;
        public string strMode;
        public string strLimit;
        public string strDecision;
        public string strDescription;

        public CLSAnalyzer receiver;
        public MonitorIf monitor;
        public bool bScan;
        public DataGridView dgvScan;
        public DataGridView dgvSweep;
        public bool bOsilloscopeFFT;
        public SimpleTable stblSpanParms;
        public SimpleTable stblSweepSpan;
    }
}
