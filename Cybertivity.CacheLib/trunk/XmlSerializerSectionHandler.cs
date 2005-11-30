using System;
using System.Configuration;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;


namespace Cybertivity.CacheLib.Utilities {

    /// <summary>
    /// This class reads and processes an XML section of a configuration file.
    /// </summary>
	public class XmlSerializerSectionHandler : IConfigurationSectionHandler {
        /// <summary>
        /// Identifies the specified section of the configuration file and returns an object representing it.
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="configContext"></param>
        /// <param name="section"></param>
        /// <returns></returns>
		public object Create(
				object parent,
				object configContext ,
				System.Xml.XmlNode section) {

			XPathNavigator nav = section.CreateNavigator ();
			string typename = ( string ) nav.Evaluate ("string(@type)");
			Type t = Type.GetType ( typename );
			XmlSerializer ser = new XmlSerializer (t);
			return ser.Deserialize ( new XmlNodeReader (section));
		}
	}
}