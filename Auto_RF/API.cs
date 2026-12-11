using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Threading;
using QC.QMSLPhone;
using System.Management;
using System.IO.Ports;

namespace Auto_RF
{
    class API
    {
        //============================================ Macro =======================================
        public bool LTE_FTM_RF_Tx(FTM_RF_Mode_Enum mode, UInt32 iChannel, FTM_SecondaryChainMode secChain, ushort irxChanBW, ushort itxChanBW, ulong iModulationType)
        {
            bool ret = false;
            Log.ConsoleOutput("=========Start to set LTE_FTM_RF_Tx===================");
            //Disconnect all DUT
            DisConnectDUT();

            //Connect DUT
            ret = ConnectDUT();
            if (!ret) return false;

            

            //set FTM mode
            ret = DIAG_CONTROL_F(mode_enum_type.MODE_FTM_F, 1000);
            if (!ret) return false;

            if (IsFTM_Mode() == false)
            {
                Log.ConsoleOutput("FTM Mode fail.");
                return false;
            }

            //set calibration mode
            ret = FTM_SET_CAL_MODE(1);
            if (!ret) return false;

            //set band
            ret = SetMode(mode);
            if (!ret) return false;

            //set TX BW
            ret = LTESetTxBandwidth(itxChanBW);
            if (!ret) return false;

            //set RX BW
            ret = LTESetRxBandwidth(irxChanBW);
            if (!ret) return false;

            //set channel
            ret = Set_CHAN(iChannel);
            if (!ret) return false;

            //secondary chain, 1:enable, 0:disable
            ret = FTM_SET_SECONDARY_CHAIN(secChain);
            if (!ret) return false;

            ret = LTESetTxModulation(iModulationType);
            if (!ret) return false;
            Log.ConsoleOutput("=========Set LTE_FTM_RF_Tx OK!===================");
            return true;
            
        }

        public bool LTE_Tx_ON()
        {
            bool ret = false;
            UInt16 iFTM_Error_Code = 0;

            Log.ConsoleOutput("=========Start to set LTE_Tx_ON===================");

            //set TX waveform
            ret = FTM_LTE_SET_TX_WAVEFORM(1, 1, 0, 0);
            if (!ret) return false;

            //set PA range
            ret = Set_CDMA_Set_PA_Range(0);
            if (!ret) return false;

            //set PA state
            ret = FTM_SET_PA_STATE(0, ref iFTM_Error_Code);
            if (!ret) return false;

            //set gain index
            ret = FTM_Set_TX_GAIN_INDEX(1);
            if (!ret) return false;

            //set TX on
            ret = SetTxState(true);
            if (!ret) return false;

            Log.ConsoleOutput("=========Set LTE_Tx_ON OK!===================");
            return true;
        }

        public bool GSM_FTM_RF(FTM_RF_Mode_Enum mode, UInt32 iChannel)
        {
            bool ret = false;
            Log.ConsoleOutput("=========Start to set GSM_FTM_RF===================");
            //Disconnect all DUT
            DisConnectDUT();

            //Connect DUT
            ret = ConnectDUT();
            if (!ret) return false;

            //set calibration mode
            ret = FTM_SET_CAL_MODE(1);
            if (!ret) return false;

            //set FTM mode
            ret = DIAG_CONTROL_F(mode_enum_type.MODE_FTM_F, 1000);
            if (!ret) return false;

            if (IsFTM_Mode() == false)
            {
                Log.ConsoleOutput("FTM Mode fail.");
                return false;
            }

            //set band
            ret = SetMode(mode);
            if (!ret) return false;

            //set channel
            ret = Set_CHAN(iChannel);
            if (!ret) return false;

            //set TX continue
            ret = Set_Transmit_Cont(1, 0, 0, 0, 0);
            if (!ret) return false;

            //set TX on
            ret = SetTxState(true);
            if (!ret) return false;

            Log.ConsoleOutput("=========Set GSM_FTM_RF OK!===================");
            return true;
        }
        //============================================= API==========================================
        public static UInt32 phoneHandle;

        // Request and response buffers used by the send sync command.
        private bool initialized = false;

        private LibraryModeEnum libraryMode = LibraryModeEnum.QPST;
        LibraryModeEnum QMSLLibraryMode
        {
            set
            { libraryMode = value; }
            get
            { return libraryMode; }
        }

        public static int port = 0;
        public bool ConnectDUT()
        {
            bool ret = false;
            Detect_DUT_port();
            if (port == 0)
            {
                Console.WriteLine("COM port not found!");
                return false;
            }

            Console.WriteLine("COM" + port.ToString());
            ret = ConnectToServer(port, TargetType.QLIB_TARGET_TYPE_MSM_MDM, libraryMode);
            if (ret == false)
            {
                Console.WriteLine("QLib connect fail.");
                return false;
            }
            Console.WriteLine("ConnectToServer(" + port.ToString() + ")");
            Console.WriteLine("phoneHandle :" + phoneHandle);
            foreach (var item in resourceList)
            {
                Console.WriteLine("recource id : " + item);
            }
            return true;
        }

        public void DisConnectDUT()
        {
            DisconnectToServer();
            DisconnectAllServers();
            Log.ConsoleOutput("phoneHandle :" + phoneHandle);
            if (resourceList.Count == 0)
            {
                Log.ConsoleOutput("recource id : null");
            }
            else
            {
                foreach (var item in resourceList)
                {
                    Log.ConsoleOutput("recource id : " + item);
                }
            }
        }
        public bool ConnectToServer(int comPortNum, TargetType targetType, LibraryModeEnum libModeType)
        {
            try
            {
                QMSLLibraryMode = libModeType;
                Log.ConsoleOutput("QLIB_SetTargetType(MSM_MDM)");
                QLIB_SetTargetType((byte)targetType);

                return connectToServerAutoDetect((uint)comPortNum);
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public void Detect_DUT_port()
        {
            Log.ConsoleOutput("Waiting for port start");
            string COMport = "";
            while (COMport == "")
            {

                COMport = findComPort();
                if (COMport != "")
                {
                    COMport = COMport.Substring(3);
                    API.port = Int32.Parse(COMport);
                    Log.ConsoleOutput("COM" + API.port.ToString() + " is found.");
                }
            }
        }

        public static List<string> allComPorts = new List<string>();
        public string findComPort()
        {
            string ret = "";
            allComPorts = SerialPort.GetPortNames().ToList();

            ManagementObjectCollection ManObjReturn;
            ManagementObjectSearcher ManObjSearch;

            ManObjSearch = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE ClassGuid=\"{4d36e978-e325-11ce-bfc1-08002be10318}\"");
            ManObjReturn = ManObjSearch.Get();

            foreach (ManagementObject ManObj in ManObjReturn)
            {
                for (int x = 0; x < allComPorts.Count; x++)
                {
                    string name = ManObj["Name"].ToString();
                    string man = ManObj["Manufacturer"].ToString();
                    string port = name.Substring(name.IndexOf("(")).Replace("(", "").Replace(")", "").Replace(" ", "");

                    //AppendMsg("name:" + name);
                    //AppendMsg("port:" + port);
                    Log.ConsoleOutput("port:" + port);
                    if (string.Equals(man, "Qualcomm Incorporated") && string.Compare(port.ToLower(), allComPorts[x].ToLower()) == 0)
                    {
                        Log.ConsoleOutput("ok:" + port);
                        //AppendMsg(allComPorts[x]);
                        ret = allComPorts[x];
                        break;
                    }
                }
            }


            return ret;


        }

        /// <summary>
        /// Set transmit continuously
        /// </summary>
        /// <param name="iSlotNum, iDataSource, iTSCindex, iNumBursts, bIsInfiniteDuration"></param>
        public bool Set_Transmit_Cont(byte iSlotNum, Modulation_Data_Source iDataSource, byte iTSCindex, ulong iNumBursts, IsInfiniteDuration bIsInfiniteDuration)
        {
            Log.ConsoleOutput("SEND: QLIB_FTM_SET_TRANSMIT_CONT(" + iSlotNum + "," + iDataSource + "," + iTSCindex + "," + iNumBursts + "," + bIsInfiniteDuration + ")");
            if (QLIB_FTM_SET_TRANSMIT_CONT(phoneHandle, iSlotNum, iDataSource, iTSCindex, (UInt32)iNumBursts, bIsInfiniteDuration) == 0)
            {
                Log.ConsoleOutput("Error setting transmit continuously (CW mode)");
                return false;
            }
            Log.ConsoleOutput("Success: QLIB_FTM_SET_TRANSMIT_CONT()");
            return true;
        }

        /// <summary>
        /// Set Tx ON/OFF
        /// </summary>
        /// <param name="on_off">true = tx on, false = tx off</param>
        public bool SetTxState(bool onOff)
        {
            if (onOff)
            {
                Log.ConsoleOutput("SEND: QLIB_FTM_SET_TX_ON()");
                if (QLIB_FTM_SET_TX_ON(phoneHandle) == 0)
                {
                    Log.ConsoleOutput("Could not turn ON the TX");
                    return false;
                }
                Log.ConsoleOutput("Success: QLIB_FTM_SET_TX_ON()");
                return true;
            }
            else
            {
                Log.ConsoleOutput("SEND: QLIB_FTM_SET_TX_OFF()");
                if (QLIB_FTM_SET_TX_OFF(phoneHandle) == 0)
                {
                    Log.ConsoleOutput("Could not turn OFF the TX");
                    return false;
                }
                Log.ConsoleOutput("Success: QLIB_FTM_SET_TX_OFF()");
                return true;
            }
        }
        /// <summary>
        /// This API forces the transmitter to use the specified RF gain index.
        /// </summary>
        /// <param name="iSlotNum,iDACinput,mode"></param>

        public bool FTM_Set_TX_GAIN_INDEX(ushort iRgiIndex)
        {
            Log.ConsoleOutput("SEND: QLIB_FTM_SET_TX_GAIN_INDEX(" + iRgiIndex + ")");
            //if (QLIB_FTM_GSM_SET_LINEAR_RGI(phoneHandle, iSlotNum, iRgiIndex, iModeType) == 0)
            if (QLIB_FTM_SET_TX_GAIN_INDEX(phoneHandle, iRgiIndex) == 0)
            {
                Log.ConsoleOutput("Error setting RF gain index");
                return false;
            }
            Log.ConsoleOutput("Success: QLIB_FTM_SET_TX_GAIN_INDEX()");
            return true;
        }

        public bool FTM_SET_PA_STATE(byte iPA_State, ref UInt16 iFTM_Error_Code)
        {
            Log.ConsoleOutput("SEND: QLIB_FTM_SET_PA_STATE(" + iPA_State + ")");
            if (QLIB_FTM_SET_PA_STATE(phoneHandle, iPA_State, ref iFTM_Error_Code) == 0)
            {
                Log.ConsoleOutput("Error setting QLIB_FTM_SET_PA_STATE");
                return false;
            }
            Log.ConsoleOutput("Success: QLIB_FTM_SET_PA_STATE()");
            return true;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="iPArange"></param>
        public bool Set_CDMA_Set_PA_Range(ushort iPArange)
        {
            Log.ConsoleOutput("SEND: QLIB_FTM_SET_PA_RANGE(" + iPArange + ")");
            if (QLIB_FTM_SET_PA_RANGE(phoneHandle, iPArange) == 0)
            {
                Log.ConsoleOutput("Error setting CDMA PA Range");
                return false;
            }
            Log.ConsoleOutput("Success: QLIB_FTM_SET_PA_RANGE()");
            return true;
        }

        public bool FTM_LTE_SET_TX_WAVEFORM(byte iTxWaveform, byte inumRBsPUSCH, byte inumRBsPUCCH, byte iPUSCHStartRBIndex)
        {
            Log.ConsoleOutput("SEND: QLIB_FTM_LTE_SET_TX_WAVEFORM(" + iTxWaveform + "," + inumRBsPUSCH + "," + inumRBsPUCCH + "," + iPUSCHStartRBIndex + ")");
            if (QLIB_FTM_LTE_SET_TX_WAVEFORM(phoneHandle, iTxWaveform, inumRBsPUSCH, inumRBsPUCCH, iPUSCHStartRBIndex) == 0)
            {
                Log.ConsoleOutput("Fail to set QLIB_FTM_LTE_SET_TX_WAVEFORM");
                return false;
            }
            Log.ConsoleOutput("Success: QLIB_FTM_LTE_SET_TX_WAVEFORM()");
            return true;

        }
        ///// <summary>
        ///// This command is used to set LTE TX modulation type:QPSK,16QAM,64QAM...
        ///// </summary>
        public bool LTESetTxModulation(ulong iModulationType)
        {
            Log.ConsoleOutput("SEND: QLIB_FTM_LTE_SET_TX_MODULATION_TYPE(" + iModulationType + ")");
            if (QLIB_FTM_LTE_SET_TX_MODULATION_TYPE(phoneHandle, iModulationType) == 0)
            {
                Log.ConsoleOutput("Fail to set LTE Tx modulation: " + iModulationType);
                return false;
            }
            Log.ConsoleOutput("Success: QLIB_FTM_LTE_SET_TX_MODULATION_TYPE()");
            return true;
        }
        /// <summary>
        /// Set Secondary Chain Mode
        /// </summary>
        /// <param name="newMode"></param>
        public bool FTM_SET_SECONDARY_CHAIN(FTM_SecondaryChainMode newMode)
        {
            Log.ConsoleOutput("SEND: QLIB_FTM_SET_SECONDARY_CHAIN(" + newMode + ")");
            if (QLIB_FTM_SET_SECONDARY_CHAIN(phoneHandle, (ushort)newMode) == 0)
            {
                Log.ConsoleOutput("Error setting secondary chain mode");
                return false;
            }
            Log.ConsoleOutput("Success: QLIB_FTM_SET_SECONDARY_CHAIN()");
            return true;
        }
        /// <summary>
        /// Set Channel
        /// </summary>
        /// <param name="iChannel"></param>
        public bool Set_CHAN(UInt32 iChannel)
        {
            Log.ConsoleOutput("SEND: QLIB_FTM_SET_CHAN(" + iChannel + ")");
            if (QLIB_FTM_SET_CHAN(phoneHandle, iChannel) == 0)
            {
                Log.ConsoleOutput("Error setting CH to the phone");
                return false;
            }
            Log.ConsoleOutput("Success: QLIB_FTM_SET_CHAN()");
            return true;
        }
        /// <summary>
        /// This command is used to set LTE RX band width
        /// </summary>
        public bool LTESetRxBandwidth(ushort itxChanBW)
        {
            Log.ConsoleOutput("SEND: QLIB_FTM_LTE_SET_RX_BANDWIDTH(" + itxChanBW + ")");
            if (QLIB_FTM_LTE_SET_RX_BANDWIDTH(phoneHandle, itxChanBW) == 0)
            {
                Log.ConsoleOutput("Fail to set LTE Rx bandwidth: " + itxChanBW);
                return false;
            }
            Log.ConsoleOutput("Success: QLIB_FTM_LTE_SET_RX_BANDWIDTH()");
            return true;
        }

        /// <summary>
        /// This command is used to set LTE TX band width
        /// </summary>
        public bool LTESetTxBandwidth(ushort itxChanBW)
        {
            Log.ConsoleOutput("SEND: QLIB_FTM_LTE_SET_TX_BANDWIDTH(" + itxChanBW + ")");
            if (QLIB_FTM_LTE_SET_TX_BANDWIDTH(phoneHandle, itxChanBW) == 0)
            {
                Log.ConsoleOutput("Fail to set LTE Tx bandwidth: " + itxChanBW);
                return false;
            }
            Log.ConsoleOutput("Success: QLIB_FTM_LTE_SET_TX_BANDWIDTH()");
            return true;
        }

        /// <summary>
        /// Set FTM mode
        /// </summary>
        /// <param name="mode"></param>
        public bool SetMode(FTM_RF_Mode_Enum mode)
        {
            Log.ConsoleOutput("SEND: QLIB_FTM_SET_MODE_ID(" + mode.ToString() + ")");
            if (QLIB_FTM_SET_MODE(phoneHandle, (short)mode) == 0)
            {
                Log.ConsoleOutput("Error setting RF Mode in the phone");
                return false;
            }
            Log.ConsoleOutput("Success: QLIB_FTM_SET_MODE_ID()");
            return true;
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

        /// </summary>
        /// <param name="mode">Phone state (online, offline-d, reset, ftm,...)</param>
        /// <param name="resetdelay">Delay in mSec before return</param>
        public bool DIAG_CONTROL_F(mode_enum_type mode, int resetdelay)
        {
            if (QLIB_DIAG_CONTROL_F(phoneHandle, (int)mode) == 0)
            {
                Log.ConsoleOutput("Error in QTA.Phone.ModeControl :Error in setting phone mode to " + mode.ToString());
                return false;
            }
            Log.ConsoleOutput("Success: QLIB_DIAG_CONTROL_F(MODE_FTM_F)");
            //Sleep for the specified time
            Thread.Sleep(resetdelay);
            return true;
        }

        /// <summary>
        /// Set to calibaration mode
        /// </summary>
        /// <param name="iCalState"></param>
        public bool FTM_SET_CAL_MODE(UInt16 iCalState)
        {
            Console.WriteLine("SEND: QLIB_FTM_SET_CALIBRATION_STATE(" + iCalState + ")");
            if (QLIB_FTM_SET_CALIBRATION_STATE(phoneHandle, iCalState) == 0)//1---cal state
            {
                Console.WriteLine("Fail to set to cal mode");
                return false;
            }

            Console.WriteLine("Success: QLIB_FTM_SET_CALIBRATION_STATE()");
            return true;
        }
        public void DisconnectToServer()
        {
            try
            {
                QLIB_DisconnectServer(phoneHandle);
                phoneHandle = 0;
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


        struct contextInfo
        {
            public UInt32 phoneHandle;
            public IntPtr hUserhandle;
        }
        Dictionary<string, contextInfo> resourceList = new Dictionary<string, contextInfo>();


        // Resource ID
        private string resourceID;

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
        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_SECONDARY_CHAIN(UInt32 hResourceContext, ushort mode);
        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_LTE_SET_TX_MODULATION_TYPE(UInt32 hResourceContext, ulong iModulationType);
        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_LTE_SET_TX_WAVEFORM(UInt32 hResourceContext, byte iTxWaveform, byte inumRBsPUSCH, byte inumRBsPUCCH, byte iPUSCHStartRBIndex);
        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_PA_RANGE(UInt32 hResourceContext, ushort iPArange);
        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_PA_STATE(UInt32 hResourceContext, byte iPA_State, ref UInt16 iFTM_Error_Code);
        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_GSM_SET_LINEAR_RGI(UInt32 hResourceContext, ushort iSlotNum, ushort iRgiIndex, byte iModeType);
        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_TX_ON(UInt32 hResourceContext);
        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_TX_OFF(UInt32 hResourceContext);
        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_TX_GAIN_INDEX(UInt32 hResourceContext, ushort iTxGainIndex);
        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_TRANSMIT_CONT(UInt32 hResourceContext, byte iSlotNum, Modulation_Data_Source iDataSource, byte iTSCindex, uint iNumBursts, IsInfiniteDuration bIsInfiniteDuration);
        public enum TargetType
        {
            QLIB_TARGET_TYPE_MSM_MDM = 0,       // The target supports WWAN modem.   
            QLIB_TARGET_TYPE_APQ = 1,           // Application processor only type target (APQ).  No WWAN modem
            QLIB_TARGET_TYPE_MAX_INVALID = 2   // The invalid target type
        }
    }
}
