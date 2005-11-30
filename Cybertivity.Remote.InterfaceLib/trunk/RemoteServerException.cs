using System;

namespace Cybertivity.Remote.InterfaceLib
{
	/// <summary>
    /// RemoteServerException.
	/// </summary>
	public class RemoteServerException : System.Exception
	{
        /// <summary>
        /// RemoteServerException Constructor
        /// </summary>
        /// <param name="errMessage">Any exception message to include.</param>
		public RemoteServerException(string errMessage)  : base(errMessage)
		{
		}
	}
}
