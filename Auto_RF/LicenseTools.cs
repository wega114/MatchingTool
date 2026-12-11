using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic.Devices;
using System.Management;

namespace Auto_RF
{
	class LicenseTools
	{
		public static string getMac()
		{
			NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
			foreach (var nic in nics)
			{
				// 因為電腦中可能有很多的網卡(包含虛擬的網卡)，
				// 我只需要 Ethernet 網卡的 MAC
				if (nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
				{
					return nic.GetPhysicalAddress().ToString();
				}
			}

			return "";
		}
		public static String mailContent_new(String username)
		{
			//MyUserSettings mus = new MyUserSettings();

			String modelHash = LicenseTools.diskModelHash();
			String comName = System.Environment.GetEnvironmentVariable("COMPUTERNAME");
			String comOS = new ComputerInfo().OSFullName;
			String comMac = getMac();
			String comWork = Environment.UserDomainName;
			string id = "";
			//String appVersion = mus.AppVersion;
			//String mail_content = $"PC:{comName}\r\nSN:{modelHash}\r\nAppVer:{appVersion}\r\n";
			String mail_content = $"1200,Tool:LoadPull,PC:{comName},SN:{modelHash},MAC:{comMac},OS:{comOS},WorkGroup:{comWork},";
			if (username != "")
			{
				mail_content += $"UserName:{username},";

			}
			id = comName.Split('-')[0];
			mail_content += $"UserMail:{id}";
			return mail_content;
		}
		public static String mailContent(String username, String mail)
		{
			//MyUserSettings mus = new MyUserSettings();

			String modelHash = LicenseTools.diskModelHash();
			String comName = System.Environment.GetEnvironmentVariable("COMPUTERNAME");
			String comOS = new ComputerInfo().OSFullName;
			String comMac = getMac();
			String comWork = Environment.UserDomainName;
			//String appVersion = mus.AppVersion;
			//String mail_content = $"PC:{comName}\r\nSN:{modelHash}\r\nAppVer:{appVersion}\r\n";
			String mail_content = $"\r\nTool:LoadPull\r\nPC:{comName}\r\nSN:{modelHash}\r\nMAC:{comMac}\r\nOS:{comOS}\r\nWorkGroup:{comWork}\r\n";
			if (username != "")
			{
				mail_content += $"UserName:{username}\r\n";

			}
			if (mail != "")
			{
				mail_content += $"UserMail:{mail}\r\n";

			}
			return mail_content;
		}

		public static String diskModelHash()
		{
			String model = $"diskModel >> {diskModel()}";
			return GetHash(model);
		}

		private static String diskModel()
		{
			return identifier("Win32_DiskDrive", "Model");
		}
		private static String identifier(string wmiClass, string wmiProperty)
		{
			String result = "";
			System.Management.ManagementClass mc = new System.Management.ManagementClass(wmiClass);
			System.Management.ManagementObjectCollection moc = mc.GetInstances();
			foreach (System.Management.ManagementObject mo in moc)
			{
				//Only get the first one
				if (result == "")
				{
					try
					{
						result = mo[wmiProperty].ToString();
						break;
					}
					catch
					{

					}
				}
			}
			return result;
		}

		private static string GetHash(string s)
		{
			MD5 sec = new MD5CryptoServiceProvider();
			ASCIIEncoding enc = new ASCIIEncoding();
			byte[] bt = enc.GetBytes(s);
			return GetHexString(sec.ComputeHash(bt));
		}

		public static string GetHexString(byte[] bt)
		{
			String s = String.Empty;
			for (int i = 0; i < bt.Length; i++)
			{
				byte b = bt[i];
				int n, n1, n2;
				n = (int)b;
				n1 = n & 15;
				n2 = (n >> 4) & 15;

				if (n2 > 9)
				{
					s += ((char)(n2 - 10 + (int)'A')).ToString();
				}
				else
				{
					s += n2.ToString();
				}

				if (n1 > 9)
				{
					s += ((char)(n1 - 10 + (int)'A')).ToString();
				}
				else
				{
					s += n1.ToString();
				}

				if ((i + 1) != bt.Length && (i + 1) % 2 == 0) s += "-";
			}
			return s;
		}

		public static void sendAutomatedEmail(string mail_content)
		{
			System.Net.Mail.SmtpClient mySmtp = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587);

			mySmtp.Credentials = new System.Net.NetworkCredential("erwingitdns@gmail.com", "a0932966981");
			mySmtp.EnableSsl = true;
			/*
			MailMessage mail = new MailMessage();
			mail.From = new MailAddress("erwin_chang@usiglobal.com", "AutoThermal License Request");
			mail.Priority = MailPriority.Normal;
			//mail.Subject = "Mail Title";
			mail.Body = mail_content;
			mySmtp.Send(mail);
			mySmtp.Dispose();
			*/
			mySmtp.Send("m9207216@gmail.com", "wega_wu@usiglobal.com", "AutoThermal License Request", mail_content);
			mySmtp.Dispose();
		}
	}
}
