using System;

namespace Cybertivity.CacheLib
{
	/// <summary>
	/// Only objects that implement this interface may be cached using the cache manager.
	/// </summary>
	public interface ICachedObject
	{

		/// <summary>
		/// Returns the name of the class;  i.e. a Merchant class would return "merchant" (case insensitive)
		/// </summary>
		/// <returns></returns>
		string GetCacheObjectType();

		/// <summary>
		/// Returns a key to reference the cached item.  This MUST be unique for all objects of this type;
		/// For example, a Customer class might return the CustomerID here.
		/// </summary>
		/// <returns></returns>
		object GetCacheKey();

	}
}
