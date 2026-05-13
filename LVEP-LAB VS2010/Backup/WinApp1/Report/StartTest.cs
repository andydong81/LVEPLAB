using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using LFILAB.WaveForms;

namespace LFILAB
{
    public class StartTest
    {
        ReportCI220Tmpl rt;
        SampleInfoTmpl sf;
        string m_strWaveFormName = "";
        WaveForm m_wf;
        string m_reportTmpl = "";

        public StartTest(MainForm mf, string reportTmpl, string waveFormName, WaveForm wf)
        {
            rt = mf.GetReportCI220Tmpl();
            rt.LoadTestReport(reportTmpl);
            m_reportTmpl = reportTmpl;
            m_strWaveFormName = waveFormName;
            sf = mf.GetSampleInfoTmpl();
            sf.LoadSampleInfo(rt.GetSampleInfoTmplName());
            rt.strProductName = sf.GetProductName();
            m_wf = wf;
        }

        public bool Start()
        {
            SampleSelection ss = new SampleSelection(sf.GetSampleInfo());
            if (ss.ShowDialog() == DialogResult.OK)
            {
                m_wf.LoadTestReportTmpl(m_reportTmpl);
                if (m_wf.TestExists(m_strWaveFormName, ss.GetSampleInfo()))
                {
                    if (MessageBox.Show("Test has been done, Oeverwirte exist test?", "", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    {
                        return false;
                    }
                    else
                    {
                        m_wf.SelectUC(m_strWaveFormName, ss.GetSampleInfo());
                        m_wf.SaveReportTmpl();
                        return true;
                    }
                }
                else
                {
                    m_wf.CreateTestResultUC(ss.GetSampleInfo());
                    m_wf.SetWaveForm(m_strWaveFormName);
                    m_wf.SaveReportTmpl();
                    return true;
                }
            }
            else
                return false;
        }
    }
}
