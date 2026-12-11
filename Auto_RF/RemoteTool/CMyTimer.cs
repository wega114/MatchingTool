using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Auto_RF
{
    public class CMyTimer : IMyTimer
    {


        static AutoResetEvent TimerEvent = new AutoResetEvent(false);

        static AutoResetEvent DelayTimerEvent = new AutoResetEvent(false);

        public static void Delay(int ms)
        {
            int start_time = Environment.TickCount;
            int past_time = 0;

            while ((past_time = (Environment.TickCount - start_time)) < ms)
            {
                Thread.Sleep(ms - past_time);
            }
        }

        /// <summary>
        /// Wait for N million seconds
        /// </summary>
        /// <param name="msec">
        /// million seconds
        /// </param>
        public void Sleep(int ms)
        {
            CMyTimer.WaitMS(ms);
        }

        /// <summary>
        /// 使用等待 Event 的方式來做 Delay 的效果
        /// </summary>
        /// <param name="ms"> 要等待的時間長度，單位: ms</param>
        static public void WaitMS(int ms)
        {
            DelayTimerEvent.Reset();
            DelayTimerEvent.WaitOne(ms);
        }


        static public void WaitSecByEvent(int sec)
        {

            TimerEvent.Reset();
            TimerEvent.WaitOne(sec * 1000, true);

        }

        static public void StopWaitSecByEvent()
        {

            TimerEvent.Set();
            DelayTimerEvent.Set();

        }

        static public string GetTimeStamp()
        {
            DateTime n = DateTime.Now;

            return string.Format("{0:D2}/{1:D2} {2:D2}:{3:D2}:{4:D2}", n.Month, n.Day, n.Hour, n.Minute, n.Second);

        }
    }
}
