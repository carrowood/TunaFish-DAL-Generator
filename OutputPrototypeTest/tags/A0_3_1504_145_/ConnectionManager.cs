using System;

namespace Teletrack.Common.DataLayer.Test
{
	/// <summary>
	/// Manages the connection string so if it's changed it is 
	/// only changed in one location.
	/// </summary>
	public class ConnectionManager
	{

		private static string _connString = "xxx";

		/// <summary>
		/// Returns the connection string
		/// </summary>
		/// <returns></returns>
		public static string GetConnectionString()
		{
			return _connString;
		}
	}
}
