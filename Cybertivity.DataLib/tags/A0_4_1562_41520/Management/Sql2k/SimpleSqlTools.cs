using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Runtime.InteropServices;

namespace Cybertivity.Data.Management.Sql2k
{
	/// <summary>
	/// Static methods for handling common tasks on SQL Server 2000 databases
	/// </summary>
	[Serializable]
	internal class SimpleSqlTools
	{
		internal static SqlDataReader TextQueryDataReader
			(string CommandText, SqlConnection conn)
		{
			SqlCommand cmd = new SqlCommand();
			cmd.Connection = conn;
			cmd.CommandType = CommandType.Text;
			cmd.CommandText = CommandText;
			
			try
			{
				return cmd.ExecuteReader();
			}
			catch (Exception Ex)
			{string s = Ex.ToString(); return null;}
			finally
			{
				cmd.Dispose();
			}
		}

		internal static System.Type DataType(string TypeName)
		{
			if(TypeName.EndsWith(" identity"))
				TypeName = TypeName.Substring(0,TypeName.Length - 9);

			switch (TypeName.ToLower().Trim())
			{
				case "bit":
					return typeof(SqlBoolean);
				case "tinyint":
					return typeof(SqlByte);
				case "smallint":
					return typeof(SqlInt16);
				case "int":
					return typeof(SqlInt32);
				case "bigint":
					return typeof(SqlInt64);
				case "decimal": 
				case "numeric":
					return typeof(SqlDecimal);
				case "money":
				case "smallmoney":
					return typeof(SqlMoney);
				case "float":
					return typeof(SqlDouble);
				case "real":
					return typeof(SqlSingle);
				case "datetime":
				case "smalldatetime":
					return typeof(SqlDateTime);
				case "nchar":
				case "char":
				case "nvarchar":
				case "varchar":
				case "text":
				case "ntext":
				case "sysname":
					return typeof(SqlString);
				case "binary":
				case "varbinary":
				case "image":
				case "timestamp":
					return typeof(SqlBinary);
				case "uniqueidentifier":
					return typeof(SqlGuid);
				case "sql_variant":
					return typeof(object);
			}

			return null;
		}

		internal static System.Data.SqlDbType SqlType(string TypeName)
		{
			if(TypeName.EndsWith(" identity"))
				TypeName = TypeName.Substring(0,TypeName.Length - 9);

			switch (TypeName.ToLower().Trim())
			{
				case "bit":
					return SqlDbType.Bit;
				case "tinyint":
					return SqlDbType.TinyInt;
				case "smallint":
					return SqlDbType.SmallInt;
				case "int":
					return SqlDbType.Int;
				case "bigint":
					return SqlDbType.BigInt;
				case "decimal":
					return SqlDbType.Decimal;
				case "numeric":
					return SqlDbType.Decimal;
				case "money":
					return SqlDbType.Money;
				case "smallmoney":
					return SqlDbType.SmallMoney;
				case "float":
					return SqlDbType.Float;
				case "real":
					return SqlDbType.Real;
				case "datetime":
					return SqlDbType.DateTime;
				case "smalldatetime":
					return SqlDbType.SmallDateTime;
				case "nchar":
					return SqlDbType.NChar;
				case "char":
					return SqlDbType.Char;
				case "nvarchar":
					return SqlDbType.NVarChar;
				case "varchar":
					return SqlDbType.VarChar;
				case "text":
					return SqlDbType.Text;
				case "ntext":
					return SqlDbType.NText;
				case "sysname":
					return SqlDbType.VarChar;
				case "binary":
					return SqlDbType.Binary;
				case "varbinary":
					return SqlDbType.VarBinary;
				case "image":
					return SqlDbType.Image;
				case "timestamp":
					return SqlDbType.Timestamp;
				case "uniqueidentifier":
					return SqlDbType.UniqueIdentifier;
				case "sql_variant":
					return SqlDbType.Variant;
			}

			return SqlDbType.Variant;
		}

		internal static string[] EnumerateSqlServers()
		{
			Servers servers = new Servers(ServerType.SQLServer);

			ArrayList AL = new ArrayList();

			foreach (string svr in servers)
				AL.Add(svr);

			string[] sa = new string[AL.Count];
			AL.ToArray(typeof(string)).CopyTo(sa, 0);

			return sa;
		}



		private class Win32API
		{
		#region Win32 API Interfaces
			[DllImport( "netapi32.dll", EntryPoint = "NetApiBufferFree" )]
			internal static extern void NetApiBufferFree(IntPtr bufptr);

			[DllImport( "netapi32.dll", EntryPoint = "NetServerEnum" )]
			internal static extern uint NetServerEnum(
				IntPtr ServerName, 
				uint level,
				ref IntPtr siPtr,
				uint prefmaxlen,
				ref uint entriesread,
				ref uint totalentries,
				uint servertype,
				[MarshalAs(UnmanagedType.LPWStr)] string domain, 
				IntPtr resumeHandle);

			/// <summary>
			/// Windows NT/2000/XP Only
			/// </summary>
			[DllImport( "netapi32.dll", EntryPoint = "NetServerGetInfo" )]
			internal static extern uint NetServerGetInfo(
				[MarshalAs(UnmanagedType.LPWStr)] string ServerName, 
				int level,
				ref IntPtr buffPtr);

			[StructLayoutAttribute(LayoutKind.Sequential, CharSet=CharSet.Auto)]
			internal struct SERVER_INFO_101 
			{ 
				public Int32 dwPlatformID; 
				public IntPtr lpszServerName;
				public Int32 dwVersionMajor; 
				public Int32 dwVersionMinor; 
				public Int32 dwType; 
				public IntPtr lpszComment;
			}
		#endregion
		}

		private enum ServerType : uint
		{
			/// <summary>
			/// Opposite of All.  No servers will be returned.
			/// </summary>
			None = 0x00000000,
			/// <summary>
			/// All workstations
			/// </summary>
			Workstation = 0x00000001,
			/// <summary>
			/// All servers
			/// </summary>
			Server = 0x00000002,
			/// <summary>
			/// Any server running with Microsoft SQL Server
			/// </summary>
			SQLServer = 0x00000004,
			/// <summary>
			/// Primary domain controller
			/// </summary>
			DomainController = 0x00000008,
			/// <summary>
			/// Backup domain controller
			/// </summary>
			DomainBackupController = 0x00000010,
			/// <summary>
			/// Server running the Timesource service
			/// </summary>
			TimeSource = 0x00000020,
			/// <summary>
			/// Apple File Protocol servers
			/// </summary>
			AFP = 0x00000040,
			/// <summary>
			/// Novell servers
			/// </summary>
			Novell = 0x00000080,
			/// <summary>
			/// LAN Manager 2.x domain member
			/// </summary>
			DomainMember = 0x00000100,
			/// <summary>
			/// Server sharing print queue
			/// </summary>
			PrintQueue = 0x00000200,
			/// <summary>
			/// Server running dial-in service
			/// </summary>
			Dialin = 0x00000400,
			/// <summary>
			/// Xenix server
			/// </summary>
			Xenix = 0x00000800,
			/// <summary>
			/// Unix servers?
			/// </summary>
			Unix = Xenix,
			/// <summary>
			/// Windows NT workstation or server
			/// </summary>
			NT = 0x00001000,
			/// <summary>
			/// Server running Windows for Workgroups
			/// </summary>
			WFW = 0x00002000,
			/// <summary>
			/// Microsoft File and Print for NetWare
			/// </summary>
			MFPN = 0x00004000,
			/// <summary>
			/// Server that is not a domain controller
			/// </summary>
			NTServer = 0x00008000,
			/// <summary>
			/// Server that can run the browser service
			/// </summary>
			PotentialBrowser = 0x00010000,
			/// <summary>
			/// Server running a browser service as backup
			/// </summary>
			BackupBrowser = 0x00020000,
			/// <summary>
			/// Server running the master browser service
			/// </summary>
			MasterBrowser = 0x00040000,
			/// <summary>
			/// Server running the domain master browser
			/// </summary>
			DomainMaster = 0x00080000,
			/// <summary>
			/// Not documented on MSDN? Help Microsoft!
			/// </summary>
			OSF = 0x00100000,
			/// <summary>
			/// Running VMS
			/// </summary>
			VMS = 0x00200000,
			/// <summary>
			/// Windows 95 or later
			/// </summary>
			Windows = 0x00400000,
			/// <summary>
			/// Distributed File System??
			/// </summary>
			DFS = 0x00800000,
			/// <summary>
			/// Not documented on MSDN? Help Microsoft!
			/// </summary>
			ClusterNT = 0x01000000,
			/// <summary>
			/// Terminal Server
			/// </summary>
			TerminalServer = 0x02000000,
			/// <summary>
			/// Not documented on MSDN? Help Microsoft!
			/// </summary>
			DCE = 0x10000000,
			/// <summary>
			/// Not documented on MSDN? Help Microsoft!
			/// </summary>
			AlternateXPort =0x20000000,
			/// <summary>
			/// Servers maintained by the browser
			/// </summary>
			ListOnly = 0x40000000,
			/// <summary>
			/// List Domains
			/// </summary>
			DomainEnum = 0x80000000,
			/// <summary>
			/// All servers
			/// </summary>
			All = 0xFFFFFFFF
		}
		private class Servers : IEnumerable
		{
			private ServerType serverType;
			private string domainName;

		#region Properties
			public ServerType Type
			{
				get { return serverType; }
				set { serverType = value; }
			}
			public string DomainName
			{
				get { return domainName; }
				set	{ domainName = value; }
			}
		#endregion

			public Servers()
			{
				Type = ServerType.None;
			}
			public Servers(ServerType aServerType)
			{
				Type = aServerType;
			}
			public IEnumerator GetEnumerator()
			{
				return new ServerEnumerator(serverType, domainName);    		
			}
			public static ServerType GetServerType(string serverName)
			{
				ServerType result = ServerType.None;

				IntPtr serverInfoPtr = IntPtr.Zero;
				uint rc = Win32API.NetServerGetInfo
					( serverName, 101, ref serverInfoPtr );
				if ( rc != 0 )
				{
					Win32API.SERVER_INFO_101 si =
						(Win32API.SERVER_INFO_101)Marshal.PtrToStructure
						(serverInfoPtr, typeof(Win32API.SERVER_INFO_101));
					result = (ServerType) si.dwType;

					Win32API.NetApiBufferFree(serverInfoPtr);
					serverInfoPtr = IntPtr.Zero;		
				}
				return result;
			}
		}
		private class ServerEnumerator : IEnumerator
		{
#region Instance Variables
			protected IntPtr serverInfoPtr;
			protected int currentItem;
			protected uint itemCount;
			protected string currentServerName;
			protected static int SERVER_INFO_101_SIZE;
#endregion

			public object Current
			{
				get { return currentServerName; }
			}
			public bool MoveNext()
			{
				bool result = false;

				if ( ++currentItem < itemCount )
				{
					int newOffset = serverInfoPtr.ToInt32() +
						SERVER_INFO_101_SIZE * currentItem;
					Win32API.SERVER_INFO_101 si =
						(Win32API.SERVER_INFO_101)Marshal.PtrToStructure
						(new IntPtr(newOffset), typeof(Win32API.SERVER_INFO_101));
					currentServerName =
						Marshal.PtrToStringAuto(si.lpszServerName);
					result = true;
				}
				return result;
			}
			public void Reset()
			{
				currentItem = -1;
				currentServerName = null;
			}
			static ServerEnumerator()
			{
				SERVER_INFO_101_SIZE =
					Marshal.SizeOf(new Win32API.SERVER_INFO_101());
			}
			protected internal ServerEnumerator(ServerType serverType)
				: this(serverType, null) {}
			protected internal ServerEnumerator
				(ServerType serverType, string domainName)
			{
				uint level = 101, prefmaxlen = 0xFFFFFFFF, entriesread = 0, totalentries = 0; 

				Reset();
				serverInfoPtr = IntPtr.Zero;

				uint nRes = Win32API.NetServerEnum(
					IntPtr.Zero,		// Server Name: Reserved; must be NULL. 
					level,				// Return server names, types, and associated software. The bufptr parameter points to an array of SERVER_INFO_101 structures.
					ref serverInfoPtr,	// Pointer to the buffer that receives the data.
					prefmaxlen,			// Specifies the preferred maximum length of returned data, in bytes.
					ref entriesread,	// count of elements actually enumerated.
					ref totalentries,	// total number of visible servers and workstations on the network
					(uint) serverType,	// value that filters the server entries to return from the enumeration
					null,				// Pointer to a constant string that specifies the name of the domain for which a list of servers is to be returned.
					IntPtr.Zero);		// Reserved; must be set to zero. 

				itemCount = entriesread;
			}
			~ServerEnumerator()
			{
				if ( ! serverInfoPtr.Equals( IntPtr.Zero ) )
				{
					Win32API.NetApiBufferFree(serverInfoPtr);
					serverInfoPtr = IntPtr.Zero;		
				}
			}
		}


	}
}
