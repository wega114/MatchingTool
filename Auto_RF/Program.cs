using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Net.NetworkInformation;
using System.IO;

namespace Auto_RF
{
    static class Program
    {
        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            shareArea.licenseEnable = CheckMacAddress();

            if (shareArea.licenseEnable)
            {
                Console.WriteLine("System Success");
            }
            else
            {
                Console.WriteLine("System Error");
            }
            Application.Run(new Form1());
            
        }

        static private bool CheckMacAddress()
        {
            string licenseFile = shareArea.Location_2_cfg + "license.txt";
            if (!File.Exists(licenseFile))
            {
                return false;
            }
            string licenseRead = File.ReadAllText(licenseFile);
            string key;
            //Console.WriteLine(licenseRead.ToString());
            int keyRight = 0;

            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
            foreach (var nic in nics)
            {
                // 因為電腦中可能有很多的網卡(包含虛擬的網卡)，
                // 我只需要 Ethernet 網卡的 MAC
                if (nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
                {
                    key = CRC32Cls.GetCRC32Str(nic.GetPhysicalAddress().ToString()).ToString() + CRC32Cls.GetCRC32Str("FEDSLoadPull").ToString() + CRC32Cls.GetCRC32Str(System.Environment.GetEnvironmentVariable("COMPUTERNAME")).ToString();
                    Console.WriteLine(nic.GetPhysicalAddress().ToString());
                    Console.WriteLine(CRC32Cls.GetCRC32Str(nic.GetPhysicalAddress().ToString()));
                    if (string.Compare(key, licenseRead) == 0)
                        keyRight = 1;
                }
            }
            if (keyRight > 0)
                return true;
            else
                return false;
        }
        
    }
    class CRC32Cls
    {
        static protected ulong[] Crc32Table;
        //生成CRC32码表
        static public void GetCRC32Table()
        {
            ulong Crc;
            Crc32Table = new ulong[256];
            int i, j;
            for (i = 0; i < 256; i++)
            {
                Crc = (ulong)i;
                for (j = 8; j > 0; j--)
                {
                    if ((Crc & 1) == 1)
                        Crc = (Crc >> 1) ^ 0xEDB88320;
                    else
                        Crc >>= 1;
                }
                Crc32Table[i] = Crc;
            }
        }
        //获取字符串的CRC32校验值
        static public ulong GetCRC32Str(string sInputString)
        {
            //生成码表
            GetCRC32Table();
            byte[] buffer = System.Text.ASCIIEncoding.ASCII.GetBytes(sInputString); ulong value = 0xffffffff;
            int len = buffer.Length;
            for (int i = 0; i < len; i++)
            {
                value = (value >> 8) ^ Crc32Table[(value & 0xFF) ^ buffer[i]];
            }
            return value ^ 0xffffffff;
        }
    }


    
}
