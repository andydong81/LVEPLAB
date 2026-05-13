using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using CSDATABASE;

namespace SGIF
{
    public interface SgIf
    {
        string Initialize();

        void SetFrequency(double dFreq); // in Hz

        void SetPower(double dPower);

        void SetPowerInt(int dPower);

        void PowerOff();

        void PowerOn();

        void SetNoneModulation();

        void SetAmplitudeModulation();

        void SetAM(double iAM);

        void SetPulseModulation();

        void SetPF(double iPF);

        void SetPM(double iPM);

        bool GetCorrectResponse();

        void Close();
    }
}
