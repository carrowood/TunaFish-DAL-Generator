using System;
using System.IO;

namespace Cybertivity.TunaFish.Utility {
	/// <summary>
	/// 
	/// </summary>
	public class FileUtils {
		public static bool dirExists(string dirPathAndName) {
			DirectoryInfo dir = new DirectoryInfo(dirPathAndName);
			return dir.Exists;
		}
	}
}
