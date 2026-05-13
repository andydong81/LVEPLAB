using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace LFILAB
{
    public static class TestStandard
    {
        public static ArrayList GetTestItemTitle(string testStandard)
        {
            ArrayList al = new ArrayList();

            switch (testStandard)
            {
                case "CI 220":
                    al.Add("Transient Mode");
                    al.Add("Pulse");
                    break;

                case "RI 150":
                    al.Add("Frequency Range (kHz)/ Test level Ipp (A)");
                    break;

                default:
                    break;
            }

            return al;
        }


    }
}
