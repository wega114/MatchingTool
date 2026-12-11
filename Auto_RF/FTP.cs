using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.IO;
using System.Windows.Forms;

namespace Auto_RF
{
    class FTP
    {
        public static string ftpUserID = "FEDSDataForRFMeas";
        public static string ftpPassword = "Auto20220112!";
        public static string ftpURI = @"ftp://ftp.usiglobal.com/TimeStamp/Loadpull/";

        private bool isValidConnection(string url, string user, string password)
        {
            FtpWebRequest request;
            try
            {
                request = (FtpWebRequest)FtpWebRequest.Create(url);
                request.Method = WebRequestMethods.Ftp.ListDirectory;
                request.KeepAlive = true;
                request.Credentials = new NetworkCredential(user, password);
                request.GetResponse();
            }
            catch (WebException ex)
            {
                return false;
            }
            finally
            {
                request = null;
            }

            return true;
        }
        private void checkPassword()
        {
            List<string> PassWord = new List<string> { "AutoMeaLogA1!", "AutoMeaLogB1!", "AutoMeaLogC1!", "AutoMeaLogD1!", "AutoMeaLogE1!", "AutoMeaLogF1!" };
            foreach (var item in PassWord)
            {
                if (isValidConnection(@"ftp://ftp.usiglobal.com/", ftpUserID, item))
                {
                    Console.WriteLine("OK");
                    ftpPassword = item;
                    break;
                }
                else
                    Console.WriteLine("Fail");
            }
        }
        public void Upload(string filename)
        {
            checkPassword();
            FileInfo fileInf = new FileInfo(filename);
            string uri = ftpURI + fileInf.Name;
            FtpWebRequest reqFTP; reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));
            reqFTP.Credentials = new NetworkCredential(ftpUserID, ftpPassword);
            reqFTP.KeepAlive = false;
            reqFTP.Proxy = null;
            reqFTP.Method = WebRequestMethods.Ftp.UploadFile;
            reqFTP.UseBinary = false;
            reqFTP.ContentLength = fileInf.Length;
            int buffLength = 2048;
            byte[] buff = new byte[buffLength];
            int contentLen;
            FileStream fs = fileInf.OpenRead();
            try
            {
                Stream strm = reqFTP.GetRequestStream();
                contentLen = fs.Read(buff, 0, buffLength);
                while (contentLen != 0)
                {
                    strm.Write(buff, 0, contentLen);
                    contentLen = fs.Read(buff, 0, buffLength);
                }
                strm.Close();
                fs.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("FTP Error, Please Error Log\n" + "Upload Error --> " + ex.Message + "\r\n" + ex.StackTrace);
            }
        }
        // ftpPath:FTP 位置
        //ftpUser:FTP帳號
        //ftpPassword:FTP密碼
        //strExtension:被搜尋的副檔名
        //strFileList:回傳的檔案名稱(數量要先計算，要先new好該有的數量，另一篇會教如何計算數量)


        public bool CheckFTPFileList()
        {
            bool success = false;
            FtpWebRequest ftpWebRequest = null;
            WebResponse webResponse = null;
            StreamReader reader = null;
            try
            {
                string url = "ftp://ftp.usiglobal.com/License_Verify/Key/";
                //new 一個FTP連線
                ftpWebRequest = (FtpWebRequest)FtpWebRequest.Create(new Uri(url));
                //建立FTP連線
                ftpWebRequest.Credentials = new NetworkCredential(ftpUserID, ftpPassword);
                //選擇通訊協定方法
                ftpWebRequest.Method = WebRequestMethods.Ftp.ListDirectory;
                //完成要求動做後，關閉連線
                ftpWebRequest.KeepAlive = false;
                // 取得FTP回應
                webResponse = ftpWebRequest.GetResponse();
                //讀取FTP資訊
                reader = new StreamReader(webResponse.GetResponseStream());

                string line = "";
                //int intFileCount = 0;
                while (line != null)
                {
                    //讀取目錄下檔案名稱及根目錄名稱
                    line = reader.ReadLine();
                    Console.WriteLine(line);
                   //如有包含指定副檔名，即可記錄
                    //if (line.Contains(strExtension))
                    //{
                        //strFileList[intFileCount] = line;
                        //intFileCount++;
                    //}
                }
            }
            catch (Exception)
            {
                success = false;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                if (webResponse != null)
                {
                    webResponse.Close();
                }
            }
            return success;
        }

    }
}