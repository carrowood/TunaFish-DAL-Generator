using System;
using System.IO;

namespace Cybertivity.DAL.Generator.Common {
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
		public static string FirstCharToUpperCase(string s) {
			if(s==null || s.Trim().Length<1 ) return s;
			return s.ToUpper().Substring(0,1) + s.Substring(1,s.Length-1);
		}

		/// <summary>
		/// Given a string, the first character will be made lower case
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string FirstCharToLowerCase(string s) {
			if(s==null || s.Trim().Length<1 ) return s;
			return s.ToLower().Substring(0,1) + s.Substring(1,s.Length-1);
		}


		/// <summary>
		/// ONLY for 1 char strings!!!
		/// </summary>
		/// <param name="s"></param>
		/// <param name="strToRemove"></param>
		/// <returns></returns>
		public static string RemoveStringAndCapNextChar(string s, string strToRemove) {
			if(s==null || s.Length<1 ) return s;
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
					returnString += FirstCharToUpperCase(tempString);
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
			return RemoveSurroundingString(s, "\"");
		}

		/// <summary>
		/// Removes single quotes from the front and end of the given string.
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string removeSingleQuotes(string s){
			return RemoveSurroundingString(s, "\'");
		}

		/// <summary>
		/// Removes square brackets from the front and end of the given string.
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string RemoveSquareBrackets(string s){
			string temp = RemoveSurroundingString(s, "[");
			return RemoveSurroundingString(temp, "]");
		}

		/// <summary>
		/// Removes parens from the front and end of the given string.
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string RemoveParens(string s){
			string temp = RemoveSurroundingString(s, "(");
			return RemoveSurroundingString(temp, ")");
		}

		/// <summary>
		/// Removes angle brackets from the front and end of the given string.
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string RemoveAngleBrackets(string s){
			string temp = RemoveSurroundingString(s, "<");
			return RemoveSurroundingString(temp, ">");
		}

		/// <summary>
		/// Removes curly brackets from the front and end of the given string.
		/// If s is null, null is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string RemoveCurlyBrackets(string s){
			string temp = RemoveSurroundingString(s, "{");
			return RemoveSurroundingString(temp, "}");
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
		public static string RemoveSurroundingString(string s, string strToRemove){
			if(s==null || s.Length<1 ) return s;
			s = RemoveLeadingString(s,strToRemove);
			s = RemoveTrailingString(s,strToRemove);
			return s;
		}	

		public static string RemoveLeadingString(string s, string strToRemove){
			if(s==null || s.Length<1 ) return s;
			if(s.StartsWith(strToRemove)){
				s = s.Substring(strToRemove.Length,s.Length);
			}
			return s;
		}	
		
		/// <summary>
		/// Removes a trailing section of a string
		/// </summary>
		/// <param name="s">The original string that we want modified</param>
		/// <param name="strToRemove">The part we want to remove from the end</param>
		/// <returns>The original string without the trailing string</returns>
		public static string RemoveTrailingString(string s, string strToRemove){
			if(s==null || s.Length<1 ) return s;
			if(s.EndsWith(strToRemove)){
				s = s.Substring(0,s.Length-strToRemove.Length);
			}
			return s;
		}	

		/// <summary>
		/// Takes a string representing a database table name nd makes it title case.
		/// Some symbols will be removed (square brackets, periods, etc)
		/// </summary>
		/// <param name="s">The table name</param>
		/// <returns>The table name in title case</returns>
		public static string DBTableNameToTitleCase(String s){
			s = StringUtils.RemoveSquareBrackets(s);
			if (s==null || s==string.Empty ) return s;
			string newS = s.Trim();
			newS = StringUtils.RemoveStringAndCapNextChar(newS,"_");			
			newS = StringUtils.RemoveStringAndCapNextChar(newS,".");			
			newS = StringUtils.RemoveStringAndCapNextChar(newS," ");			
			newS = StringUtils.RemoveStringAndCapNextChar(newS,"-");

			//remove brackets i.e. - [table name]
			newS = RemoveSurroundingString(newS,"[");
			newS = RemoveSurroundingString(newS,"]");

			return StringUtils.FirstCharToUpperCase(newS);
		}

		public static string DBTableNameToCamelCase(String s){
			return StringUtils.FirstCharToLowerCase(DBTableNameToTitleCase(s));
		}
	}
}

