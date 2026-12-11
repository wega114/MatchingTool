/******************************************************************************
 * $Header$
 * $DateTime$
 *
 *
 ******************************************************************************
 *
 * Copyright (c) 2014-2019 Qualcomm Technologies, Inc.
 * All rights reserved.
 * Qualcomm Technologies, Inc. Confidential and Proprietary.
 *
 ******************************************************************************
 */
using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using System.Threading;
using System.Runtime.Serialization;

namespace QC.QMSLPhone 
{
    /// <summary>
    /// The Phone class provides an interface to the phone under test.
    /// For GPSOne testing, functions are provided to send GPS diag
    /// messages to the phone that are packed with the SILK library.
    /// 
    /// Errors are not indicated by member function return codes. Rather,
    /// execution errors cause exceptions to be thrown, so user code 
    /// should use try blocks around code using this class to properly 
    /// detect and handle errors.
    /// </summary>
    public partial class Phone
    {
        const string emmcDownloadDllName = "eMMCDownload.dll";
        #if (DEBUG)
            const string qmslDllName = "QMSL_MSVC10D.dll";
        #else
            const string qmslDllName = "QMSL_MSVC10R.dll";
        #endif

        #region QMSL_Functions_Imported

        /// <summary>
        /// Send Sync funtion. 
        /// </summary>
        /// <param name="hResourceContext"></param>
        /// <param name="requestSize">size of request buffer</param>
        /// <param name="requestBytes">byte buffer containing the diag cmd to be sent</param>
        /// <param name="responseSize">size of the response got back from the phone</param>
        /// <param name="responseBytes">byte buffer containing the diag cmd response</param>
        /// <param name="timeout">max time to wait for response from the phone</param>
        /// <returns>True =  diag cmd successfully received and executed by the phone, False = diag cmd execution failure</returns>
        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_SendSync( uint hResourceContext, 
            short requestSize,
            byte [] requestBytes,
            ref short responseSize,
            byte [] responseBytes,
            uint timeout      
            );

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_QPHONEMS_DLoad_Reset(UInt32 hResourceContext, UInt32 timeoutSeconds);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_QPHONEMS_DLoadVersionReq(UInt32 hResourceContext, UInt32 timeoutSeconds);

        #region Connection Functions

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern void QLIB_SetLibraryMode( byte useQPST );

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern UInt32 QLIB_ConnectServer(uint comPort);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern UInt32 QLIB_ConnectServerWithWait(uint comPort, uint wait_ms);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern UInt32 QLIB_ConnectServerWithWaitByHandleID(uint protocol_type, ulong device_handle_id, ulong protocol_handle_id, uint iWait_ms);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_GetAvailablePhonesHandleIDList(uint protocol_type, ref uint iNumListSize, ulong[]  iDeviceHandleList, ulong[] iProtocolHandleList, ref uint iDescriptionLength, ref IntPtr pDescriptionList, ref uint iErrorCode);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern UInt32 QLIB_QPHONEMS_ConnectServer_Sahara(uint ComPort, ref uint version, ref uint serialno, ref uint msmid, StringBuilder pkhash, byte getInfo, int mode, uint timeout, QPHONEMSCBSWDownloadHandlerCallBack pSWDLCallBack);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_DisconnectServer_Sahara(UInt32 hResourceContext);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern UInt32 QLIB_QPHONEMS_ConnectServer_FireHose(uint ComPort, QPHONEMSCBSWDownloadHandlerCallBack pSWDLCallBack);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]      
        static extern UInt32 QLIB_QPHONEMS_ConnectServerSimple_FireHose(QPHONEMSCBSWDownloadHandlerCallBack pSWDLCallBack);
      
      [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_GetAvailablePhonesPortList(
            ref ushort NumPorts, ushort[] PortList,
            ushort NumIgnorePorts, ushort[] IgnorePortList);
      
        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_GetComPortNumber(UInt32 hResourceContext, ushort[] physicalPort);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_IsPhoneConnected(UInt32 hResourceContext);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern void QLIB_SetTargetType(byte targetType);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern void QLIB_SetDiagType(byte diagType);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_DisconnectServer_FireHose(UInt32 hResourceContext);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_DisconnectServer(UInt32 hResourceContext);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_DisconnectAllServers();

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern UInt32 QLIB_ConnectServer_UserDefinedTransport(
        IntPtr hUserHandle,
        IntPtr pUserDefinedSend,
        IntPtr pUserDefinedReceive,
        IntPtr pUserDefinedFlushRx,
        char bQMSL_HandlesTxHDLC,
        char bQMSL_HandlesRxHDLC);
        #endregion

        #region Kernel import functions
        /// <summary>
        /// microsoft dlls require stdcall 
        /// </summary>
        /// <param name="dllToLoad"></param>
        /// <returns></returns>
        [DllImport("kernel32.dll", SetLastError = true, CallingConvention = CallingConvention.StdCall)]
        static extern IntPtr LoadLibrary(string dllToLoad);

        [DllImport("kernel32.dll", SetLastError = true, CallingConvention = CallingConvention.StdCall)]
        static extern IntPtr GetProcAddress(IntPtr hModule, string procedureName);

        [DllImport("kernel32.dll", SetLastError = true, CallingConvention = CallingConvention.StdCall)]
        static extern bool FreeLibrary(IntPtr hModule);
        #endregion

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_CONTROL_F(UInt32 hResourceContext, int mode);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_IsFTM_Mode(UInt32 hResourceContext, byte[] isFTMMode);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_GetPhoneOperatingMode(UInt32 hResourceContext, ref uint piPhoneMode);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_ChangeFTM_BootMode(UInt32 hResourceContext, byte ftmMode, byte reset);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_ChangeFTM_ModeRuntime(UInt32 hResourceContext, byte ftmMode);

        #region DIAG

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_SPC_F(UInt32 hResourceContext, byte[] iSPC, ref ushort piSPC_Result);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_EXT_BUILD_ID_F(UInt32 hResourceContext,
                                                    uint[] iMSM_HW_Version,
                                                    uint[] iMobModel,
                                                    byte[] sMobSwRev,
                                                    byte[] sModelStr);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_AddExtendedLogCode(UInt32 hResourceContext, byte equipmentID, ushort logCode);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_ClearAllLogCodes(UInt32 hResourceContext, byte equipmentID);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_ClearPhoneLogQueue(UInt32 hResourceContext);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_SetPhoneLoggingState(UInt32 hResourceContext, [MarshalAs(UnmanagedType.U1)] bool enableLogging);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_GetNextPhoneLog
        (
                UInt32 hResourceContext,
                ushort[] logSize,
                byte[] requestBytes,
                uint timeOut
        );

        #endregion
        

        #region QMSL_Functions_Imported
        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_GSDIDIAG_GET_AVAILABLE_APPS(UInt32 hResourceContext, ref ushort numSlots, ref ushort slot1Inserted, ref ushort slot1Apps, ref ushort slot2Inserted, ref ushort slot2Apps);
        #endregion

        #region FTM CALL

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SECOND_CHAIN_TEST_CALL(UInt32 hResourceContext, ushort iMode);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_TX_ON(UInt32 hResourceContext);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_TX_OFF(UInt32 hResourceContext);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_PA_STATE(UInt32 hResourceContext, byte iPA_State, ref UInt16 iFTM_Error_Code);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_MODE_ID(UInt32 hResourceContext, short modeId);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_SECONDARY_CHAIN(UInt32 hResourceContext, ushort mode);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_MODE(UInt32 hResourceContext, short mdeId);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_GET_CTON(UInt32 hResourceContext, long[] cToN);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_CHAN(UInt32 hResourceContext, ushort iChannel);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_SET_CALIBRATION_STATE(UInt32 hResourceContext, ushort iCalState);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_GET_UNIFIED_ENH_THERM_V2(UInt32 hResourceContext, byte iTechFamily, byte iBand, byte iSubBand,
                                                             byte iSigPath, byte iRfmDevice,
                                                             ref Int16 iThermValue, ref Int16 iThermValueDegC );



        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_LTE_SET_TX_CARRIER_INDEX(UInt32 hResourceContext, ref byte status);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_RF_MODE_EXIT(UInt32 hResourceContext, ref ushort status);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_LTE_SET_HD_FDD(UInt32 hResourceContext, byte bEnable_HD_FDD, ref byte piStatus);

        //[DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        //static extern byte QLIB_FTM_SET_TRANSMIT_BURST(UInt32 hResourceContext, byte iSlotNum, Modulation_Data_Source iDataSource, byte iTSCindex, ulong iNumBursts, IsInfiniteDuration bIsInfiniteDuration);

        //[DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        //static extern byte QLIB_FTM_SET_TRANSMIT_CONT(UInt32 hResourceContext, byte iSlotNum, Modulation_Data_Source iDataSource, byte iTSCindex, ulong iNumBursts, IsInfiniteDuration bIsInfiniteDuration);

        //[DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        //static extern byte QLIB_FTM_SET_PA_DAC_INPUT(UInt32 hResourceContext, ushort iDACinput);

        //[DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        //static extern byte QLIB_FTM_SET_TX_WAVEFORM(UInt32 hResourceContext, byte iWaveformType, byte iWaveformAttrib);

        //[DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        //static extern byte QLIB_FTM_CDMA_CW_WAVEFORM(UInt32 hResourceContext, byte bSelectCW);

        //[DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        //static extern byte QLIB_FTM_SET_PA_RANGE(UInt32 hResourceContext, ushort iPArange);

        //[DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        //static extern byte QLIB_FTM_SET_PDM(UInt32 hResourceContext, ushort iPDMtype, ushort iPDMvalue);

        //[DllImport(qmslDllName, SetLastError = true)]
        //static extern byte QLIB_FTM_GSM_SET_LINEAR_RGI(UInt32 hResourceContext, ushort iSlotNum, ushort iRgiIndex, byte iModeType);

        //[DllImport(qmslDllName, SetLastError = true)]
        //static extern byte QLIB_FTM_SET_TX_FRAME_MATRIX(UInt32 hResourceContext, byte iSlotNum, byte iTurnSlotOn, ushort iPwrLevel, byte iModScheme);

        //[DllImport(qmslDllName, SetLastError = true)]
        //static extern byte QLIB_FTM_SET_GSM_LINEAR_PA_RANGE(UInt32 hResourceContext, byte iSlotNum, ushort iPArange);

        //[DllImport(qmslDllName, SetLastError = true)]
        //static extern byte QLIB_FTM_GET_LNA_OFFSET(UInt32 hResourceContext, ushort iLNAindex, short iExpectedRX_AGC, ref short piLNAoffsetValue);
 
        //#endregion

        //#region FTM_LTE_RF

        //[DllImport(qmslDllName, SetLastError = true)]
        //static extern byte QLIB_FTM_LTE_SET_TX_BANDWIDTH(UInt32 hResourceContext, ushort itxChanBW);

        //[DllImport(qmslDllName, SetLastError = true)]
        //static extern byte QLIB_FTM_LTE_SET_RX_BANDWIDTH(UInt32 hResourceContext, ushort itxChanBW);

        //[DllImport(qmslDllName, SetLastError = true)]
        //static extern byte QLIB_FTM_LTE_SET_TX_MODULATION_TYPE(UInt32 hResourceContext, ulong iModulationType);

        #endregion

        #region FTM Test

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_RF_TEST_CMD_RADIO_CONFIGURE(UInt32 hResourceContext, 
            UInt32 subscriber,
            UInt32 technology,
            byte[] request_data,
            byte[] response_data,
            ref UInt32 error_code,
            ref UInt32 specific_err_code);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_RF_DEBUG_CMD_RADIO_CONFIGURE(UInt32 hResourceContext,
            UInt32 technology,
            byte[] req_struct,
            byte[] rsp_struct,
            ref UInt32 error_code,
            ref UInt32 specific_err_code);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_RF_DEBUG_CMD_TX_OVERRIDE(UInt32 hResourceContext,
            UInt32 technology,
            byte[] req_struct,
            byte[] rsp_struct,
            ref UInt32 error_code,
            ref UInt32 specific_err_code);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_RF_DEBUG_CMD_RX_OVERRIDE(UInt32 hResourceContext,
            UInt32 technology,
            byte[] req_struct,
            byte[] rsp_struct,
            ref UInt32 error_code,
            ref UInt32 specific_err_code);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_RF_DEBUG_CMD_TX_MEASURE(UInt32 hResourceContext,
            UInt32 technology,
            byte[] req_struct,
            byte[] rsp_struct,
            ref UInt32 error_code,
            ref UInt32 specific_err_code);
 
        #endregion

        #region Misc
        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_VERNO_F(UInt32 hResourceContext,
                                             byte[] comp_date,
                                             byte[] comp_time,
                                             byte[] rel_date,
                                             byte[] rel_time,
                                             byte[] ver_dir,
                                             byte[] scm,
                                             byte[] mob_cai_rev,
                                             byte[] mob_model,
                                             ushort[] mob_firm_rev,
                                             byte[] slot_cycle_index,
                                             byte[] voc_maj,
                                             byte[] voc_min); 
        #endregion

        #region QMSL Logging

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_StartDLF_Logging(UInt32 hResourceContext,string sLogFile,byte bAlwaysUsePC_Time );

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_StopDLF_Logging( UInt32 hResourceContext );

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_StartLogging(UInt32 hResourceContext, string logFile);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_StopLogging(UInt32 hResourceContext);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern void QLIB_ConfigureLibraryTextLogCallBack(UInt32 ResourceContext, asyncMessageCB pAsyncMessageCB);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void asyncMessageCB(UInt16 iMessageSize, IntPtr iMessageBuffer, UInt32 contextID);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_SetLogFlags( UInt32 hResourceContext,  uint uiLogFlags );
        
        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_SetMessageFilter(UInt32 hResourceContext, ushort iSSID, uint iRT_MASK);
        
        [DllImport(qmslDllName, SetLastError = true, CallingConvention=CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_SetPhoneLoggingState( UInt32 hResourceContext, byte bEnableLogging );

        #endregion

        #region timeout

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern UInt32 QLIB_GetTimeOut(UInt32 hResourceContext, UInt32 eTimeOutId);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_ConfigureTimeOut(UInt32 hResourceContext, UInt32 eTimeOutId, UInt32 iNewValue_ms);

        #endregion

        #endregion //QMSL_Functions_Imported

        #region Constants
        // Constant value for UDT User Handles offset
        private const int UDT_OFFSET_PORT_NUM = 1024;
        #endregion
        
        #region private member variables

        // Request and response buffers used by the send sync command.
        private bool initialized = false;

        private FTM_Mode_Id_Enum currentModeID;

        //Phone object
        UInt32 phoneHandle;

        // User defined dll handle
        IntPtr hUserHandle;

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
        /// <summary>
        /// Com Port number of connected phone.
        /// </summary>
        string ResourceID
        {
            get
            {
                return resourceID;
            }
        }

        private LibraryModeEnum libraryMode = LibraryModeEnum.QPST;
        /// <summary>
        /// Sets the library mode enum
        /// </summary>
        LibraryModeEnum QMSLLibraryMode
        {
            set
            { libraryMode = value;}
            get
            { return libraryMode;}
        }

        static Mutex phoneMutex = null;
        /// <summary>
        /// Static phone object.
        /// </summary>
        static Phone phoneInstance = null;
        /// <summary>
        /// Reference to the phone object property.
        /// </summary>
        static public Phone PhoneInstance
        {
            get
            {
                phoneMutex = new Mutex(false, "PHONEDOTNET_MUTEX");
                phoneMutex.WaitOne();
                if (phoneInstance == null)
                {
                    // Create a new phone object if it wasn't already created.
                    phoneInstance = new Phone();
                }
                phoneMutex.ReleaseMutex();
                return phoneInstance;
            }
        }

        static Dictionary<string, Phone> phoneInstanceMap = new Dictionary<string,Phone>();
        static public Phone SpecificPhoneInstance(string schedulerID, out bool isNew)
        {
            phoneMutex = new Mutex(false, "PHONEDOTNET_MUTEX");
            phoneMutex.WaitOne();
            isNew = false;
            if (phoneInstanceMap.ContainsKey(schedulerID) == false)
            {
                if (phoneInstance != null)
                {
                    //if phoneInstance is initialize, the DLL is used together with non thread-safe DLL, then set the DLL to multi process mode
                    phoneInstanceMap.Add(schedulerID, phoneInstance);
                }
                else
                {
                    phoneInstanceMap.Add(schedulerID, new Phone());
                    isNew = true;
                }
            }
            phoneMutex.ReleaseMutex();
            return phoneInstanceMap[schedulerID];
        }
        #endregion

        /// <summary>
        /// Phone constructor. 
        /// </summary>
        public Phone()
        {
            logQueue = new AsyncMsgQueue();
            f3MsgQueue = new AsyncMsgQueue();
            eventMsgQueue = new AsyncMsgQueue();
            fileList = new List<EfsEntry>();
            asyncHandlerCB = new asyncHandlerCallBack(asyncCB);
            
            generalSWDownloadHandlerCallBack_delegate = new GeneralSWDownloadHandlerCallBack(generalSWDownloadHandlerCallBack);

            //add a new handler here if need it. 
            qphoneDwonloadHandlerCallBack_delegate = new QPHONEMSCBSWDownloadHandlerCallBack(qphoneEMSCBSWDownloadHandlerCallBack);

            //Adding a new handler in order to display the log messages onto the QSPR Debug/Callback window
            swdownloadEMMCloghandlerCallBack_delegate = new SWDownloadEMMCLogHandlerCallBack(swdownloademmcLogHandlerCallBack);

            eFireHoseLibSrc = FireHoseLibSrc.FIREHOSE_LIB_QMSL;
        }

        /// <summary>
        /// Activate a specific phone using a resource Id 
        /// </summary>
        /// <param name="newResourceId">Usually a com port number converted to string, but could be an IP address for user defined transport</param>
        /// <returns>true if the resource is connected, false if not</returns>
        public bool activateResource( string newResourceId )
        {
            if (resourceList.ContainsKey(newResourceId))
            {
                contextInfo cInfo = resourceList[newResourceId];
                phoneHandle = cInfo.phoneHandle;
                hUserHandle = cInfo.hUserhandle;
    
                resourceID = newResourceId;

                int stPos = 0;
                if (newResourceId.ToUpper().StartsWith("COM"))
                {
                    stPos = 3;
                }
                UInt32 comport;
                if (UInt32.TryParse(newResourceId.Substring(stPos), out comport) == true)
                {
                    comPortNum = comport;
                }
                return true;
            }
            return false;
        }

        /// <summary>
        /// Return phone version information.
        /// </summary>
        /// <param name="SWVersion">AMSS version string</param>
        /// <param name="CompileDate">Compile Date String</param>
        /// <returns>Large string containing lots of version info</returns>
        public string GetPhoneVersionInfo(out string SWVersion, out string CompileDate)
        {
            // QLIB_DIAG_VERNO_F variables
            byte[] comp_date = new byte[11];
            byte[] comp_time = new byte[8];
            byte[] rel_date = new byte[11];
            byte[] rel_time = new byte[8];
            byte[] ver_dir = new byte[8];
            byte[] scm = new byte[1];
            byte[] mob_cai_rev = new byte[1];
            byte[] mob_model = new byte[1];
            ushort[] mob_firm_rev = new ushort[1];
            byte[] slot_cycle_index = new byte[1];
            byte[] voc_maj = new byte[1];
            byte[] voc_min = new byte[1];

            char[] comp_date_c = new char[11];
            char[] comp_time_c = new char[8];
            char[] rel_date_c = new char[11];
            char[] rel_time_c = new char[8];
            char[] ver_dir_c = new char[8];

            // QLIB_DIAG_EXT_BUILD_ID_F variables
            uint[] iMSM_HW_Version = new uint[1];
            uint[] iMobModel = new uint[1];
            byte[] sMobSwRev = new byte[512];
            byte[] sModelStr = new byte[512];

            char[] sMobSwRev_c = new char[512];
            char[] sModelStr_c = new char[512];

            // 
            byte iHWmajor=0;
            byte iHWminor=0;
            byte iHWpatch=0;
            byte iSWmajor=0;
            byte iSWminor=0;
            byte iSWpatch=0;
            byte iSWbuild=0;

            QLIB_DIAG_EXT_BUILD_ID_F(phoneHandle, iMSM_HW_Version, iMobModel, sMobSwRev, sModelStr);

            string compileDate = System.Text.ASCIIEncoding.ASCII.GetString(comp_date);
            string releaseDate = System.Text.ASCIIEncoding.ASCII.GetString(rel_date);
            string compileTime = System.Text.ASCIIEncoding.ASCII.GetString(comp_time);
            string releaseTime = System.Text.ASCIIEncoding.ASCII.GetString(rel_time);
            string verDir = System.Text.ASCIIEncoding.ASCII.GetString(ver_dir);
            string mobileSoftwareRev = System.Text.ASCIIEncoding.ASCII.GetString(sMobSwRev);
            string model = System.Text.ASCIIEncoding.ASCII.GetString(sModelStr);

            // format results
            string result =
            "\nCommon version information:" +
            "\n  compile date:\t\t" + compileDate.Replace('\0', ' ').Trim() +
            "\n  compile time:\t\t" + compileTime.Replace('\0', ' ').Trim() +
            "\n  release date:\t\t" + releaseDate.Replace('\0', ' ').Trim() +
            "\n  release time:\t\t" + releaseTime.Replace('\0', ' ').Trim() +
            "\n  version directory:\t\t" + verDir.Replace('\0', ' ').Trim() +
            "\n  version directory V2:\t\t" + mobileSoftwareRev.Replace('\0', ' ').Trim() +
            "\n  MSM:\t\t\t" +
            "\n  MSM V2:\t\t\t" + iMSM_HW_Version[0].ToString() +
            "\n  Model:\t\t\t" + mob_model[0].ToString() +
            "\n  Model V2:\t\t" + iMobModel[0].ToString() +
            "\n  Model Name V2:\t\t" + model.Replace('\0', ' ').Trim() +

            "\n1X specific version information:" +
            "\n  Station Class Mark:\t\t" + scm[0].ToString() +
            "\n  Slot cycle:\t\t" + slot_cycle_index[0].ToString() +

            "\nOther version information:" +
            "\n  CAI rev:\t\t\t" + mob_cai_rev[0].ToString() +
            "\n  Firmware Rev:\t\t" + mob_firm_rev[0].ToString() +
            "\n  Vocoder Major Version:\t" + voc_maj[0].ToString() +
            "\n  Vocoder Minor Version:\t" + voc_min[0].ToString() +
            "\n  HW version:\t\t" + iHWmajor.ToString() + iHWminor.ToString() + iHWpatch.ToString() +
            "\n  SW version:\t\t" + iSWmajor.ToString() + iSWminor.ToString() + iSWpatch.ToString() + iSWbuild.ToString();

            SWVersion = mobileSoftwareRev.Replace('\0', ' ').Trim();
            CompileDate = compileDate.Replace('\0', ' ').Trim() + " " + compileTime.Replace('\0', ' ').Trim();

            return result;
        }

        /// <summary>
        /// Return phone version information.
        /// </summary>
        /// <param name="SWVersion">AMSS version string</param>
        /// <param name="CompileDate">Compile Date String</param>
        /// <param name="FLOVersion">FLO Version string</param>
        /// <returns>Large string containing lots of version info</returns>
        public string GetPhoneVersionInfo(out string SWVersion, out string CompileDate, out string FLOVersion)
        {
            // QLIB_DIAG_VERNO_F variables
            byte[] comp_date = new byte[11];
            byte[] comp_time = new byte[8];
            byte[] rel_date = new byte[11];
            byte[] rel_time = new byte[8];
            byte[] ver_dir = new byte[8];
            byte[] scm = new byte[1];
            byte[] mob_cai_rev = new byte[1];
            byte[] mob_model = new byte[1];
            ushort[] mob_firm_rev = new ushort[1];
            byte[] slot_cycle_index = new byte[1];
            byte[] voc_maj = new byte[1];
            byte[] voc_min = new byte[1];

            char[] comp_date_c = new char[11];
            char[] comp_time_c = new char[8];
            char[] rel_date_c = new char[11];
            char[] rel_time_c = new char[8];
            char[] ver_dir_c = new char[8];

            // QLIB_DIAG_EXT_BUILD_ID_F variables
            uint[] iMSM_HW_Version = new uint[1];
            uint[] iMobModel = new uint[1];
            byte[] sMobSwRev = new byte[512];
            byte[] sModelStr = new byte[512];

            char[] sMobSwRev_c = new char[512];
            char[] sModelStr_c = new char[512];

            // QUERIES
            QLIB_DIAG_VERNO_F(phoneHandle, comp_date, comp_time, rel_date, rel_time,
                ver_dir, scm, mob_cai_rev, mob_model, mob_firm_rev,
                slot_cycle_index, voc_maj, voc_min);

            QLIB_DIAG_EXT_BUILD_ID_F(phoneHandle, iMSM_HW_Version, iMobModel, sMobSwRev, sModelStr);

            string compileDate = System.Text.ASCIIEncoding.ASCII.GetString(comp_date);
            string releaseDate = System.Text.ASCIIEncoding.ASCII.GetString(rel_date);
            string compileTime = System.Text.ASCIIEncoding.ASCII.GetString(comp_time);
            string releaseTime = System.Text.ASCIIEncoding.ASCII.GetString(rel_time);
            string verDir = System.Text.ASCIIEncoding.ASCII.GetString(ver_dir);
            string mobileSoftwareRev = System.Text.ASCIIEncoding.ASCII.GetString(sMobSwRev);
            string model = System.Text.ASCIIEncoding.ASCII.GetString(sModelStr);

            // format results
            string result =
            "\nCommon version information:" +
            "\n  compile date:\t\t" + compileDate.Replace('\0', ' ').Trim() +
            "\n  compile time:\t\t" + compileTime.Replace('\0', ' ').Trim() +
            "\n  release date:\t\t" + releaseDate.Replace('\0', ' ').Trim() +
            "\n  release time:\t\t" + releaseTime.Replace('\0', ' ').Trim() +
            "\n  version directory:\t\t" + verDir.Replace('\0', ' ').Trim() +
            "\n  version directory V2:\t\t" + mobileSoftwareRev.Replace('\0', ' ').Trim() +
            "\n  MSM:\t\t\t" +
            "\n  MSM V2:\t\t\t" + iMSM_HW_Version[0].ToString() +
            "\n  Model:\t\t\t" + mob_model[0].ToString() +
            "\n  Model V2:\t\t" + iMobModel[0].ToString() +
            "\n  Model Name V2:\t\t" + model.Replace('\0', ' ').Trim() +

            "\n1X specific version information:" +
            "\n  Station Class Mark:\t\t" + scm[0].ToString() +
            "\n  Slot cycle:\t\t" + slot_cycle_index[0].ToString() +

            "\nOther version information:" +
            "\n  CAI rev:\t\t\t" + mob_cai_rev[0].ToString() +
            "\n  Firmware Rev:\t\t" + mob_firm_rev[0].ToString() +
            "\n  Vocoder Major Version:\t" + voc_maj[0].ToString() +
            "\n  Vocoder Minor Version:\t" + voc_min[0].ToString() +

            //"\nMFLO version information:" +
            //"\n  HW version:\t\t" + iHWmajor.ToString() + iHWminor.ToString() + iHWpatch.ToString() +
            //"\n  SW version:\t\t" + iSWmajor.ToString() + iSWminor.ToString() + iSWpatch.ToString() + iSWbuild.ToString();
            "\n";

            SWVersion = mobileSoftwareRev.Replace('\0', ' ').Trim();
            CompileDate = compileDate.Replace('\0', ' ').Trim() + " " + compileTime.Replace('\0', ' ').Trim();
            //FLOVersion = iSWmajor.ToString() + "." + iSWminor.ToString() + "." + iSWpatch.ToString() + "." + iSWbuild.ToString();
            FLOVersion = "";

            return result;
        }

        /// <summary>
        /// Return phone version information.
        /// </summary>
        /// <param name="SWVersion">AMSS version string</param>              
        /// <param name="HWVersion">Get HW version from the device</param>
        /// <param name="Model">Model number</param>
        public void DIAG_EXT_BUILD_ID_F(out string SWVersion, out string HWVersion, out string Model)
        {

            // QLIB_DIAG_EXT_BUILD_ID_F variables
            uint[] iMSM_HW_Version = new uint[1];
            uint[] iMobModel = new uint[1];
            byte[] sMobSwRev = new byte[512];
            byte[] sModelStr = new byte[512];

            char[] sMobSwRev_c = new char[512];
            char[] sModelStr_c = new char[512];


            QLIB_DIAG_EXT_BUILD_ID_F(phoneHandle, iMSM_HW_Version, iMobModel, sMobSwRev, sModelStr);
            SWVersion = System.Text.ASCIIEncoding.ASCII.GetString(sMobSwRev);
            SWVersion = SWVersion.Replace('\0', ' ').Trim();
            HWVersion = iMSM_HW_Version[0].ToString();
            Model = iMobModel[0].ToString();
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

        /// <summary>
        /// To check whether the phone is in FTM Mode.
        /// This functions needs to return a bool.
        /// </summary>
        /// <returns>True= Phone is in FTM Mode, False otherwise</returns>
        public bool IsPhoneInFTMMode()
        {
            
            bool result = false;

            // just call new function
            result = IsFTM_Mode();

            return result;
        }
        /// <summary>
        /// Check modem operating mode (FTM, ONLINE, LPM, etc)
        /// </summary>
        /// <returns></returns>
        public void GetPhoneOperatingMode(ref ulong iPhoneMode)
        {
            uint phoneMode = 0;
            if (QLIB_GetPhoneOperatingMode(phoneHandle, ref phoneMode) == 0)
            {
                throw new PhoneException("QLIB_GetPhoneOperatingMode Failed");
            }

            iPhoneMode = phoneMode;
        }


        /// <summary>
        /// Changes the FTM Boot Mode to Online or FTM mode
        /// </summary>
        /// <param name="PutInFTMMode"></param>
        /// <param name="Reset"></param>
        public void ChangeFTMBootMode(bool PutInFTMMode, bool Reset)
        {
            ChangeFTM_BootMode(PutInFTMMode, Reset);
        }

        /// <summary>
        /// Changes the FTM Boot Mode to Online or FTM mode
        /// </summary>
        /// <param name="PutInFTMMode"></param>
        /// <param name="Reset"></param>
        public void ChangeFTM_BootMode(bool PutInFTMMode, bool Reset)
        {
            byte bFTMMode = 0;
            byte bReset = 0;

            if (PutInFTMMode)
            {
                bFTMMode = 1;
            }
            if (Reset)
            {
                bReset = 1;
            }
            if (QLIB_ChangeFTM_BootMode(phoneHandle, bFTMMode, bReset) == 0)
            {
                throw new PhoneException("Error changing the FTM Boot Mode");
            }
        }

        /// <summary>
        /// Sets the library mode setting (takes effect next time connectToServerAutoDetect is called)
        /// </summary>
        public void SetLibraryMode(LibraryModeEnum LibraryMode)
        {
            byte lMode = Convert.ToByte(LibraryMode);

            QMSLLibraryMode = LibraryMode;

            QLIB_SetLibraryMode(lMode);
        }

        /// <summary>
        /// Sets target type
        /// </summary>
        public void SetTargetType(Phone.TargetType targetType)
        {
            byte tMode = Convert.ToByte(targetType);
            QLIB_SetTargetType(tMode);
        }

        /// <summary>
        /// Changes the FTM Runtime Mode to Online or FTM mode
        /// </summary>
        /// <param name="PutInFTMMode"></param>
        public void ChangeFTM_ModeRuntime(bool PutInFTMMode)
        {
            byte bFTMMode = 0;
            if (PutInFTMMode)
                bFTMMode = 1;

            if(QLIB_ChangeFTM_ModeRuntime(phoneHandle, bFTMMode) == 0)
            {
                throw new PhoneException("Error changing the FTM Runtime Mode");
            }
        }

        public enum TargetType
        {
            QLIB_TARGET_TYPE_MSM_MDM = 0,       // The target supports WWAN modem.   
            QLIB_TARGET_TYPE_APQ = 1,           // Application processor only type target (APQ).  No WWAN modem
            QLIB_TARGET_TYPE_MAX_INVALID = 2   // The invalid target type
        }

        public enum DiagType
        {
            QLIB_DIAG_TYPE_STANDARD = 0,
            QLIB_DIAG_TYPE_LITE = 1, 
            QLIB_DIAG_TYPE_MAX_INVALID = 2   // The invalid target type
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

       /// <summary>
        /// Connect to a specific comport without using the QMSL CC. Throws an exception if 
        /// unsuccessful or error. 
        /// </summary>
        public void ConnectToServer(int comPortNum, TargetType targetType)
        {
            uint comPortAutoDetectTimeout = 60;
            QLIB_SetTargetType((byte)targetType);
            connectToServerAutoDetect((uint)comPortNum, comPortAutoDetectTimeout);
        }

        public void ConnectToServer(int comPortNum, TargetType targetType, DiagType diagType)
        {
            uint comPortAutoDetectTimeout = 60;
            QLIB_SetTargetType((byte)targetType);
            QLIB_SetDiagType((byte)diagType);
            connectToServerAutoDetect((uint)comPortNum, comPortAutoDetectTimeout);
        }

        /// <summary>
        /// Connect to a specific comport without using the QMSL CC. Throws an exception if 
        /// unsuccessful or error. 
        /// </summary>
        public void ConnectToServer(int comPortNum)
        {
            uint comPortAutoDetectTimeout = 60;
            try
            {
                connectToServerAutoDetect((uint)comPortNum, comPortAutoDetectTimeout);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Connect to a specific comport without using the QMSL CC. Throws an exception if 
        /// unsuccessful or error. 
        /// </summary>
        public void ConnectToServer(int comPortNum, uint timeOut)
        {
            try
            {
                connectToServerAutoDetect((uint)comPortNum, timeOut);
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        /// <summary>
        /// Connect to a specific comport time out and target type without using the QMSL CC. Throws an exception if 
        /// unsuccessful or error. 
        /// </summary>
        public void ConnectToServer(int comPortNum, uint timeOut, TargetType targetType)
        {
            try
            {
                QLIB_SetTargetType((byte)targetType);
                connectToServerAutoDetect((uint)comPortNum, timeOut);
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        /// <summary>
        /// Connect to a specific comport time out and target type and librart mode without using the QMSL CC. 
        /// Throws an exception if unsuccessful or error. 
        /// </summary>
        public void ConnectToServer(int comPortNum, uint timeOut, TargetType targetType, LibraryModeEnum libModeType)
        {
            try
            {
                QMSLLibraryMode = libModeType;

                QLIB_SetTargetType((byte)targetType);

                connectToServerAutoDetect((uint)comPortNum, timeOut);
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public void connectToServerWithWaitByHandleID(string resourceId, ulong device_handle_id, ulong protocol_handle_id, uint iWait_ms)
        {
            //for the com port
            ushort[] physicalPort = new ushort[1];

            //only if the phone was not initialized before or this is a new connection
            if (!initialized)
            {
                try
                {
                    phoneHandle = QLIB_ConnectServerWithWaitByHandleID(0, /* for future usase. Set 0 for PROT_DIAG */
                        device_handle_id, protocol_handle_id, iWait_ms);;
                    if (phoneHandle != 0)
                    {
                        QLIB_GetComPortNumber(phoneHandle, physicalPort);
                        comPortNum = physicalPort[0];
                        initialized = true;

                        resourceID = resourceId;

                        // See if we have this handle in the resource list
                        if (resourceList.ContainsKey(resourceID) == false)
                        {
                            // If not, add it
                            contextInfo cInfo = new contextInfo();
                            cInfo.phoneHandle = phoneHandle;
                            cInfo.hUserhandle = (IntPtr)0;
                            resourceList.Add(resourceID, cInfo);
                        }
                    }
                    else
                    { 
                        throw new PhoneException("Could not connect to the COMPORT");
                    }
                }
                catch (Exception e)
                {
                    throw new PhoneException("Exception in connectToServerWithWaitByHandleID.  Exception = " + e.Message);
                }
            }//end of if ! _Initialized
        }

        /// <summary>
        /// Connect to phone server without using the QMSL CC. Throws an exception if 
        /// unsuccessful or error.
        /// </summary>
        public void connectToServerAutoDetect(uint comPort, uint cOMPortAutoDetectTimeout )
        {
            //for the com port
            ushort[] physicalPort = new ushort[1];
                
            //only if the phone was not initialized before or this is a new connection
            if (!initialized || (comPort < 0xffff && (comPort != ComPortNum)))
            {
                //initialize the phone handle to zero
                phoneHandle = 0;

                // Set the library mode. The default mode is QPST. 
                // If we want to set the library mode to QPhoneMS then call SetLibraryMode
                // to set the QMSLLibraryMode property prior to calling this function.
                QLIB_SetLibraryMode((byte)QMSLLibraryMode); 

                if (comPort != PhoneConstants.AutoSearchComPort)
                {
                    // Start the thread on the desired COM port
                    phoneHandle = QLIB_ConnectServer(comPort);
                }
                else
                {
                    // Auto detect the COM port if mcomPortNum was set to -1.  Use the 
                    // QLIB_ConnectServerWithWait function because the phone may need 
                    // time to power up and register with QPST when this function is called.
                    phoneHandle = QLIB_ConnectServerWithWait(comPort, cOMPortAutoDetectTimeout * 1000);
                }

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
                    }
                }
                else
                { 
                    throw new PhoneException("Could not connect to the COMPORT");
                }

            }//end of if ! _Initialized
             
        }

        /// <summary>
        /// Connect to Phone server specifically for Sahara Protocol, so that once the connection
        /// is established the data from the port is not flushed, therefore helping us detect the
        /// Sahara Hello Packet and respond to it.
        /// </summary>
        /// <param name="comPort"></param>
        /// <param name="version"> Sahara version info read from PBL</param>
        /// <param name="serialno"> MSM serial number read from PBL </param>
        /// <param name="msmid"> MSM ID read from PBL </param>
        /// <param name="pkhash"> MSM public key hash read from PBL </param>
        public void ConnectToServer_Sahara(uint comPort, ref ulong version, ref ulong serialno, ref ulong msmid, ref string pkhash, int mode, ulong timeout)
        {
            pkhash = "";
            uint iVersion = 0;
            uint iSerialno = 0;
            uint iMsmid = 0;
            uint iTimeout = (uint)timeout;
            //version = 0;
            //only if the phone was not initialized before or this is a new connection
            if (!initialized || (comPort < 0xffff && (comPort != ComPortNum)))
            {
                //initialize the phone handle to zero
                phoneHandle = 0;

                // Set the library mode. The default mode is QPST. 
                // If we want to set the library mode to QPhoneMS then call SetLibraryMode
                // to set the QMSLLibraryMode property prior to calling this function.
                QLIB_SetLibraryMode((byte)QMSLLibraryMode);
                pkhash = "";
                StringBuilder pkhashArray = new StringBuilder(256);
                phoneHandle = QLIB_QPHONEMS_ConnectServer_Sahara(comPort, ref iVersion, ref iSerialno, ref iMsmid, pkhashArray, 1, mode, iTimeout, qphoneDwonloadHandlerCallBack_delegate);

                version = iVersion;
                serialno = iSerialno;
                msmid = iMsmid;
                timeout = iTimeout;

                if (phoneHandle != 0)
                {
                    pkhash = pkhashArray.ToString();
                    comPortNum = comPort;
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
                    }
                }
                else
                {
                    throw new PhoneException("Could not connect to the COMPORT");
                }

            }//end of if ! _Initialized
        }

        /// <summary>
        /// Connect to Phone server specifically for Sahara Protocol, so that once the connection
        /// is established the data from the port is not flushed, therefore helping us detect the
        /// Sahara Hello Packet and respond to it.
        /// </summary>
        /// <param name="comPort"></param>
        /// <param name="version"></param>
        public void ConnectToServer_Sahara(uint comPort, ref ulong version, int mode, ulong timeout)
        {
            //version = 0;
            //only if the phone was not initialized before or this is a new connection
            if (!initialized || (comPort < 0xffff && (comPort != ComPortNum)))
            {
                uint iSerialno = 0;
                uint iMsmid = 0;
                uint iVersion = 0;
                uint iTimeout = (uint)timeout;
                //initialize the phone handle to zero
                phoneHandle = 0;

                // Set the library mode. The default mode is QPST. 
                // If we want to set the library mode to QPhoneMS then call SetLibraryMode
                // to set the QMSLLibraryMode property prior to calling this function.
                QLIB_SetLibraryMode((byte)QMSLLibraryMode);
                StringBuilder pkhashArray = new StringBuilder(256);
                phoneHandle = QLIB_QPHONEMS_ConnectServer_Sahara(comPort, ref iVersion, ref iSerialno, ref iMsmid, pkhashArray, 0, mode, iTimeout, qphoneDwonloadHandlerCallBack_delegate);

                version = iVersion;

                if (phoneHandle != 0)
                {
                    comPortNum = comPort;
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
                    }
                }
                else
                {
                    throw new PhoneException("Could not connect to the COMPORT");
                }

            }//end of if ! _Initialized
        }


        /// <summary>
        /// Disconnect from FireHose server
        /// Release the com port handle
        /// </summary>
        public void DisconnectServer_Sahara()
        {
            initialized = false;
            QLIB_DisconnectServer_Sahara(phoneHandle);
            resourceList.Remove(resourceID); // Delete this entry from the resource list
            if (hUserHandle != IntPtr.Zero)
            {
                CloseUserDefinedTransport(ResourceID);
                FreeLibrary(hUserHandle);
                hUserHandle = IntPtr.Zero;
            }
        }


        /// <summary>
        /// Connect to Phone server specifically for Firehose Protocol
        /// </summary>
        /// <param name="comPort"></param>
        /// <param name="version"></param>
        public void ConnectToServer_FireHose(uint comPort)
        {
            //version = 0;
            //only if the phone was not initialized before or this is a new connection
            //initialize the phone handle to zero
            phoneHandle = 0;
            if (!initialized || (comPort < 0xffff && (comPort != ComPortNum)))
            {
                if (this.eFireHoseLibSrc != FireHoseLibSrc.FIREHOSE_LIB_EMMCDL)
                {
                    // Set the library mode. The default mode is QPST. 
                    // If we want to set the library mode to QPhoneMS then call SetLibraryMode
                    // to set the QMSLLibraryMode property prior to calling this function.
                    QLIB_SetLibraryMode((byte)QMSLLibraryMode);
                    phoneHandle = QLIB_QPHONEMS_ConnectServer_FireHose(comPort, qphoneDwonloadHandlerCallBack_delegate);
                }
                else
                {
                    //EMMC DLL is not thread safe so always return 1 while success
                    phoneHandle = QEMMCLib_FireHoseOpenPort(comPort, swdownloadEMMCloghandlerCallBack_delegate);
                }

                if (phoneHandle != 0)
                {
                    comPortNum = comPort;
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
                    }
                }
                else
                {
                    throw new PhoneException("Could not connect to the COMPORT");
                }
            }//end of if ! _Initialized
        }

        /// <summary>
        /// Connect to firehose server without a phone
        /// </summary>
        public void ConnectToServerSimple_FireHose()
        {
            //version = 0;
            //only if the phone was not initialized before or this is a new connection
            //initialize the phone handle to zero
            phoneHandle = 0;
            if (!initialized)
            {
                if (this.eFireHoseLibSrc != FireHoseLibSrc.FIREHOSE_LIB_EMMCDL)
                {
                    // Set the library mode. The default mode is QPST. 
                    // If we want to set the library mode to QPhoneMS then call SetLibraryMode
                    // to set the QMSLLibraryMode property prior to calling this function.
                    QLIB_SetLibraryMode((byte)QMSLLibraryMode);
                    phoneHandle = QLIB_QPHONEMS_ConnectServerSimple_FireHose(qphoneDwonloadHandlerCallBack_delegate);
                }
                else
                {
                    
                }

                if (phoneHandle != 0)
                {
                    comPortNum = 0;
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
                    }
                }
                else
                {
                    throw new PhoneException("Could not connect to the FireHose Server");
                }
            }//end of if ! _Initialized
        }

        /// <summary>
        /// Disconnect from FireHose server
        /// Release the com port handle
        /// </summary>
        public void DisconnectServer_FireHose()
        {
            initialized = false;

            if (this.eFireHoseLibSrc != FireHoseLibSrc.FIREHOSE_LIB_EMMCDL)
            {
                QLIB_DisconnectServer_FireHose(phoneHandle);
                resourceList.Remove(resourceID); // Delete this entry from the resource list
                if (hUserHandle != IntPtr.Zero)
                {
                    CloseUserDefinedTransport(ResourceID);
                    FreeLibrary(hUserHandle);
                    hUserHandle = IntPtr.Zero;
                }
            }
            else
            {
                QEMMCLib_FireHoseClosePort(swdownloadEMMCloghandlerCallBack_delegate);
                resourceList.Remove(resourceID); // Delete this entry from the resource list
            }
        }


        /// <summary>
        /// Return the phone's COM PORT #
        /// </summary>
        /// <returns></returns>
        public uint GetPhoneComPort()
        {
            return comPortNum;
        }


        /// <summary>
        /// Uses GetAllPortList() to determine which ports have phones available, then 
        /// attempts a connection on each of the ports returned.
        /// </summary>
        /// <param name="NumPorts">input/output, The input value is the maximum number of entries that can be added to the pPortList array.  The output value is updated to reflect how many valid ports were found on the system.</param>
        /// <param name="PortList">output, ushort array.  Each value indicates a COM port number that is available on the system.</param>
        /// <param name="NumIgnorePorts">number of ports in the "ignore port list."  Zero to check all ports</param>
        /// <param name="IgnorePortList">a list of port numbers that are to be ignored.  This can speed up the auto detection of ports.</param>
        public void GetAvailablePhonesPortList(ref ushort NumPorts, out ushort[] PortList, ushort NumIgnorePorts, ushort[] IgnorePortList)
        {
           PortList = new ushort[NumPorts];
           byte commandStatus = 0;

           try
           {
              commandStatus = QLIB_GetAvailablePhonesPortList(ref NumPorts, PortList, NumIgnorePorts, IgnorePortList);

              if (commandStatus != 1)
              {
                 throw new PhoneException("Error GetAvailablePhonesPortList");
              }
           }
           catch (Exception e)
           {
              throw new PhoneException("Exception in GetAvailablePhonesPortList.  Exception = " + e.Message);
           }
        }

        public void GetAvailablePhonesHandleIDList(ref uint iNumListSize, ref ulong[] iDeviceHandleList, ref ulong[] iProtocolHandleList, ref uint iDescriptionLength, ref string[] sDescriptionList)
        {
           uint iErrorCode = 0;
           uint iSize = iNumListSize;

           try
           {
              IntPtr[] pDescriptionList = new IntPtr[iNumListSize];
              for (int i=0; i<iSize; i++)
              {
                  pDescriptionList[i] = Marshal.AllocHGlobal((int)iDescriptionLength);
                  sDescriptionList[i] = "";
              }
              
              byte bOK =  QLIB_GetAvailablePhonesHandleIDList(0, /* for future usase. Set 0 for PROT_DIAG */
                     ref iNumListSize,
                     iDeviceHandleList,
                     iProtocolHandleList,
                     ref iDescriptionLength, ref pDescriptionList[0],
                     ref iErrorCode);
              if ((bOK == 0) || (0 == iNumListSize))
              {
                 throw new PhoneException("Error GetAvailablePhonesHandleIDList");
              }
              
              for (int i=0; i<iNumListSize; i++)
              {
                  sDescriptionList[i] = Marshal.PtrToStringAnsi(pDescriptionList[i]);
              }
              for (int i=0; i<iSize; i++)
              {
                  Marshal.FreeHGlobal(pDescriptionList[i]);
                  pDescriptionList[i] = IntPtr.Zero;
              }
           }
           catch (Exception e)
           {
              throw new PhoneException("Exception in GetAvailablePhonesHandleIDList.  Exception = " + e.Message);
           }
        }

        /// <summary>
        /// Loads the User Defined transport C++ library and connects to the DUT
        /// Returns phone handle after connecting to the DUT
        /// </summary>
        public UInt32 LoadUserDefinedTransportLibraryAndConnectDUT(string resourceId, string userDefinedDll)
        {
            // Lets load the library and get all the function handles
            hUserHandle = LoadLibrary(userDefinedDll);
            if (hUserHandle != null)
            {
                // Lets get function pointers for all the functions
                IntPtr pConnect = GetProcAddress(hUserHandle, "OpenUserDefinedTransport");
                IntPtr pUserDefinedSend = GetProcAddress(hUserHandle, "UserDefinedSend");
                IntPtr pUserDefinedReceive = GetProcAddress(hUserHandle, "UserDefinedReceive");
                IntPtr pUserDefinedFlushRx = GetProcAddress(hUserHandle, "UserDefinedFlushTxRx");
                IntPtr pDisconnect = GetProcAddress(hUserHandle, "CloseUserDefinedTransport");
                
                // Check all functions
                if (pConnect == IntPtr.Zero || pUserDefinedReceive == IntPtr.Zero||
                    pUserDefinedSend == IntPtr.Zero || pUserDefinedFlushRx == IntPtr.Zero || pDisconnect == IntPtr.Zero)
                {
                    // There is a problem lets free library
                    FreeLibrary(hUserHandle);
                    hUserHandle = IntPtr.Zero;
                    throw new PhoneException("Error: Loaded User Defined Transport dll does not contain" +
                                             " right function calls: " + userDefinedDll);
                }

                // Make a call to OpenUserDefinedTransport function inside the loaded library
                int ret;
                resourceID = resourceId;
                if (resourceList.ContainsKey(resourceID) == false)
                {
                if ((ret = OpenUserDefinedTransport(resourceId)) == 0)
                {
                        // User handle represents a unique number per UDT connection
                        // This should not conflict with COM port numbers in case there are multi-DUT
                        // situations with UDT and Phone. Hence using a simple mechanism to offset the UDT user handle number.
                        phoneHandle = QLIB_ConnectServer_UserDefinedTransport((IntPtr)(UDT_OFFSET_PORT_NUM + resourceList.Count), 
                                                    pUserDefinedSend, pUserDefinedReceive, pUserDefinedFlushRx, (char)1, (char)1);
                        if (phoneHandle != 0)
                    {
                        contextInfo cInfo = new contextInfo();
                            cInfo.phoneHandle = phoneHandle;
                        cInfo.hUserhandle = hUserHandle;

                            resourceList.Add(resourceID, cInfo);
                            // Doing a ping to ensure that the DUT is connected
                            // This could be used on UDT side to associate phoneHandle 
                            // with the userHandle to handle multi-DUT via UDT situations.
                            IsPhoneConnected();
                            return phoneHandle;
                    }
                    else
                    {
                        throw new PhoneException("OpenUserDefinedTransport command failed; handle = 0");
                    }
                }
                else
                {
                    throw new PhoneException("OpenUserDefinedTransport command failed; Return value: " + ret.ToString());
                }
            }
            else
            {
                    if (activateResource(resourceID))
                    {
                        // Doing a ping to ensure that the DUT is connected
                        // This could be used on UDT side to associate phoneHandle 
                        // with the userHandle to handle multi-DUT via UDT situations.
                        IsPhoneConnected();
                        return phoneHandle;
                    }
                    else
                        throw new PhoneException("OpenUserDefinedTransport command failed; could activate existing resourceID: " + resourceID);
                }
            }
            else
            {
                throw new PhoneException("Could not load User Defined Transport dll: " + userDefinedDll);
            }
        }

        #region Private functions for User Defined transport

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        delegate int OpenUserDefinedDelegate(string resourceId);
        /// <summary>
        /// Method to call a function pointer using delegate for open function
        /// </summary>
        /// <param name="resourceId">String to be passed to the library</param>
        /// <returns>Return value of the called function</returns>
        private int OpenUserDefinedTransport(string resourceId)
        {
            if (hUserHandle != null)
            {
                // Lets get function pointers for all the functions
                IntPtr pConnect = GetProcAddress(hUserHandle, "OpenUserDefinedTransport");
                OpenUserDefinedDelegate openFunc = (OpenUserDefinedDelegate)Marshal.GetDelegateForFunctionPointer(pConnect, typeof(OpenUserDefinedDelegate));
                return openFunc(resourceId);
            }
            else
                throw new PhoneException("UserDefinedTransport layer dll not loaded!");
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        delegate void CloseUserDefinedDelegate(string resourceId);
        /// <summary>
        /// Method to call a function pointer using delegate for close function
        /// </summary>
        /// <param name="resourceId">String to be passed to the library</param>
        /// <returns>Return value of the called function</returns>
        private void CloseUserDefinedTransport(string resourceId)
        {
            if (hUserHandle != null)
            {
                // Lets get function pointers for all the functions
                IntPtr pDisconnect = GetProcAddress(hUserHandle, "CloseUserDefinedTransport");
                CloseUserDefinedDelegate closeFunc = (CloseUserDefinedDelegate)Marshal.GetDelegateForFunctionPointer(pDisconnect, typeof(CloseUserDefinedDelegate));
                closeFunc(resourceId);
            }
        }
        #endregion

        /// <summary>
        /// Check to see if the phone is connected or not
        /// </summary>
        public bool IsPhoneConnected()
        {
            byte connectStatus = 0;
            connectStatus = QLIB_IsPhoneConnected(phoneHandle);
            if (connectStatus == 1)
            {
                return true;
            }
            else
            {
                return false;
            }            
        }

        /// <summary>
        /// Send a send/response type packet to the phone.
        /// </summary>
        /// <param name="requestSize">Size of send message</param>
        /// <param name="reqBuffer">Request message byte buffer</param>
        /// <param name="resSize">Max response message size allowed</param>
        /// <param name="respBuff">Byte buffer to hold response packet</param>
        public void SendSync(short requestSize, byte[] reqBuffer, ref short resSize, byte[] respBuff)
        {
            //resSize =0 gives error while sending the packet and hence set it to
            //non-zero if its zero
            if (resSize == 0)
            {
                resSize = PhoneConstants.DefaultRespSize;
            }

            byte result = QLIB_SendSync(phoneHandle, requestSize, reqBuffer, ref resSize,respBuff, 20000);
            
            if (result == 0)
            {
                throw new PhoneException("SendSync: QMSL Error occurred");
            }
        }

        /// <summary>
        /// This function is used to reboot the device based on the DMSS Download Protocol
        /// </summary>
        /// <param name="timeoutSeconds"></param>

        public void QPHONEMS_DLoad_Reset(uint timeoutSeconds)
        {
            byte retval = 0x00;
            retval = QLIB_QPHONEMS_DLoad_Reset(phoneHandle, timeoutSeconds);
            if (retval != 1) { throw new Exception("Failed to reboot the phone " + retval); }
        }
        
        ///<summary>
        /// This function is used to get the phone version in the Download mode based on the DMSS Download Protocol
        ///</summary>
        ///<param name="timeoutSeconds"></param>

        public void QPHONEMS_DLoadVersionReq(uint timeoutSeconds)
        {
            byte retval = 0x00;            
            retval = QLIB_QPHONEMS_DLoadVersionReq(phoneHandle, timeoutSeconds);
            if (retval != 1) { throw new Exception("Failed to get the phone version " + retval ); }
        }

        /// <summary>
        /// Mode control commands for the phone.
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="resetdelay"></param>
        public void ModeControl(mode_enum_type mode, int resetdelay)
        {
            if (QLIB_DIAG_CONTROL_F(phoneHandle, (int)mode) == 0)
            {
                throw new PhoneException("Error in QTA.Phone.ModeControl :Error in setting phone mode to " + mode.ToString());
            }
            //Sleep for the specified time
            Thread.Sleep(resetdelay);
        }

        /// </summary>
        /// <param name="mode">Phone state (online, offline-d, reset, ftm,...)</param>
        /// <param name="resetdelay">Delay in mSec before return</param>
        public void DIAG_CONTROL_F(mode_enum_type mode, int resetdelay)
        {
            if( QLIB_DIAG_CONTROL_F( phoneHandle, (int)mode ) == 0)
            {
               throw new PhoneException("Error in QTA.Phone.ModeControl :Error in setting phone mode to "+mode.ToString());
            }
            //Sleep for the specified time
            Thread.Sleep(resetdelay);
        }

        /// <summary>
        /// Resets the phone, and waits specified time before returning
        /// </summary>
        /// <param name="resetdelay"></param>
        public void ResetPhone(int resetdelay)
        {
            // must wait before issuing commands
            ModeControl(mode_enum_type.MODE_OFFLINE_D_F, 2000);

            // after sending command, want to delay before returning based on input
            // this allows phone to reboot, and load AMSS
            ModeControl(mode_enum_type.MODE_RESET_F, resetdelay);
        }

        /// <summary>
        /// Set Tx ON/OFF
        /// </summary>
        /// <param name="on_off">true = tx on, false = tx off</param>
        public void SetTxState(bool onOff)
        {
            if( onOff )
           {
                if (QLIB_FTM_SET_TX_ON(phoneHandle) == 0)
                {
                    throw new PhoneException("Could not turn ON the TX");
                }
           }
           else
           {
                if (QLIB_FTM_SET_TX_OFF(phoneHandle) == 0)
                {
                    throw new PhoneException("Could not turn OFF the TX");
                }
           }
        }

       
        /// <summary>
        /// Set Tx ON/OFF
        /// </summary>
        /// <param name="on_off"></param>
        /// <returns></returns>
        public void SetTxON(bool on_off)
        {
            if( on_off )
           {
                if( QLIB_FTM_SET_TX_ON( phoneHandle )==0)
                {
                    throw new PhoneException("Could not turn ON the TX");
                }
           }
           else
           {
                if(QLIB_FTM_SET_TX_OFF( phoneHandle )==0)
                {
                    throw new PhoneException("Could not turn OFF the TX");
                }
           }
        }

        public void FTM_SET_TX_ON()
        {
            if (QLIB_FTM_SET_TX_ON(phoneHandle) == 0)
            {
                throw new PhoneException("Could not turn ON the TX");
            }
        }
        public void FTM_SET_TX_OFF()
        {
            if (QLIB_FTM_SET_TX_OFF(phoneHandle) == 0)
            {
                throw new PhoneException("Could not turn offthe TX");
            }
        }

        public void FTM_SET_PA_STATE(byte iPA_State, ref UInt16 iFTM_Error_Code)
        {
            if (QLIB_FTM_SET_PA_STATE(phoneHandle, iPA_State, ref iFTM_Error_Code) == 0)
            {
                throw new PhoneException("QLIB_FTM_SET_PA_STATE throws exception");
            }
        }

        public void FTM_SET_PDM(UInt16 iPDMtype, UInt16 iPDMvalue)
        {
            if (QLIB_FTM_SET_PDM(phoneHandle, iPDMtype, iPDMvalue) == 0)
            {
                throw new PhoneException("QLIB_FTM_SET_PDM throws exception");
            }
        }

        public void FTM_SET_CHAN(UInt16 iChannel)
        {
            if (QLIB_FTM_SET_CHAN(phoneHandle, iChannel) == 0)
            {
                throw new PhoneException("QLIB_FTM_SET_CHAN throws exception");   
            }
        }
        /// <summary>
        /// Set Rx1 ON/OFF
        /// </summary>
        /// <param name="rx1On"></param>
        public void SetRx1On(bool rx1On)
        {
           if (rx1On == true)
            {
                currentModeID = FTM_Mode_Id_Enum.FTM_MODE_ID_CDMA_1X_RX1;
            }
           else
            {
                currentModeID = FTM_Mode_Id_Enum.FTM_MODE_ID_CDMA_1X;
            }
           if(QLIB_FTM_SET_MODE_ID(phoneHandle, (short)currentModeID)==0)
            {
                throw new PhoneException("Could not turn set Rx1 On");
            }
        }

        /// <summary>
        /// Set Secondary Chain Mode
        /// </summary>
        /// <param name="newMode"></param>
        public void FTM_SET_SECONDARY_CHAIN(FTM_SecondaryChainMode newMode)
        {
            if (QLIB_FTM_SET_SECONDARY_CHAIN(phoneHandle, (ushort)newMode) == 0)
            {
                throw new PhoneException("Error setting secondary chain mode");
            }
        }
 
        /// <summary>
        /// Set FTM mode
        /// </summary>
        /// <param name="mode">Phone mode (technology and band class)</param>
        public void FTM_SET_MODE(FTM_RF_Mode_Enum mode)
        {
            //currentMode = mode;

            if (QLIB_FTM_SET_MODE(phoneHandle, (short)mode) == 0)
            {
                throw new PhoneException("Error setting RF Mode in the phone");
            }
        }

        public void FTM_SET_MODE(CDMA_Bands cdmaBand)
        {
            //currentMode = mode;

            if (QLIB_FTM_SET_MODE(phoneHandle, (short)cdmaBand) == 0)
            {
                throw new PhoneException("Error setting RF Mode in the phone");
            }
        }
        public void FTM_SET_MODE(WCDMA_Bands wcdmaBand)
        {
            //currentMode = mode;

            if (QLIB_FTM_SET_MODE(phoneHandle, (short)wcdmaBand) == 0)
            {
                throw new PhoneException("Error setting RF Mode in the phone");
            }
        }
        public void FTM_SET_MODE(GSM_Bands gsmBand)
        {
            //currentMode = mode;

            if (QLIB_FTM_SET_MODE(phoneHandle, (short)gsmBand) == 0)
            {
                throw new PhoneException("Error setting RF Mode in the phone");
            }
        }


        /// <summary>
        /// Set Secondary Chain Mode
        /// </summary>
        /// <param name="newMode"></param>
        public void SetSecondaryChainMode(FTM_SecondaryChainMode newMode)
        {
            if (QLIB_FTM_SET_SECONDARY_CHAIN(phoneHandle, (ushort)newMode)==0)
            {
                throw new PhoneException("Error setting secondary chain mode");
            }
        }
        
        /// <summary>
        /// Set FTM mode
        /// </summary>
        /// <param name="mode"></param>
        public void SetMode( FTM_RF_Mode_Enum mode )
        {
            if (QLIB_FTM_SET_MODE(phoneHandle, (short)mode)==0)
            {
                throw new PhoneException("Error setting RF Mode in the phone");
            }
        }


        /// <summary>
        /// Get GPS CN
        /// </summary>
        /// <param name="iCtoN"></param>
        public void FTM_GET_CTON(long[] cToN)
        {
            if (QLIB_FTM_GET_CTON(phoneHandle, cToN) == 0)
            {
                throw new PhoneException("Error getting GPS CN from the phone");
            }
        }
        
        /// <summary>
        /// Get GPS CN
        /// </summary>
        /// <param name="iCtoN"></param>
        public void Get_GPS_CN( long[] cToN)
        {
            if(QLIB_FTM_GET_CTON( phoneHandle, cToN)==0)
            {
                throw new PhoneException("Error getting GPS CN from the phone");
            }
        }

        /// <summary>
        /// Set Channel
        /// </summary>
        /// <param name="iChannel"></param>
        public void Set_CHAN( ushort iChannel)
        {
            if (QLIB_FTM_SET_CHAN(phoneHandle, iChannel) == 0)
            {
                throw new PhoneException("Error setting CH to the phone");
            }
        }

        public void FTM_LTE_SET_TX_CARRIER_INDEX()
        {
            byte status = 0;
            QLIB_FTM_LTE_SET_TX_CARRIER_INDEX(phoneHandle, ref status);
            return;
        }

        public void FTM_RF_MODE_EXIT()
        {
            ushort status = 0;
            QLIB_FTM_RF_MODE_EXIT(phoneHandle, ref status);
            return;
        }

        public bool FTM_StateConfirm()
        {
            ulong iPhoneMode = 0;
            if (!IsFTM_Mode())
            {
                //throw new PhoneException("QLIB_GetPhoneOperatingMode Failed");
                if (iPhoneMode != 1)
                {
                    if (QLIB_DIAG_CONTROL_F(phoneHandle, 3) == 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }


        ///// <summary>
        ///// Set transmit burst
        ///// </summary>
        ///// <param name="iSlotNum, iDataSource, iTSCindex, iNumBursts, bIsInfiniteDuration"></param>
        //public void Set_Tranmit_Burst(byte iSlotNum, Modulation_Data_Source iDataSource, byte iTSCindex, ulong iNumBursts, IsInfiniteDuration bIsInfiniteDuration)
        //{
        //    if (QLIB_FTM_SET_TRANSMIT_BURST(phoneHandle, iSlotNum, iDataSource, iTSCindex, iNumBursts, bIsInfiniteDuration) == 0)
        //    {
        //        throw new PhoneException("Error setting transmit burst");
        //    }
        //}

        ///// <summary>
        ///// Set transmit continuously
        ///// </summary>
        ///// <param name="iSlotNum, iDataSource, iTSCindex, iNumBursts, bIsInfiniteDuration"></param>
        //public void Set_Transmit_Cont(byte iSlotNum, Modulation_Data_Source iDataSource, byte iTSCindex, ulong iNumBursts, IsInfiniteDuration bIsInfiniteDuration)
        //{
        //    if (QLIB_FTM_SET_TRANSMIT_CONT(phoneHandle, iSlotNum, iDataSource, iTSCindex, iNumBursts, bIsInfiniteDuration) == 0)
        //    {
        //        throw new PhoneException("Error setting transmit continuously (CW mode)");
        //    }
        //}

        ///// <summary>
        ///// Set PA DAC Input
        ///// </summary>
        ///// <param name="iDACinput"></param>
        //public void Set_PA_DAC_Input(ushort iDACinput)
        //{
        //    if (QLIB_FTM_SET_PA_DAC_INPUT(phoneHandle, iDACinput) == 0)
        //    {
        //        throw new PhoneException("Error setting PA DAC Input");
        //    }
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="iWaveformType"></param>
        ///// <param name="iWaveformAttrib"></param>
        //public void Set_CDMA_Tx_Waveform(byte iWaveformType, byte iWaveformAttrib)
        //{
        //    if (QLIB_FTM_SET_TX_WAVEFORM(phoneHandle, iWaveformType, iWaveformAttrib) == 0)
        //    {
        //        throw new PhoneException("Error setting CDMA Tx Waveform");
        //    }
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="bSelectCW"></param>
        //public void Set_CDMA_CW_Waveform(byte bSelectCW)
        //{
        //    if (QLIB_FTM_CDMA_CW_WAVEFORM(phoneHandle, bSelectCW) == 0)
        //    {
        //        throw new PhoneException("Error setting CDMA CW Waveform");
        //    }
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="iPArange"></param>
        //public void Set_CDMA_Set_PA_Range(ushort iPArange)
        //{
        //    if (QLIB_FTM_SET_PA_RANGE(phoneHandle, iPArange) == 0)
        //    {
        //        throw new PhoneException("Error setting CDMA PA Range");
        //    }
        //}

        //public void Set_CDMA_Set_PDM(ushort iPDMtype, ushort iPDMvalue)
        //{
        //    if (QLIB_FTM_SET_PDM(phoneHandle, iPDMtype, iPDMvalue) == 0)
        //    {
        //        throw new PhoneException("Error setting CDMA PDM Value");
        //    }
        //}

        ///// <summary>
        ///// This API forces the transmitter to use the specified RF gain index.
        ///// </summary>
        ///// <param name="iSlotNum,iDACinput,mode"></param>

        //public void Set_Tx_Liner_RGI(ushort iSlotNum, ushort iRgiIndex, byte iModeType)
        //{
        //    if (QLIB_FTM_GSM_SET_LINEAR_RGI(phoneHandle, iSlotNum, iRgiIndex, iModeType) == 0)
        //    {
        //        throw new PhoneException("Error setting TX_LINEAR_RGI");
        //    }
        //}


        ///// <summary>
        /////Factory Test Mode GSM Commands Set Tx frame matrix,this function configures the Tx slots,PwrLevel,ModScheme.
        ///// iModScheme  = Modulation Code Scheme; 0=MCS1, 1=MCS2, to 8=MCS9 
        ///// iSlotNum  = Slot number to be configured, 0 to 7  
        /////iTurnSlotOn  = Turn the slot on or off, 0=OFF, 1=ON  
        /////iPwrLevel  = Power level for this slot; should be in dB*100  
        ///// </summary>
        ///// <param name="iSlotNum,iTurnSlotOn,iPwrLevel,iModScheme"></param>

        //public void Set_Tx_Fram_Matrix(byte iSlotNum, byte iTurnSlotOn, ushort iPwrLevel, byte iModScheme)
        //{
        //    if (QLIB_FTM_SET_TX_FRAME_MATRIX(phoneHandle, iSlotNum, iTurnSlotOn, iPwrLevel, iModScheme) == 0)
        //    {
        //        throw new PhoneException("Error setting Fram_Matrix");
        //    }
        //}

        ///// <summary>
        ///// Sets up Linear PA Range
        ///// </summary>
        ///// <param name="iSlotNum, iPArange"></param>
        //public void Set_FTM_SET_GSM_LINEAR_PA_RANGE(byte iSlotNum, ushort iPArange)
        //{
        //    if (QLIB_FTM_SET_GSM_LINEAR_PA_RANGE(phoneHandle, iSlotNum, iPArange) == 0)
        //    {
        //        throw new PhoneException("Error setting PA Range");
        //    }
        //}

        ///// <summary>
        ///// This command is used to set LTE TX band width
        ///// </summary>
        //public void LTESetTxBandwidth(ushort itxChanBW)
        //{
        //    if (QLIB_FTM_LTE_SET_TX_BANDWIDTH(phoneHandle, itxChanBW) == 0)
        //    {
        //        throw new PhoneException("Fail to set LTE Tx bandwidth: " + itxChanBW);
        //    }
        //}

        ///// <summary>
        ///// This command is used to set LTE RX band width
        ///// </summary>
        //public void LTESetRxBandwidth(ushort itxChanBW)
        //{
        //    if (QLIB_FTM_LTE_SET_RX_BANDWIDTH(phoneHandle, itxChanBW) == 0)
        //    {
        //        throw new PhoneException("Fail to set LTE Rx bandwidth: " + itxChanBW);
        //    }
        //}

        ///// <summary>
        ///// This command is used to set LTE TX modulation type:QPSK,16QAM,64QAM...
        ///// </summary>
        //public void LTESetTxModulation(ulong iModulationType)
        //{
        //    if (QLIB_FTM_LTE_SET_TX_MODULATION_TYPE(phoneHandle, iModulationType) == 0)
        //    {
        //        throw new PhoneException("Fail to set LTE Tx modulation: " + iModulationType);
        //    }
        //}

        ///// <summary>
        ///// This command is used to Get RX LAN offset
        ///// </summary>
        //public void GetLNAOffset(ushort iLNAindex, short iExpectedRX_AGC, out short iLNAoffsetValue)
        //{
        //    byte _ok = 0x0;
        //    short LNAoffsetValue = 0;
        //    if (QLIB_FTM_GET_LNA_OFFSET(phoneHandle, iLNAindex, iExpectedRX_AGC, ref LNAoffsetValue) != 0)
        //    {
        //        iLNAoffsetValue = LNAoffsetValue;
        //    }
        //    else
        //    {
        //        iLNAoffsetValue = 0;
        //        throw new PhoneException("Fail to get LNA Offset.");
        //    }
        //}

        /// <summary>
        /// Write an SPC to the phone
        /// </summary>
        /// <returns>true if successful</returns>
        public void SendSPC(byte[] spcBytes)
        {
            ushort _eStatus = (ushort)nv_stat_enum_type.NV_FAIL_S;
            byte[] spcCode = new byte[6];
            byte _ok = 0x0;

            _ok = QLIB_DIAG_SPC_F(phoneHandle, spcBytes, ref _eStatus);

//            if (_eStatus == (ushort)nv_stat_enum_type.NV_DONE_S || _eStatus == (ushort)nv_stat_enum_type.NV_NOTACTIVE_S)
            if(_ok == 0x1)
            {
                return;
            }
            else
            {
                throw new PhoneException("Failed to set SPC.  Error Code = " + _eStatus.ToString());
            }
        }

        #region QMSL Logging

        /// <summary>
        /// Start QLIB Text Logging
        /// </summary>
        /// <param name="logFileName">full path name of log file</param>
        public void StartLogging(string logFileName)
        {
            if (QLIB_StartLogging(phoneHandle, logFileName) == 0)
            {
                throw new PhoneException("Error starting QLIB Text Logging");
            }
        }

        /// <summary>
        /// Stop QLIB Text Logging
        /// </summary>
        public void StopLogging()
        {
            if (QLIB_StopLogging(phoneHandle) == 0)
        {
                throw new PhoneException("Error stopping QLIB Text Logging");
            }
        }
        public delegate void QMSLTextLogCB(UInt32 timeInMS, UInt16 logLevel, string message);

        public void ConfigureLibraryTextLogCallBack(QMSLTextLogCB pAsyncMessageCB)
        {
            qmslTextLogCB = pAsyncMessageCB;
            AsyncMessageCB = MyAsyncMessageCB;
           
            QLIB_ConfigureLibraryTextLogCallBack(phoneHandle, AsyncMessageCB);
        }

        public void MyAsyncMessageCB(ushort iMessageSize, IntPtr iMessageBuffer, UInt32 contextID)
        {

            byte[] rawmessage = new byte[512];
            
            Marshal.Copy(iMessageBuffer, rawmessage, 0, 512);

            UInt16 marker = 0;

            for (UInt16 i = 8; i < 512; i++)
            {
                if (rawmessage[i] == 0x00)
                {
                    marker = i;
                    break;
                }
            }

            string result = System.Text.Encoding.ASCII.GetString(rawmessage, 8, marker - 8 );

            UInt32 logLevel = 0;
            logLevel = (UInt32)(rawmessage[1]);
            logLevel = logLevel << 8;
            logLevel += (UInt32)(rawmessage[0]);
            //logLevel += (UInt16)(rawmessage[1]) << (UInt16)(8);

            UInt32 time = 0;
            time = (UInt32)(rawmessage[7]);
            time = time << 8;
            time += (UInt32)(rawmessage[6]);
            time = time << 8;
            time += (UInt32)(rawmessage[5]);
            time = time << 8;
            time += (UInt32)(rawmessage[4]);
       
            if (qmslTextLogCB != null)
                qmslTextLogCB(time,(UInt16)logLevel, result);
        }

        public asyncMessageCB AsyncMessageCB = null;
        private QMSLTextLogCB qmslTextLogCB = null;
        /// <summary>
        /// Start QLIB Text Logging
        /// </summary>
        /// <param name="logFileName">full path name of log file</param>
        public void SetLogFlags()
        {
            if (QLIB_SetLogFlags(phoneHandle, PhoneConstants.LOG_DEFAULT) == 0)
        {
                throw new PhoneException("Error setting QLIB Log Flags");
            }
        }
        
        /// <summary>
        /// Start DLF Logging
        /// </summary>
        /// <param name="logFileName">full path name of log file</param>
        public void StartDLF_Logging(string logFileName)
        {
            if (QLIB_StartDLF_Logging(phoneHandle, logFileName, (byte)1) != 1) 
            {
                throw new PhoneException("Error starting DLF Logging");
            }
        }

        /// <summary>
        /// Stop DLF Logging
        /// </summary>
        public void StopDLF_Logging()
        {
            if (QLIB_StopDLF_Logging(phoneHandle) != 1)
            {
                throw new PhoneException("Error stopping DLF Logging");
            }
        }

         /// <summary>
        /// Stop DLF Logging
        /// </summary>
        public void StartAsyncCapture( int iSSID, int iRT_MASK )
        {
            if(QLIB_DIAG_SetMessageFilter(phoneHandle, (ushort)iSSID, (uint)iRT_MASK) == 0)
            {
                throw new PhoneException("Error setting message filter");
            }

            // Enable all phone logging
            if(QLIB_DIAG_SetPhoneLoggingState(phoneHandle, true) == 0)
            {
                throw new PhoneException("Error setting phone logging state");
            }
        }

        #endregion
       
        /// <summary>
        /// Disconnect from QPST server
        /// Release the com port handle
        /// </summary>
        public void DisconnectServer()
        {
            initialized = false;
            QLIB_DisconnectServer(phoneHandle);
            resourceList.Remove(resourceID); // Delete this entry from the resource list
            if (hUserHandle != IntPtr.Zero)
            {
                CloseUserDefinedTransport(ResourceID);
                FreeLibrary(hUserHandle);
                hUserHandle = IntPtr.Zero;
            }
        }

        /// <summary>
        /// Disconnect from All servers
        /// Release the com port handle
        /// </summary>
        public void DisconnectAllServers()
        {
            initialized = false;
            QLIB_DisconnectAllServers();

            foreach (KeyValuePair<string, contextInfo> item in resourceList)
            {
                if (item.Value.hUserhandle != IntPtr.Zero)
                {
                    CloseUserDefinedTransport(item.Key);
                    FreeLibrary(item.Value.hUserhandle);
                }
            }
            hUserHandle = IntPtr.Zero;
            resourceList.Clear();   // clear the resource list
        }

        /// <summary>
        /// Set dual antenna phone test call mode
        /// </summary>
        /// <param name="mode"></param>
        public void FTM_SECOND_CHAIN_TEST_CALL(TestCallMode mode)
        {
            if (QLIB_FTM_SECOND_CHAIN_TEST_CALL(phoneHandle, ((ushort)mode))==0)
            {
                throw new PhoneException("Fail to set test call mode.");
            }
        }

        /// <summary>
        /// Set system Mode ID
        /// </summary>
        /// <param name="modeID"></param>
        public void FTM_SET_MODE_ID(FTM_Mode_Id_Enum modeID)
        {
            if (QLIB_FTM_SET_MODE_ID(phoneHandle, ((short)modeID))==0)
            {
                throw new PhoneException("Fail to set mode ID:" + modeID);
            }
            currentModeID = modeID;
        }

        public void FTM_LTE_SET_HD_FDD(byte bEnable_HD_FDD)
        {
            byte status = 0;
            if (QLIB_FTM_LTE_SET_HD_FDD(phoneHandle, bEnable_HD_FDD, ref status) == 0)
            {
                throw new PhoneException("set HD FDD fail!");
            }
        }

        /// <summary>
        /// Set to calibaration mode
        /// </summary>
        /// <param name="iCalState"></param>
        public void FTM_SET_CAL_MODE(UInt16 iCalState)
        {
            if (QLIB_FTM_SET_CALIBRATION_STATE(phoneHandle, iCalState) == 0)//1---cal state
            {
                throw new PhoneException("Fail to set to cal mode");
            }
        }

        public void  FTM_GET_UNIFIED_ENH_THERM_V2(byte iTechFamily, byte iBand, byte iSubBand,
                                                             byte iSigPath, byte iRfmDevice,
                                                             ref Int16 iThermValue, ref Int16 iThermValueDegC )
        {
            if (QLIB_FTM_GET_UNIFIED_ENH_THERM_V2(phoneHandle, iTechFamily, iBand, iSubBand,
                                                              iSigPath, iRfmDevice,
                                                             ref iThermValue, ref iThermValueDegC) == 0)
            {
                throw new PhoneException("FTM_GET_UNIFIED_ENH_THERM_V2 failure");
            }        
        }

        /// <summary>
        /// This command is used to get applications available on a SIM card
        /// </summary>
        public bool Check_SIM_Card(out ushort numSlots, out ushort slot1Inserted, out ushort slot1Apps, out ushort slot2Inserted, out ushort slot2Apps)
        {
            byte _ok = 0x0;
            ushort _numSlots = 0;
            ushort _slot1Inserted = 0;
            ushort _slot1Apps = 0;
            ushort _slot2Inserted = 0;
            ushort _slot2Apps = 0;

            _ok = QLIB_GSDIDIAG_GET_AVAILABLE_APPS(phoneHandle, ref _numSlots, ref _slot1Inserted, ref _slot1Apps, ref _slot2Inserted, ref _slot2Apps);

            numSlots = _numSlots;
            slot1Inserted = _slot1Inserted;
            slot2Inserted = _slot2Inserted;
            slot1Apps = _slot1Apps;
            slot2Apps = _slot2Apps;
            
            if (_ok == 0x1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private byte[] GetRadioConfigReqByteArray(FTM_RF_Debug_Property_Struct req_struct)
        {
            List<byte> reqList = new List<byte>();
            byte[] temp = BitConverter.GetBytes(req_struct.num_properties);
            reqList.AddRange(temp);

            for (int i = 0; i < req_struct.num_properties; i++)
            {
                temp = BitConverter.GetBytes(req_struct.properties[i].type);
                reqList.AddRange(temp);
                temp = BitConverter.GetBytes(req_struct.properties[i].value);
                reqList.AddRange(temp);
            }

            int len = reqList.Count;
            byte[] reqArray = new byte[len];
            for (int i = 0; i < len; i++)
            {
                reqArray[i] = reqList[i];
            }

            return reqArray;
        }

        const int MAX_SIZESOF_FTM_RF_TEST_PROPERTY_DATA = 3076;

        private void GenRadioConfigRspStruct(ref FTM_RF_Debug_Property_Struct rspStruct, byte[] rspArray)
        {
            int index = 0;
            rspStruct.num_properties = BitConverter.ToUInt32(rspArray, index);
            index += 4;
            if ( rspStruct.num_properties > 0 )
            {
                rspStruct.properties = new FTM_RF_Debug_Property_Date_Type[rspStruct.num_properties];
                for (int i = 0; i < rspStruct.num_properties; i++)
                {
                    rspStruct.properties[i].type = BitConverter.ToUInt32(rspArray, index);
                    index += 4;
                    rspStruct.properties[i].value = BitConverter.ToInt64(rspArray, index);
                    index += 8;
                }
            }
            else
                rspStruct.properties = null;
        }

        public void FTM_RF_TEST_CMD_RADIO_CONFIGURE(
            UInt32 subscriber,
            UInt32 technology,
            ref FTM_RF_Debug_Property_Struct request_struct,
            ref FTM_RF_Debug_Property_Struct response_struct,
            ref UInt32 error_code,
            ref UInt32 specific_err_code)
        {
            byte[] reqArray = GetRadioConfigReqByteArray(request_struct);
            byte[] rspArray = new byte[MAX_SIZESOF_FTM_RF_TEST_PROPERTY_DATA];
            if (QLIB_FTM_RF_TEST_CMD_RADIO_CONFIGURE(phoneHandle,
                subscriber,
                technology,
                reqArray,
                rspArray,
                ref error_code,
                ref specific_err_code) == 0)
            {
                throw new PhoneException("QLIB_FTM_RF_TEST_CMD_RADIO_CONFIGURE failure");
            }

            GenRadioConfigRspStruct(ref response_struct, rspArray);

        }

        public void FTM_RF_DEBUG_CMD_RADIO_CONFIGURE(
            UInt32 technology,
            ref FTM_RF_Debug_Property_Struct req_struct,
            ref FTM_RF_Debug_Property_Struct rsp_struct,
            ref UInt32 error_code,
            ref UInt32 specific_err_code)
        {
            byte[] reqArray = GetRadioConfigReqByteArray(req_struct);
            byte[] rspArray = new byte[MAX_SIZESOF_FTM_RF_TEST_PROPERTY_DATA];
            if (QLIB_FTM_RF_DEBUG_CMD_RADIO_CONFIGURE(
                phoneHandle,
                technology,
                reqArray,
                rspArray,
                ref error_code,
                ref specific_err_code) == 0)
            {
                throw new PhoneException("QLIB_FTM_RF_Debug_CMD_RADIO_CONFIGURE failure");
            }

            GenRadioConfigRspStruct(ref rsp_struct, rspArray);
        }

        public void FTM_RF_DEBUG_CMD_TX_OVERRIDE(
            UInt32 technology,
            ref FTM_RF_Debug_Property_Struct req_struct,
            ref FTM_RF_Debug_Property_Struct rsp_struct,
            ref UInt32 error_code,
            ref UInt32 specific_err_code)
        {
            byte[] reqArray = GetRadioConfigReqByteArray(req_struct);
            byte[] rspArray = new byte[MAX_SIZESOF_FTM_RF_TEST_PROPERTY_DATA];
            if (QLIB_FTM_RF_DEBUG_CMD_TX_OVERRIDE(
                phoneHandle,
                technology,
                reqArray,
                rspArray,
                ref error_code,
                ref specific_err_code) == 0)
            {
                throw new PhoneException("QLIB_FTM_RF_Debug_CMD_TX_OVERRIDE failure");
            }

            GenRadioConfigRspStruct(ref rsp_struct, rspArray);
        }

        public void FTM_RF_DEBUG_CMD_RX_OVERRIDE(
            UInt32 technology,
            ref FTM_RF_Debug_Property_Struct req_struct,
            ref FTM_RF_Debug_Property_Struct rsp_struct,
            ref UInt32 error_code,
            ref UInt32 specific_err_code)
        {
            byte[] reqArray = GetRadioConfigReqByteArray(req_struct);
            byte[] rspArray = new byte[MAX_SIZESOF_FTM_RF_TEST_PROPERTY_DATA];
            if (QLIB_FTM_RF_DEBUG_CMD_RX_OVERRIDE(
                phoneHandle,
                technology,
                reqArray,
                rspArray,
                ref error_code,
                ref specific_err_code) == 0)
            {
                throw new PhoneException("QLIB_FTM_RF_Debug_CMD_RX_OVERRIDE failure");
            }

            GenRadioConfigRspStruct(ref rsp_struct, rspArray);
        }

        public void FTM_RF_DEBUG_CMD_TX_MEASURE(
            UInt32 technology,
            ref FTM_RF_Debug_Property_Struct req_struct,
            ref FTM_RF_Debug_Property_Struct rsp_struct,
            ref UInt32 error_code,
            ref UInt32 specific_err_code)
        {
            byte[] reqArray = GetRadioConfigReqByteArray(req_struct);
            byte[] rspArray = new byte[MAX_SIZESOF_FTM_RF_TEST_PROPERTY_DATA];
            if (QLIB_FTM_RF_DEBUG_CMD_TX_MEASURE(
                phoneHandle,
                technology,
                reqArray,
                rspArray,
                ref error_code,
                ref specific_err_code) == 0)
            {
                throw new PhoneException("QLIB_FTM_RF_Debug_CMD_TX_MEASURE failure");
            }

            GenRadioConfigRspStruct(ref rsp_struct, rspArray);
        }

       
    }//end phone class

}
