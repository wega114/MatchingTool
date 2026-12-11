using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Collections;


namespace Auto_RF
{
    public class QRCT
    {
        public static int Ret_OK = 0;
        public static int Ret_NOK = 1;
        public static int Continue = 2;
        public static int QRCT_Status = 0;
        
        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(int hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
        [DllImport("user32.dll")]
        public static extern int GetSystemMetrics(int screensize);
        public const int SM_CXSCREEN = 0;
        public const int SM_CYSCREEN = 1;
        private static IntPtr HWND_TOP = IntPtr.Zero;
        private const int SWP_SHOWWINDOW = 64;

        int w;
        int h;
        [DllImport("user32.dll")]
        private static extern int ShowWindow(int hwnd, int command);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        struct DEVMODE
        {
            public const int DM_DISPLAYFREQUENCY = 0x400000;
            public const int DM_PELSWIDTH = 0x80000;
            public const int DM_PELSHEIGHT = 0x100000;
            private const int CCHDEVICENAME = 32;
            private const int CCHFORMNAME = 32;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = CCHDEVICENAME)]
            public string dmDeviceName;
            public short dmSpecVersion;
            public short dmDriverVersion;
            public short dmSize;
            public short dmDriverExtra;
            public int dmFields;
            public int dmPositionX;
            public int dmPositionY;
            public DMDO dmDisplayOrientation;
            public int dmDisplayFixedOutput;
            public short dmColor;
            public short dmDuplex;
            public short dmYResolution;
            public short dmTTOption;
            public short dmCollate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = CCHFORMNAME)]
            public string dmFormName;
            public short dmLogPixels;
            public int dmBitsPerPel;
            public int dmPelsWidth;
            public int dmPelsHeight;
            public int dmDisplayFlags;
            public int dmDisplayFrequency;
            public int dmICMMethod;
            public int dmICMIntent;
            public int dmMediaType;
            public int dmDitherType;
            public int dmReserved1;
            public int dmReserved2;
            public int dmPanningWidth;
            public int dmPanningHeight;
        }
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        static extern int ChangeDisplaySettings([In] ref DEVMODE lpDevMode, int dwFlags);

        public enum DMDO
        {
            DEFAULT = 0,
            D90 = 1,
            D180 = 2,
            D270 = 3
        }

        private void change(int intWidth, int intHeight, int intFrequency)
        {
            long RetVal = 0;
            DEVMODE dm = new DEVMODE();
            dm.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
            dm.dmPelsWidth = intWidth;
            dm.dmPelsHeight = intHeight;
            dm.dmDisplayFrequency = intFrequency;
            dm.dmFields = DEVMODE.DM_PELSWIDTH | DEVMODE.DM_PELSHEIGHT | DEVMODE.DM_DISPLAYFREQUENCY;
            RetVal = ChangeDisplaySettings(ref dm, 0);
            w = intWidth;
            h = intHeight;
        }


        public int QRCT_RC_setting()
        {
            switch (QRCT_Status)
            {
                case 0:
                    Console.WriteLine("0:Open(); --> 1");
                    Open();
                    QRCT_Status = 1;
                    break;
                case 1:
                    //MessageBox.Show("test");
                    Console.WriteLine("1:select_Target_LibMode();--> 2");
                    MaxWindow("Qualcomm Radio Control Tool");
                    select_Target_LibMode();
                    QRCT_Status = 2;
                    break;
                case 2:
                    if (select_COM() == Ret_OK)
                    {
                        Console.WriteLine("2:select_COM()==Ret_OK -->3");
                        QRCT_Status = 3;
                    }
                    else
                    {
                        Console.WriteLine("2:select_COM()==Ret_NOK -->9");
                        QRCT_Status = 9;
                    }
                    break;

                case 3:
                    if (connect_Button_click() == Ret_OK)
                    {
                        Console.WriteLine("3:connect_Button_click() == Ret_OK -->4");
                        QRCT_Status = 4;
                    }
                    else
                    {
                        Console.WriteLine("3:connect_Button_click() == Ret_NOK -->2");
                        connect_Button_click();//disconnect 
                        QRCT_Status = 2;
                    }
                    break;
                case 4:
                    if (FTM_Button_click() == Ret_OK)
                    {
                        Console.WriteLine("4:FTM_Button_click() == Ret_OK-->5");
                        QRCT_Status = 5;
                    }
                    else
                    {
                        Console.WriteLine("4:FTM_Button_click() == Ret_NOK-->2");
                        connect_Button_click();//disconnect
                        QRCT_Status = 2;
                    }
                    break;
                case 5:
                    Console.WriteLine("5:select_Category();,click_API();-->6");
                    select_Category_click_API();
                    QRCT_Status = 6;
                    break;
                case 6:
                    if (isConfigExist() == Ret_OK)
                    {
                        Console.WriteLine("6:isConfigExist() == Ret_OK -->8");
                        QRCT_Status = 8;
                    }
                    else
                    {
                        Console.WriteLine("6:isConfigExist() == Ret_NOK -->7");
                        QRCT_Status = 7;
                    }
                    break;
                case 7:
                    Console.WriteLine("7:Query();-->6");
                    Query();
                    QRCT_Status = 6;
                    break;
                case 8:
                    Console.WriteLine("8:setRadioConfig();-->return ");
                    QRCT_Status = 0;
                    setRadioConfig();
                    MinWindow("Qualcomm Radio Control Tool");
                    int ret = isRadioConfigOK();
                    Console.WriteLine(ret);
                    //bringToFront("Form1");
                    
                    return ret;
                case 9:
                    Console.WriteLine("9:Close();-->return");
                    Close();
                    QRCT_Status = 0;
                    MinWindow("Qualcomm Radio Control Tool");
                    bringToFront("Form1");
                    return Ret_NOK;
                default:
                    Console.WriteLine("輸入錯誤…-->0");
                    QRCT_Status = 0;
                    break;
            }
            bringToFront("Qualcomm Radio Control Tool");
            return Continue;
        }

        public int QRCT_FTMRF_setting()
        {
            switch (QRCT_Status)
            {
                case 0:
                    Console.WriteLine("0:Open(); --> 1");
                    Open();
                    QRCT_Status = 1;
                    break;
                case 1:
                    //MessageBox.Show("test");
                    Console.WriteLine("1:select_Target_LibMode();--> 2");
                    MaxWindow("Qualcomm Radio Control Tool");
                    select_Target_LibMode();
                    QRCT_Status = 2;
                    break;
                case 2:
                    if (select_COM() == Ret_OK)
                    {
                        Console.WriteLine("2:select_COM()==Ret_OK -->3");
                        QRCT_Status = 3;
                    }
                    else
                    {
                        Console.WriteLine("2:select_COM()==Ret_NOK -->9");
                        QRCT_Status = 9;
                    }
                    break;

                case 3:
                    if (connect_Button_click() == Ret_OK)
                    {
                        Console.WriteLine("3:connect_Button_click() == Ret_OK -->4");
                        QRCT_Status = 4;
                    }
                    else
                    {
                        Console.WriteLine("3:connect_Button_click() == Ret_NOK -->2");
                        connect_Button_click();//disconnect 
                        QRCT_Status = 2;
                    }
                    break;
                case 4:
                    if (FTM_Button_click() == Ret_OK)
                    {
                        Console.WriteLine("4:FTM_Button_click() == Ret_OK-->5");
                        QRCT_Status = 5;
                    }
                    else
                    {
                        Console.WriteLine("4:FTM_Button_click() == Ret_NOK-->2");
                        connect_Button_click();//disconnect
                        QRCT_Status = 2;
                    }
                    break;
                case 5:
                    Console.WriteLine("5:select_Category();,click_API();-->6");
                    select_Category_click_API_FTM();
                    QRCT_Status = 6;
                    break;
                case 6:
                    Console.WriteLine("6:setting();-->return ");
                    QRCT_Status = 0;
                    setFTM_RF();
                    MinWindow("Qualcomm Radio Control Tool");
                    return Ret_OK;
                case 9:
                    Console.WriteLine("9:Close();-->return");
                    Close();
                    QRCT_Status = 0;
                    MinWindow("Qualcomm Radio Control Tool");
                    bringToFront("Form1");
                    return Ret_NOK;
                default:
                    Console.WriteLine("輸入錯誤…-->0");
                    QRCT_Status = 0;
                    break;
            }
            bringToFront("Qualcomm Radio Control Tool");
            return Continue;
        }
        //start & max & must only one QRCT
        public Process QRCT_t;
        public void Open()
        {
            
            QRCT_t = new Process();

            Process[] processes = Process.GetProcessesByName("QRCT");
            foreach (Process p in processes)
            {
                bringToFront("Qualcomm Radio Control Tool");
                pythonCommand("disconnect");
                //Console.WriteLine(Process.GetCurrentProcess().Id);
                p.CloseMainWindow();
                p.WaitForExit(1000);
            }
            string fileName = shareArea.Location_2_project + @"cfg\QRCT\QRCT_log.txt";
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
            }
            QRCT_t.StartInfo.FileName = "QRCT.exe";
            QRCT_t.Start();
            QRCT_t.WaitForExit(5000);
        }
        public void getQRCTprocess()
        {
            QRCT_t = new Process();

            Process[] processes = Process.GetProcessesByName("QRCT");
            foreach (Process p in processes)
            {
                //Console.WriteLine(Process.GetCurrentProcess().Id);
                QRCT_t = p;
            }
        }
        //close one QRCT
        private void Close()
        {

        }

        private void select_Target_LibMode()
        {
            pythonCommand("Target_LibMode");
        }

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool BringWindowToTop(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("USER32.DLL", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindow(String lpClassName, String lpWindowName);

        public static void bringToFront(string title)
        {
            // Get a handle to the Calculator application.
            IntPtr handle = FindWindow(null, title);
            // Verify that Calculator is a running process.
            Console.WriteLine(title);
            if (handle == IntPtr.Zero)
            {
                return;
            }
            BringWindowToTop(handle); // 將視窗浮在最上層
            
        }

        public static void MaxWindow(string title)
        {
            IntPtr handle = FindWindow(null, title);
            // Verify that Calculator is a running process.
            if (handle == IntPtr.Zero)
            {
                return;
            }
            ShowWindow(handle, 3); // 將視窗最大化
        }

        public static void MinWindow(string title)
        {
            IntPtr handle = FindWindow(null, title);
            // Verify that Calculator is a running process.
            if (handle == IntPtr.Zero)
            {
                return;
            }
            ShowWindow(handle, 6); // 將視窗最小化
        }

        private int select_COM()
        {
            return pythonCommand("COMselect");
        }

        private int connect_Button_click()
        {
            pythonCommand("buttonConn");
            if (isConnected() == Ret_OK)
                return Ret_OK;
            else
                return Ret_NOK;
        }

        private int isConnected()
        {
            string lastStr = getStatus();

            var values = lastStr.Split(':');

            Console.WriteLine(values[values.Length - 1].ToString());
            if (string.Compare(values[values.Length - 1].ToString(), " Connected") == 0)
            {
                return Ret_OK;
            }
            else
            {
                return Ret_NOK;
            }
        }

        private string getStatus()
        {
            string fileName = shareArea.Location_2_project + @"cfg\QRCT\QRCT_log.txt";
            string[] strRead;
            string lastStr = "";

            try
            {
                strRead = File.ReadAllLines(fileName);
                foreach (var item in strRead)
                {
                    lastStr = item;
                }
                File.Delete(fileName);
            }
            catch (InvalidCastException e)
            {
                if (e.Source != null) 
                    Console.WriteLine("IOException source: {0}", e.Source);
                return lastStr;
            }
            return lastStr;
        }

        private int FTM_Button_click()
        {
            pythonCommand("buttonFTM");
            if (isFTM() == Ret_OK)
                return Ret_OK;
            else
                return Ret_NOK;
        }

        private int isFTM()
        {
            string lastStr = getStatus();

            var values = lastStr.Split(':');

            Console.WriteLine(values[values.Length - 2].ToString());
            if (string.Compare(values[values.Length - 2].ToString(), " Success") == 0)
            {
                return Ret_OK;
            }
            else
            {
                return Ret_NOK;
            }
        }

        private void select_Category_click_API()
        {
            pythonCommand("Category_API");
        }
        private void select_Category_click_API_FTM()
        {
            pythonCommand("Category_API_new");
        }

        private int isConfigExist()
        {

            string fileName = shareArea.Location_2_project + @"cfg\QRCT\" + shareArea.bandName + ".qstate";
            Console.WriteLine(fileName);
            if (!File.Exists(fileName))
            {
                return Ret_NOK;
            }
            return Ret_OK;
        }
        private void Query()
        {
            QueryConfigModify(shareArea.BandSelectIndex);
            pythonCommand("query");
            ConfigFileModify();
        }

        private int pythonCommand(string script)
        { 
            try
            {
                QRCT_t.StartInfo.FileName = script + ".pyw";
                QRCT_t.StartInfo.CreateNoWindow = true;
                QRCT_t.Start();
                QRCT_t.WaitForExit();
                return Ret_OK;
            }
            catch (InvalidCastException e)
            {
                if (e.Source != null)
                    Console.WriteLine("IOException source: {0}", e.Source);
                return Ret_NOK;
            }
        }
        public static string[] bandMap = {"0", "1","2","3","4","6","7","8","9","10","11","12","13","16","17","18","19","20","21","23","24","25","26","27","27","27","28","29","30","31","32","33","34","35","36","37","38","39","40","40","41","42","43","N","44","45","46","47","N","N","N","48","N","49","50","51","N","N","52","53","N","54","N","N","N", "N", "N" };
        public static string[] RxChannel = {"300","900","1200","1950","2525","3100","3625","3975","4450","4850","5095","5230","5330","5790","8925","6075","6300","6525","7000","7870","8365","8865","9125","9435","N","N","9715","9820","9895","10140","36100","36275","36650","37250","37650","38000","38450","39150","40620","N","42590","44590","46090","46690","50665","54890","55990","57490","58665","59115","59640","60197","65986","66886","67436","67686","68086","68461","68761","68961","69011","69251","69891","70341","70456","N","70571"};
        public static string[] TxChannel = { "18300","18900","19575","20175","20525","21100","21625","21975","22450","22850","23095","23230","23330","23790","23925","24075","24300","24525","25000","25870","26365","26865","27125","27435","N","N","N","27710","27785","N","N","N","N","N","N","N","N","N","N","N","N","N","N","N","N","N","N","N","N","N","N","N","131522","132322","N","132822","N","133047","133297","133497","133547","133787","N","N","134092","N","134207"};
        
        private void QueryConfigModify(int Band)
        {
            string fileName = shareArea.Location_2_project + @"cfg\QRCT\Query.qstate";

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(fileName);
            XmlNode memberlist = xmlDoc.SelectSingleNode("Macro");
            XmlNodeList nodelist = memberlist.ChildNodes;

            nodelist[3].ChildNodes[23].InnerText = bandMap[Band];
            nodelist[4].ChildNodes[23].InnerText = "0";
            nodelist[5].ChildNodes[23].InnerText = "0";
            //Console.WriteLine(nodelist[3].ChildNodes[23].InnerText);
            xmlDoc.Save(fileName);

        }

        private void ConfigFileModify()
        {
            string[] config = new string[9];
            string NewConfigName = shareArea.Location_2_project + @"cfg\QRCT\" + shareArea.bandName + ".qstate";
            string LTEConfig = shareArea.Location_2_project + @"cfg\QRCT\LTE.qstate";
            File.Copy(LTEConfig, NewConfigName,true);

            config = ReadQueryValue();

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(NewConfigName);
            XmlNode memberlist = xmlDoc.SelectSingleNode("Macro");
            XmlNodeList nodelist = memberlist.ChildNodes;

            nodelist[3].ChildNodes[23].InnerText = bandMap[shareArea.BandSelectIndex];
            nodelist[4].ChildNodes[23].InnerText = "0";
            nodelist[5].ChildNodes[23].InnerText = "0";

            nodelist[8].ChildNodes[22].InnerText = config[6];
            nodelist[9].ChildNodes[22].InnerText = config[7];
            nodelist[10].ChildNodes[22].InnerText = config[8];
            nodelist[14].ChildNodes[22].InnerText = bandMap[shareArea.BandSelectIndex];
            nodelist[15].ChildNodes[22].InnerText = TxChannel[shareArea.BandSelectIndex];
            nodelist[19].ChildNodes[22].InnerText = config[0];
            nodelist[20].ChildNodes[22].InnerText = config[1];
            nodelist[21].ChildNodes[22].InnerText = config[2];
            nodelist[31].ChildNodes[22].InnerText = config[3];
            nodelist[32].ChildNodes[22].InnerText = config[4];
            nodelist[33].ChildNodes[22].InnerText = config[5];
            nodelist[67].ChildNodes[22].InnerText = bandMap[shareArea.BandSelectIndex];
            nodelist[68].ChildNodes[22].InnerText = RxChannel[shareArea.BandSelectIndex];

            xmlDoc.Save(NewConfigName);
            File.Copy(NewConfigName, LTEConfig, true);
            

        }

        private string[] ReadQueryValue()
        {
            char[] a = { '0', '1', '2' };
            int i = 0, j = 0;
            string[] config = new string[9];
            XmlDocument xmlDoc = new XmlDocument();

            xmlDoc.Load(shareArea.queryGenerateFile);
            XmlNode memberlist = xmlDoc.SelectSingleNode("FTM_UNIFIED_RF_Path_Info/band_data");
            XmlNodeList nodelist = memberlist.ChildNodes;

            foreach (XmlNode node in nodelist)
            {
                string path_data = node.ChildNodes[1].InnerText;
                char[] aryChar = path_data.ToCharArray();
                if (a[i] == aryChar[10])
                {
                    config[j++] = aryChar[1].ToString();
                    config[j++] = aryChar[2].ToString();
                    config[j++] = aryChar[3].ToString();
                    i++;
                }
            }
            Console.WriteLine(config);
            return config;
        }

        public void setRadioConfig()
        {
            string NewConfigName = shareArea.Location_2_project + @"cfg\QRCT\" + shareArea.bandName + ".qstate";
            string LTEConfig = shareArea.Location_2_project + @"cfg\QRCT\LTE.qstate";

            File.Copy(NewConfigName, LTEConfig, true);
            pythonCommand("SetRadioConfig");    
        }

        public void setFTM_RF()
        {
            string NewConfigName = shareArea.Location_2_project + @"cfg\QRCT\Merlot\" + shareArea.bandName + ".qstate";
            string LTEConfig = shareArea.Location_2_project + @"cfg\QRCT\Merlot\LTE.qstate";
            File.Copy(NewConfigName, LTEConfig, true);
            pythonCommand("setFTMRF");
        }

        public int isRadioConfigOK()
        {

            string lastStr = getStatus();


            var values = lastStr.Split(':');

            Console.WriteLine(values[values.Length - 1].ToString());
            if (string.Compare(values[values.Length - 1].ToString(), " QLIB_FTM_RF_TEST_CMD_RADIO_CONFIGURE(SUCCESS, SUCCESS, 0 )") == 0)
            {
                return Ret_OK;
            }
            else
            {
                return Ret_NOK;
            }
        }

        
    }
}
