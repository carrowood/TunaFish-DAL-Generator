using System;

namespace Cybertivity.Remote.InterfaceLib
{
	/// <summary>
	/// Summary description for CacheServerException.
	/// </summary>
	public class RemoteServerException : System.Exception
	{
		public RemoteServerException(string errMessage)  : base(errMessage)
		{
		}
	}
}
