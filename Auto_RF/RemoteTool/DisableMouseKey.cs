using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Auto_RF
{
    public class HookKeyBoard
    {
        private enum HookType
        {
            WH_CALLWNDPROC = 4, //安裝在系統將訊息傳送到目標視窗過程之前監視郵件的掛鉤過程。
            WH_CALLWNDPROCRET = 12, //安裝在目標視窗過程處理完郵件後監視訊息的掛鉤過程。
            WH_CBT = 5, //安裝接收對 CBT 應用程式有用的通知的掛鉤過程。
            WH_DEBUG = 9, //安裝用於除錯其他掛鉤過程的掛鉤過程。
            WH_FOREGROUNDIDLE = 11, //安裝將在應用程式的前景執行緒即將變為空閒時呼叫的掛鉤過程。此掛鉤對於在空閒時間執行低優先順序任務非常有用。
            WH_GETMESSAGE = 3, //安裝用於監視張貼到訊息佇列的郵件的掛鉤過程。
            WH_HARDWARE = 8, //安裝一個掛接過程, 用於張貼以前由 WH_JOURNALRECORD 掛鉤過程記錄的訊息。
            WH_JOURNALPLAYBACK = 1, //安裝一個掛接過程, 用於張貼以前由 WH_JOURNALRECORD 掛鉤過程記錄的訊息。
            WH_JOURNALRECORD = 0,//安裝用於記錄張貼到系統訊息佇列中的輸入訊息的掛鉤過程。
            WH_KEYBOARD = 2,//安裝監視擊鍵訊息的掛鉤過程。
            WH_MOUSE = 7,//安裝監視滑鼠訊息的掛鉤過程。
            WH_MSGFILTER = (-1), //安裝一個鉤子過程, 用於監視對話方塊、訊息框、選單或滾動條中由於輸入事件而生成的訊息。
            WH_SHELL = 10,//安裝接收對 shell 應用程式有用的通知的掛鉤過程。
            WH_SYSMSGFILTER = 6,//安裝一個鉤子過程, 用於監視對話方塊、訊息框、選單或滾動條中由於輸入事件而生成的訊息。掛鉤過程監視與呼叫執行緒在同一桌面上的所有應用程式的這些訊息。
            WH_KEYBOARD_LL = 13,//安裝用於監視低階鍵盤輸入事件的掛鉤過程。
            WH_MOUSE_LL = 14,//安裝用於監視低級別滑鼠輸入事件的掛鉤過程。
        }

        private const int WM_KEYUP = 0X101;
        private const int WM_SYSKEYUP = 0X105;

        private delegate int HookProc(int nCode, Int32 wParam, IntPtr lParam);

        private int KeyHook;

        private int MouseHook;

        public event KeyEventHandler keyeventhandler;

        [StructLayout(LayoutKind.Sequential)]
        private class KeyBoardHookStruct
        {
            public int vkCode;
            public int scanCode;
            public int flags;
            public int time;
            public int dwExtraInfo;
        }

        //設定鉤子 
        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        private static extern int SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hInstance, int threadId);// 鉤子型別  回撥函式地址  例項控制代碼 執行緒ID

        //解除安裝鉤子 
        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        private static extern bool UnhookWindowsHookEx(int idHook); //要移除的鉤子的控制代碼。此引數是由以前對 SetWindowsHookEx 的呼叫獲取的掛鉤控制代碼。

        [DllImport("kernel32.dll")]
        public static extern IntPtr GetModuleHandle(string name); //獲取程序控制代碼

        [DllImport("user32", EntryPoint = "GetMessage")]
        public static extern int GetMessage(  //呼叫執行緒的訊息佇列裡取得一個訊息並將其放於指定的結構.此函式可取得與指定視窗聯絡的訊息和由PostThreadMessage寄送的執行緒訊息
                        out tagMSG lpMsg,//指向MSG結構的指標，該結構從執行緒的訊息佇列裡接收訊息資訊。
                        IntPtr hwnd,//取得其訊息的視窗的控制代碼。當其值取NULL時，GetMessage為任何屬於呼叫執行緒的視窗檢索訊息，執行緒訊息通過PostThreadMessage寄送給呼叫執行緒。
                        int wMsgFilterMin,//指定被檢索的最小訊息值的整數。
                        int wMsgFilterMax//指定被檢索的最大訊息值的整數。
        );
        [DllImport("user32", EntryPoint = "DispatchMessage")]
        public static extern int DispatchMessage(ref tagMSG lpMsg); //函式將鍵盤訊息轉化

        [DllImport("user32", EntryPoint = "TranslateMessage")]
        public static extern int TranslateMessage(ref tagMSG lpMsg); //函式將訊息傳給窗體函式去處理
        public struct tagMSG
        {
            public int hwnd;
            public uint message;
            public int wParam;
            public long lParam;
            public uint time;
            public int pt;
        }


        public void InstallHook(Form form)
        {
            if (KeyHook.Equals(0))
            {
                HookProc hp = new HookProc(KeyMouseHookProc);
                KeyHook = SetWindowsHookEx((int)HookType.WH_KEYBOARD_LL,
                          hp,
                        GetModuleHandle(System.Diagnostics.Process.GetCurrentProcess().MainModule.ModuleName), 0);
                MouseHook = SetWindowsHookEx((int)HookType.WH_MOUSE_LL, hp,
                    GetModuleHandle(System.Diagnostics.Process.GetCurrentProcess().MainModule.ModuleName), 0);
            }
            if (KeyHook.Equals(0) && MouseHook.Equals(0))
            {
                Hook_Clear();
                throw new Exception("安裝鉤子失敗");
            }
        }

        /// <summary>
        /// 自己想要的資訊處理 
        /// </summary>
        /// <param name="nCode"></param>
        /// <param name="wParam"></param>
        /// <param name="lParam"></param>
        /// <returns></returns>
        private int KeyMouseHookProc(int nCode, Int32 wParam, IntPtr lParam)
        {
            if (keyeventhandler != null && nCode >= 0)
            {
                KeyBoardHookStruct kbh = (KeyBoardHookStruct)Marshal.PtrToStructure(lParam, typeof(KeyBoardHookStruct));
                if ((wParam == WM_KEYUP || wParam == WM_SYSKEYUP))
                {
                    Keys keyData = (Keys)kbh.vkCode;
                    KeyEventArgs e = new KeyEventArgs(keyData);
                    keyeventhandler(this, e);
                }
            }
            return 1;
        }

        //取消鉤子事件 
        public void Hook_Clear()
        {
            bool retKeyboard = true;
            if (!KeyHook.Equals(0) && !MouseHook.Equals(0))
            {
                retKeyboard = UnhookWindowsHookEx(KeyHook);
                if (retKeyboard) retKeyboard = UnhookWindowsHookEx(MouseHook);
            }
            //如果去掉鉤子失敗. 
            if (!retKeyboard) throw new Exception("UnhookWindowsHookEx failed.");
        }
    }
}
