using System;
using System.IO;

using log4net;
using log4net.Repository.Hierarchy;

namespace Cybertivity.TunaFish
{
	/// <summary>
	/// A generic log4net configuration class that can be dropped into any
	/// project to auto-configure a namespace-level ILogger.
	/// 
	/// For this class to work as intended, the class must exist in the same
	/// namespace as the library's default namespace.  Any classes that use
	/// log4net logging should contain a static constructor that accesses a
	/// member of this class (If nothing else avails itself, use the
	/// Configure() method or check the IsConfigured property.
	/// </summary>
	internal class LibLog : ILog
	{
		private static readonly string _assm =
			System.Reflection.Assembly.GetExecutingAssembly().Location;
		private static readonly string _assmDir =
			System.IO.Path.GetDirectoryName(_assm);
		private static readonly string _assmName =
			System.IO.Path.GetFileName(_assm);

		private static string _libLoggerName =
			System.Reflection.MethodInfo.GetCurrentMethod
			().DeclaringType.Namespace;
		private static bool _configured = false;

		private static log4net.spi.Level _fileCutoff = log4net.spi.Level.ERROR;

		/// <summary>
		/// The library-level logger used to configure the default
		/// options for the library's default namespace.
		/// </summary>
		private static Logger _libLog = (Logger)
			log4net.LogManager.GetLogger(_libLoggerName);

		/// <summary>
		/// log-level file watchers to watch for our "trigger" files.
		/// we don't have trigger files for ERROR and FATAL because they're
		/// always logged.
		/// </summary>
		private static System.IO.FileSystemWatcher _debug = null;
		private static System.IO.FileSystemWatcher _info = null;
		private static System.IO.FileSystemWatcher _warn = null;

		private static object _lock = new object();

		static LibLog()
		{
			if (!System.IO.File.Exists(_assm))
				return;

			_libLog.Level = _fileCutoff;

			SetLogLevel();
			Configure();
			ResetFSWatchers();
		}

		private LibLog() {} // Prevent instancing of this class

		private static void ResetFSWatchers()
		{
			lock(_lock)
			{
				try
				{
					//Set up the filewatchers
					if (_debug != null)
						_debug.Dispose();
					_debug = new FileSystemWatcher(_assmDir, _assmName + ".debug");
					_debug.NotifyFilter =
						NotifyFilters.CreationTime
						| NotifyFilters.FileName
						| NotifyFilters.LastWrite;
					_debug.EnableRaisingEvents = true;
					AttachFSHandlers(_debug);

					if (_info != null)
						_info.Dispose();
					_info = new FileSystemWatcher(_assmDir, _assmName + ".info");
					_info.NotifyFilter =
						NotifyFilters.CreationTime
						| NotifyFilters.FileName
						| NotifyFilters.LastWrite;
					_info.EnableRaisingEvents = true;
					AttachFSHandlers(_info);

					if (_warn != null)
						_warn.Dispose();
					_warn = new FileSystemWatcher(_assmDir, _assmName + ".warn");
					_warn.NotifyFilter =
						NotifyFilters.CreationTime
						| NotifyFilters.FileName
						| NotifyFilters.LastWrite;
					_warn.EnableRaisingEvents = true;
					AttachFSHandlers(_warn);
				}
				catch {}
			}
		}

		private static void AttachFSHandlers(FileSystemWatcher fs)
		{
			lock(_lock)
			{
				if (fs == null)
					return;

				fs.Changed += new FileSystemEventHandler(LogTriggerChanged);
				fs.Created += new FileSystemEventHandler(LogTriggerChanged);
				fs.Deleted += new FileSystemEventHandler(LogTriggerChanged);
				fs.Renamed += new RenamedEventHandler(LogTriggerRenamed);
				fs.Error += new ErrorEventHandler(LogTriggerError);
			}
		}

		public static void Configure()
		{
			lock(_lock)
			{
				if (_configured)
					return;

				ReConfigure();

				_configured = true;
			}
		}

		private static void ReConfigure()
		{
			lock(_lock)
			{
				/* *********************************************************** *
				 * Configure default logging for the namespace that this
				 * class belongs to (_libLoggerName)
				 * *********************************************************** */

				try
				{
					//Try to launch the basic configurator
					if (!log4net.LogManager.GetLoggerRepository().Configured)
						log4net.Config.BasicConfigurator.Configure();
				}
				catch {}

				log4net.Layout.PatternLayout pattern =
					new log4net.Layout.PatternLayout
					(_libLoggerName + ".FilePattern");
				pattern.ConversionPattern =
					"[%d] [%t] [%-5p] [%c] [%x]%n%m%n%n";
				pattern.Header =
					"[ -------- Start Log -------- ]\r\n";
				pattern.Footer =
					"[ --------  End Log  -------- ]\r\n\r\n";

				if (_libLog.Level.Value < _fileCutoff.Value)
				{
					// If the file appender isn't present, attach it
					if (_libLog.GetAppender(_libLoggerName + ".file") == null)
					{
						log4net.Appender.RollingFileAppender file =
							new log4net.Appender.RollingFileAppender();
						file.ImmediateFlush = true;
						file.AppendToFile = true;
						file.StaticLogFileName = false;
						file.File = @".\Logs\" + _assmName + @".logs\";
						file.DatePattern = @"yyyyMMdd.\l\o\g";
						file.RollingStyle =
							log4net.Appender.RollingFileAppender.RollingMode.Composite;
						file.MaxSizeRollBackups = 10;
						file.MaximumFileSize = "1MB";
						file.Layout = pattern;
						file.Name = _libLoggerName + ".file";

						_libLog.AddAppender(file);

						//When creating/adding/modifying appenders
						//programattically, we have to activate the appender
						//options after they're all set and the appender has
						//been add to a logger
						file.ActivateOptions();
					}
				}
				else
				{
					// Remove the file appender if it exists
					if (_libLog.GetAppender(_libLoggerName + ".file") != null)
						_libLog.RemoveAppender(_libLoggerName + ".file");
				}
			}
		}

		public static string LibraryLoggerName
		{
			get
			{
				lock(_lock)
				{
					return _libLoggerName;
				}
			}
		}

		public static bool IsConfigured
		{
			get
			{
				lock(_lock)
				{
					return _configured;
				}
			}
		}

		public static log4net.spi.Level FileCutoffLevel
		{
			get
			{
				lock(_lock)
				{
					return _fileCutoff;
				}
			}
			set
			{
				lock(_lock)
				{
					if (value == null)
						throw new NullReferenceException();

					_fileCutoff = value;
					ReConfigure();
				}
			}
		}
		private static void SetLogLevel()
		{
			lock(_lock)
			{
				log4net.spi.Level newLevel;
				newLevel = _fileCutoff;

				if (System.IO.File.Exists(_assmDir + @"\" + _assmName + ".warn"))
					newLevel = log4net.spi.Level.WARN;
				if (System.IO.File.Exists(_assmDir + @"\" + _assmName + ".info"))
					newLevel = log4net.spi.Level.INFO;
				if (System.IO.File.Exists(_assmDir + @"\" + _assmName + ".debug"))
					newLevel = log4net.spi.Level.DEBUG;

				if (newLevel != _libLog.Level)
				{
					_libLog.Level = newLevel;
				}
			}
		}
		
		private static void LogTriggerChanged(object sender, FileSystemEventArgs e)
		{
			lock(_lock)
			{
				SetLogLevel();
				ReConfigure();
			}
		}

		private static void LogTriggerRenamed(object sender, RenamedEventArgs e)
		{
			lock(_lock)
			{
				SetLogLevel();
				ReConfigure();
			}
		}

		private static void LogTriggerError(object sender, ErrorEventArgs e)
		{
			lock(_lock)
			{
				ReConfigure();
				ResetFSWatchers();
			}
		}


#region ILog Interface Properties
		public static bool IsDebugEnabled
		{
			get
			{
				lock(_lock)
				{
					return _libLog.IsDebugEnabled;
				}
			}
		}
		bool ILog.IsDebugEnabled
		{
			get
			{
				lock(_lock)
				{
					return IsDebugEnabled;
				}
			}
		}
		public static bool IsInfoEnabled
		{
			get
			{
				lock(_lock)
				{
					return _libLog.IsInfoEnabled;
				}
			}
		}
		bool ILog.IsInfoEnabled
		{
			get
			{
				lock(_lock)
				{
					return IsInfoEnabled;
				}
			}
		}
		public static bool IsWarnEnabled
		{
			get
			{
				lock(_lock)
				{
					return _libLog.IsWarnEnabled;
				}
			}
		}
		bool ILog.IsWarnEnabled
		{
			get
			{
				lock(_lock)
				{
					return IsWarnEnabled;
				}
			}
		}
		public static bool IsErrorEnabled
		{
			get
			{
				lock(_lock)
				{
					return _libLog.IsErrorEnabled;
				}
			}
		}
		bool ILog.IsErrorEnabled
		{
			get
			{
				lock(_lock)
				{
					return IsErrorEnabled;
				}
			}
		}
		public static bool IsFatalEnabled
		{
			get
			{
				lock(_lock)
				{
					return _libLog.IsFatalEnabled;
				}
			}
		}
		bool ILog.IsFatalEnabled
		{
			get
			{
				lock(_lock)
				{
					return IsFatalEnabled;
				}
			}
		}
#endregion

#region ILog Interface Methods
		public static void Debug(object message)
		{
			lock(_lock)
			{
				_libLog.Debug(message);
			}
		}
		void ILog.Debug(object message)
		{
			lock(_lock)
			{
				_libLog.Debug(message);
			}
		}
		public static void Debug(object message, Exception t)
		{
			lock(_lock)
			{
				_libLog.Debug(message, t);
			}
		}
		void ILog.Debug(object message, Exception t)
		{
			lock(_lock)
			{
				_libLog.Debug(message, t);
			}
		}

		public static void Info(object message)
		{
			lock(_lock)
			{
				_libLog.Info(message);
			}
		}
		void ILog.Info(object message)
		{
			lock(_lock)
			{
				_libLog.Info(message);
			}
		}
		public static void Info(object message, Exception t)
		{
			lock(_lock)
			{
				_libLog.Info(message, t);
			}
		}
		void ILog.Info(object message, Exception t)
		{
			lock(_lock)
			{
				_libLog.Info(message, t);
			}
		}

		public static void Warn(object message)
		{
			lock(_lock)
			{
				_libLog.Warn(message);
			}
		}
		void ILog.Warn(object message)
		{
			lock(_lock)
			{
				_libLog.Warn(message);
			}
		}
		public static void Warn(object message, Exception t)
		{
			lock(_lock)
			{
				_libLog.Warn(message, t);
			}
		}
		void ILog.Warn(object message, Exception t)
		{
			lock(_lock)
			{
				_libLog.Warn(message, t);
			}
		}

		public static void Error(object message)
		{
			lock(_lock)
			{
				_libLog.Error(message);
			}
		}
		void ILog.Error(object message)
		{
			lock(_lock)
			{
				_libLog.Error(message);
			}
		}
		public static void Error(object message, Exception t)
		{
			lock(_lock)
			{
				_libLog.Error(message, t);
			}
		}
		void ILog.Error(object message, Exception t)
		{
			lock(_lock)
			{
				_libLog.Error(message, t);
			}
		}

		public static void Fatal(object message)
		{
			lock(_lock)
			{
				_libLog.Fatal(message);
			}
		}
		void ILog.Fatal(object message)
		{
			lock(_lock)
			{
				_libLog.Fatal(message);
			}
		}
		public static void Fatal(object message, Exception t)
		{
			lock(_lock)
			{
				_libLog.Fatal(message, t);
			}
		}
		void ILog.Fatal(object message, Exception t)
		{
			lock(_lock)
			{
				_libLog.Fatal(message, t);
			}
		}
#endregion
	}
}
