using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Text;

using Cybertivity.Data.Utility;
using Cybertivity.Data.Management;
using Cybertivity.Data.Management.Common;

namespace Cybertivity.Data.Management.Sql2k
{
	/// <summary>
	/// A SQL Server 2000 implementation of the IDBManager interface
	/// </summary>
	[Serializable]
	public class Sql2kManager : IDBManager
	{
        public delegate void LogMsgHandler(object sender, LogMsgEventArg e);
        public event LogMsgHandler LogMsg;
		string _server = "(local)";
		string _database = null;
		bool _trustedConnection = true;
		string _userName = "sa";
		string _password = "";

	public static readonly string[] SystemUserTables =
		new string[]
		{
			"dtproperties",
			"sysconstraints",
			"syssegments"
		};

	public static readonly string[] ReplicationTablePatterns =
		new string []
		{
			"conflict_",
			"ctsv_",
			"tsvw_",
			"sysmerge",
			"MSmerge_",
			"MSdynamicsnapshot",
			"MSrepl_",
			"MSsubscription_"
		};

		public Sql2kManager(string Server, string Database)
		{
			if (Server == null)
				throw new ArgumentNullException("Server");

			this._trustedConnection = true;
			this._server = Server;
			this._database = Database;
		}
		public Sql2kManager(string Server, string Database, string LoginName)
			: this(Server, Database, LoginName, "") {}

		public Sql2kManager(string Server, string Database, string LoginName, string Password)
		{
			if (Server == null)
				throw new ArgumentNullException("Server");
			if (LoginName == null)
				throw new ArgumentNullException("LoginName");
			if (Password == null)
				Password = "";

			this._trustedConnection = false;
			this._server = Server;
			this._database = Database;
			this._userName = LoginName;
			this._password = Password;
		}
		
#region " Interface Implementations "
		// The IDBManager.EnumerateTables() interface implementation calls our class's
		// public EnumerateTables() method.
		string IDBManager.ConnectionString
		{get{return this.ConnectionString;}}

		DBTableInfoCollection IDBManager.EnumerateTables()
		{return this.EnumerateTables();}
		DBTableInfoCollection IDBManager.EnumerateTables(string[] IgnoreExact)
		{return this.EnumerateTables(true, true, IgnoreExact);}
		
		IDBTableInfo IDBManager.GetTableInfo(string TableName)
		{return this.GetTableInfo(TableName);}

		DBTableInfoCollection IDBManager.GetTableInfos()
		{return this.GetTableInfos();}
		DBTableInfoCollection IDBManager.GetTableInfos(string[] Tables)
		{return this.GetTableInfos(Tables);}
#endregion

		public static string[] EnumerateServers()
		{return SimpleSqlTools.EnumerateSqlServers();}


		public string ConnectionString
		{
			get
			{
				StringBuilder sb = new StringBuilder();

				sb.Append(string.Concat("Data Source=", this._server, ";"));

				if (this._database != null)
					sb.Append(string.Concat("Initial Catalog=", this._database, ";"));

				if (this._trustedConnection)
				{
					sb.Append("Integrated Security=SSPI;");
				}
				else
				{
					sb.Append(string.Concat("User ID=", this._userName, ";"));
					sb.Append(string.Concat("Password=", this._password, ";"));
				}

				return sb.ToString();
			}
		}

		public string[] EnumerateDatabases()
		{
			SqlConnection conn = new SqlConnection(this.ConnectionString);
			SqlDataReader rdr = null;
			string nameField = "";

			try
			{
				conn.Open();

				try
				{
					SqlCommand cmd = new SqlCommand();
					cmd.Connection = conn;
					cmd.CommandType = CommandType.Text;
					cmd.CommandText =
						"SELECT DISTINCT name " +
						"FROM master..sysdatabases " +
						"ORDER BY name ";
					nameField = "name";

					rdr = cmd.ExecuteReader();
					
					if (rdr == null)
					return null;

					ArrayList a = new ArrayList();

					try
					{
						while (rdr.Read())
						{
							a.Add(rdr[nameField]);
						}
					}
					finally
					{
						if (rdr != null)
							rdr.Close();
					}

					string[] sa = new string[a.Count];
					Array A = a.ToArray(typeof(string));
					A.CopyTo(sa, 0);

					return sa.Length > 0 ? sa : null;
				}
				finally
				{
					conn.Close();
				}
			}
			finally
			{
				conn.Dispose();
			}
		}

		public Sql2kTableInfoCollection EnumerateTables()
		{
			return this.EnumerateTables(true,true);
		}
		public Sql2kTableInfoCollection EnumerateTables(
			bool Tables,
			bool Views
			)
		{
			return this.EnumerateTables(Tables, Views, null);
		}
		public Sql2kTableInfoCollection EnumerateTables(
			bool Tables,
			bool Views,
			string[] IgnoreExact
			)
		{
			return this.EnumerateTables(Tables, Views, IgnoreExact, null);
		}
		public Sql2kTableInfoCollection EnumerateTables(
			bool Tables,
			bool Views,
			string[] IgnoreExact,
			string[] IgnoreLike
			)
		{
			SqlConnection conn = new SqlConnection(this.ConnectionString);
			if (IgnoreExact == null)
				IgnoreExact = Sql2kManager.SystemUserTables;
			if (IgnoreLike == null)
				IgnoreLike = Sql2kManager.ReplicationTablePatterns;

			try 
			{
				conn.Open();

				//set @table_type parameter info
				string tableTypes = null;
				if(Tables && Views)
				{
					tableTypes="'View','Table'";
				}
				else if(Tables)
				{
					tableTypes="'Table'";
				}
				else if(Views)
				{
					tableTypes="'View'";
				}
			
				try
				{
					SqlCommand cmd = new SqlCommand();
					cmd.Connection = conn;
					cmd.CommandType = CommandType.StoredProcedure;
					cmd.CommandText = "sp_tables";
                    cmd.Parameters.AddWithValue("@table_type", tableTypes);

					SqlDataReader rdr = cmd.ExecuteReader();

					if (rdr == null)
						return null;

					ArrayList ignExact = new ArrayList(IgnoreExact);
					Sql2kTableInfoCollection tic = new Sql2kTableInfoCollection();
					Sql2kTableInfo ti;

					try
					{
						while (rdr.Read())
						{
                            //ignore system related tables and views.  Added for sql2005
                            if ( string.Compare( rdr["TABLE_OWNER"].ToString(),"INFORMATION_SCHEMA",true )!=0
                                && string.Compare(rdr["TABLE_OWNER"].ToString(), "sys", true) != 0
                                ) 
                            {

							/* ignore any tables in the "IgnoreExact" list
							   and automatically filter out any tables with
							   a signature that matches that of a replication
							   table */
                                if (ignExact.IndexOf(rdr["TABLE_NAME"]) < 0) {
                                    bool add = true;

                                    foreach (string igLike in IgnoreLike) {
                                        if (rdr["TABLE_NAME"].ToString().StartsWith(igLike)) {
                                            add = false;
                                            break;
                                        }
                                    }

                                    if (add) {
                                        ti = new Sql2kTableInfo(rdr["TABLE_NAME"].ToString());
                                        tic.Add(rdr["TABLE_NAME"].ToString(), ti);

                                        string sType = rdr["TABLE_TYPE"].ToString();

                                        if (sType == "SYSTEM TABLE") {
                                            ti.Type = TableType.SystemTable;
                                        } else if (sType == "TABLE") {
                                            ti.Type = TableType.Table;
                                        } else if (sType == "VIEW") {
                                            ti.Type = TableType.View;
                                        } else {
                                            ti.Type = TableType.Unknown;
                                        }
                                    }
                                }

								
							}
						}
					}
					finally
					{
						rdr.Close();
					}

					return tic.Count > 0 ? tic : null;
				}
				finally
				{
					conn.Close();
				}
			}
			finally
			{
				conn.Dispose();
			}
		}

		public Sql2kTableInfo GetTableInfo(string TableName)
		{
			SqlConnection conn = new SqlConnection(this.ConnectionString);

			conn.Open();

			try
			{
				return new Sql2kTableInfo(TableName, conn);
			}
			finally
			{
				conn.Close();
				conn.Dispose();
			}
		}

//		public Sql2kTableInfoCollection GetTableInfos()
//		{
//			return GetTableInfos(this.EnumerateTables());
//		}

		public Sql2kTableInfoCollection GetTableInfos() {
			Sql2kTableInfoCollection tic = this.EnumerateTables();
			string[] sa = new string[tic.Count];
			int i = 0;

			IEnumerator enumerator = tic.GetEnumerator();
			while(enumerator.MoveNext()){
				Sql2kTableInfo table = (Sql2kTableInfo) enumerator.Current;
				sa[i] = table.TableName;
			}

			return GetTableInfos(sa);
		}

		public Sql2kTableInfoCollection GetTableInfos(ArrayList TableNames) {
            LogMsgEventArg args;
            string currentTableName = string.Empty;
			Sql2kTableInfoCollection tic = new Sql2kTableInfoCollection();

			SqlConnection conn = new SqlConnection(this.ConnectionString);

			conn.Open();

			try {
                foreach (string s in TableNames) {
                    currentTableName = s;
                    args = new LogMsgEventArg("Examining table: " + currentTableName);
                    LogMsg(this, args);
                    tic.Add(currentTableName, new Sql2kTableInfo(currentTableName, conn));
                }
			}
			finally {
				conn.Close();
				conn.Dispose();
			}

			return tic.Count > 0 ? tic : null;
		}

		public Sql2kTableInfoCollection GetTableInfos(string[] Tables)
		{
			ArrayList tableNames = new ArrayList(Tables);
			return GetTableInfos(tableNames);
		}
	}
}
