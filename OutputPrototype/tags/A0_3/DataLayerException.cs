using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Teletrack.Common.DataLayer
{ 
	public class DataLayerException : Exception {

		#region Constructors
		public DataLayerException() 
		{
		}

		public DataLayerException(String message) 
			:base(message)
		{
		}

		public DataLayerException(String message, Exception innerException) 
			:base(message, innerException)
		{
		}

		protected DataLayerException(SerializationInfo info, StreamingContext context) 
			:base(info, context)
		{
		}

		#endregion Constructors

	}//end class 

}//end namespace 

