using System;

namespace Cybertivity.CacheLib
{
	/// <summary>
	/// 
	/// </summary>
	public class CacheLibException : System.Exception
	{
		/// <summary>
		/// An exception thrown by the CacheLib.  It usually is created when
		/// the cachelib catches an exception.
		/// </summary>
		/// <param name="errMessage"></param>
		public CacheLibException(string errMessage)  : base(errMessage)
		{

		}
	}
}
