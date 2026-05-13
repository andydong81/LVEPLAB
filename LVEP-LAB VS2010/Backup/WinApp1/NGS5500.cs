using System;
using System.Collections.Generic;
using System.Text;
using System;
using System.Collections;

namespace LFILAB
{
    public static class  NGS5500
    {
        public static ArrayList Pulse1_Comm_12V(int level)
        {
            ArrayList commList = new ArrayList();

            commList.Add(":INST:SEL P1\r");
            commList.Add(":PULS:TRAN 1E-06\r");
            commList.Add(":OUTP:IMP 10\r");
            commList.Add(":PULS:WIDT 0.002\r");
            commList.Add(":PULS:COUP NPAR\r");
            commList.Add(":OUTP:OFFS:OFFM TIME\r");
            commList.Add(":OUTP:OFFS:OFFT 0.2\r");
            commList.Add(":OUTP:OFFS ON\r");
            commList.Add(":VOLT:MOD FIX\r");

            if(level==1 || level==2) commList.Add(":VOLT 75\r");
            else if (level == 3) commList.Add(":VOLT 112\r");
            else commList.Add(":VOLT 150\r");

            commList.Add(":TRIG:TIM:MOD FIX\r");
            commList.Add(":TRIG:TIM:INT 0.5\r");
            commList.Add(":OUTP:RI OFF\r");
            commList.Add(":TRIG:COUN 500\r");
            commList.Add(":INIT\r");

            return commList;
        }

        public static ArrayList Pulse2a_Comm_12V(int level)
        {
            ArrayList commList = new ArrayList();

            commList.Add(":INST:SEL P2\r");
            commList.Add(":PULS:TRAN 1E-06\r");
            commList.Add(":OUTP:IMP 2\r");
            commList.Add(":PULS:WIDT 5E-05\r");
            commList.Add(":PULS:COUP PSER\r");
            commList.Add(":OUTP:OFFS:OFFM ONALWAYS\r");
            commList.Add(":OUTP:OFFS ON\r");
            commList.Add(":VOLT:MOD FIX\r");

            if (level == 1 || level == 2) commList.Add(":VOLT 37\r");
            else if (level == 3) commList.Add(":VOLT 55\r");
            else commList.Add(":VOLT 112\r");

            commList.Add(":TRIG:TIM:MOD FIX\r");
            commList.Add(":TRIG:TIM:INT 0.2\r");
            commList.Add(":OUTP:RI OFF\r");
            commList.Add(":TRIG:COUN 500\r");
            commList.Add(":INIT\r");

            return commList;
        }

        public static ArrayList Pulse2c_Comm_12V(int level)
        {
            ArrayList commList = new ArrayList();

            commList.Add(":INST:SEL P2\r");
            commList.Add(":PULS:TRAN 1E-06\r");
            commList.Add(":OUTP:IMP 2\r");
            commList.Add(":PULS:WIDT 5E-05\r");
            commList.Add(":PULS:COUP NPAR\r");
            commList.Add(":OUTP:OFFS:OFFM TIME\r");
            commList.Add(":OUTP:OFFS:OFFM 0.2\r");
            commList.Add(":OUTP:OFFS ON\r");
            commList.Add(":VOLT:MOD FIX\r");

            commList.Add(":VOLT 50\r");

            commList.Add(":TRIG:TIM:MOD FIX\r");
            commList.Add(":TRIG:TIM:INT 1\r");
            commList.Add(":OUTP:RI OFF\r");
            commList.Add(":TRIG:COUN 500\r");
            commList.Add(":INIT\r");

            return commList;
        }

        public static ArrayList Pulse3a_Comm_12V(int level)
        {
            ArrayList commList = new ArrayList();

            commList.Add(":INST:SEL PTHR\r");
            commList.Add(":SOUR:PULS:TFO 0.01\r");
            commList.Add(":PULS:WIDT 1.5E-07\r");
            commList.Add(":TRIG:TIM:MOD FIX\r");
            commList.Add(":TRIG:TIM:INT 0.09\r");
            commList.Add(":OUTP:SWI INT\r");
            commList.Add(":SOUR:PULS:POL INV\r");
            commList.Add(":OUTP:OFFS ON\r");
            commList.Add(":VOLT:MOD FIX\r");

            if (level == 1 || level == 2) commList.Add(":VOLT 112\r");
            else if (level == 3) commList.Add(":VOLT 165\r");
            else commList.Add(":VOLT 220\r");

            commList.Add(":SOUR:PULS:PER:MOD FIX\r");
            commList.Add(":SOUR:PULS:PER:INT 0.0001\r");
            commList.Add(":INIT:CONT 1\r");

            return commList;
        }

        public static ArrayList Pulse3b_Comm_12V(int level)
        {
            ArrayList commList = new ArrayList();

            commList.Add(":INST:SEL PTHR\r");
            commList.Add(":SOUR:PULS:TFO 0.01\r");
            commList.Add(":PULS:WIDT 1.5E-07\r");
            commList.Add(":TRIG:TIM:MOD FIX\r");
            commList.Add(":TRIG:TIM:INT 0.09\r");
            commList.Add(":OUTP:SWI INT\r");
            commList.Add(":SOUR:PULS:POL NORM\r");
            commList.Add(":OUTP:OFFS ON\r");
            commList.Add(":VOLT:MOD FIX\r");

            if (level == 1 || level == 2) commList.Add(":VOLT 75\r");
            else if (level == 3) commList.Add(":VOLT 112\r");
            else commList.Add(":VOLT 150\r");

            commList.Add(":SOUR:PULS:PER:MOD FIX\r");
            commList.Add(":SOUR:PULS:PER:INT 0.0001\r");
            commList.Add(":INIT:CONT 1\r");

            return commList;
        }

        public static ArrayList Fast_a_CCC()
        {
            ArrayList commList = new ArrayList();

            commList.Add(":INST:SEL PTHR\r");
            commList.Add(":SOUR:PULS:TFO 0.01\r");
            commList.Add(":PULS:WIDT 1.5E-07\r");
            commList.Add(":TRIG:TIM:MOD FIX\r");
            commList.Add(":TRIG:TIM:INT 0.09\r");
            commList.Add(":OUTP:SWI EXT\r");
            commList.Add(":SOUR:PULS:POL INV\r");
            commList.Add(":OUTP:OFFS ON\r");
            commList.Add(":VOLT:MOD FIX\r");

            commList.Add(":VOLT 60\r");

            commList.Add(":SOUR:PULS:PER:MOD FIX\r");
            commList.Add(":SOUR:PULS:PER:INT 0.0001\r");
            commList.Add(":INIT:CONT 1\r");

            return commList;
        }

        public static ArrayList Fast_b_CCC()
        {
            ArrayList commList = new ArrayList();

            commList.Add(":INST:SEL PTHR\r");
            commList.Add(":SOUR:PULS:TFO 0.01\r");
            commList.Add(":PULS:WIDT 1.5E-07\r");
            commList.Add(":TRIG:TIM:MOD FIX\r");
            commList.Add(":TRIG:TIM:INT 0.09\r");
            commList.Add(":OUTP:SWI EXT\r");
            commList.Add(":SOUR:PULS:POL NORM\r");
            commList.Add(":OUTP:OFFS ON\r");
            commList.Add(":VOLT:MOD FIX\r");

            commList.Add(":VOLT 40\r");

            commList.Add(":SOUR:PULS:PER:MOD FIX\r");
            commList.Add(":SOUR:PULS:PER:INT 0.0001\r");
            commList.Add(":INIT:CONT 1\r");

            return commList;
        }

        public static ArrayList Slow_Plus_ICC()
        {
            ArrayList commList = new ArrayList();

            commList.Add(":INST:SEL P2\r");
            commList.Add(":PULS:TRAN 1E-06\r");
            commList.Add(":OUTP:IMP 2\r");
            commList.Add(":PULS:WIDT 7E-06\r");
            commList.Add(":PULS:COUP PBNC\r");
            commList.Add(":OUTP:OFFS:OFFM ONALWAYS\r");
            commList.Add(":OUTP:OFFS ON\r");
            commList.Add(":VOLT:MOD FIX\r");

            commList.Add(":VOLT 6\r");

            commList.Add(":TRIG:TIM:MOD FIX\r");
            commList.Add(":TRIG:TIM:INT 0.5\r");
            commList.Add(":OUTP:RI OFF\r");
            commList.Add(":TRIG:COUN 1500\r");
            commList.Add(":INIT\r");

            return commList;
        }
        public static ArrayList Slow_Negative_ICC()
        {
            ArrayList commList = new ArrayList();

            commList.Add(":INST:SEL P2\r");
            commList.Add(":PULS:TRAN 1E-06\r");
            commList.Add(":OUTP:IMP 2\r");
            commList.Add(":PULS:WIDT 7E-06\r");
            commList.Add(":PULS:COUP NBNC\r");
            commList.Add(":OUTP:OFFS:OFFM ONALWAYS\r");
            commList.Add(":OUTP:OFFS ON\r");
            commList.Add(":VOLT:MOD FIX\r");

            commList.Add(":VOLT 6\r");

            commList.Add(":TRIG:TIM:MOD FIX\r");
            commList.Add(":TRIG:TIM:INT 0.5\r");
            commList.Add(":OUTP:RI OFF\r");
            commList.Add(":TRIG:COUN 1500\r");
            commList.Add(":INIT\r");

            return commList;
        }
    }
}
