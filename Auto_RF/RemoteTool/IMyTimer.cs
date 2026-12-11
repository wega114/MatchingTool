using System;
using System.Collections.Generic;
//using System.Linq;
using System.Text;

namespace Auto_RF
{
    /// <summary>
    /// Timer 相關的功能介面
    /// </summary>
    public interface IMyTimer
    {
        /// <summary>
        /// Wait for N million seconds
        /// </summary>
        /// <param name="msec">
        /// million seconds
        /// </param>
        void Sleep(int msec);
    }
}
