using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace Auto_RF
{
    class IniManager
    {
        private string filePath;
        private StringBuilder lpReturnedString;
        private int bufferSize;
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key,
        string lpString, string lpFileName);
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string
        lpDefault, StringBuilder lpReturnedString, int nSize, string lpFileName);
        public IniManager(string iniPath)
        {
            filePath = iniPath;
            bufferSize = 512;
            lpReturnedString = new StringBuilder(bufferSize);
        }
        // read ini date depend on section and key
        public string ReadIniFile(string section, string key, string defaultValue)
        {
            lpReturnedString.Clear();
            GetPrivateProfileString(section, key, defaultValue, lpReturnedString, bufferSize,
            filePath);
            return lpReturnedString.ToString();
        }
        // write ini data depend on section and key
        public void WriteIniFile(string section, string key, Object value)
        {
            WritePrivateProfileString(section, key, value.ToString(), filePath);
        }

        [DllImport("kernel32")]
        private static extern uint GetPrivateProfileSectionNames(IntPtr buffer, uint bufferSize, string fileName);

        public  List<string> GetSectionNames()
        {
            const int MAX_BUFFER_SIZE = 32767; // Maximum buffer size allowed by the API

            // Allocate a buffer to hold the section names
            IntPtr pSectionNamesBuffer = Marshal.AllocHGlobal(MAX_BUFFER_SIZE);
            try
            {
                uint bytesReturned = GetPrivateProfileSectionNames(pSectionNamesBuffer, MAX_BUFFER_SIZE, filePath);
                if (bytesReturned == 0)
                {
                    throw new Exception("Failed to get section names from INI file");
                }

                // Convert the buffer to a string and split it into section names
                string sectionNamesBuffer = Marshal.PtrToStringAnsi(pSectionNamesBuffer, (int)bytesReturned - 1); // Exclude the last null terminator
                return sectionNamesBuffer.Split('\0').ToList();
            }
            finally
            {
                // Free the buffer
                Marshal.FreeHGlobal(pSectionNamesBuffer);
            }
        }



        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern uint GetPrivateProfileString(string section, string key, string defaultValue, StringBuilder value, uint size, string filePath);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern uint GetPrivateProfileSection(string section, IntPtr keyValue, uint size, string filePath);

        // 獲取指定部分中的所有鍵
        public  List<string> GetPrivateProfileKeys(string section)
        {
            const int maxCapacity = 32768; // Maximum buffer size of 32KB
            var keyValuePtr = Marshal.AllocHGlobal(maxCapacity);
            uint result = GetPrivateProfileSection(section, keyValuePtr, (uint)maxCapacity, filePath);

            if (result == 0)
            {
                throw new Exception($"Failed to get section '{section}' from file '{filePath}'");
            }

            var keyList = new List<string>();
            var keyValueBytes = new byte[result];
            Marshal.Copy(keyValuePtr, keyValueBytes, 0, (int)result);
            var keyValueString = Encoding.Unicode.GetString(keyValueBytes);

            foreach (var keyValue in keyValueString.Split('\0'))
            {
                var index = keyValue.IndexOf('=');
                if (index > 0)
                {
                    var key = keyValue.Substring(0, index);
                    keyList.Add(key);
                }
            }

            Marshal.FreeHGlobal(keyValuePtr);
            return keyList;
        }

        public  List<string> GetPrivateProfileValues(string section)
        {
            const int bufferSize = 512; // Buffer size of 512 characters
            var valueList = new List<string>();
            var keyValuePtr = Marshal.AllocHGlobal(bufferSize);
            uint result = 0;
            uint offset = 0;
            do
            {
                result = GetPrivateProfileSection(section, keyValuePtr, bufferSize, filePath);
                if (result == 0)
                {
                    break;
                }
                var keyValueBytes = new byte[result];
                Marshal.Copy(keyValuePtr, keyValueBytes, 0, (int)result);
                var keyValueString = Encoding.Unicode.GetString(keyValueBytes);

                foreach (var keyValue in keyValueString.Split('\0'))
                {
                    var index = keyValue.IndexOf('=');
                    if (index > 0)
                    {
                        var value = keyValue.Substring(index + 1);
                        valueList.Add(value);
                    }
                }

                offset += result - 2; // Subtract 2 to account for the final null-terminator
            } while (result == bufferSize - 2);

            Marshal.FreeHGlobal(keyValuePtr);
            return valueList;
        }
    }
}
