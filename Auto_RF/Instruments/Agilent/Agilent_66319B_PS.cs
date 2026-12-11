using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//using NationalInstruments.Visa;
using Ivi.Visa;

namespace Auto_RF
{
    class Agilent_66319B_PS
    {
        public static string resourceName = "GPIB0::5::INSTR"; // GPIB adapter 0, Instrument address 20
        public static bool Ret_OK = true;
        public static bool Ret_NOK = false;
        public static string voltage = "3.8";
        public static string current = "2";

        public bool connect()
        {
            try
            {
                var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession;
                visa.RawIO.Write("*IDN?\n"); // write to instrument
                string res = visa.RawIO.ReadString(); // read from instrument
                Log.ConsoleOutput("Power supply connection is Successful!");
                return Ret_OK;
            }
            catch
            {
                Log.ConsoleOutput("Power supply connection is failed!");
                return Ret_NOK;
            }
            
        }

        public void outputOn()
        {
            var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession;
            visa.RawIO.Write("OUTP 1");         
            Log.ConsoleOutput("Power supply output on");
        }

        public void outputOff()
        {
            var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession;
            visa.RawIO.Write("OUTP 0");
            Log.ConsoleOutput("Power supply output off");
        }

        public void reset()
        {
            var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession;
            visa.RawIO.Write("*RST");
            Log.ConsoleOutput("Reset Power supply");
        }

        public void setVoltage()
        { 
            string cmd = "VOLT " + voltage;

            var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession;
            visa.RawIO.Write(cmd);
            Log.ConsoleOutput("Set Voltage : " + voltage + "V");
        }

        public void setCurrent()
        {
            string cmd = "CURR " + current;

            var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession;
            visa.RawIO.Write(cmd);
            Log.ConsoleOutput("Set Current : " + current + "A");
        }
    }
}
