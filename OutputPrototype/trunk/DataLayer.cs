using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Reflection;
using System.Runtime.CompilerServices;
using Teletrack.Common.DataLayer.DBObjects.BaseClasses;
using Teletrack.Common.DataLayer.DBObjects;

namespace Teletrack.Common.DataLayer { 
	public class DataLayer {

		#region Local Members
		private static String _exClass = System.Reflection.MethodInfo.GetCurrentMethod().DeclaringType.ToString();
		private static string _connString = string.Empty;
		private static bool _connStringAlreadyRead = false;
		#endregion Local Members

		#region Constructors

		/// <summary>
		/// Use this constructor if your Connection String is defined in
		/// the config file in the AppSettings section under a key called
		/// "ConnectionString"
		/// </summary>
		/// <param name="ConnectionString"></param>
		public DataLayer(): this(null) {

		}

		public DataLayer(string ConnectionString) {
			_connString = ConnectionString;
			ReadConnStringFromConfigFile();

			if (_connString == null)
				throw new NullReferenceException("The ConnectionString can not be NULL");
		}

		#endregion Constructors

		#region Methods

		private static void ReadConnStringFromConfigFile(){
			try{
				if(!_connStringAlreadyRead){
					String s = System.Configuration.ConfigurationSettings.AppSettings.Get("ConnectionString");
					if(s!=null){
						_connString = s;
					}
					_connStringAlreadyRead = true;
				}
			}catch{}
		}

		/// <summary>
		/// Creates an Address object and tries to populate it from the
		/// database with the specified parameters		
		/// </summary>
		/// <param name="AddressId">The AddressId that we should use when we populate this from the database</param>
		public Address Address( Int32 AddressId) {
			try {
				return new Teletrack.Common.DataLayer.DBObjects.Address(this,  AddressId);
			}
			catch (Exception ex) {
				throw new DataLayerException(_exClass + ".Address(Int32): " + ex.Message,ex);
			}
		}

		/// <summary>
		/// Creates a new, empty Address object for insert
		/// </summary>
		public Address Address() {
			try {
				return new Teletrack.Common.DataLayer.DBObjects.Address(this );
			}
			catch (Exception ex) {
				throw new DataLayerException(_exClass + ".Address(): " + ex.Message, ex);
			}
		}


		#endregion Methods

		#region Properties

		/// <summary>
		/// Returns a new SQLConnection using the cached connection string.
		/// Connection caching occurs automatically and can be controlled by
		/// the end user by modifying the connection string. See:
		/// http://msdn.microsoft.com/library/default.asp?url=/library/en-us/cpguide/html/cpconConnectionPoolingForSQLServerNETDataProvider.asp
		/// </summary>
		public SqlConnection Connection {
			get {
				try{
					return new SqlConnection(_connString);
				}catch (Exception Ex) {
					throw new DataLayerException(_exClass + "(SqlConnection): " + Ex.Message,Ex);
				}
			}
		}

		#endregion Properties

	}//end class 

}//end namespace 

