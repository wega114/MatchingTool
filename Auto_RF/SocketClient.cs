using System;
using System.Text;
using System.Net.Sockets;
using System.Net;
using System.Threading;
using System.IO;

namespace Auto_RF
{
    class SocketClient
    {

        private static byte[] result = new byte[1024];
        public static string sendMsg = "";
        public static Socket clientSocket = null;
        public void connect()
        {
            //設定伺服器IP地址
            IPAddress ip = IPAddress.Parse("10.3.0.80");
            clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                clientSocket.Connect(new IPEndPoint(ip, 4300)); //配置伺服器IP與埠
                Console.WriteLine("連線伺服器成功");
            }
            catch
            {
                Console.WriteLine("連線伺服器失敗，請按回車鍵退出！");
                return;
            }
            //通過clientSocket接收資料
            int receiveLength = clientSocket.Receive(result);
            Console.WriteLine("接收伺服器訊息：{0}", Encoding.ASCII.GetString(result, 0, receiveLength));
            //通過 clientSocket 傳送資料

        }

        public bool connect_server(string s_ip, int port)
        {
            //設定伺服器IP地址
            IPAddress ip = IPAddress.Parse(s_ip);
            clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                clientSocket.Connect(new IPEndPoint(ip, port)); //配置伺服器IP與埠
                Console.WriteLine("連線伺服器成功");
                return true;
            }
            catch
            {
                Console.WriteLine("連線伺服器失敗，請按回車鍵退出！");
                return false;
            }
           
            
             
        }

        public void stop()
        {
            clientSocket.Close();
        }

        public bool getFile(string Filename)
        {
            clientSocket.Send(Encoding.ASCII.GetBytes(sendMsg));
            //通過clientSocket接收資料
            byte[] arrMsgRec = new byte[1024 * 1024 * 2];
            int receiveLength = clientSocket.Receive(result);
            int totalLength = receiveLength;
            System.Buffer.BlockCopy(result, 0, arrMsgRec, totalLength, receiveLength);
            int start = BitConverter.ToInt32(result, 0) + receiveLength;
            string rev = Encoding.ASCII.GetString(result, 0, receiveLength);
            if (string.Compare(rev, "NA") == 0)
            {
                return false;
            }
            while (true)
            {
                receiveLength = clientSocket.Receive(result);
                if (receiveLength == 0)
                    break;
                //Console.WriteLine(receiveLength);
                System.Buffer.BlockCopy(result, 0, arrMsgRec, totalLength, receiveLength);
                totalLength += receiveLength;
            }
            using (FileStream fs = new FileStream(Filename, FileMode.Create))
            {
                fs.Write(arrMsgRec, start, totalLength - start);
            }
            return true;
        }

        public void sendSocketFile(string Project, string PathIndex, string fileName)
        {
            FileInfo fi = new FileInfo(fileName);

            byte[] len = BitConverter.GetBytes(fi.Length);
            string PsendMsg = $"U," + Project + "," + PathIndex + "," + fileName + "," + len.Length.ToString() + "," + fi.Length;
            clientSocket.Send(Encoding.ASCII.GetBytes(PsendMsg));
            //通過clientSocket接收資料
            int receiveLength = clientSocket.Receive(result);
            Console.WriteLine("接收伺服器訊息：{0}", Encoding.ASCII.GetString(result, 0, receiveLength));
            string rev = Encoding.ASCII.GetString(result, 0, receiveLength);
            if (string.Compare(rev, "OK") == 0)
            {
                SendFile(fileName);
            }
            return ;
        }
        public void SendFile(string filename)

        {

            FileInfo fi = new FileInfo(filename);

            byte[] len = BitConverter.GetBytes(fi.Length);
            Console.WriteLine(len.Length.ToString());
            //首先把文件長度發送過去
            clientSocket.BeginSendFile(filename,

                len,

                null,

                TransmitFileOptions.UseDefaultWorkerThread,

                new AsyncCallback(SendFileCallback),

                null);
        }
        private void SendFileCallback(IAsyncResult iar)
        {
            try
            {
                clientSocket.EndSendFile(iar);
            }
            catch(Exception ex)
            {
                Log.ConsoleOutput(ex.ToString());
            }

        }
        public string sendSocketMsg()
        {
            if (true)
            {
                clientSocket.Send(Encoding.ASCII.GetBytes(sendMsg));
                //通過clientSocket接收資料
                int receiveLength = clientSocket.Receive(result);
                Console.WriteLine("接收伺服器訊息：{0}", Encoding.ASCII.GetString(result, 0, receiveLength));
                string rev = Encoding.ASCII.GetString(result, 0, receiveLength);
                return rev;
            }
            else
            {
                for (int i = 0; i < 10; i++)
                {
                    try
                    {
                        Thread.Sleep(1000);    //等待1秒鐘
                        string sendMessage = "client send Message Hellp" + DateTime.Now;
                        clientSocket.Send(Encoding.ASCII.GetBytes(sendMessage));
                        Console.WriteLine("向伺服器傳送訊息：{0}" + sendMessage);

                        clientSocket.Shutdown(SocketShutdown.Both);
                        clientSocket.Close();
                    }
                    catch
                    {
                        clientSocket.Shutdown(SocketShutdown.Both);
                        clientSocket.Close();
                        break;
                    }
                }
            }
            Console.WriteLine("傳送完畢，按回車鍵退出");
            //Console.ReadLine();
        }
    }
}
