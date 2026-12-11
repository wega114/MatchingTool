using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QC.QMSLPhone;
using System.Runtime.InteropServices;
using System.IO;
using System.Threading;

namespace Auto_RF
{
    class LTE_debug_API
    {
        List<FTM_RF_Mode_Enum> LTEband = new List<FTM_RF_Mode_Enum> { FTM_RF_Mode_Enum.PHONE_MODE_LTE_B1, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B2, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B3, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B4, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B5, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B7, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B8, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B9, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B10, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B11, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B12, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B13, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B14
        , FTM_RF_Mode_Enum.PHONE_MODE_LTE_B17, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B18, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B19, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B20, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B21, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B22, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B24, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B25, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B26, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B27, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B28, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B28, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B28, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B29, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B30
        , FTM_RF_Mode_Enum.PHONE_MODE_LTE_B31, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B32, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B33, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B34, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B35, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B36, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B37, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B38, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B39, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B40, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B41, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B42, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B43, FTM_RF_Mode_Enum.PHONE_MODE_MAX
        , FTM_RF_Mode_Enum.PHONE_MODE_LTE_B45, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B46, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B47, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B48, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B66, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX
        , FTM_RF_Mode_Enum.PHONE_MODE_LTE_B71, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B72, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B73, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B85, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX};

        public static int[] TxChannel = { 18300, 18900, 19575, 20175, 20525, 21100, 21625, 21975, 22450, 22850, 23095, 23230, 23330, 23790, 23925, 24075, 24300, 24525, 25000, 25870, 26365, 26865, 27125, 27435, 27210, 27659, 0, 27710, 27785, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 131522, 132322, 0, 132822, 0, 133047, 133297, 133497, 133547, 133787, 0, 0, 134092, 0, 134207 };
        public bool Query(string Project, string band, bool lte)
        {
            structFTM_RF_TEST_PROPERTY_DATA_BULK pathInfo = new structFTM_RF_TEST_PROPERTY_DATA_BULK();
            structFtmUnifiedTxRxPathInfoResponse retInfo = new structFtmUnifiedTxRxPathInfoResponse();
            List<string> AllPaths = new List<string> { };
            List<string> tmp_path = new List<string> { };
            string tmp_p = "";
            string rxAsso = "";
            API rAPI = new API();

            bool ret = false;
            Log.ConsoleOutput("=========Start Query===================");
   
            //Disconnect all DUT
            //rAPI.DisConnectDUT();

            //Connect DUT
            rAPI.ConnectDUT();


            /*
            //set FTM mode
            ret = rAPI.DIAG_CONTROL_F(mode_enum_type.MODE_FTM_F, 1000);
            if (!ret) return false;

            if (rAPI.IsFTM_Mode() == false)
            {
                Log.ConsoleOutput("FTM Mode fail.");
                return false;
            }
            
            //set calibration mode
            ret = rAPI.FTM_SET_CAL_MODE(1);
            if (!ret) return false;

            */
            //Log.ConsoleOutput("band" + band.ToString());
            try
            {
                pathInfo.num_properties = 5;
                pathInfo.propertyData = new structFtmRfTestPropertyDataType[pathInfo.num_properties];
                pathInfo.propertyData[0].type = 0; // Technology
                if (lte)
                {
                    pathInfo.propertyData[0].value = 10;//LTE:10, 5G:18
                }
                else
                {
                    pathInfo.propertyData[0].value = 18;//LTE:10, 5G:18
                }

                pathInfo.propertyData[1].type = 2; // Band
                if (lte)
                {
                    pathInfo.propertyData[1].value = (uint)Int16.Parse(band.Replace('B', ' '));
                }
                else
                {
                    pathInfo.propertyData[1].value = (uint)Int16.Parse(band.Replace('N', ' '));
                }

                pathInfo.propertyData[2].type = 3; // SubBand
                pathInfo.propertyData[2].value = 0;

                pathInfo.propertyData[3].type = 1; // Version
                pathInfo.propertyData[3].value = 1;//0xFFFF; // Ask MPSS to return the max version

                pathInfo.propertyData[4].type = 13; // IDC Bitmask
                pathInfo.propertyData[4].value = 65535;
                retInfo.bandData = new structFtmUnifiedTxRxPathInfoBandData[pathInfo.num_properties];
                retInfo.bandData[0].version0Data = new structFtmUnifiedTxRxPathInfoVersion0[30];
               ret = FTM_GET_UNIFIED_RF_PATH_INFORMATION(ref pathInfo, ref retInfo);
                Log.ConsoleOutput("retInfo.errorstatus:" + retInfo.errorstatus.ToString());
                Log.ConsoleOutput("retInfo.version:" + retInfo.version.ToString());
                Log.ConsoleOutput("band:" + retInfo.bandData[0].band.ToString());
                Log.ConsoleOutput("sub_band:" + retInfo.bandData[0].sub_band.ToString());
                Log.ConsoleOutput("startFreqKHz:" + retInfo.bandData[0].startFreqKHz.ToString());
                Log.ConsoleOutput("num_of_paths:" + retInfo.bandData[0].num_of_paths.ToString());
            }
            catch (Exception ex)
            {
                //Log.ConsoleOutput(ex.ToString());
                return true;
            }
            
           
            //Title
            tmp_path.Add("PATH ID");
            tmp_path.Add("RFM Device");
            tmp_path.Add("Signal Path");
            tmp_path.Add("ANT Switch");
            tmp_path.Add("Path Type");
            tmp_path.Add("Band");
            tmp_path.Add("0");
            tmp_path.Add("0");
            tmp_path.Add("BW");
            tmp_path.Add("PLL");

            tmp_path.Add("Freq");//freq rule TBD
           // tmp_path.Add("0");
            tmp_p = String.Join(",", tmp_path);
            AllPaths.Add(tmp_p);
            List<string> Value = new List<string> { };
            string item = "";
            for (int i = 0; i < retInfo.bandData[0].num_of_paths; i++)
            {
                if (retInfo.bandData[0].version0Data[i].path_type == 1)
                {
                    Value.Clear();
                    Value.Add(retInfo.bandData[0].version0Data[i].pathID.ToString());
                    Value.Add(retInfo.bandData[0].version0Data[i].rfmpath.sigPath.ToString());
                    Value.Add(retInfo.bandData[0].version0Data[i].rfmpath.rfmDevice.ToString());
                    Value.Add(retInfo.bandData[0].version0Data[i].rfmpath.antennaSwitchPath.ToString());
                    rxAsso = retInfo.bandData[0].version0Data[i].associatedRxpaths[0].ToString();
                    //Log.ConsoleOutput("sigPath:" + retInfo.bandData[0].version0Data[i].rfmpath.sigPath.ToString());
                   // Log.ConsoleOutput("numberofassociatedRxPaths:" + retInfo.bandData[0].version0Data[i].numberofassociatedRxPaths.ToString());
                    for (int j = 1; j < retInfo.bandData[0].version0Data[i].numberofassociatedRxPaths; j++)
                    {
                       // Log.ConsoleOutput("associatedRxpaths:" + retInfo.bandData[0].version0Data[i].associatedRxpaths[j].ToString());
                        rxAsso = rxAsso + ";" + retInfo.bandData[0].version0Data[i].associatedRxpaths[j].ToString();
                    }
                    Value.Add(rxAsso);
                    item = String.Join(",", Value);
                    LTE_RF_Debug.queryItem.Add(item);
                }
                tmp_path.Clear();
                tmp_path.Add(retInfo.bandData[0].version0Data[i].pathID.ToString());
                tmp_path.Add(retInfo.bandData[0].version0Data[i].rfmpath.rfmDevice.ToString());
                tmp_path.Add(retInfo.bandData[0].version0Data[i].rfmpath.sigPath.ToString());
                tmp_path.Add(retInfo.bandData[0].version0Data[i].rfmpath.antennaSwitchPath.ToString());
                if (retInfo.bandData[0].version0Data[i].path_type == 0)
                    tmp_path.Add("1");
                else
                    tmp_path.Add("0");
                tmp_path.Add(band.Replace('B', ' '));
                tmp_path.Add("0");
                tmp_path.Add("0");
                tmp_path.Add("3");
                if (retInfo.bandData[0].version0Data[i].path_type == 1)
                {
                    tmp_path.Add("3");
                    tmp_path.Add("12");
                    tmp_path.Add("19");
                    tmp_path.Add("0");
                }
                tmp_path.Add(retInfo.bandData[0].version0Data[i].rfmpath.pllId.ToString());
                Log.ConsoleOutput("band=" + band);
                tmp_path.Add(getFreq(retInfo.bandData[0].version0Data[i].path_type, band));//freq rule TBD
                //tmp_path.Add("0");
                tmp_p = String.Join(",", tmp_path);
                AllPaths.Add(tmp_p);
                /*
                Log.ConsoleOutput("======" + retInfo.bandData[0].version0Data[i].pathID.ToString() + "======");
                Log.ConsoleOutput("pathID:" + retInfo.bandData[0].version0Data[i].pathID.ToString());
                Log.ConsoleOutput("rfmDevice:" + retInfo.bandData[0].version0Data[i].rfmpath.rfmDevice.ToString());
                Log.ConsoleOutput("sigPath:" + retInfo.bandData[0].version0Data[i].rfmpath.sigPath.ToString());
                Log.ConsoleOutput("antennaSwitchPath:" + retInfo.bandData[0].version0Data[i].rfmpath.antennaSwitchPath.ToString());
                Log.ConsoleOutput("beamId:" + retInfo.bandData[0].version0Data[i].rfmpath.beamId.ToString());
                Log.ConsoleOutput("pllId:" + retInfo.bandData[0].version0Data[i].rfmpath.pllId.ToString());
                Log.ConsoleOutput("numberofassociatedRxPaths:" + retInfo.bandData[0].version0Data[i].numberofassociatedRxPaths.ToString());
                for (int j = 0; j < retInfo.bandData[0].version0Data[i].numberofassociatedRxPaths; j++)
                {
                    Log.ConsoleOutput("associatedRxpaths:" + retInfo.bandData[0].version0Data[i].associatedRxpaths[j].ToString());
                }
                Log.ConsoleOutput("numberofassociatedTxPaths:" + retInfo.bandData[0].version0Data[i].numberofassociatedTxPaths.ToString());
                for (int j = 0; j < retInfo.bandData[0].version0Data[i].numberofassociatedTxPaths; j++)
                {
                    Log.ConsoleOutput("associatedRxpaths:" + retInfo.bandData[0].version0Data[i].associatedTxpaths[j].ToString());
                }
                Log.ConsoleOutput("antenna_number:" + retInfo.bandData[0].version0Data[i].antenna_number.ToString());
                Log.ConsoleOutput("antenna_config_state:" + retInfo.bandData[0].version0Data[i].antenna_config_state.ToString());
                Log.ConsoleOutput("tx_rx_calaction:" + retInfo.bandData[0].version0Data[i].tx_rx_calaction.ToString());
                Log.ConsoleOutput("path_type:" + retInfo.bandData[0].version0Data[i].path_type.ToString());
                Log.ConsoleOutput("signal_pathcapability:" + retInfo.bandData[0].version0Data[i].signal_pathcapability.ToString());
                */
            }
            string QRCT_Folder = shareArea.Location_1 + Project + @"\cfg\QRCT\"; 
            if (!Directory.Exists(QRCT_Folder))
            {
                Directory.CreateDirectory(QRCT_Folder);
            }
            if (!Directory.Exists(QRCT_Folder+ @"LTE_RF_debug\") )
            {
                Directory.CreateDirectory(QRCT_Folder + @"LTE_RF_debug\");
            }
            File.WriteAllLines(QRCT_Folder + @"LTE_RF_debug\" + band + @".csv", AllPaths);
            return true;
        }
        private string getFreq(int type, string band)
        {
            string LTE = shareArea.Location_2_cfg + @"FreqTable\LTE_Freq.csv";
            var reader = new StreamReader(File.Open(LTE, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            var line = reader.ReadLine();
            Double freq = 0;
            try
            {
                while (!reader.EndOfStream)
                {
                    line = reader.ReadLine();
                    var values = line.Split(',');
                    if (string.Compare(values[0], band) == 0)
                    {
                        if (type == 0)
                        {
                            //Log.ConsoleOutput("values[2]=" + values[2]);
                            freq = double.Parse(values[2]) * 1000;
                        }
                        else
                        {
                            //Log.ConsoleOutput("values[5]=" + values[5]);
                            freq = double.Parse(values[5]) * 1000;
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Log.ConsoleOutput(ex.ToString());
            }
            return freq.ToString();
        }
        public bool RadioConfig(List<string> values)
        {
            UInt32 error_code = 0;
            UInt32 specific_err_code = 0;
            List<uint> rType = new List<uint> { };
            List<long> rValue = new List<long> { };
            long tmp = 0;
            API rAPI = new API();
            Console.WriteLine("test");
            for(int j = 0; j <values.Count;j++)
            {
                Log.ConsoleOutput("[" + values[j] + "]");
            }
            bool ret = false;
            Log.ConsoleOutput("=========Start Radio Config===================");
            //Disconnect all DUT
            rAPI.DisConnectDUT();

            //Connect DUT
            ret = rAPI.ConnectDUT();
            if (!ret) return false;

            API api = new API();
            ret = api.DIAG_CONTROL_F(mode_enum_type.MODE_FTM_F, 1000);


            values.RemoveAt(0);
            UInt32 tech = UInt32.Parse(values[0]);
            values.RemoveAt(0);


            rType = RadioCfgType();
            rValue.Add(0);
            rValue.Add(0);
            for(int r = 0; r < values.Count; r++)
            {
                Log.ConsoleOutput("values[r]=" + values[r]);
                tmp = long.Parse(values[r]);
                rValue.Add(tmp);
            }
            rValue.Add(0);
            Log.ConsoleOutput("rValue.count=" + rValue.Count);
            try
            {
                FTM_RF_Debug_Property_Struct req_struct = new FTM_RF_Debug_Property_Struct();
                req_struct.num_properties = 37;
                req_struct.properties = new FTM_RF_Debug_Property_Date_Type[req_struct.num_properties];

             
                for (int i = 0; i < req_struct.num_properties; i++)
                {
                    req_struct.properties[i].type = rType[i]; 
                    req_struct.properties[i].value = rValue[i];
                }
                FTM_RF_Debug_Property_Struct rsp_struct = new FTM_RF_Debug_Property_Struct();

                FTM_RF_DEBUG_CMD_RADIO_CONFIGURE(tech, ref req_struct, ref rsp_struct, ref error_code, ref specific_err_code);

                rsp_struct.properties = new FTM_RF_Debug_Property_Date_Type[37];
                Log.ConsoleOutput("rsp_struct.properties[0].type:" + rsp_struct.properties[0].type);
                Log.ConsoleOutput("rsp_struct.properties[0].value:" + rsp_struct.properties[0].value);
                Log.ConsoleOutput("error_code:" + error_code.ToString());
                Log.ConsoleOutput("specific_err_code:" + specific_err_code.ToString());
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(ex.ToString());
                return false;
            }
            return true;

        }

        private List<uint> RadioCfgType()
        {
            List<uint> Type = new List<uint> { };
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_IS_TEARDOWN);//1
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_RADIO_SETUP_TYPE);//2

            //RX, 3,4,5,6,7,8,9,12,25,28
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_RFM_DEVICE);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_SIG_PATH);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_ANT_PATH);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_RFM_PATH_TYPE);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_BAND);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_SUBBAND);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_RESERVED);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_BANDWIDTH);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_PLL_ID);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_FREQUENCY);

            //RX, 3,4,5,6,7,8,9,12,25,28
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_RFM_DEVICE);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_SIG_PATH);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_ANT_PATH);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_RFM_PATH_TYPE);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_BAND);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_SUBBAND);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_RESERVED);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_BANDWIDTH);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_PLL_ID);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_FREQUENCY);

            //TX, 3,4,5,6,7,8,9,11,12,13,14,17,25,28
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_RFM_DEVICE);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_SIG_PATH);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_ANT_PATH);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_RFM_PATH_TYPE);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_BAND);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_SUBBAND);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_RESERVED);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_WAVEFORM);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_BANDWIDTH);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_NUM_RB);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_START_RB);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_MOD_TYPE);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_PLL_ID);
            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_FREQUENCY);

            Type.Add(FTM_RF_DEBUG_RADIO_CFG_PROP_SET_MOD);
            return Type;
        }

        public void TearDown(bool lte)
        {
            UInt32 error_code = 0;
            UInt32 specific_err_code = 0;
            FTM_RF_Debug_Property_Struct req_struct = new FTM_RF_Debug_Property_Struct();
            req_struct.num_properties = 1;
            req_struct.properties = new FTM_RF_Debug_Property_Date_Type[req_struct.num_properties];

            req_struct.properties[0].type = 0x1; // IS_TEARDOWN
            req_struct.properties[0].value = 1;

            FTM_RF_Debug_Property_Struct rsp_struct = new FTM_RF_Debug_Property_Struct();
            if (lte)
            {
                FTM_RF_DEBUG_CMD_RADIO_CONFIGURE(3, ref req_struct, ref rsp_struct, ref error_code, ref specific_err_code);
            }
            else
            {
                FTM_RF_DEBUG_CMD_RADIO_CONFIGURE(7, ref req_struct, ref rsp_struct, ref error_code, ref specific_err_code);
            }
            rsp_struct.properties = new FTM_RF_Debug_Property_Date_Type[20];
            Log.ConsoleOutput("rsp_struct.properties[0].type:" + rsp_struct.properties[0].type);
            Log.ConsoleOutput("rsp_struct.properties[0].value:" + rsp_struct.properties[0].value);
            Log.ConsoleOutput("error_code:" + error_code.ToString());
            Log.ConsoleOutput("specific_err_code:" + specific_err_code.ToString());
        }
        public class structRFPathInformationRequest
        {
            public byte technology; /*!< Technology information 0 - CDMA , 1 - WCDMA, 2 - GSM, 10 - LTE, 11 - TDSCDMA */
            public UInt16 band; /*!< Band Information. 0xFFFF will retrieve information for all bands in that technology*/
            public byte subBand; /* Sub Band Information for Split Bands */
            public byte version; /*!< Version of the response packet  */
        };
        public bool FTM_GET_UNIFIED_RF_PATH_INFORMATION(ref structFTM_RF_TEST_PROPERTY_DATA_BULK req, ref structFtmUnifiedTxRxPathInfoResponse rsp)
        {
            byte[] rspArray = new byte[SIZE_OF_STRUCT_FTM_UNIFIED_TXRX_PATH_INFO_RESPONSE];
            if (rspArray == null)
            {
                Log.ConsoleOutput("Unable to allocate sufficient memory for QLIB_FTM_UNIFIED_TX_RX_CAL_PATH_INFORMATION command response!");
                return false;
            }
            try
            {
                byte[] reqArray = genReqByteArrayForGetUnifiedRFPath(req);
                Log.ConsoleOutput("reqArray:" + reqArray);
                if (QLIB_FTM_UNIFIED_TX_RX_CAL_PATH_INFORMATION(API.phoneHandle, reqArray, rspArray) == 0)
                {
                    Log.ConsoleOutput("QLIB_FTM_UNIFIED_TX_RX_CAL_PATH_INFORMATION failed!");
                    return false;
                }

                rsp = genStructGetUnifiedRfPathRspFromRspArray(rspArray);
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(ex.ToString());
                return false;
            }
            return true;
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
                API.phoneHandle,
                technology,
                reqArray,
                rspArray,
                ref error_code,
                ref specific_err_code) == 0)
            {
                Log.ConsoleOutput("QLIB_FTM_RF_Debug_CMD_RADIO_CONFIGURE failure");
            }

            GenRadioConfigRspStruct(ref rsp_struct, rspArray);
        }
        private void GenRadioConfigRspStruct(ref FTM_RF_Debug_Property_Struct rspStruct, byte[] rspArray)
        {
            int index = 0;
            rspStruct.num_properties = BitConverter.ToUInt32(rspArray, index);
            index += 4;
            Log.ConsoleOutput("rspStruct.num_properties:" + rspStruct.num_properties);
            if (rspStruct.num_properties > 0)
            {
                rspStruct.properties = new FTM_RF_Debug_Property_Date_Type[rspStruct.num_properties];
                for (int i = 0; i < rspStruct.num_properties; i++)
                {
                    rspStruct.properties[i].type = BitConverter.ToUInt32(rspArray, index);
                    index += 4;
                    rspStruct.properties[i].value = BitConverter.ToInt64(rspArray, index);
                    index += 8;
                }
                for (int i = 0; i < rspStruct.num_properties; i++)
                {
                    Log.ConsoleOutput("rspStruct.properties[" + i.ToString() + "].type:" + rspStruct.properties[i].type);
                    Log.ConsoleOutput("rspStruct.properties[" + i.ToString() + "].type:" + rspStruct.properties[i].value);
                }
            }
            else
                rspStruct.properties = null;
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
                //Log.ConsoleOutput(" reqArray[" + i.ToString() + "]:" + reqArray[i]);
            }

            return reqArray;
        }
        public struct structFTM_RF_TEST_PROPERTY_DATA_BULK
        {
            public UInt32 num_properties; /* Number of properties*/
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
            public structFtmRfTestPropertyDataType[] propertyData; // Max 2000
        };
        public struct structFtmRfTestPropertyDataType
        {
            public UInt32 type; /*!< Defines the type of property defined */
            public UInt64 value;  /*!< Variable to hold the value for the given property */
        };


        public struct structFtmUnifiedTxRxPathInfoResponse
        {
            public UInt32 errorstatus;
            public UInt32 version;
            public UInt16 numberofbands;
            public structFtmUnifiedTxRxPathInfoBandData[] bandData; //MAX_NUM_BANDS 62
        };
        public struct structRFm_path_type_v1
        {
            public UInt16 rfmDevice;
            public UInt16 sigPath;
            public UInt16 antennaSwitchPath;
            public UInt16 beamId;
            public UInt16 pllId;
        };
        public struct structFtmUnifiedTxRxPathInfoVersion0
        {
            public UInt16 pathID;
            public structRFm_path_type_v1 rfmpath;
            public byte numberofassociatedRxPaths;
            public UInt16[] associatedRxpaths; //MAX_NUM_ASSOCIATED_PATHS 8     
            public byte numberofassociatedTxPaths;
            public UInt16[] associatedTxpaths; //MAX_NUM_ASSOCIATED_PATHS 8
            public byte antenna_number;
            public byte antenna_config_state;
            public byte tx_rx_calaction;
            public byte path_type;
            public UInt32 signal_pathcapability;
            public byte num_ndr_states;
            public ndr_state_info[] ndrStateInfo; //MAX_NUM_NDR_STATES

        };
        public struct structFtmUnifiedTxRxPathInfoBandData
        {
            public UInt16 band;
            public byte sub_band;
            public UInt32 startFreqKHz;
            public UInt32 stopFreqKHz;
            public UInt16 num_of_paths;
            public structFtmUnifiedTxRxPathInfoVersion0[] version0Data; //MAX_NUM_PATHS 1000
            public byte num_of_idc_types;
            public structidc_cal_path_info[] idc_path_info; //MAX_IDC_TYPES 4
        };
        public struct structidc_cal_path_info
        {
            public byte idc_type;
            public structIdc_per_cal_info idc_cal_info;
        };
        public struct structIdc_per_cal_info
        {
            public UInt16 no_of_entries;
            public structFtm_unified_idc_cal_path_prop[] idc_path_entry; //MAX_NUM_PATHS 1000
        };
        public struct ndr_state_info
        {
            /* ndr state */
            public UInt16 ndrstate;
            /* Calibration flag */
            public byte tx_rx_calaction;
            /* Number of BW to calibrate */
            public byte numberofBWtoCalibrate;
            /* Cal BW list */
            public byte[] calBW; //MAX_NUM_CAL_BW 4
            /* Start and stop frequency range */
            public UInt32 startFreqKHz;
            public UInt32 stopFreqKHz;
        };
        public struct structFtm_unified_idc_cal_path_prop
        {
            public UInt16 rfm_path_idx;
            public UInt16 valid_bw_cnt;
            public UInt32 bw_bitmask;
            public UInt16 valid_xfmr_bw_cnt;
            public UInt32 xfmr_bw_bitmask;
            public byte freq_arr_size;
            public UInt32[] freq_array; //IDC_MAX_NUM_FREQ 5
        };
        private structFtmUnifiedTxRxPathInfoResponse genStructGetUnifiedRfPathRspFromRspArray(byte[] outArray)
        {
            structFtmUnifiedTxRxPathInfoResponse rsp = new structFtmUnifiedTxRxPathInfoResponse();
            int index = 0;
            rsp.errorstatus = BitConverter.ToUInt32(outArray, index);
            index += 4;
            rsp.version = BitConverter.ToUInt32(outArray, index);
            index += 4;

            rsp.numberofbands = BitConverter.ToUInt16(outArray, index);
            index += 2;
            rsp.bandData = new structFtmUnifiedTxRxPathInfoBandData[rsp.numberofbands];
            for (int i = 0; i < rsp.numberofbands; i++)
            {
                int bandStartIndex = index;
                int count = 0;

                rsp.bandData[i].band = BitConverter.ToUInt16(outArray, index);
                index += 2;
                rsp.bandData[i].sub_band = outArray[index++];

                rsp.bandData[i].startFreqKHz = BitConverter.ToUInt32(outArray, index);
                index += 4;

                rsp.bandData[i].stopFreqKHz = BitConverter.ToUInt32(outArray, index);
                index += 4;

                rsp.bandData[i].num_of_paths = BitConverter.ToUInt16(outArray, index);
                index += 2;
                rsp.bandData[i].version0Data = new structFtmUnifiedTxRxPathInfoVersion0[rsp.bandData[i].num_of_paths];
                for (int j = 0; j < rsp.bandData[i].num_of_paths; j++)
                {
                    //rsp.bandData[i].version0Data[j] = new structFtmUnifiedTxRxPathInfoVersion0();
                    rsp.bandData[i].version0Data[j].pathID = BitConverter.ToUInt16(outArray, index);
                    index += 2;
                    rsp.bandData[i].version0Data[j].rfmpath.rfmDevice = BitConverter.ToUInt16(outArray, index);
                    index += 2;
                    rsp.bandData[i].version0Data[j].rfmpath.sigPath = BitConverter.ToUInt16(outArray, index);
                    index += 2;
                    rsp.bandData[i].version0Data[j].rfmpath.antennaSwitchPath = BitConverter.ToUInt16(outArray, index);
                    index += 2;
                    rsp.bandData[i].version0Data[j].rfmpath.beamId = BitConverter.ToUInt16(outArray, index);
                    index += 2;
                    rsp.bandData[i].version0Data[j].rfmpath.pllId = BitConverter.ToUInt16(outArray, index);
                    index += 2;

                    count = rsp.bandData[i].version0Data[j].numberofassociatedRxPaths = outArray[index++];
                    rsp.bandData[i].version0Data[j].associatedRxpaths = new UInt16[count];
                    for (int k = 0; k < count; k++)
                    {
                        rsp.bandData[i].version0Data[j].associatedRxpaths[k] = BitConverter.ToUInt16(outArray, index);
                        index += 2;
                    }
                    index += 2 * (MAX_NUM_ASSOCIATED_PATHS - count);

                    count = rsp.bandData[i].version0Data[j].numberofassociatedTxPaths = outArray[index++];
                    rsp.bandData[i].version0Data[j].associatedTxpaths = new UInt16[count];
                    for (int k = 0; k < count; k++)
                    {
                        rsp.bandData[i].version0Data[j].associatedTxpaths[k] = BitConverter.ToUInt16(outArray, index);
                        index += 2;
                    }
                    index += 2 * (MAX_NUM_ASSOCIATED_PATHS - count);

                    rsp.bandData[i].version0Data[j].antenna_number = outArray[index++];
                    rsp.bandData[i].version0Data[j].antenna_config_state = outArray[index++];
                    rsp.bandData[i].version0Data[j].tx_rx_calaction = outArray[index++];
                    rsp.bandData[i].version0Data[j].path_type = outArray[index++];
                    rsp.bandData[i].version0Data[j].signal_pathcapability = BitConverter.ToUInt32(outArray, index);
                    index += 4;
                    count = rsp.bandData[i].version0Data[j].num_ndr_states = outArray[index++];
                    rsp.bandData[i].version0Data[j].ndrStateInfo = new ndr_state_info[count]; //MAX_NUM_NDR_STATES
                    for (int k = 0; k < count; k++)
                    {
                        rsp.bandData[i].version0Data[j].ndrStateInfo[k].ndrstate = BitConverter.ToUInt16(outArray, index);
                        index += 2;
                        rsp.bandData[i].version0Data[j].ndrStateInfo[k].tx_rx_calaction = outArray[index++];
                        rsp.bandData[i].version0Data[j].ndrStateInfo[k].numberofBWtoCalibrate = outArray[index++];
                        rsp.bandData[i].version0Data[j].ndrStateInfo[k].calBW = new byte[rsp.bandData[i].version0Data[j].ndrStateInfo[k].numberofBWtoCalibrate]; //MAX_NUM_CAL_BW 4
                        for (int l = 0; l < rsp.bandData[i].version0Data[j].ndrStateInfo[k].numberofBWtoCalibrate; l++)
                        {
                            rsp.bandData[i].version0Data[j].ndrStateInfo[k].calBW[l] = outArray[index];
                            index++;
                        }
                        index += (MAX_NUM_CAL_BW - rsp.bandData[i].version0Data[j].ndrStateInfo[k].numberofBWtoCalibrate);

                        rsp.bandData[i].version0Data[j].ndrStateInfo[k].startFreqKHz = BitConverter.ToUInt32(outArray, index);
                        index += 4;
                        rsp.bandData[i].version0Data[j].ndrStateInfo[k].stopFreqKHz = BitConverter.ToUInt32(outArray, index);
                        index += 4;
                    }
                    index += SIZE_OF_STRUCT_NDR_STATE_INFO * (MAX_NUM_NDR_STATES - rsp.bandData[i].version0Data[j].num_ndr_states);
                }

                index += SIZE_OF_STRUCT_FTM_UNIFIED_TXRX_PATH_INFO_VERSION0 * (MAX_NUM_PATHS - rsp.bandData[i].num_of_paths);

                rsp.bandData[i].num_of_idc_types = outArray[index++];
                int idcEndIndex = index + MAX_IDC_TYPES * SIZE_OF_STRUCT_IDC_CAL_PATH_INFO;// jump to IDCs end bytes for next band, to be consistent with QLib_Defines.h
                rsp.bandData[i].idc_path_info = new structidc_cal_path_info[rsp.bandData[i].num_of_idc_types];
                for (int j = 0; j < rsp.bandData[i].num_of_idc_types; j++)
                {
                    rsp.bandData[i].idc_path_info[j].idc_type = outArray[index++];

                    count = rsp.bandData[i].idc_path_info[j].idc_cal_info.no_of_entries = BitConverter.ToUInt16(outArray, index);
                    index += 2;
                    rsp.bandData[i].idc_path_info[j].idc_cal_info.idc_path_entry = new structFtm_unified_idc_cal_path_prop[count];
                    for (int k = 0; k < count; k++)
                    {
                        rsp.bandData[i].idc_path_info[j].idc_cal_info.idc_path_entry[k].rfm_path_idx = BitConverter.ToUInt16(outArray, index);
                        index += 2;
                        rsp.bandData[i].idc_path_info[j].idc_cal_info.idc_path_entry[k].valid_bw_cnt = BitConverter.ToUInt16(outArray, index);
                        index += 2;
                        rsp.bandData[i].idc_path_info[j].idc_cal_info.idc_path_entry[k].bw_bitmask = BitConverter.ToUInt32(outArray, index);
                        index += 4;
                        rsp.bandData[i].idc_path_info[j].idc_cal_info.idc_path_entry[k].valid_xfmr_bw_cnt = BitConverter.ToUInt16(outArray, index);
                        index += 2;
                        rsp.bandData[i].idc_path_info[j].idc_cal_info.idc_path_entry[k].xfmr_bw_bitmask = BitConverter.ToUInt32(outArray, index);
                        index += 4;
                        rsp.bandData[i].idc_path_info[j].idc_cal_info.idc_path_entry[k].freq_arr_size = outArray[index++];
                        rsp.bandData[i].idc_path_info[j].idc_cal_info.idc_path_entry[k].freq_array = new UInt32[rsp.bandData[i].idc_path_info[j].idc_cal_info.idc_path_entry[k].freq_arr_size];
                        for (int l = 0; l < rsp.bandData[i].idc_path_info[j].idc_cal_info.idc_path_entry[k].freq_arr_size; l++)
                        {
                            rsp.bandData[i].idc_path_info[j].idc_cal_info.idc_path_entry[k].freq_array[l] = BitConverter.ToUInt32(outArray, index);
                            index += 4;
                        }
                        index += 4 * (IDC_MAX_NUM_FREQ - rsp.bandData[i].idc_path_info[j].idc_cal_info.idc_path_entry[k].freq_arr_size);
                    }
                    index += SIZE_OF_STRUCT_FTM_UNIFIED_IDC_CAL_PATH_PROP * (MAX_NUM_PATHS - count);
                }

                index = idcEndIndex;
            }

            return rsp;

        }
        const int SIZE_OF_STRUCT_GET_UNIFIED_RF_PATH_REQ = 64;
        private byte[] genReqByteArrayForGetUnifiedRFPath(structFTM_RF_TEST_PROPERTY_DATA_BULK req)
        {
            byte[] reqByte = new byte[SIZE_OF_STRUCT_GET_UNIFIED_RF_PATH_REQ];

            int index = 0;

            byte[] temp = BitConverter.GetBytes(req.num_properties);
            for (int i = 0; i < temp.Length; i++)
            {
                reqByte[index++] = temp[i];
            }

            for (int i = 0; i < req.num_properties; i++)
            {
                temp = BitConverter.GetBytes(req.propertyData[i].type);
                for (int j = 0; j < temp.Length; j++)
                {
                    reqByte[index++] = temp[j];
                }

                temp = BitConverter.GetBytes(req.propertyData[i].value);
                for (int j = 0; j < temp.Length; j++)
                {
                    reqByte[index++] = temp[j];
                }
            }

            //structFTM_RF_TEST_PROPERTY_DATA_BULK pathInfo = new structFTM_RF_TEST_PROPERTY_DATA_BULK();
            //pathInfo.num_properties = 5;
            //pathInfo.propertyData[0].type = 0; // Technology
            //pathInfo.propertyData[0].value = technology;

            //pathInfo.propertyData[1].type = 2; // Band
            //pathInfo.propertyData[1].value = band;

            //pathInfo.propertyData[2].type = 3; // SubBand
            //pathInfo.propertyData[2].value = sub_band;

            //pathInfo.propertyData[3].type = 1; // Version
            //pathInfo.propertyData[3].value = 0xFFFF; // Ask MPSS to return the max version

            //pathInfo.propertyData[4].type = 13; // IDC Bitmask
            //pathInfo.propertyData[4].value = idc_bitmask;


            return reqByte;
        }
        const int MAX_SIZESOF_FTM_RF_TEST_PROPERTY_DATA = 3076;
        const int SIZE_OF_STRUCT_FTM_UNIFIED_TXRX_PATH_INFO_RESPONSE = 10 + MAX_NUM_BANDS * SIZE_OF_STRUCT_FTM_UNIFIED_TXRX_PATH_INFO_BAND_DATA;
        const int MAX_NUM_BANDS = 62;
        const int SIZE_OF_STRUCT_FTM_UNIFIED_TXRX_PATH_INFO_BAND_DATA = 14 + MAX_NUM_PATHS * SIZE_OF_STRUCT_FTM_UNIFIED_TXRX_PATH_INFO_VERSION0 + MAX_IDC_TYPES * SIZE_OF_STRUCT_IDC_CAL_PATH_INFO;
        const int MAX_NUM_PATHS = 1000;
        const int SIZE_OF_STRUCT_FTM_UNIFIED_TXRX_PATH_INFO_VERSION0 = 13 + SIZE_OF_STRUCT_RFM_PATH_TYPE_V1 + 4 * MAX_NUM_ASSOCIATED_PATHS + MAX_NUM_NDR_STATES * SIZE_OF_STRUCT_NDR_STATE_INFO;
        const int MAX_IDC_TYPES = 4;
        const int SIZE_OF_STRUCT_IDC_CAL_PATH_INFO = 1 + SIZE_OF_STRUCT_IDC_PER_CAL_INFO;
        const int SIZE_OF_STRUCT_RFM_PATH_TYPE_V1 = 10;
        const int MAX_NUM_ASSOCIATED_PATHS = 8;
        const int MAX_NUM_NDR_STATES = 32;
        const int SIZE_OF_STRUCT_NDR_STATE_INFO = MAX_NUM_CAL_BW + 12;
        const int SIZE_OF_STRUCT_IDC_PER_CAL_INFO = 2 + MAX_NUM_PATHS * SIZE_OF_STRUCT_FTM_UNIFIED_IDC_CAL_PATH_PROP;
        const int MAX_NUM_CAL_BW = 4;
        const int SIZE_OF_STRUCT_FTM_UNIFIED_IDC_CAL_PATH_PROP = 15 + IDC_MAX_NUM_FREQ * 4;
        const int IDC_MAX_NUM_FREQ = 5;

        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_UNASSIGNED = 0; //Unassigned property
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_IS_TEARDOWN = 1; // If teardown needs to be done
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_RADIO_SETUP_TYPE = 2; // Type of Radio setup needed
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_RFM_DEVICE = 3; // RFM Device
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_SIG_PATH = 4; // Signal Path for AT forward
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_ANT_PATH = 5; // Antenna Path
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_RFM_PATH_TYPE = 6; // RFM Path type - Tx/PRx/DRx
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_BAND = 7; // Operating Tech Band
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_SUBBAND = 8;// Radio Bandwidth
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_RESERVED = 9;// Reserved for future use
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_CHANNEL = 10; // Operating Tech channel
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_WAVEFORM = 11; // Tx waveform type
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_BANDWIDTH = 12; // Radio Bandwidth
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_NUM_RB = 13;// Number of RBs
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_START_RB = 14; // Start RB Index
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_CW_OFFSET = 15; // Offset frequency wrt channel to be tuned to
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_IS_DC = 16; // Flag for Dual Carrier
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_MOD_TYPE = 17; // Modulation type
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_PLL_ID = 25; // PLL id is part of the RFM Path definition
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_TUNE_TX_TO_RX_FREQ = 26; // Flag indicating tune to Rx frequency
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_FREQUENCY = 28; // Operating Tech frequency
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_VERSION = 29; // Radio setup version type
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_SWITCH_TDSCDMA_WAVEFORM = 30; // flag to indicate only switch TDSCDMA waveform - TDSCDMA specic
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_SET_MOD = 31; // Flag to indicate onnly Change Modulation during radio setup call
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_CC_SCS = 32; // 5GNR Only// Sub-carrier spacing for the Component Carrier
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_WAVEFORM_ORIGIN = 33; // GNB Only// Waveform source CPM or Modem
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_NDR_STATE = 34; // NDR state
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_NR5G_MOD_TYPE = 35; // NR5G Modulation Type
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_WAVEFORM_IMMEDIATE = 36; // Waveform Immediate
        const uint FTM_RF_DEBUG_RADIO_CFG_PROP_NUM = 100; // Defines maximum number of properties


        const string qmslDllName = "QMSL_MSVC10R.dll";
        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_UNIFIED_TX_RX_CAL_PATH_INFORMATION(UInt32 hResourceContext,
           [MarshalAs(UnmanagedType.LPArray)] byte[] request,
           [MarshalAs(UnmanagedType.LPArray)] byte[] response);
        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FTM_RF_DEBUG_CMD_RADIO_CONFIGURE(UInt32 hResourceContext,
            UInt32 technology,
            byte[] req_struct,
            byte[] rsp_struct,
            ref UInt32 error_code,
            ref UInt32 specific_err_code);
    }
}
