using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Win32;

using Cybertivity;
using Cybertivity.Data;
using Cybertivity.Data.Management.Common;
using Cybertivity.Data.Management.Sql2k;
using Cybertivity.DAL.Generator.DBSupport;
using Cybertivity.DAL.Generator.Common;
using Cybertivity.DAL.Generator.Project;
using Cybertivity.DAL.Generator.CodeGen;

namespace Cybertivity.DAL.Generator {
	/// <summary>
	/// 
	/// </summary>
	public class TunaFishForm : System.Windows.Forms.Form {

		#region " Member Variables "
		static internal System.Diagnostics.FileVersionInfo _appVersionInfo =
			System.Diagnostics.FileVersionInfo.GetVersionInfo
			(System.Reflection.Assembly.GetExecutingAssembly().Location);
		private Settings _settings = null;

		static private string _appTitle =
			_appVersionInfo.ProductName.Trim();
		static private string _appVersion =
			_appVersionInfo.FileMajorPart.ToString() +
			"." + _appVersionInfo.FileMinorPart.ToString();
		static private string _appKey =
			@"Software\Cybertivity\" + _appTitle;
		static private string _appVersionKey =
			@"Software\Cybertivity\" + _appTitle + @"\(" + _appVersion + @")";

		private bool _bSettingsDirty = false;
		private string _currentDBServer = string.Empty;
		private string _currentDBName = string.Empty;

		private ArrayList _knownServers = new ArrayList();
		private System.Windows.Forms.ToolTip ttTunaFishForm;
		private System.Windows.Forms.TabControl tbctlServerTypes;
		private System.Windows.Forms.TabPage tabSql2k;
		private System.Windows.Forms.Panel pnlSql2kLoginOptions;
		private System.Windows.Forms.TextBox txtSql2kPassword;
		private System.Windows.Forms.Label lblSql2kPassword;
		private System.Windows.Forms.Label lblSql2kLoginName;
		private System.Windows.Forms.TextBox txtSql2kLoginName;
		private System.Windows.Forms.RadioButton rbSql2kSqlLogin;
		private System.Windows.Forms.RadioButton rbSql2kTrustedConnection;
		private System.Windows.Forms.Button btnSql2kEnumerateServers;
		private System.Windows.Forms.ComboBox cmbSql2kServer;
		private System.Windows.Forms.Label lblSql2kDatabase;
		private System.Windows.Forms.ComboBox cmbSql2kDatabase;
		private System.Windows.Forms.RadioButton rbSql2kTables;
		private System.Windows.Forms.RadioButton rbSql2kViews;
		private System.Windows.Forms.RadioButton rbSql2kTablesAndViews;
		private System.Windows.Forms.Panel pnlSql2kTablesViews;
		private System.Windows.Forms.Panel pnlDatabaseOptions;
		private System.Windows.Forms.TabPage tabDatabaseOptions;
		private System.Windows.Forms.TabPage tabCodeOptions;
		private System.Windows.Forms.Panel pnlCodeOptions;
		private System.Windows.Forms.Panel pnlDatabaseOptionsLeft;
		private System.Windows.Forms.Panel pnlDatabaseOptionsRight;
		private System.Windows.Forms.MenuItem mnuGridBaseOn;
		private System.Windows.Forms.MenuItem mnuGridUserOn;
		private System.Windows.Forms.MenuItem mnuGridCollectionOn;
		private System.Windows.Forms.MenuItem mnuGridCollectionOff;
		private System.Windows.Forms.MenuItem mnuGridSelectAll;
		private System.Windows.Forms.MenuItem mnuGridLine2;
		private System.Windows.Forms.MenuItem mnuGridLine1;
		private System.Windows.Forms.ContextMenu mnuGrid;
		private System.Windows.Forms.TabControl tbctlMain;
		private System.Windows.Forms.StatusBar sbMain;
		private System.Windows.Forms.Panel pnlMain;
		private System.Windows.Forms.TabPage tabOutput;
		private System.Windows.Forms.Button btnChooseDirectory;
		private System.Windows.Forms.Label lblOutputDirectory;
		private System.Windows.Forms.Button btnGenerateCode;
		private System.ComponentModel.IContainer components;
		private System.Windows.Forms.Label lblNamespace;
		private System.Windows.Forms.TextBox txtNamespace;
		private System.Windows.Forms.Panel pnlOutput;
		private System.Windows.Forms.CheckBox chkIgnoreSQL2KReplicationObjects;
		private System.Windows.Forms.TextBox txtOutputDirectory;
		private PersistWindowState m_windowState;
		private System.Windows.Forms.Panel pnlOutputControls;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.TextBox txtOutputResults;

		//these exist so we do not have to create a string everytime we reference
		//a column; 
		private const string COLUMN_FIELDNAME_USER			= "User";
		private const string COLUMN_FIELDNAME_BASE			= "Base";
		private const string COLUMN_FIELDNAME_COLLECTION	= "Collection";
		private const string COLUMN_FIELDNAME_TABLE			= "Table Name";
		private const string COLUMN_FIELDNAME_CLASS			= "ClassName";
		private const string COLUMN_FIELDNAME_SQL2K_LOCK_HINT_SELECT = "Select Locking Hint";
		private const string COLUMN_FIELDNAME_SQL2K_LOCK_HINT_INSERT = "Insert Locking Hint";
		private const string COLUMN_FIELDNAME_SQL2K_LOCK_HINT_UPDATE = "Update Locking Hint";
		private const string COLUMN_FIELDNAME_SQL2K_LOCK_HINT_DELETE = "Delete Locking Hint";
		private const string COLUMN_FIELDNAME_TABLETYPE  = "TableType";
		private const int COLUMN_INDEX_USER					= 3;
		private const int COLUMN_INDEX_BASE					= 2;
		private const int COLUMN_INDEX_COLLECTION			= 4;
		private const int COLUMN_INDEX_TABLE				= 0;
		private const int COLUMN_INDEX_CLASS				= 1;
		private const int COLUMN_INDEX_SQL2K_LOCK_HINT_SELECT = 5;
		private const int COLUMN_INDEX_SQL2K_LOCK_HINT_INSERT = 6;
		private const int COLUMN_INDEX_SQL2K_LOCK_HINT_UPDATE = 7;
		private const int COLUMN_INDEX_SQL2K_LOCK_HINT_DELETE = 8;
		private System.Windows.Forms.DataGrid _grid;
		private DataTable _dataTable = null;
		private DataView _dataView = null; 
		private DataGridTableStyle _tableStyle = null;
		private const string TABLE_NAME = "Tables";
		private System.Windows.Forms.CheckBox chkAllBases;
		private System.Windows.Forms.CheckBox chkAllExtended;
		private System.Windows.Forms.CheckBox chkAllCollections;
		private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
		private System.Windows.Forms.GroupBox grpSQLOptions;
		private System.Windows.Forms.CheckBox chkSQLDate;
		private System.Windows.Forms.CheckBox chkSQLTime;
		private System.Windows.Forms.TextBox txtSQLNameExample;
		private System.Windows.Forms.Label lblSQLNameExample;
		private System.Windows.Forms.Label lblSQLNameExampleValue;
		private System.Windows.Forms.CheckBox chkSQLCustomText;
		private System.Windows.Forms.Panel pnlDatabaseGeneral;
		private System.Windows.Forms.MainMenu mainMenu1;
		private System.Windows.Forms.MenuItem menuItem4;
		private System.Windows.Forms.MenuItem mnuFile;
		private System.Windows.Forms.MenuItem mnuFileOpen;
		private System.Windows.Forms.MenuItem mnuFileSave;
		private System.Windows.Forms.MenuItem mnuFileExit;
		private System.Windows.Forms.MenuItem mnuFileSaveAs;
		private System.Windows.Forms.MenuItem mnuFileClose;
		private System.Windows.Forms.MenuItem mnuHelp;
		private System.Windows.Forms.MenuItem mnuHelpAbout;
		private System.Windows.Forms.SaveFileDialog saveFileDialog1;
		private System.Windows.Forms.OpenFileDialog openFileDialog1;
		private System.Windows.Forms.Button btnSQL2kLockingHints;
        private GroupBox grpTargetFramework;
        private RadioButton radioFramework2_0;
        private RadioButton radioFramework1_1;
	
		private enum DBType : byte {
			SQL2K = 0
		}
		private DBType _dbType = DBType.SQL2K;

		#endregion

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main() {
			Application.Run(new TunaFishForm());
		}

		public TunaFishForm() {
			InitializeComponent();
			PersistFormState();

			this.cmbSql2kDatabase.Tag = false;
			this.txtSql2kLoginName.TextChanged += new EventHandler(this.Sql2kConnectionInfoChanged);
			this.txtSql2kPassword.TextChanged += new EventHandler(this.Sql2kConnectionInfoChanged);
			this.cmbSql2kServer.TextChanged += new EventHandler(this.Sql2kConnectionInfoChanged);
			this.cmbSql2kDatabase.DropDown += new EventHandler(this.Sql2kDatabaseDropDown);
			this.cmbSql2kDatabase.SelectionChangeCommitted += new System.EventHandler(this.cmbSql2kDatabase_SelectionChangeCommitted);

			this.txtSql2kLoginName.GotFocus += new EventHandler(this.TextBoxGotFocus);
			this.txtSql2kLoginName.MouseDown += new MouseEventHandler(this.TextBoxMouseDown);
			this.txtSql2kPassword.GotFocus += new EventHandler(this.TextBoxGotFocus);
			this.txtSql2kPassword.MouseDown += new MouseEventHandler(this.TextBoxMouseDown);

			this.rbSql2kTrustedConnection.CheckedChanged += new EventHandler(this.SqlLoginAuthenticationChanged);

			this.Text = _appTitle + " (v " + _appVersion + ") [New]";
            UpdateSQLExampleName();

			_dataTable = CreateDataTable();

			this.ReadAppSettings();

			if (this.cmbSql2kServer.Text.Length == 0)
				this.cmbSql2kServer.Text = "(local)";			

			//if (_dataTable.Rows.Count == 0)	SetGridMenus(false);

		}

		#region PersistFormState
		public void PersistFormState() {
			m_windowState = new PersistWindowState();
			m_windowState.Parent = this;
			m_windowState.RegistryPath = _appVersionKey; // set registry path in HKEY_CURRENT_USER
			m_windowState.LoadStateEvent += new PersistWindowState.WindowStateDelegate(LoadState);
			m_windowState.SaveStateEvent += new PersistWindowState.WindowStateDelegate(SaveState);
		}

		private void LoadState(object sender, RegistryKey key) {
			// get additional state information from registry
			txtOutputDirectory.Text = (string)key.GetValue("txtOutputDirectory", @"C:\");
			txtNamespace.Text = (string)key.GetValue("txtNamespace", "MyCompany.ORMLib");
			txtSql2kLoginName.Text = (string)key.GetValue("txtSql2kLoginName", "sa");
			chkIgnoreSQL2KReplicationObjects.Checked  = Convert.ToBoolean((string)key.GetValue("chkIgnoreSQL2KReplicationObjects", "true"));
		}

		private void SaveState(object sender, RegistryKey key) {
			// save additional state information to registry
			key.SetValue("txtOutputDirectory", txtOutputDirectory.Text);
			key.SetValue("txtNamespace", txtNamespace.Text);
			key.SetValue("txtSql2kLoginName", txtSql2kLoginName.Text);
			key.SetValue("chkIgnoreSQL2KReplicationObjects", chkIgnoreSQL2KReplicationObjects.Checked);
		}

		#endregion PersistFormState

		protected override void Dispose( bool disposing ) {
			if( disposing ) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		private void ReadAppSettings() {
			//Application General Settings

			//Sql2k Specific Settings
			string lastServer = Sql2k.ReadLastServerUsed(_appKey);
			_knownServers = new ArrayList(Sql2k.ReadKnownServers(_appKey));
			foreach (Sql2k.KnownServer kSvr in _knownServers) {
				if ((kSvr.Name != null) &&
					(kSvr.Name.Trim().Length > 0)) {
					this.cmbSql2kServer.Items.Add(kSvr.Name);
				}
			}
			if (this.cmbSql2kServer.SelectedIndex < 0)
				this.cmbSql2kServer.Text = lastServer;
		}
		private void WriteAppSettings() {
			//Application General Settings
			//### look at region PersistFormState ###

			//Sql2k Specific Settings
			Sql2k.KnownServer[] ksa = new Sql2k.KnownServer[_knownServers.Count];
			_knownServers.ToArray(typeof(Sql2k.KnownServer)).CopyTo(ksa, 0);
			Sql2k.WriteKnownServers(_appKey, ksa);
			Sql2k.WriteLastServerUsed(_appKey, this.cmbSql2kServer.Text);
		}


		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            this.ttTunaFishForm = new System.Windows.Forms.ToolTip(this.components);
            this.btnSQL2kLockingHints = new System.Windows.Forms.Button();
            this.mnuGrid = new System.Windows.Forms.ContextMenu();
            this.mnuGridBaseOn = new System.Windows.Forms.MenuItem();
            this.mnuGridUserOn = new System.Windows.Forms.MenuItem();
            this.mnuGridLine1 = new System.Windows.Forms.MenuItem();
            this.mnuGridCollectionOn = new System.Windows.Forms.MenuItem();
            this.mnuGridCollectionOff = new System.Windows.Forms.MenuItem();
            this.mnuGridLine2 = new System.Windows.Forms.MenuItem();
            this.mnuGridSelectAll = new System.Windows.Forms.MenuItem();
            this.tbctlServerTypes = new System.Windows.Forms.TabControl();
            this.tabSql2k = new System.Windows.Forms.TabPage();
            this.chkIgnoreSQL2KReplicationObjects = new System.Windows.Forms.CheckBox();
            this.pnlSql2kTablesViews = new System.Windows.Forms.Panel();
            this.rbSql2kTablesAndViews = new System.Windows.Forms.RadioButton();
            this.rbSql2kViews = new System.Windows.Forms.RadioButton();
            this.rbSql2kTables = new System.Windows.Forms.RadioButton();
            this.pnlSql2kLoginOptions = new System.Windows.Forms.Panel();
            this.txtSql2kPassword = new System.Windows.Forms.TextBox();
            this.lblSql2kPassword = new System.Windows.Forms.Label();
            this.lblSql2kLoginName = new System.Windows.Forms.Label();
            this.txtSql2kLoginName = new System.Windows.Forms.TextBox();
            this.rbSql2kSqlLogin = new System.Windows.Forms.RadioButton();
            this.rbSql2kTrustedConnection = new System.Windows.Forms.RadioButton();
            this.btnSql2kEnumerateServers = new System.Windows.Forms.Button();
            this.cmbSql2kServer = new System.Windows.Forms.ComboBox();
            this.lblSql2kDatabase = new System.Windows.Forms.Label();
            this.cmbSql2kDatabase = new System.Windows.Forms.ComboBox();
            this.chkAllCollections = new System.Windows.Forms.CheckBox();
            this.chkAllExtended = new System.Windows.Forms.CheckBox();
            this.chkAllBases = new System.Windows.Forms.CheckBox();
            this.pnlDatabaseOptionsLeft = new System.Windows.Forms.Panel();
            this.pnlDatabaseGeneral = new System.Windows.Forms.Panel();
            this.pnlDatabaseOptionsRight = new System.Windows.Forms.Panel();
            this._grid = new System.Windows.Forms.DataGrid();
            this.pnlDatabaseOptions = new System.Windows.Forms.Panel();
            this.tbctlMain = new System.Windows.Forms.TabControl();
            this.tabDatabaseOptions = new System.Windows.Forms.TabPage();
            this.tabCodeOptions = new System.Windows.Forms.TabPage();
            this.pnlCodeOptions = new System.Windows.Forms.Panel();
            this.grpTargetFramework = new System.Windows.Forms.GroupBox();
            this.radioFramework2_0 = new System.Windows.Forms.RadioButton();
            this.radioFramework1_1 = new System.Windows.Forms.RadioButton();
            this.grpSQLOptions = new System.Windows.Forms.GroupBox();
            this.lblSQLNameExampleValue = new System.Windows.Forms.Label();
            this.lblSQLNameExample = new System.Windows.Forms.Label();
            this.txtSQLNameExample = new System.Windows.Forms.TextBox();
            this.chkSQLCustomText = new System.Windows.Forms.CheckBox();
            this.chkSQLTime = new System.Windows.Forms.CheckBox();
            this.chkSQLDate = new System.Windows.Forms.CheckBox();
            this.txtNamespace = new System.Windows.Forms.TextBox();
            this.lblNamespace = new System.Windows.Forms.Label();
            this.tabOutput = new System.Windows.Forms.TabPage();
            this.pnlOutput = new System.Windows.Forms.Panel();
            this.txtOutputResults = new System.Windows.Forms.TextBox();
            this.pnlOutputControls = new System.Windows.Forms.Panel();
            this.btnGenerateCode = new System.Windows.Forms.Button();
            this.lblOutputDirectory = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnChooseDirectory = new System.Windows.Forms.Button();
            this.txtOutputDirectory = new System.Windows.Forms.TextBox();
            this.sbMain = new System.Windows.Forms.StatusBar();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.mainMenu1 = new System.Windows.Forms.MainMenu(this.components);
            this.mnuFile = new System.Windows.Forms.MenuItem();
            this.mnuFileOpen = new System.Windows.Forms.MenuItem();
            this.mnuFileSave = new System.Windows.Forms.MenuItem();
            this.mnuFileSaveAs = new System.Windows.Forms.MenuItem();
            this.mnuFileClose = new System.Windows.Forms.MenuItem();
            this.menuItem4 = new System.Windows.Forms.MenuItem();
            this.mnuFileExit = new System.Windows.Forms.MenuItem();
            this.mnuHelp = new System.Windows.Forms.MenuItem();
            this.mnuHelpAbout = new System.Windows.Forms.MenuItem();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.tbctlServerTypes.SuspendLayout();
            this.tabSql2k.SuspendLayout();
            this.pnlSql2kTablesViews.SuspendLayout();
            this.pnlSql2kLoginOptions.SuspendLayout();
            this.pnlDatabaseOptionsLeft.SuspendLayout();
            this.pnlDatabaseGeneral.SuspendLayout();
            this.pnlDatabaseOptionsRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.pnlDatabaseOptions.SuspendLayout();
            this.tbctlMain.SuspendLayout();
            this.tabDatabaseOptions.SuspendLayout();
            this.tabCodeOptions.SuspendLayout();
            this.pnlCodeOptions.SuspendLayout();
            this.grpTargetFramework.SuspendLayout();
            this.grpSQLOptions.SuspendLayout();
            this.tabOutput.SuspendLayout();
            this.pnlOutput.SuspendLayout();
            this.pnlOutputControls.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSQL2kLockingHints
            // 
            this.btnSQL2kLockingHints.Location = new System.Drawing.Point(8, 208);
            this.btnSQL2kLockingHints.Name = "btnSQL2kLockingHints";
            this.btnSQL2kLockingHints.Size = new System.Drawing.Size(120, 23);
            this.btnSQL2kLockingHints.TabIndex = 10;
            this.btnSQL2kLockingHints.Text = "Copy Locking Hints";
            this.ttTunaFishForm.SetToolTip(this.btnSQL2kLockingHints, "This will set the locking hints for all tables the same as the first table in the" +
                    " grid.");
            this.btnSQL2kLockingHints.Click += new System.EventHandler(this.btnSQL2kLockingHints_Click);
            // 
            // mnuGrid
            // 
            this.mnuGrid.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mnuGridBaseOn,
            this.mnuGridUserOn,
            this.mnuGridLine1,
            this.mnuGridCollectionOn,
            this.mnuGridCollectionOff,
            this.mnuGridLine2,
            this.mnuGridSelectAll});
            // 
            // mnuGridBaseOn
            // 
            this.mnuGridBaseOn.Index = 0;
            this.mnuGridBaseOn.Text = "Set Base Classes On";
            // 
            // mnuGridUserOn
            // 
            this.mnuGridUserOn.Index = 1;
            this.mnuGridUserOn.Text = "Set User Classes On";
            // 
            // mnuGridLine1
            // 
            this.mnuGridLine1.Index = 2;
            this.mnuGridLine1.Text = "-";
            // 
            // mnuGridCollectionOn
            // 
            this.mnuGridCollectionOn.Index = 3;
            this.mnuGridCollectionOn.Text = "Set Collections On";
            // 
            // mnuGridCollectionOff
            // 
            this.mnuGridCollectionOff.Index = 4;
            this.mnuGridCollectionOff.Text = "Set Collections Off";
            // 
            // mnuGridLine2
            // 
            this.mnuGridLine2.Index = 5;
            this.mnuGridLine2.Text = "-";
            // 
            // mnuGridSelectAll
            // 
            this.mnuGridSelectAll.Index = 6;
            this.mnuGridSelectAll.Text = "Select &All Rows";
            // 
            // tbctlServerTypes
            // 
            this.tbctlServerTypes.Controls.Add(this.tabSql2k);
            this.tbctlServerTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbctlServerTypes.Location = new System.Drawing.Point(4, 4);
            this.tbctlServerTypes.Name = "tbctlServerTypes";
            this.tbctlServerTypes.SelectedIndex = 0;
            this.tbctlServerTypes.Size = new System.Drawing.Size(224, 365);
            this.tbctlServerTypes.TabIndex = 1;
            // 
            // tabSql2k
            // 
            this.tabSql2k.Controls.Add(this.btnSQL2kLockingHints);
            this.tabSql2k.Controls.Add(this.chkIgnoreSQL2KReplicationObjects);
            this.tabSql2k.Controls.Add(this.pnlSql2kTablesViews);
            this.tabSql2k.Controls.Add(this.pnlSql2kLoginOptions);
            this.tabSql2k.Controls.Add(this.btnSql2kEnumerateServers);
            this.tabSql2k.Controls.Add(this.cmbSql2kServer);
            this.tabSql2k.Controls.Add(this.lblSql2kDatabase);
            this.tabSql2k.Controls.Add(this.cmbSql2kDatabase);
            this.tabSql2k.Location = new System.Drawing.Point(4, 22);
            this.tabSql2k.Name = "tabSql2k";
            this.tabSql2k.Size = new System.Drawing.Size(216, 339);
            this.tabSql2k.TabIndex = 0;
            this.tabSql2k.Text = "SQL Server 2000/2005";
            this.tabSql2k.UseVisualStyleBackColor = true;
            // 
            // chkIgnoreSQL2KReplicationObjects
            // 
            this.chkIgnoreSQL2KReplicationObjects.Checked = true;
            this.chkIgnoreSQL2KReplicationObjects.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIgnoreSQL2KReplicationObjects.Location = new System.Drawing.Point(8, 180);
            this.chkIgnoreSQL2KReplicationObjects.Name = "chkIgnoreSQL2KReplicationObjects";
            this.chkIgnoreSQL2KReplicationObjects.Size = new System.Drawing.Size(168, 24);
            this.chkIgnoreSQL2KReplicationObjects.TabIndex = 9;
            this.chkIgnoreSQL2KReplicationObjects.Text = "Ignore Replication Objects";
            this.chkIgnoreSQL2KReplicationObjects.CheckedChanged += new System.EventHandler(this.chkIgnoreSQL2KReplicationObjects_CheckedChanged);
            // 
            // pnlSql2kTablesViews
            // 
            this.pnlSql2kTablesViews.Controls.Add(this.rbSql2kTablesAndViews);
            this.pnlSql2kTablesViews.Controls.Add(this.rbSql2kViews);
            this.pnlSql2kTablesViews.Controls.Add(this.rbSql2kTables);
            this.pnlSql2kTablesViews.Location = new System.Drawing.Point(0, 156);
            this.pnlSql2kTablesViews.Name = "pnlSql2kTablesViews";
            this.pnlSql2kTablesViews.Size = new System.Drawing.Size(216, 20);
            this.pnlSql2kTablesViews.TabIndex = 8;
            // 
            // rbSql2kTablesAndViews
            // 
            this.rbSql2kTablesAndViews.Location = new System.Drawing.Point(160, 0);
            this.rbSql2kTablesAndViews.Name = "rbSql2kTablesAndViews";
            this.rbSql2kTablesAndViews.Size = new System.Drawing.Size(56, 20);
            this.rbSql2kTablesAndViews.TabIndex = 2;
            this.rbSql2kTablesAndViews.Text = "Both";
            this.rbSql2kTablesAndViews.CheckedChanged += new System.EventHandler(this.Sql2kTablesViews_CheckedChanged);
            // 
            // rbSql2kViews
            // 
            this.rbSql2kViews.Location = new System.Drawing.Point(68, 0);
            this.rbSql2kViews.Name = "rbSql2kViews";
            this.rbSql2kViews.Size = new System.Drawing.Size(56, 20);
            this.rbSql2kViews.TabIndex = 1;
            this.rbSql2kViews.Text = "Views";
            this.rbSql2kViews.CheckedChanged += new System.EventHandler(this.Sql2kTablesViews_CheckedChanged);
            // 
            // rbSql2kTables
            // 
            this.rbSql2kTables.Checked = true;
            this.rbSql2kTables.Location = new System.Drawing.Point(8, 0);
            this.rbSql2kTables.Name = "rbSql2kTables";
            this.rbSql2kTables.Size = new System.Drawing.Size(56, 20);
            this.rbSql2kTables.TabIndex = 0;
            this.rbSql2kTables.TabStop = true;
            this.rbSql2kTables.Text = "Tables";
            this.rbSql2kTables.CheckedChanged += new System.EventHandler(this.Sql2kTablesViews_CheckedChanged);
            // 
            // pnlSql2kLoginOptions
            // 
            this.pnlSql2kLoginOptions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSql2kLoginOptions.Controls.Add(this.txtSql2kPassword);
            this.pnlSql2kLoginOptions.Controls.Add(this.lblSql2kPassword);
            this.pnlSql2kLoginOptions.Controls.Add(this.lblSql2kLoginName);
            this.pnlSql2kLoginOptions.Controls.Add(this.txtSql2kLoginName);
            this.pnlSql2kLoginOptions.Controls.Add(this.rbSql2kSqlLogin);
            this.pnlSql2kLoginOptions.Controls.Add(this.rbSql2kTrustedConnection);
            this.pnlSql2kLoginOptions.Location = new System.Drawing.Point(0, 32);
            this.pnlSql2kLoginOptions.Name = "pnlSql2kLoginOptions";
            this.pnlSql2kLoginOptions.Size = new System.Drawing.Size(216, 88);
            this.pnlSql2kLoginOptions.TabIndex = 2;
            // 
            // txtSql2kPassword
            // 
            this.txtSql2kPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSql2kPassword.Enabled = false;
            this.txtSql2kPassword.Location = new System.Drawing.Point(100, 68);
            this.txtSql2kPassword.Name = "txtSql2kPassword";
            this.txtSql2kPassword.PasswordChar = '*';
            this.txtSql2kPassword.Size = new System.Drawing.Size(112, 20);
            this.txtSql2kPassword.TabIndex = 5;
            this.txtSql2kPassword.WordWrap = false;
            // 
            // lblSql2kPassword
            // 
            this.lblSql2kPassword.Location = new System.Drawing.Point(16, 68);
            this.lblSql2kPassword.Name = "lblSql2kPassword";
            this.lblSql2kPassword.Size = new System.Drawing.Size(84, 20);
            this.lblSql2kPassword.TabIndex = 4;
            this.lblSql2kPassword.Text = "Password:";
            this.lblSql2kPassword.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSql2kLoginName
            // 
            this.lblSql2kLoginName.Location = new System.Drawing.Point(16, 48);
            this.lblSql2kLoginName.Name = "lblSql2kLoginName";
            this.lblSql2kLoginName.Size = new System.Drawing.Size(84, 20);
            this.lblSql2kLoginName.TabIndex = 3;
            this.lblSql2kLoginName.Text = "Login Name:";
            this.lblSql2kLoginName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtSql2kLoginName
            // 
            this.txtSql2kLoginName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSql2kLoginName.Enabled = false;
            this.txtSql2kLoginName.Location = new System.Drawing.Point(100, 48);
            this.txtSql2kLoginName.Name = "txtSql2kLoginName";
            this.txtSql2kLoginName.Size = new System.Drawing.Size(112, 20);
            this.txtSql2kLoginName.TabIndex = 2;
            this.txtSql2kLoginName.WordWrap = false;
            // 
            // rbSql2kSqlLogin
            // 
            this.rbSql2kSqlLogin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.rbSql2kSqlLogin.Location = new System.Drawing.Point(8, 28);
            this.rbSql2kSqlLogin.Name = "rbSql2kSqlLogin";
            this.rbSql2kSqlLogin.Size = new System.Drawing.Size(204, 20);
            this.rbSql2kSqlLogin.TabIndex = 1;
            this.rbSql2kSqlLogin.Text = "Use SQL Server authentication";
            // 
            // rbSql2kTrustedConnection
            // 
            this.rbSql2kTrustedConnection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.rbSql2kTrustedConnection.Checked = true;
            this.rbSql2kTrustedConnection.Location = new System.Drawing.Point(8, 4);
            this.rbSql2kTrustedConnection.Name = "rbSql2kTrustedConnection";
            this.rbSql2kTrustedConnection.Size = new System.Drawing.Size(204, 20);
            this.rbSql2kTrustedConnection.TabIndex = 0;
            this.rbSql2kTrustedConnection.TabStop = true;
            this.rbSql2kTrustedConnection.Text = "Use Windows authentication";
            // 
            // btnSql2kEnumerateServers
            // 
            this.btnSql2kEnumerateServers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSql2kEnumerateServers.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSql2kEnumerateServers.Location = new System.Drawing.Point(188, 4);
            this.btnSql2kEnumerateServers.Name = "btnSql2kEnumerateServers";
            this.btnSql2kEnumerateServers.Size = new System.Drawing.Size(24, 21);
            this.btnSql2kEnumerateServers.TabIndex = 1;
            this.btnSql2kEnumerateServers.Text = "...";
            this.btnSql2kEnumerateServers.Click += new System.EventHandler(this.btnSql2kEnumerateServers_Click);
            // 
            // cmbSql2kServer
            // 
            this.cmbSql2kServer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbSql2kServer.Location = new System.Drawing.Point(4, 4);
            this.cmbSql2kServer.Name = "cmbSql2kServer";
            this.cmbSql2kServer.Size = new System.Drawing.Size(180, 21);
            this.cmbSql2kServer.Sorted = true;
            this.cmbSql2kServer.TabIndex = 0;
            this.cmbSql2kServer.SelectedIndexChanged += new System.EventHandler(this.cmbSql2kServer_SelectedIndexChanged);
            // 
            // lblSql2kDatabase
            // 
            this.lblSql2kDatabase.Location = new System.Drawing.Point(4, 128);
            this.lblSql2kDatabase.Name = "lblSql2kDatabase";
            this.lblSql2kDatabase.Size = new System.Drawing.Size(56, 20);
            this.lblSql2kDatabase.TabIndex = 6;
            this.lblSql2kDatabase.Text = "Database:";
            this.lblSql2kDatabase.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbSql2kDatabase
            // 
            this.cmbSql2kDatabase.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbSql2kDatabase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSql2kDatabase.Location = new System.Drawing.Point(60, 128);
            this.cmbSql2kDatabase.Name = "cmbSql2kDatabase";
            this.cmbSql2kDatabase.Size = new System.Drawing.Size(152, 21);
            this.cmbSql2kDatabase.Sorted = true;
            this.cmbSql2kDatabase.TabIndex = 7;
            // 
            // chkAllCollections
            // 
            this.chkAllCollections.Enabled = false;
            this.chkAllCollections.Location = new System.Drawing.Point(8, 56);
            this.chkAllCollections.Name = "chkAllCollections";
            this.chkAllCollections.Size = new System.Drawing.Size(192, 24);
            this.chkAllCollections.TabIndex = 12;
            this.chkAllCollections.Text = "Select all Collection classes";
            this.chkAllCollections.CheckedChanged += new System.EventHandler(this.chkAllCollections_CheckedChanged);
            // 
            // chkAllExtended
            // 
            this.chkAllExtended.Enabled = false;
            this.chkAllExtended.Location = new System.Drawing.Point(8, 32);
            this.chkAllExtended.Name = "chkAllExtended";
            this.chkAllExtended.Size = new System.Drawing.Size(192, 24);
            this.chkAllExtended.TabIndex = 11;
            this.chkAllExtended.Text = "Select all User classes";
            this.chkAllExtended.CheckedChanged += new System.EventHandler(this.chkAllExtended_CheckedChanged);
            // 
            // chkAllBases
            // 
            this.chkAllBases.Checked = true;
            this.chkAllBases.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAllBases.Enabled = false;
            this.chkAllBases.Location = new System.Drawing.Point(8, 8);
            this.chkAllBases.Name = "chkAllBases";
            this.chkAllBases.Size = new System.Drawing.Size(152, 24);
            this.chkAllBases.TabIndex = 10;
            this.chkAllBases.Text = "Select all Base classes";
            this.chkAllBases.CheckedChanged += new System.EventHandler(this.chkAllBases_CheckedChanged);
            // 
            // pnlDatabaseOptionsLeft
            // 
            this.pnlDatabaseOptionsLeft.Controls.Add(this.pnlDatabaseGeneral);
            this.pnlDatabaseOptionsLeft.Controls.Add(this.tbctlServerTypes);
            this.pnlDatabaseOptionsLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlDatabaseOptionsLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlDatabaseOptionsLeft.Name = "pnlDatabaseOptionsLeft";
            this.pnlDatabaseOptionsLeft.Padding = new System.Windows.Forms.Padding(4, 4, 0, 4);
            this.pnlDatabaseOptionsLeft.Size = new System.Drawing.Size(228, 373);
            this.pnlDatabaseOptionsLeft.TabIndex = 2;
            // 
            // pnlDatabaseGeneral
            // 
            this.pnlDatabaseGeneral.Controls.Add(this.chkAllCollections);
            this.pnlDatabaseGeneral.Controls.Add(this.chkAllExtended);
            this.pnlDatabaseGeneral.Controls.Add(this.chkAllBases);
            this.pnlDatabaseGeneral.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDatabaseGeneral.Location = new System.Drawing.Point(4, 289);
            this.pnlDatabaseGeneral.Name = "pnlDatabaseGeneral";
            this.pnlDatabaseGeneral.Size = new System.Drawing.Size(224, 80);
            this.pnlDatabaseGeneral.TabIndex = 2;
            // 
            // pnlDatabaseOptionsRight
            // 
            this.pnlDatabaseOptionsRight.Controls.Add(this._grid);
            this.pnlDatabaseOptionsRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDatabaseOptionsRight.Location = new System.Drawing.Point(228, 0);
            this.pnlDatabaseOptionsRight.Name = "pnlDatabaseOptionsRight";
            this.pnlDatabaseOptionsRight.Padding = new System.Windows.Forms.Padding(4);
            this.pnlDatabaseOptionsRight.Size = new System.Drawing.Size(388, 373);
            this.pnlDatabaseOptionsRight.TabIndex = 3;
            // 
            // _grid
            // 
            this._grid.CaptionVisible = false;
            this._grid.DataMember = "";
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.HeaderForeColor = System.Drawing.SystemColors.ControlText;
            this._grid.Location = new System.Drawing.Point(4, 4);
            this._grid.Name = "_grid";
            this._grid.RowHeadersVisible = false;
            this._grid.Size = new System.Drawing.Size(380, 365);
            this._grid.TabIndex = 0;
            // 
            // pnlDatabaseOptions
            // 
            this.pnlDatabaseOptions.Controls.Add(this.pnlDatabaseOptionsRight);
            this.pnlDatabaseOptions.Controls.Add(this.pnlDatabaseOptionsLeft);
            this.pnlDatabaseOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDatabaseOptions.Location = new System.Drawing.Point(0, 0);
            this.pnlDatabaseOptions.Name = "pnlDatabaseOptions";
            this.pnlDatabaseOptions.Size = new System.Drawing.Size(616, 373);
            this.pnlDatabaseOptions.TabIndex = 4;
            // 
            // tbctlMain
            // 
            this.tbctlMain.Controls.Add(this.tabDatabaseOptions);
            this.tbctlMain.Controls.Add(this.tabCodeOptions);
            this.tbctlMain.Controls.Add(this.tabOutput);
            this.tbctlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbctlMain.ItemSize = new System.Drawing.Size(58, 25);
            this.tbctlMain.Location = new System.Drawing.Point(0, 0);
            this.tbctlMain.Name = "tbctlMain";
            this.tbctlMain.SelectedIndex = 0;
            this.tbctlMain.Size = new System.Drawing.Size(624, 406);
            this.tbctlMain.TabIndex = 5;
            // 
            // tabDatabaseOptions
            // 
            this.tabDatabaseOptions.Controls.Add(this.pnlDatabaseOptions);
            this.tabDatabaseOptions.Location = new System.Drawing.Point(4, 29);
            this.tabDatabaseOptions.Name = "tabDatabaseOptions";
            this.tabDatabaseOptions.Size = new System.Drawing.Size(616, 373);
            this.tabDatabaseOptions.TabIndex = 0;
            this.tabDatabaseOptions.Text = "Database";
            // 
            // tabCodeOptions
            // 
            this.tabCodeOptions.Controls.Add(this.pnlCodeOptions);
            this.tabCodeOptions.Location = new System.Drawing.Point(4, 29);
            this.tabCodeOptions.Name = "tabCodeOptions";
            this.tabCodeOptions.Size = new System.Drawing.Size(616, 373);
            this.tabCodeOptions.TabIndex = 1;
            this.tabCodeOptions.Text = "Coding Options";
            // 
            // pnlCodeOptions
            // 
            this.pnlCodeOptions.Controls.Add(this.grpTargetFramework);
            this.pnlCodeOptions.Controls.Add(this.grpSQLOptions);
            this.pnlCodeOptions.Controls.Add(this.txtNamespace);
            this.pnlCodeOptions.Controls.Add(this.lblNamespace);
            this.pnlCodeOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCodeOptions.Location = new System.Drawing.Point(0, 0);
            this.pnlCodeOptions.Name = "pnlCodeOptions";
            this.pnlCodeOptions.Size = new System.Drawing.Size(616, 373);
            this.pnlCodeOptions.TabIndex = 0;
            // 
            // grpTargetFramework
            // 
            this.grpTargetFramework.Controls.Add(this.radioFramework2_0);
            this.grpTargetFramework.Controls.Add(this.radioFramework1_1);
            this.grpTargetFramework.Location = new System.Drawing.Point(16, 158);
            this.grpTargetFramework.Name = "grpTargetFramework";
            this.grpTargetFramework.Size = new System.Drawing.Size(584, 52);
            this.grpTargetFramework.TabIndex = 6;
            this.grpTargetFramework.TabStop = false;
            this.grpTargetFramework.Text = "Target Framework";
            // 
            // radioFramework2_0
            // 
            this.radioFramework2_0.AutoSize = true;
            this.radioFramework2_0.Checked = true;
            this.radioFramework2_0.Location = new System.Drawing.Point(72, 20);
            this.radioFramework2_0.Name = "radioFramework2_0";
            this.radioFramework2_0.Size = new System.Drawing.Size(40, 17);
            this.radioFramework2_0.TabIndex = 1;
            this.radioFramework2_0.TabStop = true;
            this.radioFramework2_0.Text = "2.0";
            this.radioFramework2_0.UseVisualStyleBackColor = true;
            // 
            // radioFramework1_1
            // 
            this.radioFramework1_1.AutoSize = true;
            this.radioFramework1_1.Location = new System.Drawing.Point(24, 20);
            this.radioFramework1_1.Name = "radioFramework1_1";
            this.radioFramework1_1.Size = new System.Drawing.Size(40, 17);
            this.radioFramework1_1.TabIndex = 0;
            this.radioFramework1_1.Text = "1.1";
            this.radioFramework1_1.UseVisualStyleBackColor = true;
            // 
            // grpSQLOptions
            // 
            this.grpSQLOptions.Controls.Add(this.lblSQLNameExampleValue);
            this.grpSQLOptions.Controls.Add(this.lblSQLNameExample);
            this.grpSQLOptions.Controls.Add(this.txtSQLNameExample);
            this.grpSQLOptions.Controls.Add(this.chkSQLCustomText);
            this.grpSQLOptions.Controls.Add(this.chkSQLTime);
            this.grpSQLOptions.Controls.Add(this.chkSQLDate);
            this.grpSQLOptions.Location = new System.Drawing.Point(16, 56);
            this.grpSQLOptions.Name = "grpSQLOptions";
            this.grpSQLOptions.Size = new System.Drawing.Size(584, 96);
            this.grpSQLOptions.TabIndex = 2;
            this.grpSQLOptions.TabStop = false;
            this.grpSQLOptions.Text = "Stored Procedure Names";
            // 
            // lblSQLNameExampleValue
            // 
            this.lblSQLNameExampleValue.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblSQLNameExampleValue.Location = new System.Drawing.Point(120, 72);
            this.lblSQLNameExampleValue.Name = "lblSQLNameExampleValue";
            this.lblSQLNameExampleValue.Size = new System.Drawing.Size(384, 16);
            this.lblSQLNameExampleValue.TabIndex = 5;
            this.lblSQLNameExampleValue.Text = "dl_20040131_GetByPrimaryKey";
            // 
            // lblSQLNameExample
            // 
            this.lblSQLNameExample.Location = new System.Drawing.Point(24, 72);
            this.lblSQLNameExample.Name = "lblSQLNameExample";
            this.lblSQLNameExample.Size = new System.Drawing.Size(88, 16);
            this.lblSQLNameExample.TabIndex = 4;
            this.lblSQLNameExample.Text = "Example Name:";
            // 
            // txtSQLNameExample
            // 
            this.txtSQLNameExample.Enabled = false;
            this.txtSQLNameExample.Location = new System.Drawing.Point(192, 40);
            this.txtSQLNameExample.MaxLength = 20;
            this.txtSQLNameExample.Name = "txtSQLNameExample";
            this.txtSQLNameExample.Size = new System.Drawing.Size(216, 20);
            this.txtSQLNameExample.TabIndex = 3;
            this.txtSQLNameExample.TextChanged += new System.EventHandler(this.txtSQLNameExample_TextChanged);
            // 
            // chkSQLCustomText
            // 
            this.chkSQLCustomText.Location = new System.Drawing.Point(24, 40);
            this.chkSQLCustomText.Name = "chkSQLCustomText";
            this.chkSQLCustomText.Size = new System.Drawing.Size(176, 24);
            this.chkSQLCustomText.TabIndex = 2;
            this.chkSQLCustomText.Text = "Include Custom Text in Name";
            this.chkSQLCustomText.CheckedChanged += new System.EventHandler(this.chkSQLCustomText_CheckedChanged);
            // 
            // chkSQLTime
            // 
            this.chkSQLTime.Location = new System.Drawing.Point(192, 16);
            this.chkSQLTime.Name = "chkSQLTime";
            this.chkSQLTime.Size = new System.Drawing.Size(160, 24);
            this.chkSQLTime.TabIndex = 1;
            this.chkSQLTime.Text = "Include Time in Name";
            this.chkSQLTime.CheckedChanged += new System.EventHandler(this.chkSQLTime_CheckedChanged);
            // 
            // chkSQLDate
            // 
            this.chkSQLDate.Checked = true;
            this.chkSQLDate.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSQLDate.Location = new System.Drawing.Point(24, 16);
            this.chkSQLDate.Name = "chkSQLDate";
            this.chkSQLDate.Size = new System.Drawing.Size(136, 24);
            this.chkSQLDate.TabIndex = 0;
            this.chkSQLDate.Text = "Include Date in Name";
            this.chkSQLDate.CheckedChanged += new System.EventHandler(this.chkSQLDate_CheckedChanged);
            // 
            // txtNamespace
            // 
            this.txtNamespace.Location = new System.Drawing.Point(96, 17);
            this.txtNamespace.Name = "txtNamespace";
            this.txtNamespace.Size = new System.Drawing.Size(168, 20);
            this.txtNamespace.TabIndex = 1;
            this.txtNamespace.Text = "MyCompany.ORMLib";
            // 
            // lblNamespace
            // 
            this.lblNamespace.Location = new System.Drawing.Point(16, 16);
            this.lblNamespace.Name = "lblNamespace";
            this.lblNamespace.Size = new System.Drawing.Size(72, 23);
            this.lblNamespace.TabIndex = 0;
            this.lblNamespace.Text = "Namespace:";
            this.lblNamespace.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tabOutput
            // 
            this.tabOutput.Controls.Add(this.pnlOutput);
            this.tabOutput.Location = new System.Drawing.Point(4, 29);
            this.tabOutput.Name = "tabOutput";
            this.tabOutput.Size = new System.Drawing.Size(616, 373);
            this.tabOutput.TabIndex = 3;
            this.tabOutput.Text = "Output";
            // 
            // pnlOutput
            // 
            this.pnlOutput.Controls.Add(this.txtOutputResults);
            this.pnlOutput.Controls.Add(this.pnlOutputControls);
            this.pnlOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOutput.Location = new System.Drawing.Point(0, 0);
            this.pnlOutput.Name = "pnlOutput";
            this.pnlOutput.Size = new System.Drawing.Size(616, 373);
            this.pnlOutput.TabIndex = 4;
            // 
            // txtOutputResults
            // 
            this.txtOutputResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOutputResults.Location = new System.Drawing.Point(176, 0);
            this.txtOutputResults.Multiline = true;
            this.txtOutputResults.Name = "txtOutputResults";
            this.txtOutputResults.ReadOnly = true;
            this.txtOutputResults.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtOutputResults.Size = new System.Drawing.Size(440, 373);
            this.txtOutputResults.TabIndex = 5;
            // 
            // pnlOutputControls
            // 
            this.pnlOutputControls.Controls.Add(this.btnGenerateCode);
            this.pnlOutputControls.Controls.Add(this.lblOutputDirectory);
            this.pnlOutputControls.Controls.Add(this.panel1);
            this.pnlOutputControls.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlOutputControls.Location = new System.Drawing.Point(0, 0);
            this.pnlOutputControls.Name = "pnlOutputControls";
            this.pnlOutputControls.Size = new System.Drawing.Size(176, 373);
            this.pnlOutputControls.TabIndex = 4;
            // 
            // btnGenerateCode
            // 
            this.btnGenerateCode.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnGenerateCode.Location = new System.Drawing.Point(51, 64);
            this.btnGenerateCode.Name = "btnGenerateCode";
            this.btnGenerateCode.Size = new System.Drawing.Size(75, 23);
            this.btnGenerateCode.TabIndex = 3;
            this.btnGenerateCode.Text = "Generate!";
            this.btnGenerateCode.Click += new System.EventHandler(this.btnGenerateCode_Click);
            // 
            // lblOutputDirectory
            // 
            this.lblOutputDirectory.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblOutputDirectory.Location = new System.Drawing.Point(40, 8);
            this.lblOutputDirectory.Name = "lblOutputDirectory";
            this.lblOutputDirectory.Size = new System.Drawing.Size(96, 23);
            this.lblOutputDirectory.TabIndex = 2;
            this.lblOutputDirectory.Text = "Output Directory:";
            this.lblOutputDirectory.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel1.Controls.Add(this.btnChooseDirectory);
            this.panel1.Controls.Add(this.txtOutputDirectory);
            this.panel1.Location = new System.Drawing.Point(4, 24);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(168, 40);
            this.panel1.TabIndex = 5;
            // 
            // btnChooseDirectory
            // 
            this.btnChooseDirectory.Location = new System.Drawing.Point(136, 8);
            this.btnChooseDirectory.Name = "btnChooseDirectory";
            this.btnChooseDirectory.Size = new System.Drawing.Size(24, 23);
            this.btnChooseDirectory.TabIndex = 1;
            this.btnChooseDirectory.Text = "...";
            this.btnChooseDirectory.Click += new System.EventHandler(this.btnChooseDirectory_Click);
            // 
            // txtOutputDirectory
            // 
            this.txtOutputDirectory.Location = new System.Drawing.Point(8, 8);
            this.txtOutputDirectory.Name = "txtOutputDirectory";
            this.txtOutputDirectory.ReadOnly = true;
            this.txtOutputDirectory.Size = new System.Drawing.Size(128, 20);
            this.txtOutputDirectory.TabIndex = 0;
            this.txtOutputDirectory.Text = "c:\\";
            // 
            // sbMain
            // 
            this.sbMain.Location = new System.Drawing.Point(0, 406);
            this.sbMain.Name = "sbMain";
            this.sbMain.Size = new System.Drawing.Size(624, 22);
            this.sbMain.TabIndex = 6;
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.tbctlMain);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(624, 406);
            this.pnlMain.TabIndex = 7;
            // 
            // mainMenu1
            // 
            this.mainMenu1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mnuFile,
            this.mnuHelp});
            // 
            // mnuFile
            // 
            this.mnuFile.Index = 0;
            this.mnuFile.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mnuFileOpen,
            this.mnuFileSave,
            this.mnuFileSaveAs,
            this.mnuFileClose,
            this.menuItem4,
            this.mnuFileExit});
            this.mnuFile.Text = "&File";
            // 
            // mnuFileOpen
            // 
            this.mnuFileOpen.Enabled = false;
            this.mnuFileOpen.Index = 0;
            this.mnuFileOpen.Text = "&Open";
            this.mnuFileOpen.Click += new System.EventHandler(this.mnuFileOpen_Click);
            // 
            // mnuFileSave
            // 
            this.mnuFileSave.Enabled = false;
            this.mnuFileSave.Index = 1;
            this.mnuFileSave.Text = "&Save";
            this.mnuFileSave.Click += new System.EventHandler(this.mnuFileSave_Click);
            // 
            // mnuFileSaveAs
            // 
            this.mnuFileSaveAs.Enabled = false;
            this.mnuFileSaveAs.Index = 2;
            this.mnuFileSaveAs.Text = "Save &As";
            this.mnuFileSaveAs.Click += new System.EventHandler(this.mnuFileSaveAs_Click);
            // 
            // mnuFileClose
            // 
            this.mnuFileClose.Enabled = false;
            this.mnuFileClose.Index = 3;
            this.mnuFileClose.Text = "&Close";
            this.mnuFileClose.Click += new System.EventHandler(this.mnuFileClose_Click);
            // 
            // menuItem4
            // 
            this.menuItem4.Index = 4;
            this.menuItem4.Text = "-";
            // 
            // mnuFileExit
            // 
            this.mnuFileExit.Index = 5;
            this.mnuFileExit.Text = "Exit";
            this.mnuFileExit.Click += new System.EventHandler(this.mnuFileExit_Click);
            // 
            // mnuHelp
            // 
            this.mnuHelp.Index = 1;
            this.mnuHelp.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mnuHelpAbout});
            this.mnuHelp.Text = "&Help";
            // 
            // mnuHelpAbout
            // 
            this.mnuHelpAbout.Index = 0;
            this.mnuHelpAbout.Text = "&About";
            // 
            // TunaFishForm
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.ClientSize = new System.Drawing.Size(624, 428);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.sbMain);
            this.Menu = this.mainMenu1;
            this.MinimumSize = new System.Drawing.Size(620, 455);
            this.Name = "TunaFishForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TunaFish [New]";
            this.Closed += new System.EventHandler(this.TunaFishForm_Closed);
            this.Closing += new System.ComponentModel.CancelEventHandler(this.TunaFishForm_Closing);
            this.tbctlServerTypes.ResumeLayout(false);
            this.tabSql2k.ResumeLayout(false);
            this.pnlSql2kTablesViews.ResumeLayout(false);
            this.pnlSql2kLoginOptions.ResumeLayout(false);
            this.pnlSql2kLoginOptions.PerformLayout();
            this.pnlDatabaseOptionsLeft.ResumeLayout(false);
            this.pnlDatabaseGeneral.ResumeLayout(false);
            this.pnlDatabaseOptionsRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.pnlDatabaseOptions.ResumeLayout(false);
            this.tbctlMain.ResumeLayout(false);
            this.tabDatabaseOptions.ResumeLayout(false);
            this.tabCodeOptions.ResumeLayout(false);
            this.pnlCodeOptions.ResumeLayout(false);
            this.pnlCodeOptions.PerformLayout();
            this.grpTargetFramework.ResumeLayout(false);
            this.grpTargetFramework.PerformLayout();
            this.grpSQLOptions.ResumeLayout(false);
            this.grpSQLOptions.PerformLayout();
            this.tabOutput.ResumeLayout(false);
            this.pnlOutput.ResumeLayout(false);
            this.pnlOutput.PerformLayout();
            this.pnlOutputControls.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

		}
		#endregion

		private void PopulateTableNames(Sql2kTableInfoCollection tic) {
			_dataTable = null;
			_dataTable = CreateDataTable();
			_dataTable.Rows.Clear();
			_dataView = new DataView(_dataTable);

			//try to prevent wierdness when we repopulate the grid
			this.chkAllBases.Checked = false;
			this.chkAllExtended.Checked = false;
			this.chkAllCollections.Checked = false;

			if (tic == null)	return;

			this._grid.SuspendLayout();

			if(_dbType==DBType.SQL2K){
				AddSQL2KColumnsToDataTable();
			}

			IEnumerator e = tic.GetEnumerator();
			while(e.MoveNext()){
				DictionaryEntry de = (DictionaryEntry) e.Current;
				Sql2kTableInfo table = (Sql2kTableInfo) de.Value;

				TableOptions to = new TableOptions(table.TableName);
				DataRow rw = _dataTable.NewRow();
				rw[_dataTable.Columns[COLUMN_FIELDNAME_TABLE]] = table.TableName;
				rw[_dataTable.Columns[COLUMN_FIELDNAME_CLASS]] = StringUtils.DBTableNameToTitleCase(table.TableName);
				rw[_dataTable.Columns[COLUMN_FIELDNAME_BASE]] = to.GenBaseClass;
				rw[_dataTable.Columns[COLUMN_FIELDNAME_USER]] = to.GenUserClass;
				rw[_dataTable.Columns[COLUMN_FIELDNAME_COLLECTION]] = to.GenCollectionClass;
				if(_dbType==DBType.SQL2K){
					rw[_dataTable.Columns[COLUMN_FIELDNAME_SQL2K_LOCK_HINT_SELECT]] = string.Empty;
					rw[_dataTable.Columns[COLUMN_FIELDNAME_SQL2K_LOCK_HINT_INSERT]] = string.Empty;
					rw[_dataTable.Columns[COLUMN_FIELDNAME_SQL2K_LOCK_HINT_UPDATE]] = string.Empty;
					rw[_dataTable.Columns[COLUMN_FIELDNAME_SQL2K_LOCK_HINT_DELETE]] = string.Empty;
				}

				rw[_dataTable.Columns[COLUMN_FIELDNAME_TABLETYPE]] = table.Type;

				_dataTable.Rows.Add(rw);
			}

			sbMain.Text = _dataTable.Rows.Count + " tables loaded";

			_dataView.AllowNew = false;	//remove the "append" row at the end
			_dataView.AllowEdit = true;
			_grid.DataSource=_dataView;
			_grid.ReadOnly = false;
			_grid.RowHeadersVisible = false;  //remove that first grey column
			setGridTableStyle();

			_dataView.Sort=COLUMN_FIELDNAME_TABLE;
			this._grid.ResumeLayout();

			//only enable the "select All x" checkboxes if we have data in the grid
			if (_dataTable.Rows.Count > 0){
				this.chkAllBases.Enabled = true;
				this.chkAllExtended.Enabled = true;
				this.chkAllCollections.Enabled = true;
			}else{
				this.chkAllBases.Enabled = false;
				this.chkAllExtended.Enabled = false;
				this.chkAllCollections.Enabled = false;
			}

			this.chkAllBases.Checked = true;
			this.chkAllExtended.Checked = false;
			this.chkAllCollections.Checked = false;



			//select first row
			if (_dataTable.Rows.Count > 0){
				this._grid.Select(0) ;
			}

			//MarkSettingsDirty();

		
		}

		private void TextBoxMouseDown(object sender, MouseEventArgs e) {
			TextBoxGotFocus(sender, e);
		}

		private void TextBoxGotFocus(object sender, EventArgs e) {
			if (sender.GetType() != typeof(TextBox))
				return;

			((TextBox)sender).SelectAll();
		}
		private void SqlLoginAuthenticationChanged(object sender, System.EventArgs e) {
			// Enable or disable the SQL Server login info textboxes
			this.txtSql2kLoginName.Enabled = this.rbSql2kSqlLogin.Checked;
			this.txtSql2kPassword.Enabled = this.rbSql2kSqlLogin.Checked;

			this.Sql2kConnectionInfoChanged(sender, e);
		}

		private void Sql2kConnectionInfoChanged(object sender, System.EventArgs e) {
			if (sender.GetType() != typeof(TextBox)
				|| ((TextBox)sender).PasswordChar == '\0')
				this.txtSql2kPassword.Text = "";

			this.cmbSql2kDatabase.Tag = false;
			this.cmbSql2kDatabase.DataSource = null;
			this.cmbSql2kDatabase.Items.Clear();

			_dataTable.Rows.Clear();
		}

		private void Sql2kDatabaseDropDown(object sender, System.EventArgs e) {
			Cursor originalCursor = Cursor.Current;
			bool dbPopulated = false;

			if (this.cmbSql2kDatabase.Tag.GetType() == typeof(bool))
				dbPopulated = (bool)this.cmbSql2kDatabase.Tag;

			if (!dbPopulated) {
				// Attempt to populate cmbSql2kDatabase with a list of
				// databases on the server that the user has permission to
				// access.

				this.cmbSql2kDatabase.BeginUpdate();
				this.cmbSql2kDatabase.Items.Clear();

				try {
					Sql2kManager Sql2kMgr = null;

					if (this.rbSql2kTrustedConnection.Checked) {
						Sql2kMgr = new Sql2kManager
							(this.cmbSql2kServer.Text, null);
					}
					else {
						Sql2kMgr = new Sql2kManager
							(this.cmbSql2kServer.Text,
							null,
							this.txtSql2kLoginName.Text,
							this.txtSql2kPassword.Text);
					}

					originalCursor = Cursor.Current;
					Cursor.Current = Cursors.WaitCursor;
					string[] databases = Sql2kMgr.EnumerateDatabases();

					bool match = false;
					foreach (Sql2k.KnownServer knSvr in _knownServers) {
						if (knSvr.Name.Trim().ToLower() ==
							this.cmbSql2kServer.Text.Trim().ToLower()) {
							knSvr.ResetTime();
							match = true;
						}
					}

					if (!match) {
						_knownServers.Add(new Sql2k.KnownServer
							(this.cmbSql2kServer.Text.Trim(),
							this.rbSql2kSqlLogin.Checked
							? this.txtSql2kLoginName.Text
							: null,
							DateTime.Now));
					}

					match = false;
					foreach (string lstSvr in this.cmbSql2kServer.Items) {
						if (lstSvr.Trim().ToLower() ==
							this.cmbSql2kServer.Text.Trim().ToLower()) {
							match = true;
						}
					}

					if (!match) {
						int i = this.cmbSql2kServer.Items.Add
							(this.cmbSql2kServer.Text);
					}

					if (databases != null && databases.Length > 0) {
						this.cmbSql2kDatabase.Items.AddRange(databases);
						this.cmbSql2kDatabase.Tag = true;
					}
					mnuFileOpen.Enabled = true;
					mnuFileSave.Enabled = true;
					mnuFileSaveAs.Enabled = true;
				}
				catch (SqlException Ex) {
					MessageBox.Show
						(this, Ex.Message,
						"Unable to Connect",
						MessageBoxButtons.OK);
				}
				finally {
					this.cmbSql2kDatabase.EndUpdate();
					Cursor.Current = originalCursor;
				}
			}
		}

		private void btnSql2kEnumerateServers_Click(object sender, System.EventArgs e) {
			Cursor origCursor = Cursor.Current;

			Cursor.Current = Cursors.WaitCursor;
			sbMain.Text = "Finding MS SQL Servers";
			ArrayList svrsFound = new ArrayList(Sql2k.EnumerateServers());

			foreach (Sql2k.KnownServer kSvr in _knownServers) {
				string svrName = null;
			
				foreach (string lSvr in svrsFound) {
                    if (string.Compare(lSvr, kSvr.Name,true) == 0) svrName = lSvr;
				}

				if (svrName == null)
					svrsFound.Add(kSvr.Name);
			}

			string[] sa = new string[svrsFound.Count];
			svrsFound.ToArray(typeof(string)).CopyTo(sa, 0);
			this.cmbSql2kServer.Items.Clear();
			this.cmbSql2kServer.Items.AddRange(sa);

			sbMain.Text="Found " + svrsFound.Count + " MS-SQL 2000 servers";
			Cursor.Current = origCursor;

			this.cmbSql2kServer.DroppedDown = true;
		}

		
		private void TunaFishForm_Closed(object sender, System.EventArgs e) {
			this.WriteAppSettings();
		}

		private void cmbSql2kDatabase_SelectionChangeCommitted(object sender, System.EventArgs e) {
			Cursor originalCursor = Cursor.Current;
			bool dbPopulated = false;

			if (this.cmbSql2kDatabase.Tag.GetType() == typeof(bool))
				dbPopulated = (bool)this.cmbSql2kDatabase.Tag;

			if (this.cmbSql2kDatabase.Text.Trim().Length > 0 && dbPopulated) {
				try {
					originalCursor = Cursor.Current;
					Cursor.Current = Cursors.WaitCursor;
					PopulateSQL2kTableNames();
					_currentDBName = cmbSql2kDatabase.Text.Trim();
					_currentDBServer = cmbSql2kServer.Text;
					//disable other tabs here?
				}
				catch (SqlException Ex) {
					MessageBox.Show(
						this,
						Ex.Message,
						"Unable to Connect",
						MessageBoxButtons.OK
						);
				}
				finally {
					Cursor.Current = originalCursor;
				}
			}
		}		


		private void PopulateSQL2kTableNames(){

			Cursor originalCursor = Cursor.Current;
			Cursor.Current = Cursors.WaitCursor;

			Sql2kTableInfoCollection tic = GetSQL2KTableNames();
			_dbType = DBType.SQL2K;

			this.PopulateTableNames(tic);

			Cursor.Current = originalCursor;
		}

		private Sql2kTableInfoCollection GetSQL2KTableNames(Sql2kManager Sql2kMgr){
			Sql2kTableInfoCollection tic =  null;

			bool getTables = rbSql2kTables.Checked || rbSql2kTablesAndViews.Checked;
			bool getViews = rbSql2kViews.Checked || rbSql2kTablesAndViews.Checked;

			if(chkIgnoreSQL2KReplicationObjects.Checked!=true){
				tic = Sql2kMgr.EnumerateTables(getTables, getViews, null, null);
			}else{
				tic = Sql2kMgr.EnumerateTables(getTables, getViews);
			}
			return tic;
		}

		private Sql2kTableInfoCollection GetSQL2KTableNames(){
			Sql2kManager Sql2kMgr = GetSql2kManager();
			return GetSQL2KTableNames(Sql2kMgr);
		}

		private Sql2kTableInfoCollection GetSQL2KTableInfoCollection(){
			Sql2kManager Sql2kMgr = GetSql2kManager();
            Sql2kMgr.LogMsg += LogMsgEventHandler;
			ArrayList tableNames = GetSelectedTableNames();
			Sql2kTableInfoCollection inCol = Sql2kMgr.GetTableInfos(tableNames);
            Sql2kMgr.LogMsg -= LogMsgEventHandler;
			return inCol;
		}

		private Sql2kManager GetSql2kManager(){

			Sql2kManager Sql2kMgr = null;

			if (this.rbSql2kTrustedConnection.Checked) {
				Sql2kMgr = new Sql2kManager
					(this.cmbSql2kServer.Text,
					this.cmbSql2kDatabase.Text);
			}
			else {
				Sql2kMgr = new Sql2kManager
					(this.cmbSql2kServer.Text,
					this.cmbSql2kDatabase.Text,
					this.txtSql2kLoginName.Text,
					this.txtSql2kPassword.Text);
			}
			return Sql2kMgr;
		}


		private ArrayList GetSelectedTableNames() {
			ArrayList tables = new ArrayList();

			bool enabled = false;

			for(int i=0; i<_dataTable.Rows.Count; i++){
				enabled = false;
                if ((bool)_dataTable.Rows[i][COLUMN_FIELDNAME_BASE] == true)
                {
					enabled = true;
				}
                if ((bool)_dataTable.Rows[i][COLUMN_FIELDNAME_USER] == true)
                {
					enabled = true;
				}
                if ((bool)_dataTable.Rows[i][COLUMN_FIELDNAME_COLLECTION] == true)
                {
					enabled = true;
				}
				if(enabled){
                    tables.Add(_dataTable.Rows[i][COLUMN_FIELDNAME_TABLE]);
				}
			}
			

			return tables;
		}

        private int GetColumnIndexByName(string columnName, DataTable dataTable)
        {
            return dataTable.Columns.IndexOf(dataTable.Columns[columnName]);
        }

		private void _grid_DataRowsChanged(object sender, System.EventArgs e) {
			if (_dataTable.Rows.Count > 0) {
				//enable all of the table option menus
				//SetGridMenus(true);
			}
			else {
				//disable all of the table option menus
				//SetGridMenus(false);
			}
		}
		/*
				private void SetGridMenus(bool Enable) {
					this.mnuGridBaseOn.Enabled = Enable;
					this.mnuGridUserOn.Enabled = Enable;
					this.mnuGridCollectionOn.Enabled = Enable;
					this.mnuGridCollectionOff.Enabled = Enable;
					this.mnuGridSelectAll.Enabled = Enable;

				}

				private void mnuGrid_SelectAll(object sender, System.EventArgs e) {
					foreach (DataRow dr in _dataTable.Rows) {
						if (!this._grid.SelectedRows.Contains(dr))
							this._grid.SelectedRows.Add(dr);
					}
				}
		*/
		private void btnChooseDirectory_Click(object sender, System.EventArgs e) {
			if(txtOutputDirectory.Text.Trim().Length<1) txtOutputDirectory.Text = "c:\\" ;
			folderBrowserDialog1.SelectedPath = txtOutputDirectory.Text;
			if(folderBrowserDialog1.ShowDialog() == DialogResult.OK)
				txtOutputDirectory.Text = folderBrowserDialog1.SelectedPath ;
		}

		private TableOptionsCollection BuildTOCollectionFromGrid() {
			TableOptionsCollection toCol = new TableOptionsCollection();

			for(int i=0; i<_dataTable.Rows.Count; i++){
				TableOptions to ;
				if(_dbType == DBType.SQL2K){
                    to = new SQL2kTableOptions((string)_dataTable.Rows[i][COLUMN_FIELDNAME_TABLE]);
				}else{
                    to = new TableOptions((string)_dataTable.Rows[i][COLUMN_FIELDNAME_TABLE]);
				}
                to.ClassName = (string)_dataTable.Rows[i][COLUMN_FIELDNAME_CLASS];
                to.GenCollectionClass = (bool)_dataTable.Rows[i][COLUMN_FIELDNAME_COLLECTION];
                to.GenBaseClass = (bool)_dataTable.Rows[i][COLUMN_FIELDNAME_BASE];
                to.GenUserClass = (bool)_dataTable.Rows[i][COLUMN_FIELDNAME_USER];

				if(_dbType == DBType.SQL2K){
					SQL2kTableOptions s2kto = (SQL2kTableOptions) to;
                    s2kto.LockingHintsForSelect = FixSql2kLockingHintsForSelect((string)_dataTable.Rows[i][COLUMN_FIELDNAME_SQL2K_LOCK_HINT_SELECT]);
                    s2kto.LockingHintsForInsert = FixSql2kLockingHintsForNonSelect((string)_dataTable.Rows[i][COLUMN_FIELDNAME_SQL2K_LOCK_HINT_INSERT]);
                    s2kto.LockingHintsForUpdate = FixSql2kLockingHintsForNonSelect((string)_dataTable.Rows[i][COLUMN_FIELDNAME_SQL2K_LOCK_HINT_UPDATE]);
                    s2kto.LockingHintsForDelete = FixSql2kLockingHintsForNonSelect((string)_dataTable.Rows[i][COLUMN_FIELDNAME_SQL2K_LOCK_HINT_DELETE]);
				}
                toCol.Add((string)_dataTable.Rows[i][COLUMN_FIELDNAME_TABLE], to);
			}
			return toCol;
		}

        private long PopulateGridFromSettings(Settings settingsToLoad)
        {
            chkAllBases.Checked = false;
            chkAllCollections.Checked = false;
            chkAllExtended.Checked = false;

			if(settingsToLoad==null) settingsToLoad = new Settings(_currentDBServer,_currentDBName);
            _grid.SuspendLayout();            

			bool allUserClassesChecked = true;
			bool allBaseClassesChecked = true;
			bool allCollectionClassesChecked = true;

			IEnumerator e = settingsToLoad.TableSettings.GetEnumerator();
			long lFound = 0;
			while(e.MoveNext()){
				DictionaryEntry de = (DictionaryEntry) e.Current;
				string tableName = (string) de.Key;
				Hashtable tableSettings = (Hashtable) de.Value;
				for(int i=0; i<_dataTable.Rows.Count; i++){
                    string tableNameFromDataTable = (string)_dataTable.Rows[i][COLUMN_FIELDNAME_TABLE];
					if(tableNameFromDataTable==tableName){
						lFound +=1;

						bool userClassesChecked = (bool) tableSettings["GenUser"];
						bool baseClassesChecked = (bool) tableSettings["GenBase"];
						bool collectionClassesChecked = (bool) tableSettings["GenCol"];

						allBaseClassesChecked = allBaseClassesChecked & baseClassesChecked;
						allUserClassesChecked = allUserClassesChecked & userClassesChecked;
						allCollectionClassesChecked = allCollectionClassesChecked & collectionClassesChecked;

                        _dataTable.Rows[i][COLUMN_FIELDNAME_CLASS] = (string)tableSettings["ClassName"];

                        _dataTable.Rows[i][COLUMN_FIELDNAME_COLLECTION] = collectionClassesChecked;
                        _dataTable.Rows[i][COLUMN_FIELDNAME_BASE] = baseClassesChecked;
                        _dataTable.Rows[i][COLUMN_FIELDNAME_USER] = userClassesChecked;

						if(_dbType == DBType.SQL2K){
                            _dataTable.Rows[i][COLUMN_FIELDNAME_SQL2K_LOCK_HINT_SELECT] =
                                FixSql2kLockingHintsForSelect((Sql2kLockingHintsForSelect)tableSettings["LHintSelect"]); ;
                            _dataTable.Rows[i][COLUMN_FIELDNAME_SQL2K_LOCK_HINT_INSERT] =
                                FixSql2kLockingHintsForNonSelect((Sql2kLockingHintsForNonSelect)tableSettings["LHintInsert"]); ;
                            _dataTable.Rows[i][COLUMN_FIELDNAME_SQL2K_LOCK_HINT_UPDATE] =
                                FixSql2kLockingHintsForNonSelect((Sql2kLockingHintsForNonSelect)tableSettings["LHintUpdate"]); ;
                            _dataTable.Rows[i][COLUMN_FIELDNAME_SQL2K_LOCK_HINT_DELETE] =
                                FixSql2kLockingHintsForNonSelect((Sql2kLockingHintsForNonSelect)tableSettings["LHintDelete"]); ;
						}
					}
				}
			}

			if(lFound==settingsToLoad.TableSettings.Count){
				if(allBaseClassesChecked) chkAllBases.Checked = true;
                if (allCollectionClassesChecked) chkAllCollections.Checked = true;
                if (allUserClassesChecked) chkAllExtended.Checked = true;
			}else{
				chkAllBases.Checked = false;
				chkAllCollections.Checked = false;
				chkAllExtended.Checked = false;
			}

            _grid.ResumeLayout();

			if (_dataTable.Rows.Count > 0){
				this._grid.Select(0) ;
			}
			return lFound;
		}

		private Settings BuildSettingsFromGrid() {
			Settings newSettings = new Settings(_currentDBServer,_currentDBName);
			if(_settings!=null) newSettings.FilePath = _settings.FilePath;

			for(int i=0; i<_dataTable.Rows.Count; i++){
                string tableName = (string)_dataTable.Rows[i][COLUMN_FIELDNAME_TABLE] ;
                newSettings.AddSetting(tableName, "ClassName", (string)_dataTable.Rows[i][COLUMN_FIELDNAME_CLASS]);
                newSettings.AddSetting(tableName, "GenCol", (bool)_dataTable.Rows[i][COLUMN_FIELDNAME_COLLECTION]);
                newSettings.AddSetting(tableName, "GenBase", (bool)_dataTable.Rows[i][COLUMN_FIELDNAME_BASE]);
                newSettings.AddSetting(tableName, "GenUser", (bool)_dataTable.Rows[i][COLUMN_FIELDNAME_USER]);

				if(_dbType == DBType.SQL2K){
					newSettings.AddSetting(tableName,"LHintSelect",
                        FixSql2kLockingHintsForSelect((string)_dataTable.Rows[i][COLUMN_FIELDNAME_SQL2K_LOCK_HINT_SELECT]));
					newSettings.AddSetting(tableName,"LHintInsert",
                        FixSql2kLockingHintsForNonSelect((string)_dataTable.Rows[i][COLUMN_FIELDNAME_SQL2K_LOCK_HINT_INSERT]));
					newSettings.AddSetting(tableName,"LHintUpdate",
                        FixSql2kLockingHintsForNonSelect((string)_dataTable.Rows[i][COLUMN_FIELDNAME_SQL2K_LOCK_HINT_UPDATE]));
					newSettings.AddSetting(tableName,"LHintDelete",
                        FixSql2kLockingHintsForNonSelect((string)_dataTable.Rows[i][COLUMN_FIELDNAME_SQL2K_LOCK_HINT_DELETE]));
				}
			}
			return newSettings;
		}

		private string FixSql2kLockingHintsForSelect(Sql2kLockingHintsForSelect h ){
			string s = (string)Enum.GetName(typeof(Sql2kLockingHintsForSelect),h);
			if(s == "Unspecified") s="";
			return s;
		}

		private string FixSql2kLockingHintsForNonSelect(Sql2kLockingHintsForNonSelect h ){
			string s = (string) Enum.GetName(typeof(Sql2kLockingHintsForNonSelect),h);
			if(s == "Unspecified") s="";
			return s;
		}

		private Sql2kLockingHintsForSelect FixSql2kLockingHintsForSelect(string s ){
			if(s==string.Empty) s = "Unspecified";
			return (Sql2kLockingHintsForSelect)Enum.Parse(typeof(Sql2kLockingHintsForSelect), s);
		}

		private Sql2kLockingHintsForNonSelect FixSql2kLockingHintsForNonSelect(string s ){
			if(s==string.Empty) s = "Unspecified";
			return (Sql2kLockingHintsForNonSelect)Enum.Parse(typeof(Sql2kLockingHintsForNonSelect), s);
		}

		private void btnGenerateCode_Click(object sender, System.EventArgs e) {
			btnGenerateCode.Enabled = false;
			if(!System.IO.Directory.Exists(txtOutputDirectory.Text)) {
				MessageBox.Show(this,"The output directory is invalid.","Error",MessageBoxButtons.OK, MessageBoxIcon.Stop);
				btnGenerateCode.Enabled = true;
				return;
			}	
			if( _dataTable.Rows.Count <1)	{
				MessageBox.Show(this,"There are no tables to work with.","Error",MessageBoxButtons.OK, MessageBoxIcon.Stop);
				btnGenerateCode.Enabled = true;
				return;
			}
			
			Cursor originalCursor = Cursor.Current;
			Cursor.Current = Cursors.WaitCursor;

			if(!txtOutputDirectory.Text.EndsWith("\\")){
				txtOutputDirectory.Text = txtOutputDirectory.Text + "\\";
			}


			if(_dbType == DBType.SQL2K){
				GenerateCodeSQL2k();
			}

			Cursor.Current = originalCursor;
		}

        private void LogMsgEventHandler(object sender, Cybertivity.Data.Utility.LogMsgEventArg e) {
            AppendResultsText(e.message);
        }

		private void GenerateCodeSQL2k(){
			try{                
				txtOutputResults.Clear();
				AppendResultsText("Starting code generation against a SQL2k database");
				AppendResultsText("Retrieving table information from the database");
				Sql2kTableInfoCollection tableInfoCol = GetSQL2KTableInfoCollection();
				SetSQL2KTableTypesFromGrid(ref tableInfoCol);
				AppendResultsText("Retrieved information for " + tableInfoCol.Count + " tables" );
				AppendResultsText("Retrieving options from the grid");
				TableOptionsCollection toCol = BuildTOCollectionFromGrid();


				CodeGenerationManager coder = null;
				coder = new CodeGenerationManager(toCol, tableInfoCol, 
					(string)cmbSql2kDatabase.SelectedItem);	
				coder.NameSpace = txtNamespace.Text;
				coder.DBServer = cmbSql2kServer.Text;
				coder.OutputDirectory = txtOutputDirectory.Text;
				coder.StoredProcText = GetFinalStoredProcText() ;
				//coder.GenerateCSharp = cbCSharp.Checked;
				coder.GenerateCSharp = true;
				coder.GenerateVBNet = false;

                if (radioFramework1_1.Checked) {
                    coder.TargetFramework = TargetFramework.v1_1;
                } else {
                    coder.TargetFramework = TargetFramework.v2_0;
                }

				AppendResultsText("Generating code...");
				coder.GenerateCode();

				AppendResultsText("Done!");
			}catch(Exception ex){
				MessageBox.Show(this,"An error occured while generating the code.  Details: " + ex.Message,"Error",MessageBoxButtons.OK, MessageBoxIcon.Stop);
			}finally{
				btnGenerateCode.Enabled = true;
			}
		}


		private void SetSQL2KTableTypesFromGrid(ref Sql2kTableInfoCollection tableInfoCol){
			for(int i=0; i<_dataTable.Rows.Count; i++){
				DataRow row = _dataTable.Rows[i];
				string tableName = (string) row[COLUMN_FIELDNAME_TABLE];
				Sql2kTableInfo tableInfo = tableInfoCol[tableName];

				int typeIntValue = (int) row[COLUMN_FIELDNAME_TABLETYPE];
				if(tableInfo!=null) tableInfo.Type = (TableType) typeIntValue;
			}
		}
		public void AppendResultsText(string s){
			if(txtOutputResults.Text.Length>1){
                txtOutputResults.Text = s + "\r\n" + txtOutputResults.Text;
			}else{
				txtOutputResults.Text = s ;
			}
			Application.DoEvents();
		}
			


		private void cmbSql2kServer_SelectedIndexChanged(object sender, System.EventArgs e) {
			sbMain.Text= cmbSql2kServer.SelectedItem + " Selected";
			_currentDBServer = (string) cmbSql2kServer.SelectedItem;
		}

		private void Sql2kTablesViews_CheckedChanged(object sender, System.EventArgs e) {
			RadioButton rbSender = (RadioButton)sender;

			if (!rbSender.Checked)
				return;

			if(cmbSql2kDatabase.SelectedItem!=null && ((string)cmbSql2kDatabase.SelectedItem).Length>0){
				PopulateSQL2kTableNames();
			}			
		}

		private void chkIgnoreSQL2KReplicationObjects_CheckedChanged(object sender, System.EventArgs e) {
			if(cmbSql2kDatabase.SelectedItem!=null && ((string)cmbSql2kDatabase.SelectedItem).Length>0){
				PopulateSQL2kTableNames();
			}
		}

		private DataTable CreateDataTable(){
			DataTable table = new DataTable(TABLE_NAME);				
			DataColumn myDataColumn = null;

			myDataColumn = new DataColumn();
			myDataColumn.DataType = System.Type.GetType("System.String");
			myDataColumn.ColumnName = COLUMN_FIELDNAME_TABLE;
			myDataColumn.ReadOnly = true;
			table.Columns.Add(myDataColumn);

			myDataColumn = new DataColumn();
			myDataColumn.DataType = System.Type.GetType("System.String");
			myDataColumn.ColumnName = COLUMN_FIELDNAME_CLASS;
			myDataColumn.ReadOnly = false;
			table.Columns.Add(myDataColumn);
			

			myDataColumn = new DataColumn();
			myDataColumn.DataType = System.Type.GetType("System.Boolean");
			myDataColumn.ColumnName = COLUMN_FIELDNAME_BASE;
			myDataColumn.ReadOnly = false;
			table.Columns.Add(myDataColumn);

			myDataColumn = new DataColumn();
			myDataColumn.DataType = System.Type.GetType("System.Boolean");
			myDataColumn.ColumnName = COLUMN_FIELDNAME_USER;
			myDataColumn.ReadOnly = false;
			table.Columns.Add(myDataColumn);

			myDataColumn = new DataColumn();
			myDataColumn.DataType = System.Type.GetType("System.Boolean");
			myDataColumn.ColumnName = COLUMN_FIELDNAME_COLLECTION;
			myDataColumn.ReadOnly = false;
			table.Columns.Add(myDataColumn);

			myDataColumn = new DataColumn();
			myDataColumn.DataType = System.Type.GetType("System.Int32");
			myDataColumn.ColumnName = COLUMN_FIELDNAME_TABLETYPE;
			myDataColumn.ReadOnly = false;
			table.Columns.Add(myDataColumn);

			return table;

		}

		private void AddSQL2KColumnsToDataTable(){
			DataColumn myDataColumn = null;

			myDataColumn = new DataColumn();
			myDataColumn.DataType = string.Empty.GetType();
			myDataColumn.ColumnName = COLUMN_FIELDNAME_SQL2K_LOCK_HINT_SELECT;
			myDataColumn.ReadOnly = false;
			_dataTable.Columns.Add(myDataColumn);

			myDataColumn = new DataColumn();
			myDataColumn.DataType = string.Empty.GetType();
			myDataColumn.ColumnName = COLUMN_FIELDNAME_SQL2K_LOCK_HINT_INSERT;
			myDataColumn.ReadOnly = false;
			_dataTable.Columns.Add(myDataColumn);

			myDataColumn = new DataColumn();
			myDataColumn.DataType = string.Empty.GetType();
			myDataColumn.ColumnName = COLUMN_FIELDNAME_SQL2K_LOCK_HINT_UPDATE;
			myDataColumn.ReadOnly = false;
			_dataTable.Columns.Add(myDataColumn);

			myDataColumn = new DataColumn();
			myDataColumn.DataType = string.Empty.GetType();
			myDataColumn.ColumnName = COLUMN_FIELDNAME_SQL2K_LOCK_HINT_DELETE;
			myDataColumn.ReadOnly = false;
			_dataTable.Columns.Add(myDataColumn);
		}

		private void setGridTableStyle(){ 
			//			if(_tableStyle!=null){
			//				return;
			//			}
			_grid.TableStyles.Clear();
			_tableStyle = new DataGridTableStyle();

			//specify the table from dataset 
			_tableStyle.MappingName = TABLE_NAME;

			_tableStyle.GridLineStyle = DataGridLineStyle.Solid;

			// Set other properties 
			_tableStyle.AlternatingBackColor = System.Drawing.SystemColors.Info;
			// System.Drawing.Color.AliceBlue, FloralWhite; Honeydew; 
			//Ivory; OldLace; WhiteSmoke; System.Drawing.SystemColors.Info;

			DataGridColumnStyle colStyle;
            MyDataGridBoolColumn boolCol;

			colStyle = new DataGridTextBoxColumn(); 
			colStyle.MappingName = COLUMN_FIELDNAME_TABLE; 
			colStyle.HeaderText = COLUMN_FIELDNAME_TABLE;
			colStyle.Width = 180;
			colStyle.ReadOnly = true;
			_tableStyle.GridColumnStyles.Add(colStyle); 

			colStyle = new DataGridTextBoxColumn();
			colStyle.MappingName = COLUMN_FIELDNAME_CLASS; 
			colStyle.HeaderText = COLUMN_FIELDNAME_CLASS;
			colStyle.Width = 180;
			colStyle.ReadOnly = false;
			((DataGridTextBoxColumn)colStyle).TextBox.TextChanged += new EventHandler(HandleClassNameChanges);
			_tableStyle.GridColumnStyles.Add(colStyle); 

			boolCol = new MyDataGridBoolColumn(COLUMN_INDEX_BASE);
			boolCol.MappingName = COLUMN_FIELDNAME_BASE;
			boolCol.HeaderText = COLUMN_FIELDNAME_BASE;
			boolCol.Width = 55;
            boolCol.AllowNull = false;
			boolCol.ReadOnly = false;
            boolCol.TrueValue = true;
            boolCol.FalseValue = false;
			//hook the new event to our handler in the grid
            boolCol.BoolValueChanged += new BoolValueChangedEventHandler(HandleBoolChanges);
			_tableStyle.GridColumnStyles.Add(boolCol);

			boolCol = new MyDataGridBoolColumn(COLUMN_INDEX_USER);
			boolCol.MappingName = COLUMN_FIELDNAME_USER;
			boolCol.HeaderText = COLUMN_FIELDNAME_USER;
			boolCol.Width = 55;
			boolCol.AllowNull = false;
            boolCol.ReadOnly = false;
            boolCol.TrueValue = true;
            boolCol.FalseValue = false;
			//hook the new event to our handler in the grid
            boolCol.BoolValueChanged += new BoolValueChangedEventHandler(HandleBoolChanges);
			_tableStyle.GridColumnStyles.Add(boolCol);

			boolCol = new MyDataGridBoolColumn(COLUMN_INDEX_COLLECTION);
			boolCol.MappingName = COLUMN_FIELDNAME_COLLECTION;
			boolCol.HeaderText = COLUMN_FIELDNAME_COLLECTION;
			boolCol.Width = 55;
            boolCol.AllowNull = false;
            boolCol.ReadOnly = false;
            boolCol.TrueValue = true;
            boolCol.FalseValue = false;
			//hook the new event to our handler in the grid
            boolCol.BoolValueChanged += new BoolValueChangedEventHandler(HandleBoolChanges);
			_tableStyle.GridColumnStyles.Add(boolCol);

			_tableStyle.RowHeadersVisible = false;

			//Add the tablestyle to your datagrid's tablestlye collection
			_grid.TableStyles.Add(_tableStyle);

			if(_dbType==DBType.SQL2K){
				SetGridTableStyleSQL2K();
			}

		}

		public void MyComboValueChanged(int rowChanging, object newValue) {
			//this next line takes care of a rendering problem.  When the grid was in a frame
			//with scroll bars, and u were scrolled all the way to the right and had a combobox
			//selected, scrolling back to the left would not deselect the combobox and it would 
			//drag to the left as you sxcrolled.
			_grid.Select();
		}

		private void SetGridTableStyleSQL2K(){
			DataGridComboBoxColumn comboTextCol;

			//make the row height a little larger to handle minimum combo height

			comboTextCol = new DataGridComboBoxColumn(new ComboValueChanged(MyComboValueChanged));
			comboTextCol.MappingName = COLUMN_FIELDNAME_SQL2K_LOCK_HINT_SELECT;
			comboTextCol.HeaderText = COLUMN_FIELDNAME_SQL2K_LOCK_HINT_SELECT;
			comboTextCol.Width = 110;
			comboTextCol.TextBox.TextChanged += new EventHandler(HandleGridComboBoxChanged);
			_tableStyle.GridColumnStyles.Add(comboTextCol);
			_tableStyle.PreferredRowHeight = comboTextCol.ColumnComboBox.Height + 3;
			PopulateSQLColumnComboBoxForLockingHints(comboTextCol,true);

			comboTextCol = new DataGridComboBoxColumn(new ComboValueChanged(MyComboValueChanged));
			comboTextCol.MappingName = COLUMN_FIELDNAME_SQL2K_LOCK_HINT_INSERT;
			comboTextCol.HeaderText = COLUMN_FIELDNAME_SQL2K_LOCK_HINT_INSERT;
			comboTextCol.Width = 110;
			_tableStyle.GridColumnStyles.Add(comboTextCol);
			_tableStyle.PreferredRowHeight = comboTextCol.ColumnComboBox.Height + 3;
			PopulateSQLColumnComboBoxForLockingHints(comboTextCol,false);

			comboTextCol = new DataGridComboBoxColumn(new ComboValueChanged(MyComboValueChanged));
			comboTextCol.MappingName = COLUMN_FIELDNAME_SQL2K_LOCK_HINT_UPDATE;
			comboTextCol.HeaderText = COLUMN_FIELDNAME_SQL2K_LOCK_HINT_UPDATE;
			comboTextCol.Width = 110;
			_tableStyle.GridColumnStyles.Add(comboTextCol);
			_tableStyle.PreferredRowHeight = comboTextCol.ColumnComboBox.Height + 3;
			PopulateSQLColumnComboBoxForLockingHints(comboTextCol,false);

			comboTextCol = new DataGridComboBoxColumn(new ComboValueChanged(MyComboValueChanged));
			comboTextCol.MappingName = COLUMN_FIELDNAME_SQL2K_LOCK_HINT_DELETE;
			comboTextCol.HeaderText = COLUMN_FIELDNAME_SQL2K_LOCK_HINT_DELETE;
			comboTextCol.Width = 110;
			_tableStyle.GridColumnStyles.Add(comboTextCol);
			_tableStyle.PreferredRowHeight = comboTextCol.ColumnComboBox.Height + 3;
			PopulateSQLColumnComboBoxForLockingHints(comboTextCol,false);


		}

		private void PopulateSQLColumnComboBoxForLockingHints(DataGridComboBoxColumn col, bool select){
			col.ColumnComboBox.Items.Clear();	
			Type hints;
			if(select){
				hints = typeof(Sql2kLockingHintsForSelect);
			}else{
				hints = typeof(Sql2kLockingHintsForNonSelect);
			}
			foreach ( string s in Enum.GetNames(hints) ){
				if(s.ToLower()=="unspecified"){
					col.ColumnComboBox.Items.Add(string.Empty);
				}else{
					col.ColumnComboBox.Items.Add(s);
				}
			}
			col.ColumnComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
		}

		private void chkAllBases_CheckedChanged(object sender, System.EventArgs e) {
			_grid.SuspendLayout();
			for(int i=_dataTable.Rows.Count-1; i>=0; i--){
				DataRow rw = _dataTable.Rows[i];
				rw[COLUMN_FIELDNAME_BASE] = chkAllBases.Checked;
				//uncheck dependents if needed
				if( ! chkAllBases.Checked){
                    rw[COLUMN_FIELDNAME_USER] = false;
                    rw[COLUMN_FIELDNAME_COLLECTION] = false;
					chkAllExtended.Checked = false;
					chkAllCollections.Checked = false;
				}
			}
			_grid.ResumeLayout();
			MarkSettingsDirty();
		}

		private void chkAllExtended_CheckedChanged(object sender, System.EventArgs e) {
			_grid.SuspendLayout();
			for(int i=_dataTable.Rows.Count-1; i>=0; i--){
				DataRow rw = _dataTable.Rows[i];
				rw[COLUMN_FIELDNAME_USER] = chkAllExtended.Checked;
				if(chkAllExtended.Checked){
					chkAllBases.Checked = true;
                    rw[COLUMN_FIELDNAME_BASE] = true;
				}
				//uncheck dependents if needed
				if( ! chkAllExtended.Checked){
                    rw[COLUMN_FIELDNAME_COLLECTION] = false;
					chkAllCollections.Checked = false;
				}
			}	
			_grid.ResumeLayout();
			MarkSettingsDirty();
		}

		private void chkAllCollections_CheckedChanged(object sender, System.EventArgs e) {
			_grid.SuspendLayout();
			for(int i=_dataTable.Rows.Count-1; i>=0; i--){
				DataRow rw = _dataTable.Rows[i];
				rw[COLUMN_FIELDNAME_COLLECTION] = chkAllCollections.Checked;
				if(chkAllCollections.Checked){
					rw[COLUMN_FIELDNAME_BASE] = true;
					rw[COLUMN_FIELDNAME_USER] = true;
					chkAllBases.Checked = true;
					chkAllExtended.Checked = true;
				}
			}		
			_grid.ResumeLayout();
			MarkSettingsDirty();
		}

		private void chkSQLCustomText_CheckedChanged(object sender, System.EventArgs e) {
			txtSQLNameExample.Enabled = chkSQLCustomText.Checked;
			UpdateSQLExampleName();	
		}

		private void chkSQLDate_CheckedChanged(object sender, System.EventArgs e) {
			UpdateSQLExampleName();
		}

		private void chkSQLTime_CheckedChanged(object sender, System.EventArgs e) {
			UpdateSQLExampleName();		
		}

		private void UpdateSQLExampleName(){
            lblSQLNameExampleValue.Text = GetFinalStoredProcText() + "GetByPrimaryKey"; ;
		}

		private string GetFinalStoredProcText(){
			DateTime now = DateTime.Now;
			string storedProcNameDate = string.Empty;
            string storedProcNameTime = string.Empty;
			if(chkSQLDate.Checked) storedProcNameDate = now.ToString("yyMMdd_");
			if(chkSQLTime.Checked) storedProcNameTime = now.ToString("HHmm_");
            string rtnString = "dl_"
                + storedProcNameDate
                + storedProcNameTime;
            if (chkSQLCustomText.Checked && txtSQLNameExample.Text.Length>0) {
                rtnString += (txtSQLNameExample.Text + "_");
            }
			return rtnString;
		}

		private void txtSQLNameExample_TextChanged(object sender, System.EventArgs e) {
            txtSQLNameExample.Text = txtSQLNameExample.Text.Trim();
			if(! Regex.IsMatch(txtSQLNameExample.Text, @"^([a-zA-Z\d_\-]+)$") ) {
				if(txtSQLNameExample.Text.Length>0){
					txtSQLNameExample.Text = txtSQLNameExample.Text.Substring(0,txtSQLNameExample.Text.Length-1);
					MessageBox.Show("The Custom Text part of a stored procedure name can only include letters, numbers, underscores and dashes.");
					txtSQLNameExample.Select(txtSQLNameExample.Text.Length,0);
					return;
				}
			}
            UpdateSQLExampleName();	
		}

		private void mnuFileSave_Click(object sender, System.EventArgs e) {
			SaveFile();
		}

		private void mnuFileOpen_Click(object sender, System.EventArgs e) {
			WarnIfNotSaved();
			try{
				string path = string.Empty;

				openFileDialog1.Filter = "DataLayer Project Files (*.dlp)|*.dlp";
				DialogResult res = openFileDialog1.ShowDialog();

				if(res==DialogResult.OK){
					path = openFileDialog1.FileName;

					IFormatter formatter = new BinaryFormatter();
					Stream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
					Settings newSettings = (Settings) formatter.Deserialize(stream);
					stream.Close();		


					newSettings.FilePath = path;//in case they have manually moved the file from where it was saved

					if(VerifyFileMatchesDBInfo(newSettings)){
                        long found = PopulateGridFromSettings(newSettings);

						if(found < newSettings.TableCount){
							string msg = "One or more tables in the project no longer exist.  They have been removed from the project.";
							MessageBox.Show(this, msg, "Table Not Found", MessageBoxButtons.OK,MessageBoxIcon.Warning );
						}
						//finally 
						_settings = newSettings;
						mnuFileClose.Enabled = true;
						mnuFileSave.Enabled = true;
						mnuFileSaveAs.Enabled = true;

						MarkSettingsClean();
						this.Text = this.Text = _appTitle + " (v " + _appVersion + ") ["+openFileDialog1.FileName+"]";
					}
				}
			}catch(Exception ex){
				string msg = "Unable to open file.  The file may be damaged.";
				MessageBox.Show(this, msg + "\r\n\r\n" + ex.Message, 
					"Unable to Open", 
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);				
			}
		}

		/// <summary>
		/// Make sure the file we are opening is for the same db server and db name
		/// </summary>
		/// <param name="newSettings"></param>
		/// <returns></returns>
		private bool VerifyFileMatchesDBInfo(Settings newSettings){
			if(newSettings.DBName.Trim().ToUpper()!=_currentDBName.Trim().ToUpper() 
				|| newSettings.DBServer.Trim().ToUpper()!=_currentDBServer.Trim().ToUpper()){
				string msg = "This file is for a different server/database ("+newSettings.DBServer+ "/"+newSettings.DBName + "). Are you sure you want to continue?";
				DialogResult res = MessageBox.Show(this, msg, 
					"Confirm", 
					MessageBoxButtons.YesNo,
					MessageBoxIcon.Question);	
				if(res==DialogResult.Yes){
					return true;
				}else{
					return false;
				}
			}else{
				return true;
			}
		}

		private void mnuFileClose_Click(object sender, System.EventArgs e) {
			WarnIfNotSaved();
			_settings = null;

			//finally 
			mnuFileClose.Enabled = false;
			mnuFileSave.Enabled = false;
			mnuFileSaveAs.Enabled = false;
			mnuFileOpen.Enabled = true;

			this.Text = this.Text = _appTitle + " (v " + _appVersion + ") [New]";
		}


		private void mnuFileSaveAs_Click(object sender, System.EventArgs e) {
			if(_settings!=null){
				if(_settings.FilePath!=string.Empty){
					saveFileDialog1.InitialDirectory = new FileInfo(_settings.FilePath).DirectoryName;
				}
			}
			_settings = BuildSettingsFromGrid();
			saveFileDialog1.Filter = "DataLayer Project Files (*.dlp)|*.dlp";
			saveFileDialog1.AddExtension = true;
			DialogResult res = saveFileDialog1.ShowDialog();
			if(res==DialogResult.OK) {
				SaveFile(saveFileDialog1.FileName);
				_settings.FilePath = saveFileDialog1.FileName;
				this.Text = _appTitle + " (v " + _appVersion + ") [" + saveFileDialog1.FileName + "]";
			}
		}


		private void SaveFile(){
			if(_settings==null){
				mnuFileSaveAs_Click(null,null);
			}else{
				_settings = BuildSettingsFromGrid();
				SaveFile(_settings.FilePath);
			}
		}

		private void mnuFileExit_Click(object sender, System.EventArgs e) {
			if(ConfirmExit()){
				Application.Exit();
			}
		}

		private void WarnIfNotSaved(){
			if(_bSettingsDirty){
				string msg = "Do you want to save your changes?";
				DialogResult res = MessageBox.Show(this, msg, "Save Project?", MessageBoxButtons.YesNo);
				if(res==DialogResult.Yes) SaveFile();
			}
		}

		private bool ConfirmExit(){
			if(_bSettingsDirty){
				string msg = "Do you want to save your changes before exiting?";
				DialogResult res = MessageBox.Show(this, msg, "Save Project and Exit?", MessageBoxButtons.YesNoCancel);
				if(res==DialogResult.Yes) {
					SaveFile();
					return true;
				}else if(res==DialogResult.No) {
					return true;
				}else if(res==DialogResult.Cancel) {
					return false;
				}else{
					return false; //should never get here
				}
			}else{
				return true; 
			}
		}


		private void TunaFishForm_Closing(object sender, System.ComponentModel.CancelEventArgs e) {
			if(! ConfirmExit()) e.Cancel = true;
		}

		private void SaveFile(string filePath){
			try{
				IFormatter formatter = new BinaryFormatter();
				Stream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
				formatter.Serialize(stream, _settings);
				stream.Close();
				MarkSettingsClean();
			}catch(Exception ex){
				MessageBox.Show(this, ex.Message, "Unable to Save", MessageBoxButtons.OK);
			}
		}

		private void MarkSettingsDirty(){
			_bSettingsDirty = true;
			if( ! this.Text.EndsWith("  *"))
				this.Text = this.Text + "  *";
		}

		private void MarkSettingsClean(){
			_bSettingsDirty = false;
			if( this.Text.EndsWith("  *"))
				this.Text = this.Text.Substring(0,this.Text.Length-3);
		}

		private void HandleGridComboBoxChanged(object sender, EventArgs e) {
			MarkSettingsDirty();
		}

		private void btnSQL2kLockingHints_Click(object sender, System.EventArgs e) {
			string select = (string) _grid[0,COLUMN_INDEX_SQL2K_LOCK_HINT_SELECT];
            string update = (string)_grid[0, COLUMN_INDEX_SQL2K_LOCK_HINT_UPDATE];
            string insert = (string)_grid[0, COLUMN_INDEX_SQL2K_LOCK_HINT_INSERT];
            string delete = (string)_grid[0, COLUMN_INDEX_SQL2K_LOCK_HINT_DELETE];

			for(int i=0; i<_dataTable.Rows.Count; i++){
				DataRow rw = _dataTable.Rows[i];
				rw[_dataTable.Columns[COLUMN_FIELDNAME_SQL2K_LOCK_HINT_SELECT]] = select;
				rw[_dataTable.Columns[COLUMN_FIELDNAME_SQL2K_LOCK_HINT_UPDATE]] = update;
				rw[_dataTable.Columns[COLUMN_FIELDNAME_SQL2K_LOCK_HINT_INSERT]] = insert;
				rw[_dataTable.Columns[COLUMN_FIELDNAME_SQL2K_LOCK_HINT_DELETE]] = delete;
			}
		}

		#region Handler for catching edits to the class name in the grid
		private void HandleClassNameChanges(object sender, EventArgs e) {
			MarkSettingsDirty();
		}
		#endregion Handler for catching edits to the class name in the grid

		#region Handler for catching the bool changes in grid
		//see 5.45 at http://www.syncfusion.com/FAQ/WinForms/FAQ_c44c.asp#q758q

		private void HandleBoolChanges(object sender, BoolValueChangedEventArgs e) {
			//string s = string.Format("Bool Changes: row {0}, col {1}   value {2}", e.Row, e.Column, e.BoolValue);
			//Console.WriteLine(s);
			if(e.Column == COLUMN_INDEX_COLLECTION & e.BoolValue){
				_grid[e.Row, COLUMN_INDEX_USER] = true;
				_grid[e.Row, COLUMN_INDEX_BASE] = true;
			}
			if(e.Column == COLUMN_INDEX_USER & e.BoolValue){
				_grid[e.Row, COLUMN_INDEX_BASE] = true;
			}
			if(e.Column == COLUMN_INDEX_BASE & ! e.BoolValue){
				_grid[e.Row, COLUMN_INDEX_USER] = false;
				_grid[e.Row, COLUMN_INDEX_COLLECTION] = false;
				//chkAllBases.Checked = false;
			}
			if(e.Column == COLUMN_INDEX_USER & ! e.BoolValue){
				_grid[e.Row, COLUMN_INDEX_COLLECTION] = false;
				//chkAllExtended.Checked = false;
			}
			if(e.Column == COLUMN_INDEX_COLLECTION & ! e.BoolValue){
				//chkAllCollections.Checked = false;
			}

			MarkSettingsDirty();
		}
		#endregion
	
	}//End of Class

	#region Adding the new event for BoolValueChanged
	//see 5.45 at http://www.syncfusion.com/FAQ/WinForms/FAQ_c44c.asp#q758q

	public delegate void BoolValueChangedEventHandler(object sender, BoolValueChangedEventArgs e);

	public class BoolValueChangedEventArgs : EventArgs {
		private int _column;
		private int _row;
		private bool _value;

		public BoolValueChangedEventArgs(int row, int col, bool val) {
			_row = row;
			_column = col;
			_value = val;
		}

		public int Column {
			get{ return _column;}
			set{ _column = value;}
		}
		public int Row {
			get{ return _row;}
			set{ _row = value;}
		}
		public bool BoolValue {
			get{ return _value;}
			set{ _value = value;}
		}
	}

	#endregion

	#region Derived ColumnStyle with a BoolValueChanged event exposed
	//see 5.45 at http://www.syncfusion.com/FAQ/WinForms/FAQ_c44c.asp#q758q

	public class MyDataGridBoolColumn: DataGridBoolColumn {
		public event BoolValueChangedEventHandler BoolValueChanged;
		
		bool saveValue;
		int saveRow ;
		bool lockValue;
		bool beingEdited;
		int _column;
		public const int VK_SPACE = 32 ;// 0x20

		[System.Runtime.InteropServices.DllImport("user32.dll")]
		static extern short GetKeyState(int nVirtKey);

		public MyDataGridBoolColumn(int column) {
			saveValue = false;
			saveRow = -1;
			lockValue = false;
			beingEdited = false;
			_column = column;
		}

		protected override void Edit(System.Windows.Forms.CurrencyManager source, int rowNum, System.Drawing.Rectangle bounds, bool readOnly, string instantText, bool cellIsVisible) {
			lockValue = true;
			beingEdited = true;
			saveRow = rowNum;
			saveValue = (bool) base.GetColumnValueAtRow(source, rowNum);
			base.Edit(source, rowNum,  bounds, readOnly, instantText, cellIsVisible);
			
		}

		
		protected  override void Paint(System.Drawing.Graphics g, System.Drawing.Rectangle bounds, System.Windows.Forms.CurrencyManager source, int rowNum, System.Drawing.Brush backBrush, System.Drawing.Brush foreBrush, bool alignToRight) {
			Point mousePos = this.DataGridTableStyle.DataGrid.PointToClient(Control.MousePosition);
			DataGrid dg = this.DataGridTableStyle.DataGrid;
			bool isClickInCell = ((Control.MouseButtons == MouseButtons.Left) && 
				dg.GetCellBounds(dg.CurrentCell).Contains(mousePos) );

			bool changing = dg.Focused && ( isClickInCell 
				|| GetKeyState(VK_SPACE) < 0 ); // or spacebar
			
			if(!lockValue && beingEdited && changing && saveRow == rowNum) {
				
				saveValue = !saveValue;
				lockValue = false;

				//fire the event
				if(BoolValueChanged != null) {
					BoolValueChangedEventArgs e = new BoolValueChangedEventArgs(rowNum, _column, saveValue);
					BoolValueChanged(this, e);
				}
			}
			if(saveRow == rowNum)
				lockValue = false;	
	
			base.Paint( g, bounds, source, rowNum, backBrush, foreBrush, alignToRight);
		}

		protected override bool Commit(System.Windows.Forms.CurrencyManager dataSource, int rowNum) {
			lockValue = true;
			beingEdited = false;
			return base.Commit(dataSource, rowNum);
		}
	}
	#endregion

	#region Custom Column - DataGridComboBoxColumn
	public delegate void ComboValueChanged( int changingRow, object newValue );


	// Step 1. Derive a custom column style from DataGridTextBoxColumn
	//	a) add a ComboBox member
	//  b) track when the combobox has focus in Enter and Leave events
	//  c) override Edit to allow the ComboBox to replace the TextBox
	//  d) override Commit to save the changed data
	public class DataGridComboBoxColumn : DataGridTextBoxColumn {
		public NoKeyUpCombo ColumnComboBox = null;
		private System.Windows.Forms.CurrencyManager _source = null;
		private int _rowNum;
		private bool _isEditing = false;
		ComboValueChanged _valueChanging;
		
		public DataGridComboBoxColumn(ComboValueChanged valueChanging) : base() {
			_valueChanging = valueChanging;
			ColumnComboBox = new NoKeyUpCombo();
		
			ColumnComboBox.Leave += new EventHandler(LeaveComboBox);
			//			ColumnComboBox.Enter += new EventHandler(ComboMadeCurrent);
			ColumnComboBox.SelectedIndexChanged += new System.EventHandler(ComboIndexChanged);
			ColumnComboBox.SelectionChangeCommitted += new System.EventHandler(ComboStartEditing);
			
		}
		
		private void ComboStartEditing(object sender, EventArgs e) {
			_isEditing = true;
			base.ColumnStartedEditing((Control) sender);
		}
		
		private void ComboIndexChanged(object sender, EventArgs e) {
			_valueChanging(_rowNum , ColumnComboBox.Text); 	
		}

		//		private void ComboMadeCurrent(object sender, EventArgs e)
		//		{
		//			//_isEditing = true; 	
		//		}
		
		private void LeaveComboBox(object sender, EventArgs e) {
			if(_isEditing) {
				SetColumnValueAtRow(_source, _rowNum, ColumnComboBox.Text);
				_isEditing = false;
				Invalidate();
			}
			ColumnComboBox.Hide();
			
			
		}

		protected override void Edit(System.Windows.Forms.CurrencyManager source, int rowNum, System.Drawing.Rectangle bounds, bool readOnly, string instantText, bool cellIsVisible) {
	

			base.Edit(source,rowNum, bounds, readOnly, instantText , cellIsVisible);

			_rowNum = rowNum;
			_source = source;
		
			ColumnComboBox.Parent = this.TextBox.Parent;
			ColumnComboBox.Location = this.TextBox.Location;
			ColumnComboBox.Size = new Size(this.TextBox.Size.Width, ColumnComboBox.Size.Height);
			ColumnComboBox.SelectedIndexChanged -= new System.EventHandler(ComboIndexChanged);
			ColumnComboBox.Text =  this.TextBox.Text;
			ColumnComboBox.SelectedIndexChanged += new System.EventHandler(ComboIndexChanged);

			this.TextBox.Visible = false;
			ColumnComboBox.Visible = true;
			ColumnComboBox.BringToFront();
			ColumnComboBox.Focus();	
		}

		protected override bool Commit(System.Windows.Forms.CurrencyManager dataSource, int rowNum) {
			if(_isEditing) {
				_isEditing = false;
				SetColumnValueAtRow(dataSource, rowNum, ColumnComboBox.Text);
			}
			return true;
		}

	
	}

	public class NoKeyUpCombo : ComboBox {
		const int WM_KEYUP = 0x101;
		protected override void WndProc(ref System.Windows.Forms.Message m) {
			if(m.Msg == WM_KEYUP) {
				//ignore keyup to avoid problem with tabbing & dropdownlist;
				return;
			}
			base.WndProc(ref m);
		}
	}
	#endregion Custom Column - DataGridComboBoxColumn

} //End of Namespace
