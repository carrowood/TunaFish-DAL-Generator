using System;
using System.IO;

namespace Cybertivity.TunaFish.Utility {
	/// <summary>
	/// Misc String Utils
	/// </summary>
	public class StringUtils {
		/// <summary>
		/// Given a string, the first character will be made upper case
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string firstCharToUpperCase(string s) {
			if(s==null) return s;
			return s.ToUpper().Substring(0,1) + s.Substring(1,s.Length-1);
		}

		/// <summary>
		/// Given a string, the first character will be made lower case
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string firstCharToLowerCase(string s) {
			if(s==null) return s;
			return s.ToLower().Substring(0,1) + s.Substring(1,s.Length-1);
		}


		/// <summary>
		/// ONLY for 1 char strings!!!
		/// </summary>
		/// <param name="s"></param>
		/// <param name="strToRemove"></param>
		/// <returns></returns>
		public static string removeStringAndCapNextChar(string s, string strToRemove) {
			if(s==null) return s;
			string returnString = s;
			if(s.IndexOf(strToRemove)== -1) {
				return s;
			}
			string [] myArray = s.Split(Convert.ToChar(strToRemove));
			if(myArray.Length > 0) {
				returnString = "";
				string tempString = "";
				for(int i = 0; i< myArray.Length; i++) {
					tempString = myArray[i];
					returnString += firstCharToUpperCase(tempString);
				}
			}
			return returnString;
		}

		/// <summary>
		/// Removes quotes from the front and end of the given string.
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string removeQuotes(string s){
			return removeSurroundingString(s, "\"");
		}

		/// <summary>
		/// Removes single quotes from the front and end of the given string.
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string removeSingleQuotes(string s){
			return removeSurroundingString(s, "\'");
		}

		/// <summary>
		/// Removes square brackets from the front and end of the given string.
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string removeSquareBrackets(string s){
			string temp = removeSurroundingString(s, "[");
			return removeSurroundingString(temp, "]");
		}

		/// <summary>
		/// Removes parens from the front and end of the given string.
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string removeParens(string s){
			string temp = removeSurroundingString(s, "(");
			return removeSurroundingString(temp, ")");
		}

		/// <summary>
		/// Removes angle brackets from the front and end of the given string.
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string removeAngleBrackets(string s){
			string temp = removeSurroundingString(s, "<");
			return removeSurroundingString(temp, ">");
		}

		/// <summary>
		/// Removes curly brackets from the front and end of the given string.
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string removeCurlyBrackets(string s){
			string temp = removeSurroundingString(s, "{");
			return removeSurroundingString(temp, "}");
		}

		/// <summary>
		/// This trims the given string from the front and end of a string.  Its was
		/// written as a helper function to "removeQuotes" and "removeSquareBrackets"
		/// but I figured it may be useful in its own right so I made it public.
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <param name="strToRemove"></param>
		/// <returns></returns>
		public static string removeSurroundingString(string s, string strToRemove){
			if(s==null) return s;
			if(s.StartsWith(strToRemove)){
				s = s.Substring(strToRemove.Length,s.Length);
			}
			if(s.EndsWith(strToRemove)){
				s = s.Substring(0,s.Length-strToRemove.Length);
			}
			return s;
		}	
	}
}

