using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Auto_RF
{
    class Log
    {
              
        static ConsoleOutputDelegate pConsoleOutputDelegate = null;

        public static void SetConsoleOutputDelegate(ConsoleOutputDelegate console_output_delegate)
        {
            pConsoleOutputDelegate = console_output_delegate;
        }

        public static void ConsoleOutput(String msg_text)
        {
            if (pConsoleOutputDelegate == null) return;

            pConsoleOutputDelegate(msg_text);

        }
    }

    public delegate void ConsoleOutputDelegate(string msg_text);
}
