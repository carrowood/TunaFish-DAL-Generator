using System;
using System.Threading;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Http;
using System.Runtime.Remoting.Channels.Tcp;
using System.Collections.Specialized;

using Cybertivity.Remote.InterfaceLib;

// Configure _log4net using the .config file
[assembly: log4net.Config.DOMConfigurator(Watch=true)]
// This will cause _log4net to look for a configuration file
// called TestApp.exe.config in the application base
// directory (i.e. the directory containing TestApp.exe)

namespace BareServer1
{

	class CacheServer
	{
		#region Local Members
		private static bool _useIntegratedAuth = false;
		private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);		
		private static ulong _timeoutMs = 60000;
		private static int _port = 1234;
		private static string _connString = string.Empty;
		private static string _useRemoteErrorsSettingsFromConfig = string.Empty;
		private static string _formatterType = "binary";
		#endregion Local Members

		[STAThread]
		static void Main(string[] args)
		{
			try{

				string uri = string.Empty;

				ReadConfig();
				
				if(_useRemoteErrorsSettingsFromConfig=="1"){
					//WARNING: These 2 lines may cause a memory leak!
					string fileName = System.Reflection.Assembly.GetExecutingAssembly().Location + ".config";
					RemotingConfiguration.Configure(fileName);
				}

				ListDictionary channelProperties = new ListDictionary();

				channelProperties.Add("port", _port);
				channelProperties.Add("timeout",_timeoutMs);

				HttpChannel chnl = null;
				if(_formatterType.ToLower().Trim()=="binary"){
					chnl = new HttpChannel(channelProperties,
						new BinaryClientFormatterSinkProvider(),
						new BinaryServerFormatterSinkProvider());
					uri = "DBHelper.bin";
				}else if(_formatterType.ToLower().Trim()=="soap"){
					chnl = new HttpChannel(channelProperties,
						new SoapClientFormatterSinkProvider(),
						new SoapServerFormatterSinkProvider());
					uri = "DBHelper.soap";
				}else{ //soap
					chnl = new HttpChannel(channelProperties,
						new SoapClientFormatterSinkProvider(),
						new SoapServerFormatterSinkProvider());
					uri = "DBHelper.soap";
				}

				ChannelServices.RegisterChannel(chnl);
				RemotingConfiguration.RegisterWellKnownServiceType(
					typeof(Cybertivity.Remote.InterfaceLib.DBHelper),
					uri,
					WellKnownObjectMode.SingleCall);


				_log.Info("CacheServer listening...");
				while (true){
					Thread.Sleep(10);
				}
			}catch(Exception ex){
				_log.Fatal("Unhandled Exception: " + ex.GetType().Name + ": " + ex.Message);
			}finally{
				Console.WriteLine("Process aborted; Press Enter to exit...");
				Console.ReadLine();
			}
		}

		private static void ReadConfig(){
			_useRemoteErrorsSettingsFromConfig = System.Configuration.ConfigurationSettings.AppSettings.Get("UseRemoteErrorsSettingsFromConfig");
			string timeoutMs = System.Configuration.ConfigurationSettings.AppSettings.Get("TimeOut");
			string _connString = System.Configuration.ConfigurationSettings.AppSettings.Get("ConnectionString");
			string _formatterType = System.Configuration.ConfigurationSettings.AppSettings.Get("FormatterType");
			string port = System.Configuration.ConfigurationSettings.AppSettings.Get("Port");

			if(timeoutMs!=null) _timeoutMs = Convert.ToUInt64(timeoutMs);
			if(port!=null) _port = Convert.ToInt32(port);

			_log.Info("ConnectionString=" + _connString);
			_log.Info("TimeOut=" + _timeoutMs + " ms");
			_log.Info("Port=" + _port);
			_log.Info("FormatterType=" + _formatterType);
		}
	}
}
