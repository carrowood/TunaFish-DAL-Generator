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
		private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);		
		private static ulong _timeoutMs = 60000;
		private static int _port = 1234;
		private static string _channelType = string.Empty;
		private static string _formatterType = string.Empty;
		private static string _connString = string.Empty;
		private static string _useRemoteErrorsSettingsFromConfig = string.Empty;
		private static string _uri;
		private static string _uriExtension;
		#endregion Local Members

		[STAThread]
		static void Main(string[] args)
		{
			try{
				AppDomain currentDomain = AppDomain.CurrentDomain;
				currentDomain.AssemblyLoad += new AssemblyLoadEventHandler(MyAssemblyLoadEventHandler);

				ReadConfig();

				_uri = "DBHelper";

				
				if(_useRemoteErrorsSettingsFromConfig=="1"){
					//WARNING: These 2 lines may cause a memory leak!
					string fileName = System.Reflection.Assembly.GetExecutingAssembly().Location + ".config";
                    RemotingConfiguration.Configure(fileName, false);
				}

				IChannel chnl = GetChannel();

                ChannelServices.RegisterChannel(chnl, false);
				RemotingConfiguration.RegisterWellKnownServiceType(
					typeof(Cybertivity.Remote.InterfaceLib.DBHelper),
					_uri + _uriExtension,
					WellKnownObjectMode.SingleCall);


				_log.Info("Now listening at: "+ _channelType 
					+"://<domain>:" + _port +"/"+ _uri + _uriExtension);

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

		static void MyAssemblyLoadEventHandler(object sender, AssemblyLoadEventArgs args) {
			try{
				string name = args.LoadedAssembly.FullName;
				_log.Debug("ASSEMBLY LOADED: " + name);
			}catch{
				_log.Debug("ASSEMBLY LOADED: (Information unavailable due to an error.)");
			}
		}

		private static IChannel GetChannel(){
			IChannel chnl = null;
			IClientChannelSinkProvider clietSink = null;
			IServerChannelSinkProvider serverSink = null;

			ListDictionary channelProperties = new ListDictionary();
			channelProperties.Add("port", _port);
			channelProperties.Add("timeout",_timeoutMs);

			if(_formatterType=="binary"){
				clietSink = new BinaryClientFormatterSinkProvider();
				serverSink = new BinaryServerFormatterSinkProvider();
				_uriExtension = ".bin";
			}else{
				clietSink = new SoapClientFormatterSinkProvider();
				serverSink = new SoapServerFormatterSinkProvider();
				_uriExtension = ".soap";
			}

			if(_channelType=="tcp"){
				chnl = new TcpChannel(channelProperties, clietSink, serverSink);
			}else{
				chnl = new HttpChannel(channelProperties, clietSink, serverSink);
			}
			return chnl;
		}

        private static string GetAppSetting(string key)
        {
            System.Collections.Specialized.NameValueCollection appSettings = System.Configuration.ConfigurationManager.AppSettings;
            return appSettings[key];
        }

		private static void ReadConfig(){
            _useRemoteErrorsSettingsFromConfig = GetAppSetting("UseRemoteErrorsSettingsFromConfig");
            string timeoutMs = GetAppSetting("TimeOut");
            string _connString = GetAppSetting("ConnectionString");
            string port = GetAppSetting("Port");
            string channelType = GetAppSetting("ChannelType");
            string formatterType = GetAppSetting("FormatterType");

			if(timeoutMs!=null) _timeoutMs = Convert.ToUInt64(timeoutMs);
			if(port!=null) _port = Convert.ToInt32(port);

			if(channelType.Trim().ToLower()=="http"){
				_channelType = "http";
			}else{
				_channelType = "tcp";
			}
			_log.Info("ChannelType: " + _channelType);


			if(formatterType.Trim().ToLower()=="binary"){
				_formatterType = "binary";
			}else{
				_formatterType = "soap";
			}
			_log.Info("FormatterType: " + _formatterType);


			_log.Info("ConnectionString=" + _connString);
			_log.Info("TimeOut=" + _timeoutMs + " ms");
			_log.Info("Port=" + _port);
		}
	}
}
