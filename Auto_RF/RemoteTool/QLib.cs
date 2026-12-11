using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Threading;

namespace Auto_RF
{
    public class QLib
    {

        UInt32 phoneHandle;

        // Request and response buffers used by the send sync command.
        private bool initialized = false;

        private LibraryModeEnum libraryMode = LibraryModeEnum.QPST;

        public static int port = 0;
        List<FTM_RF_Mode_Enum> LTEband = new List<FTM_RF_Mode_Enum> { FTM_RF_Mode_Enum.PHONE_MODE_LTE_B1, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B2, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B3, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B4, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B5, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B7, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B8, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B9, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B10, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B11, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B12, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B13, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B14
        , FTM_RF_Mode_Enum.PHONE_MODE_LTE_B17, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B18, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B19, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B20, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B21, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B22, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B24, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B25, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B26, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B27, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B28, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B28, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B28, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B29, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B30
        , FTM_RF_Mode_Enum.PHONE_MODE_LTE_B31, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B32, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B33, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B34, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B35, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B36, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B37, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B38, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B39, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B40, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B41, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B42, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B43, FTM_RF_Mode_Enum.PHONE_MODE_MAX
        , FTM_RF_Mode_Enum.PHONE_MODE_LTE_B45, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B46, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B47, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B48, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B66, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX
        , FTM_RF_Mode_Enum.PHONE_MODE_LTE_B71, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B72, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B73, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B85, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX};

        public static int[] TxChannel = { 18300, 18900, 19575, 20175, 20525, 21100, 21625, 21975, 22450, 22850, 23095, 23230, 23330, 23790, 23925, 24075, 24300, 24525, 25000, 25870, 26365, 26865, 27125, 27435, 27210, 27659, 0, 27710, 27785, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 131522, 132322, 0, 132822, 0, 133047, 133297, 133497, 133547, 133787, 0, 0, 134092, 0, 134207 };
        public bool LTE_FTM_RF_Tx()
        {
            //int port = 11;
            bool ret = false;
            string logFileName = @"D:\filelog.txt";
            

            if (port == 0)
            {
                Log.ConsoleOutput("COM port not found!");
                return false;
            }
            DisconnectAllServers();
            Log.ConsoleOutput("ConnectToServer(" + port.ToString() + ")");
            ret = ConnectToServer(port, TargetType.QLIB_TARGET_TYPE_MSM_MDM, libraryMode);
            if (ret == false)
            {
                Log.ConsoleOutput("QLib connect fail.");
                return false;
            }
            StopLogging();
            StartLogging(logFileName);
            Thread.Sleep(1000);

            FTM_SET_CAL_MODE(1);
            DIAG_CONTROL_F(mode_enum_type.MODE_FTM_F, 1000);

            if (IsFTM_Mode() == false)
            {
                Log.ConsoleOutput("FTM Mode fail.");
                return false;
            }

            if (LTEband[shareArea.BandSelectIndex] == FTM_RF_Mode_Enum.PHONE_MODE_MAX)
            {
                Log.ConsoleOutput("Not support "+ shareArea.bandName);
                return false;
            }
            Log.ConsoleOutput("SetMode(" + LTEband[shareArea.BandSelectIndex].ToString() + ")");
            SetMode(LTEband[shareArea.BandSelectIndex]);

            //0 - RFCOM_BW_LTE_1P4MHz 1 - RFCOM_BW_LTE_3MHz 2 - RFCOM_BW_LTE_5MHz 3 - RFCOM_BW_LTE_10MHz 4 - RFCOM_BW_LTE_15MHz 5 - RFCOM_BW_LTE_20MHz
            LTESetTxBandwidth(3);
            LTESetRxBandwidth(3);
            Log.ConsoleOutput("Set_CHAN(" + TxChannel[shareArea.BandSelectIndex].ToString() + ")");
            Set_CHAN((UInt32)TxChannel[shareArea.BandSelectIndex]);
            return true;
        }

        /// <summary>
        /// Set to calibaration mode
        /// </summary>
        /// <param name="iCalState"></param>
        public void FTM_SET_CAL_MODE(UInt16 iCalState)
        {
            if (QLIB_FTM_SET_CALIBRATION_STATE(phoneHandle, iCalState) == 0)//1---cal state
            {
                Log.ConsoleOutput("Fail to set to cal mode");
            }
        }

        /// <summary>
        /// Set Channel
        /// </summary>
        /// <param name="iChannel"></param>
        public void Set_CHAN(UInt32 iChannel)
        {
            if (QLIB_FTM_SET_CHAN(phoneHandle, iChannel) == 0)
            {
                Log.ConsoleOutput("Error setting CH to the phone");
            }
        }

        /// <summary>
        /// This command is used to set LTE RX band width
        /// </summary>
        public void LTESetRxBandwidth(ushort itxChanBW)
        {
            if (QLIB_FTM_LTE_SET_RX_BANDWIDTH(phoneHandle, itxChanBW) == 0)
            {
                Log.ConsoleOutput("Fail to set LTE Rx bandwidth: " + itxChanBW);
            }
        }

        /// <summary>
        /// This command is used to set LTE TX band width
        /// </summary>
        public void LTESetTxBandwidth(ushort itxChanBW)
        {
            if (QLIB_FTM_LTE_SET_TX_BANDWIDTH(phoneHandle, itxChanBW) == 0)
            {
                Log.ConsoleOutput("Fail to set LTE Tx bandwidth: " + itxChanBW);
            }
        }

        /// <summary>
        /// Set FTM mode
        /// </summary>
        /// <param name="mode"></param>
        public void SetMode(FTM_RF_Mode_Enum mode)
        {
            if (QLIB_FTM_SET_MODE(phoneHandle, (short)mode) == 0)
            {
                Log.ConsoleOutput("Error setting RF Mode in the phone");
            }
        }

        public bool FTM_StateConfirm()
        {
            ulong iPhoneMode = 0;
            if (!IsFTM_Mode())
            {
                //throw new PhoneException("QLIB_GetPhoneOperatingMode Failed");
                if (iPhoneMode != 1)
                {
                    if (QLIB_DIAG_CONTROL_F(phoneHandle, (int) mode_enum_type.MODE_FTM_F) == 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// To check whether the phone is in FTM Mode.
        /// This functions needs to return a bool.
        /// </summary>
        /// <returns>True= Phone is in FTM Mode, False otherwise</returns>
        public bool IsFTM_Mode()
        {
            byte[] FTMMode = new byte[1];
            bool result = false;
            QLIB_IsFTM_Mode(phoneHandle, FTMMode);
            if (FTMMode[0] == 1)
            {
                result = true;
            }
            else
            {
                result = false;
            }
            return result;
        }

        public void DIAG_CONTROL_F(mode_enum_type mode, int resetdelay)
        {
            if (QLIB_DIAG_CONTROL_F(phoneHandle, (int) mode) == 0)
            {
                Log.ConsoleOutput("Error in QTA.Phone.ModeControl :Error in setting phone mode to " + mode.ToString());
            }
            //Sleep for the specified time
            Thread.Sleep(resetdelay);
        }

        public void StartLogging(string logFileName)
        {
            byte[] ByteArray = System.Text.Encoding.ASCII.GetBytes(logFileName);
            if (QLIB_StartLogging(phoneHandle, logFileName) == 0)
            {
                Log.ConsoleOutput("Error starting QLIB Text Logging");
            }
        }

        public void StopLogging()
        {
            if (QLIB_StopLogging(phoneHandle) == 0)
            {
                Log.ConsoleOutput("Error stopping QLIB Text Logging");
            }
        }

        LibraryModeEnum QMSLLibraryMode
        {
            set
            { libraryMode = value; }
            get
            { return libraryMode; }
        }

        

        public bool ConnectToServer(int comPortNum, TargetType targetType, LibraryModeEnum libModeType)
        {
            try
            {
                QMSLLibraryMode = libModeType;

                QLIB_SetTargetType((byte)targetType);

                return connectToServerAutoDetect((uint)comPortNum);
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public bool connectToServerAutoDetect(uint comPort)
        {
            //for the com port
            ushort[] physicalPort = new ushort[1];
            if (!initialized)
            {
                //initialize the phone handle to zero
                phoneHandle = 0;

                // Set the library mode. The default mode is QPST. 
                // If we want to set the library mode to QPhoneMS then call SetLibraryMode
                // to set the QMSLLibraryMode property prior to calling this function.
                QLIB_SetLibraryMode((byte)QMSLLibraryMode);

                // Start the thread on the desired COM port
                phoneHandle = QLIB_ConnectServer(comPort);

                if (phoneHandle != 0)
                {
                    //string logFile = string.Format("C:\\Factory_log{0}.txt", comPort);
                    //QLIB_StartLogging(phoneHandle, logFile);
                    QLIB_GetComPortNumber(phoneHandle, physicalPort);
                    comPortNum = physicalPort[0];
                    initialized = true;

                    resourceID = "COM" + comPortNum.ToString();

                    // See if we have this handle in the resource list
                    if (resourceList.ContainsKey(resourceID) == false)
                    {
                        // If not, add it
                        contextInfo cInfo = new contextInfo();
                        cInfo.phoneHandle = phoneHandle;
                        cInfo.hUserhandle = (IntPtr)0;
                        resourceList.Add(resourceID, cInfo);
                        return true;
                    }
                    return true;
                }
                else
                {
                    Log.ConsoleOutput("Could not connect to the COMPORT");
                    return false;
                }
            }
            return false;
        }

        public void DisconnectToServer()
        {
            try
            {
                QLIB_DisconnectServer(phoneHandle);
                initialized = false;
                resourceList.Remove(resourceID);   // clear the resource list
            }
            catch (Exception)
            {
                initialized = false;
            }

        }

       

        public void DisconnectAllServers()
        {
            initialized = false;
            QLIB_DisconnectAllServers();

            resourceList.Clear();   // clear the resource list
        }

        struct contextInfo
        {
            public UInt32 phoneHandle;
            public IntPtr hUserhandle;
        }
        Dictionary<string, contextInfo> resourceList = new Dictionary<string, contextInfo>();

        //comport
        private uint comPortNum;
        /// <summary>
        /// Com Port number of connected phone.
        /// </summary>
        uint ComPortNum
        {
            get
            {
                return comPortNum;
            }
        }

        // Resource ID
        private string resourceID;
        const string qmslDllName = "QMSL_MSVC10R.dll";

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_CALIBRATION_STATE(UInt32 hResourceContext, ushort iCalState);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern UInt32 QLIB_ConnectServer(uint comPort);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_DisconnectServer(UInt32 hResourceContext);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_DisconnectAllServers();

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_GetComPortNumber(UInt32 hResourceContext, ushort[] physicalPort);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_IsFTM_Mode(UInt32 hResourceContext, byte[] isFTMMode);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern void QLIB_SetLibraryMode(byte useQPST);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern void QLIB_SetTargetType(byte targetType);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_IsPhoneConnected(UInt32 hResourceContext);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_StopLogging(UInt32 hResourceContext);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_SetPhoneLoggingState(UInt32 hResourceContext, [MarshalAs(UnmanagedType.U1)] bool enableLogging);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_StartLogging(UInt32 hResourceContext, string logFile);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_CONTROL_F(UInt32 hResourceContext, int mode);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_MODE(UInt32 hResourceContext, short mdeId);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_LTE_SET_TX_BANDWIDTH(UInt32 hResourceContext, ushort itxChanBW);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_LTE_SET_RX_BANDWIDTH(UInt32 hResourceContext, ushort itxChanBW);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_CHAN(UInt32 hResourceContext, UInt32 iChannel);

        public enum TargetType
        {
            QLIB_TARGET_TYPE_MSM_MDM = 0,       // The target supports WWAN modem.   
            QLIB_TARGET_TYPE_APQ = 1,           // Application processor only type target (APQ).  No WWAN modem
            QLIB_TARGET_TYPE_MAX_INVALID = 2   // The invalid target type
        }
    }
}
