using System;
using System.Collections.Specialized;
using System.IO;
using System.Xml;

namespace Cybertivity.CacheLib
{
	/// <summary>
	/// Watches the config file for changes
	/// </summary>
	public class ConfigFileWatcher : FileSystemWatcher
	{
		#region Members
		private static ConfigFileWatcher _instance = null;
		#endregion Members

		#region Singleton
		private ConfigFileWatcher() : base()
		{
			//unused
		}

		private ConfigFileWatcher(FileInfo info): base(info.DirectoryName) {
			try{
				string path = info.DirectoryName;
				string file = info.Name;

				FileSystemWatcher watcher = new FileSystemWatcher(path);
				watcher.Filter = file;
				watcher.NotifyFilter = NotifyFilters.LastWrite;


				// Add event handlers.
				//watcher.Changed += new FileSystemEventHandler(OnChanged);
				//watcher.Created += new FileSystemEventHandler(OnChanged);
				//watcher.Deleted += new FileSystemEventHandler(OnChanged);
				//watcher.Renamed += new RenamedEventHandler(OnRenamed);

				watcher.EnableRaisingEvents = true;

			}catch (Exception ex){
				throw new System.Configuration.ConfigurationErrorsException( 
					"Unable to initialize FileSystemWatcher for configuration file", 
					ex);
			}

		}

		/// <summary>
		/// Returns a new instance of this class.  Enforces the Singleton pattern.
		/// </summary>
		/// <returns></returns>
		public static ConfigFileWatcher GetInstance() {
			if(_instance==null){
				// parse the file path and name
				FileInfo info = new FileInfo(
					AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);

				_instance = new ConfigFileWatcher(info);
			}
			return _instance;
		}

		#endregion Singleton

		#region Methods

		/// <summary>
		/// Loads a section of the app.config file
		/// </summary>
		/// <param name="tagName"></param>
		/// <returns></returns>
		public  NameValueCollection LoadConfig(string tagName){
			XmlDocument doc = new XmlDocument();
			doc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
			XmlNodeList nodes  = doc.GetElementsByTagName(tagName);
			if (nodes.Count > 0) {
				return LoadXML(nodes[0]);
			}else{
				return new NameValueCollection(0);
			}
		}

		private static  NameValueCollection LoadXML(XmlNode section){
			NameValueCollection mData = new NameValueCollection();
			XmlElement root  = (XmlElement)section;
			foreach(XmlNode node in root.ChildNodes){
				if(node.Name=="add" && node.Attributes.Count==2){
					if(node.Attributes[0].Name=="key" && node.Attributes[1].Name == "value"){
						mData.Add(node.Attributes[0].Value, node.Attributes[1].Value);
					}
				}
			}
			return mData;
		}
		#endregion Methods
	}
}
