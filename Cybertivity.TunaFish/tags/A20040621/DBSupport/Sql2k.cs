using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;

using Microsoft.Win32;

using Cybertivity.Data.Management.Sql2k;

namespace Cybertivity.DAL.Generator.DBSupport
{
	/// <summary>
	/// A utility class with routines for working with a SQL Server 2000
	/// server and/or database
	/// </summary>
	internal class Sql2k
	{
		private const int MAX_KNOWN_SERVERS = 10;
		private const int MAX_KNOWN_SERVER_DAYS = 30;
		
		internal struct KnownServer : IComparer
		{
			public string Name;
			public string LoginName;
			public DateTime WhenFound;

			public KnownServer(string Name, string LoginName, DateTime WhenFound)
			{
				this.Name = Name;
				this.LoginName = LoginName;
				this.WhenFound = WhenFound;
			}

			public void ResetTime()
			{
				this.WhenFound = DateTime.Now;
			}

			public override string ToString()
			{
				return this.Name;
			}
			public override int GetHashCode()
			{
				return this.Name.GetHashCode();
			}

			public int Compare(object ks1, object ks2)
			{
				if (((KnownServer)ks1).WhenFound < ((KnownServer)ks2).WhenFound)
					return 1;
				else if (((KnownServer)ks1).WhenFound > ((KnownServer)ks2).WhenFound)
					return -1;
				else
					return 0;
			}
		}

		private const string _Sql2kSubKey = @"Sql2k";

		public static string[] EnumerateServers()
		{
			return Sql2kManager.EnumerateServers();
		}

		public static KnownServer[] ReadKnownServers(string SubKey)
		{
			const string settingSubKey = @"KnownServers";

			string sql2kKey =
				SubKey + (SubKey.EndsWith(@"\")
				? _Sql2kSubKey
				: @"\" + _Sql2kSubKey);

			// Attempt to open the key
			RegistryKey hSql2kKey =
				Registry.CurrentUser.CreateSubKey
					(sql2kKey + (sql2kKey.EndsWith(@"\")
					? settingSubKey
					: @"\" + settingSubKey));

			
			ArrayList servers = new ArrayList();

			//int index = 0;

			string[] subKeyNames = hSql2kKey.GetSubKeyNames();

			foreach (string valName in subKeyNames)
			{
				//try
				//{
					RegistryKey knSvrKey = Registry.CurrentUser.CreateSubKey
						(sql2kKey + @"\" + settingSubKey + @"\" + valName);

					Object keyLoginName = knSvrKey.GetValue("LoginName");
					Object keyWhenFound = knSvrKey.GetValue("WhenFound");
					if(keyLoginName!=null && keyLoginName!=null){
						servers.Add(
							new KnownServer(valName,
								keyLoginName.ToString(),
								DateTime.Parse(keyWhenFound.ToString())
							)
						);
					}
				//}
				//catch {}
			}

			KnownServer[] knownServers = new KnownServer[servers.Count];
			for(int j=0; j<servers.Count; j++){
				knownServers[j] = (KnownServer) servers[j];
			}

			if (knownServers != null)
				return knownServers;
			else
				return new KnownServer[0];
		}
		public static void WriteKnownServers(string SubKey, KnownServer[] KnownServers)
		{
			const string settingSubKey = @"KnownServers";

			string sql2kKey =
				SubKey + (SubKey.EndsWith(@"\")
				? _Sql2kSubKey
				: @"\" + _Sql2kSubKey);
			// Attempt to open the key
			RegistryKey hSql2kKey =
				Registry.CurrentUser.CreateSubKey
					(sql2kKey + (sql2kKey.EndsWith(@"\")
					? settingSubKey
					: @"\" + settingSubKey));

			foreach (string value in hSql2kKey.GetSubKeyNames())
			{
					hSql2kKey.DeleteSubKey(value, false);
			}

			ArrayList svrList = new ArrayList(KnownServers);
			svrList.Sort(new KnownServer("", null, DateTime.Now));
			if (svrList.Count > MAX_KNOWN_SERVERS)
			{
				svrList.RemoveRange
					(MAX_KNOWN_SERVERS, svrList.Count - MAX_KNOWN_SERVERS);
			}

			foreach (KnownServer value in svrList)
			{
				try
				{
					RegistryKey knSvrKey = Registry.CurrentUser.CreateSubKey
						(sql2kKey + @"\" + settingSubKey + @"\" + value.Name);

					if (value.WhenFound.AddDays(MAX_KNOWN_SERVER_DAYS) >= DateTime.Now)
					{
						knSvrKey.SetValue("WhenFound", value.WhenFound.ToString());
						knSvrKey.SetValue("LoginName", (value.LoginName == null ? "" : value.LoginName));
						//hSql2kKey.SetValue(value.Name, value.WhenFound.ToString());
					}
				}
				catch {}
			}
		}


		public static string ReadLastServerUsed(string SubKey)
		{
			const string settingValueKey = @"LastServerUsed";

			string sql2kKey =
				SubKey + (SubKey.EndsWith(@"\")
				? _Sql2kSubKey
				: @"\" + _Sql2kSubKey);

			// Attempt to open the key
			RegistryKey hSql2kKey =
				Registry.CurrentUser.CreateSubKey(sql2kKey);

			// Get the value, if it exists
			if (hSql2kKey.GetValue(settingValueKey) != null)
				return (string)hSql2kKey.GetValue(settingValueKey);
			else
				return null;
		}
		public static void WriteLastServerUsed(string SubKey, string ServerName)
		{
			const string settingValueKey = @"LastServerUsed";

			string sql2kKey =
				SubKey + (SubKey.EndsWith(@"\")
				? _Sql2kSubKey
				: @"\" + _Sql2kSubKey);

			// Attempt to open the key
			RegistryKey hSql2kKey =
				Registry.CurrentUser.CreateSubKey(sql2kKey);

			// Set the value
			hSql2kKey.SetValue(settingValueKey, ServerName);
		}

	}
}
