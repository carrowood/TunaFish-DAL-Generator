using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Http;
using System.Runtime.Remoting.Channels.Tcp;
using System.Collections.Specialized;

namespace Cybertivity.Remote.InterfaceLib
{
	/// <summary>
	/// Represents a remote Datalayer.
	/// </summary>
	public class RemoteServer : IDisposable
	{
		#region Local Members

		private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);		
		private string _URL;
		private float _weight;
		private bool _useIntegratedAuth = false;
		private ulong _useCount = 0;
		private ulong _requests = 0;
		private ulong _timeoutMs = 60000;
		private byte _maxAllowedConsecutiveFailures = 0; //0 to 255
		private ushort _secondsBeforeRetryAfterOffline = 90; //0 to 65,535
		private byte _consecutiveFailures = 0;	//0 to 255
		private DateTime _removedFromService = DateTime.MinValue;

		private static bool _isChannelRegistered = false;

		// Track whether Dispose has been called.
		private bool disposed = false;

		#endregion Local Members

		#region Properties
		public string URL {
			get { return _URL; }
			set { _URL = value ;
			}
		} 

		public float Weight {
			get { return _weight; }
			set { _weight = value ;
			}
		} 

		public byte MaxAllowedConsecutiveFailures {
			get { return _maxAllowedConsecutiveFailures; }
			set { _maxAllowedConsecutiveFailures = value ;
			}
		} 

		public ushort SecondsBeforeRetryAfterOffline {
			get { return _secondsBeforeRetryAfterOffline; }
			set { _secondsBeforeRetryAfterOffline = value ;
			}
		} 

		internal ulong UseCount{
			get{
				return _useCount;
			}
			set{
				_useCount=value;
			}
		} 

		internal ulong Requests{
			get{
				return _requests;
			}
			set{
				_requests=value;
			}
		}   

		public bool UseIntegratedAuth{
			get{ return _useIntegratedAuth;}
			set{_useIntegratedAuth=value;}
		}

		/// <summary>
		/// The number of milliseconds the server will take before timing out
		/// on a bad connection.   This value is only respected when using HTTP (not TCP)
		/// Default: 60000 ms
		/// </summary>
		public ulong Timeout{
			get{
				return _timeoutMs;
			}
			set{
				_timeoutMs=value;
			}
		} 

		internal byte ConsecutiveFailures{
			get{
				return _consecutiveFailures;
			}
			set{
				_consecutiveFailures=value;
			}
		}

		//if not enabled (weight==0) then its not online
		internal bool Online{
			get{
				if(_weight==0) return false;
				if(_removedFromService==DateTime.MinValue) return true;

				bool online = DateTime.Now > 
					_removedFromService.Add(
					new TimeSpan(0,0,0,_secondsBeforeRetryAfterOffline,0)
					);

				if(online) {
					_removedFromService=DateTime.MinValue;
					Debug.WriteLine("CacheServer:Online: Marking server online: " + _URL);
				}

				return online;
			}
			set{
				if(value){
					_removedFromService=DateTime.MinValue;
				}else{
					//mark offline
					_consecutiveFailures = 0;
					_removedFromService=DateTime.Now;
				}
			}
		}

		#endregion Properties

		#region Methods
/*
		internal IRemoteDBObjectData RetrieveFromRemoteCache(
			string assemblyName, 
			string typeName){

			if(!Online) return null;

			if(_factory==null){
				//this does NOT connect to the server yet
				_factory = (IDBObjectDataFactory) Activator.GetObject(
					typeof(IDBObjectDataFactory), _URL);

				if(_factory==null){
					Debug.WriteLine("Failed to create Factory!");
				}
			}
			_factoryTimeoutSet = SetTimeOut(_factory,_factoryTimeoutSet);

			//here we connect to the server
			IRemoteDBObjectData obj = _factory.GetDBObjectDataReference(	assemblyName, typeName);

			_remoteObjectTimeoutSet = SetTimeOut(obj,_remoteObjectTimeoutSet);

			return obj;
		}
*/

		internal DataSet ExecuteDataset(string spName, object[] spParams){
			if(!Online) return null;
			IDBHelper remoteDBHelper = GetDBHelper();
			return remoteDBHelper.ExecuteDataset(spName, spParams);
		}

		internal DataSet ExecuteDataset(string cacheName, string spName, object[] spParams){
			if(!Online) return null;
			IDBHelper remoteDBHelper = GetDBHelper();
			return remoteDBHelper.ExecuteDataset(cacheName, spName, spParams);
		}

		internal int ExecuteNonQuery(string cacheName, string spName, object[] spParams){
			if(!Online) return int.MinValue;
			IDBHelper remoteDBHelper = GetDBHelper();
			return remoteDBHelper.ExecuteNonQuery(spName, spParams);
		}

		internal object ExecuteScalar(string cacheName, string spName, object[] spParams){
			if(!Online) return null;
			IDBHelper remoteDBHelper = GetDBHelper();
			return remoteDBHelper.ExecuteScalar(spName, spParams);
		}


		internal float GetUsage(ulong totalUses){
			if(_useCount==0)
				return 0;
			float rtnVal = ((float)(_useCount) / (float)totalUses );
			rtnVal = rtnVal * 100F;
			return rtnVal;
		}

		internal float GetRequests(ulong totalRequests){
			if(_requests==0)
				return 0;
			float rtnVal = ((float)(_requests) / (float)totalRequests );
			rtnVal = rtnVal * 100F;
			return rtnVal;
		}

		private IDBHelper GetDBHelper(){
			if(!Online) return null;

			if(! _isChannelRegistered){
				ListDictionary channelProperties = new ListDictionary();

				channelProperties.Add("port", 0);
				channelProperties.Add("timeout",_timeoutMs);
				if(_useIntegratedAuth) 
					channelProperties.Add("useDefaultCredentials", _useIntegratedAuth);

				HttpChannel chnl = new HttpChannel(channelProperties,
					new SoapClientFormatterSinkProvider(),
					new SoapServerFormatterSinkProvider());

				ChannelServices.RegisterChannel(chnl);
				/*RemotingConfiguration.RegisterActivatedClientType(
					typeof(DBHelper),
					_URL);*/

				_isChannelRegistered = true;
			}
			/*DBHelper remoteDBHelper = new DBHelper();*/

			_log.Debug("Retrieving remote object: Timeout=" + _timeoutMs 
				+ "; UseIntegratedAuth=" + _useIntegratedAuth
				+ "; URL=" + _URL
				);

			IDBHelper remoteDBHelper = (IDBHelper) Activator.GetObject(
				typeof(IDBHelper),_URL);

			return remoteDBHelper;
		}

		#endregion Methods

		#region IDisposable
		// Implement IDisposable.
		// Do not make this method virtual.
		// A derived class should not be able to override this method.
		public void Dispose() {
			Dispose(true);
			// Take yourself off the Finalization queue 
			// to prevent finalization code for this object
			// from executing a second time.
			GC.SuppressFinalize(this);
		}

		// Dispose(bool disposing) executes in two distinct scenarios.
		// If disposing equals true, the method has been called directly
		// or indirectly by a user's code. Managed and unmanaged resources
		// can be disposed.
		// If disposing equals false, the method has been called by the 
		// runtime from inside the finalizer and you should not reference 
		// other objects. Only unmanaged resources can be disposed.
		protected virtual void Dispose(bool disposing) {
			// Check to see if Dispose has already been called.
			if(!this.disposed) {
				// If disposing equals true, dispose all managed 
				// and unmanaged resources.
				if(disposing) {
					// Dispose managed resources.
					//Components.Dispose();
					//if(_factory!=null) _factory.Dispose();
					Debug.WriteLine("CacheServer disposing: " + _URL);
				}
				// Release unmanaged resources. If disposing is false, 
				// only the following code is executed.
				//CloseHandle(handle);
				//handle = IntPtr.Zero;
				// Note that this is not thread safe.
				// Another thread could start disposing the object
				// after the managed resources are disposed,
				// but before the disposed flag is set to true.
				// If thread safety is necessary, it must be
				// implemented by the client.

			}
			disposed = true;         
		}

		#endregion IDisposable

		#region Destructor
		~RemoteServer() {
			// Do not re-create Dispose clean-up code here.
			// Calling Dispose(false) is optimal in terms of
			// readability and maintainability.
			// ms-help://MS.VSCC.2003/MS.MSDNQTR.2003FEB.1033/cpguide/html/cpconimplementingdisposemethod.htm
			Dispose(false);
		}
		#endregion Destructor

	}
}
