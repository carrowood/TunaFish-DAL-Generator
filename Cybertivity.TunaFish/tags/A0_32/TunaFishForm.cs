using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using Microsoft.Win32;

using Cybertivity;
using Cybertivity.Data;
using Cybertivity.Data.Management.Common;
using Cybertivity.Data.Management.Sql2k;
using Cybertivity.TunaFish.DBSupport;
using Cybertivity.TunaFish.Common;
using Cybertivity.TunaFish.CodeGen;

namespace Cybertivity.TunaFish {
	/// <summary>
	/// 
	/// </summary>
	public class TunaFishForm : System.Windows.Forms.Form {

#region " Member Variables "
		static internal System.Diagnostics.FileVersionInfo _appVersionInfo =
			System.Diagnostics.FileVersionInfo.GetVersionInfo
			(System.Reflection.Assembly.GetExecutingAssembly().Location);

		static private string _appTitle =
			_appVersionInfo.ProductName.Trim();
		static private string _appVersion =
			_appVersionInfo.FileMajorPart.ToString() +
			"." + _appVersionInfo.FileMinorPart.ToString();
		static private string _appKey =
			@"Software\Cybertivity\" + _appTitle;
		static private string _appVersionKey =
			@"Software\Cybertivity\" + _appTitle + @"\(" + _appVersion + @")";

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
		private System.Windows.Forms.MenuItem mnuFile;
		private System.Windows.Forms.MenuItem mnuFileOpen;
		private System.Windows.Forms.MenuItem mnuFileClose;
		private System.Windows.Forms.MenuItem mnuFileSave;
		private System.Windows.Forms.MenuItem mnuFileSaveAs;
		private System.Windows.Forms.MenuItem mnuTables;
		private System.Windows.Forms.Panel pnlSql2kTablesViews;
		private System.Windows.Forms.MainMenu mnuMain;
		private System.Windows.Forms.Panel pnlDatabaseOptions;
		private System.Windows.Forms.TabPage tabDatabaseOptions;
		private System.Windows.Forms.TabPage tabCodeOptions;
		private System.Windows.Forms.TabPage tabStoredProcs;
		private System.Windows.Forms.Panel pnlCodeOptions;
		private System.Windows.Forms.Panel pnlStoredProcs;
		private System.Windows.Forms.Panel pnlDatabaseOptionsLeft;
		private System.Windows.Forms.Panel pnlDatabaseOptionsRight;
		private System.Windows.Forms.MenuItem mnuGridBaseOn;
		private System.Windows.Forms.MenuItem mnuGridUserOn;
		private System.Windows.Forms.MenuItem mnuGridCollectionOn;
		private System.Windows.Forms.MenuItem mnuGridCollectionOff;
		private System.Windows.Forms.MenuItem mnuGridSelectAll;
		private System.Windows.Forms.MenuItem mnuTablesBaseOn;
		private System.Windows.Forms.MenuItem mnuTablesUserOn;
		private System.Windows.Forms.MenuItem mnuTablesCollectionOn;
		private System.Windows.Forms.MenuItem mnuTablesSelectAll;
		private System.Windows.Forms.MenuItem mnuTablesCollectionOff;
		private System.Windows.Forms.MenuItem mnuGridLine2;
		private System.Windows.Forms.MenuItem mnuFileLine1;
		private System.Windows.Forms.MenuItem mnuTablesLine2;
		private System.Windows.Forms.MenuItem mnuTablesLine1;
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
		private System.Windows.Forms.CheckBox cbCSharp;
		private System.Windows.Forms.GroupBox gbLanguages;
		private System.Windows.Forms.MenuItem mnuTablesAllOff;
		private System.Windows.Forms.MenuItem mnuTablesLine3;
		private System.Windows.Forms.Panel pnlOutput;
		private System.Windows.Forms.CheckBox chkIgnoreSQL2KReplicationObjects;
		private System.Windows.Forms.TextBox txtOutputDirectory;
		private PersistWindowState m_windowState;
		private System.Windows.Forms.Panel pnlOutputControls;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.TextBox txtOutputResults;

		//these exist so we do not have to create a string everytime we reference
		//a column; 
		private const string COLUMN_FIELDNAME_USER			= "UserClass";
		private const string COLUMN_FIELDNAME_BASE			= "BaseClass";
		private const string COLUMN_FIELDNAME_COLLECTION	= "CollectionClass";
		private const string COLUMN_FIELDNAME_TABLE			= "Table Name";
		private const string COLUMN_FIELDNAME_CLASS			= "ClassName";
		private const int COLUMN_INDEX_USER					= 3;
		private const int COLUMN_INDEX_BASE					= 2;
		private const int COLUMN_INDEX_COLLECTION			= 4;
		private const int COLUMN_INDEX_TABLE				= 0;
		private const int COLUMN_INDEX_CLASS				= 1;
		private System.Windows.Forms.GroupBox gbCaching;
		private System.Windows.Forms.CheckBox cbUseCaching;
		private System.Windows.Forms.NumericUpDown udCacheMaxItems;
		private System.Windows.Forms.NumericUpDown udCacheStaleInterval;
		private System.Windows.Forms.Label lblCacheMaxItems;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.CheckBox cbUsePopularCaching;
		private System.Windows.Forms.DataGrid _grid;
		private DataTable _dataTable = null;
		private DataView _dataView = null; 
		private DataGridTableStyle _tableStyle = null;
		private const string TABLE_NAME = "Tables";
		private System.Windows.Forms.CheckBox chkAllBases;
		private System.Windows.Forms.CheckBox chkAllExtended;
		private System.Windows.Forms.CheckBox chkAllCollections;
		private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
	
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

			this.Text = _appTitle + " (v " + _appVersion + ")";

			_dataTable = CreateDataTable();

			this.ReadAppSettings();

			if (this.cmbSql2kServer.Text.Length == 0)
				this.cmbSql2kServer.Text = "(local)";			

			if (_dataTable.Rows.Count == 0)	SetGridMenus(false);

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
			cbCSharp.Checked  = Convert.ToBoolean((string)key.GetValue("cbCSharp", "true"));
			cbUseCaching.Checked  = Convert.ToBoolean((string)key.GetValue("cbUseCaching", "true"));
			cbUsePopularCaching.Checked =  Convert.ToBoolean((string)key.GetValue("cbUsePopularCaching", "true"));
			udCacheMaxItems.Value = Convert.ToInt32((string)key.GetValue("udCacheMaxItems", "100"));
			udCacheStaleInterval.Value = Convert.ToInt32((string)key.GetValue("udCacheStaleInterval", "3"));
		}

		private void SaveState(object sender, RegistryKey key) {
			// save additional state information to registry
			key.SetValue("txtOutputDirectory", txtOutputDirectory.Text);
			key.SetValue("txtNamespace", txtNamespace.Text);
			key.SetValue("txtSql2kLoginName", txtSql2kLoginName.Text);
			key.SetValue("chkIgnoreSQL2KReplicationObjects", chkIgnoreSQL2KReplicationObjects.Checked);
			key.SetValue("cbCSharp", cbCSharp.Checked);
			key.SetValue("cbUseCaching", cbUseCaching.Checked);
			key.SetValue("cbUsePopularCaching", cbUsePopularCaching.Checked);
			key.SetValue("udCacheMaxItems", udCacheMaxItems.Value);
			key.SetValue("udCacheStaleInterval", udCacheStaleInterval.Value);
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
			this.chkAllCollections = new System.Windows.Forms.CheckBox();
			this.chkAllExtended = new System.Windows.Forms.CheckBox();
			this.chkAllBases = new System.Windows.Forms.CheckBox();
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
			this.pnlDatabaseOptionsLeft = new System.Windows.Forms.Panel();
			this.pnlDatabaseOptionsRight = new System.Windows.Forms.Panel();
			this._grid = new System.Windows.Forms.DataGrid();
			this.pnlDatabaseOptions = new System.Windows.Forms.Panel();
			this.mnuMain = new System.Windows.Forms.MainMenu();
			this.mnuFile = new System.Windows.Forms.MenuItem();
			this.mnuFileOpen = new System.Windows.Forms.MenuItem();
			this.mnuFileClose = new System.Windows.Forms.MenuItem();
			this.mnuFileLine1 = new System.Windows.Forms.MenuItem();
			this.mnuFileSave = new System.Windows.Forms.MenuItem();
			this.mnuFileSaveAs = new System.Windows.Forms.MenuItem();
			this.mnuTables = new System.Windows.Forms.MenuItem();
			this.mnuTablesAllOff = new System.Windows.Forms.MenuItem();
			this.mnuTablesLine1 = new System.Windows.Forms.MenuItem();
			this.mnuTablesBaseOn = new System.Windows.Forms.MenuItem();
			this.mnuTablesUserOn = new System.Windows.Forms.MenuItem();
			this.mnuTablesLine2 = new System.Windows.Forms.MenuItem();
			this.mnuTablesCollectionOn = new System.Windows.Forms.MenuItem();
			this.mnuTablesCollectionOff = new System.Windows.Forms.MenuItem();
			this.mnuTablesLine3 = new System.Windows.Forms.MenuItem();
			this.mnuTablesSelectAll = new System.Windows.Forms.MenuItem();
			this.tbctlMain = new System.Windows.Forms.TabControl();
			this.tabDatabaseOptions = new System.Windows.Forms.TabPage();
			this.tabCodeOptions = new System.Windows.Forms.TabPage();
			this.pnlCodeOptions = new System.Windows.Forms.Panel();
			this.gbCaching = new System.Windows.Forms.GroupBox();
			this.label1 = new System.Windows.Forms.Label();
			this.lblCacheMaxItems = new System.Windows.Forms.Label();
			this.udCacheStaleInterval = new System.Windows.Forms.NumericUpDown();
			this.udCacheMaxItems = new System.Windows.Forms.NumericUpDown();
			this.cbUsePopularCaching = new System.Windows.Forms.CheckBox();
			this.cbUseCaching = new System.Windows.Forms.CheckBox();
			this.gbLanguages = new System.Windows.Forms.GroupBox();
			this.cbCSharp = new System.Windows.Forms.CheckBox();
			this.txtNamespace = new System.Windows.Forms.TextBox();
			this.lblNamespace = new System.Windows.Forms.Label();
			this.tabStoredProcs = new System.Windows.Forms.TabPage();
			this.pnlStoredProcs = new System.Windows.Forms.Panel();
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
			this.tbctlServerTypes.SuspendLayout();
			this.tabSql2k.SuspendLayout();
			this.pnlSql2kTablesViews.SuspendLayout();
			this.pnlSql2kLoginOptions.SuspendLayout();
			this.pnlDatabaseOptionsLeft.SuspendLayout();
			this.pnlDatabaseOptionsRight.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
			this.pnlDatabaseOptions.SuspendLayout();
			this.tbctlMain.SuspendLayout();
			this.tabDatabaseOptions.SuspendLayout();
			this.tabCodeOptions.SuspendLayout();
			this.pnlCodeOptions.SuspendLayout();
			this.gbCaching.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.udCacheStaleInterval)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.udCacheMaxItems)).BeginInit();
			this.gbLanguages.SuspendLayout();
			this.tabStoredProcs.SuspendLayout();
			this.tabOutput.SuspendLayout();
			this.pnlOutput.SuspendLayout();
			this.pnlOutputControls.SuspendLayout();
			this.panel1.SuspendLayout();
			this.pnlMain.SuspendLayout();
			this.SuspendLayout();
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
			this.tbctlServerTypes.Size = new System.Drawing.Size(224, 313);
			this.tbctlServerTypes.TabIndex = 1;
			// 
			// tabSql2k
			// 
			this.tabSql2k.Controls.Add(this.chkAllCollections);
			this.tabSql2k.Controls.Add(this.chkAllExtended);
			this.tabSql2k.Controls.Add(this.chkAllBases);
			this.tabSql2k.Controls.Add(this.chkIgnoreSQL2KReplicationObjects);
			this.tabSql2k.Controls.Add(this.pnlSql2kTablesViews);
			this.tabSql2k.Controls.Add(this.pnlSql2kLoginOptions);
			this.tabSql2k.Controls.Add(this.btnSql2kEnumerateServers);
			this.tabSql2k.Controls.Add(this.cmbSql2kServer);
			this.tabSql2k.Controls.Add(this.lblSql2kDatabase);
			this.tabSql2k.Controls.Add(this.cmbSql2kDatabase);
			this.tabSql2k.Location = new System.Drawing.Point(4, 22);
			this.tabSql2k.Name = "tabSql2k";
			this.tabSql2k.Size = new System.Drawing.Size(216, 287);
			this.tabSql2k.TabIndex = 0;
			this.tabSql2k.Text = "Sql2k";
			// 
			// chkAllCollections
			// 
			this.chkAllCollections.Enabled = false;
			this.chkAllCollections.Location = new System.Drawing.Point(8, 255);
			this.chkAllCollections.Name = "chkAllCollections";
			this.chkAllCollections.Size = new System.Drawing.Size(192, 24);
			this.chkAllCollections.TabIndex = 12;
			this.chkAllCollections.Text = "Select all Collection classes";
			this.chkAllCollections.CheckedChanged += new System.EventHandler(this.chkAllCollections_CheckedChanged);
			// 
			// chkAllExtended
			// 
			this.chkAllExtended.Enabled = false;
			this.chkAllExtended.Location = new System.Drawing.Point(8, 230);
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
			this.chkAllBases.Location = new System.Drawing.Point(8, 205);
			this.chkAllBases.Name = "chkAllBases";
			this.chkAllBases.Size = new System.Drawing.Size(152, 24);
			this.chkAllBases.TabIndex = 10;
			this.chkAllBases.Text = "Select all Base classes";
			this.chkAllBases.CheckedChanged += new System.EventHandler(this.chkAllBases_CheckedChanged);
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
			this.rbSql2kTablesAndViews.Checked = true;
			this.rbSql2kTablesAndViews.Location = new System.Drawing.Point(160, 0);
			this.rbSql2kTablesAndViews.Name = "rbSql2kTablesAndViews";
			this.rbSql2kTablesAndViews.Size = new System.Drawing.Size(56, 20);
			this.rbSql2kTablesAndViews.TabIndex = 2;
			this.rbSql2kTablesAndViews.TabStop = true;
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
			this.rbSql2kTables.Location = new System.Drawing.Point(8, 0);
			this.rbSql2kTables.Name = "rbSql2kTables";
			this.rbSql2kTables.Size = new System.Drawing.Size(56, 20);
			this.rbSql2kTables.TabIndex = 0;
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
			this.txtSql2kPassword.AutoSize = false;
			this.txtSql2kPassword.Enabled = false;
			this.txtSql2kPassword.Location = new System.Drawing.Point(100, 68);
			this.txtSql2kPassword.Name = "txtSql2kPassword";
			this.txtSql2kPassword.PasswordChar = '*';
			this.txtSql2kPassword.Size = new System.Drawing.Size(112, 20);
			this.txtSql2kPassword.TabIndex = 5;
			this.txtSql2kPassword.Text = "";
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
			this.txtSql2kLoginName.AutoSize = false;
			this.txtSql2kLoginName.Enabled = false;
			this.txtSql2kLoginName.Location = new System.Drawing.Point(100, 48);
			this.txtSql2kLoginName.Name = "txtSql2kLoginName";
			this.txtSql2kLoginName.Size = new System.Drawing.Size(112, 20);
			this.txtSql2kLoginName.TabIndex = 2;
			this.txtSql2kLoginName.Text = "";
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
			this.btnSql2kEnumerateServers.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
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
			this.cmbSql2kServer.Text = "(local)";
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
			// pnlDatabaseOptionsLeft
			// 
			this.pnlDatabaseOptionsLeft.Controls.Add(this.tbctlServerTypes);
			this.pnlDatabaseOptionsLeft.Dock = System.Windows.Forms.DockStyle.Left;
			this.pnlDatabaseOptionsLeft.DockPadding.Bottom = 4;
			this.pnlDatabaseOptionsLeft.DockPadding.Left = 4;
			this.pnlDatabaseOptionsLeft.DockPadding.Top = 4;
			this.pnlDatabaseOptionsLeft.Location = new System.Drawing.Point(0, 0);
			this.pnlDatabaseOptionsLeft.Name = "pnlDatabaseOptionsLeft";
			this.pnlDatabaseOptionsLeft.Size = new System.Drawing.Size(228, 321);
			this.pnlDatabaseOptionsLeft.TabIndex = 2;
			// 
			// pnlDatabaseOptionsRight
			// 
			this.pnlDatabaseOptionsRight.Controls.Add(this._grid);
			this.pnlDatabaseOptionsRight.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlDatabaseOptionsRight.DockPadding.All = 4;
			this.pnlDatabaseOptionsRight.Location = new System.Drawing.Point(228, 0);
			this.pnlDatabaseOptionsRight.Name = "pnlDatabaseOptionsRight";
			this.pnlDatabaseOptionsRight.Size = new System.Drawing.Size(380, 321);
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
			this._grid.Size = new System.Drawing.Size(372, 313);
			this._grid.TabIndex = 0;
			// 
			// pnlDatabaseOptions
			// 
			this.pnlDatabaseOptions.Controls.Add(this.pnlDatabaseOptionsRight);
			this.pnlDatabaseOptions.Controls.Add(this.pnlDatabaseOptionsLeft);
			this.pnlDatabaseOptions.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlDatabaseOptions.Location = new System.Drawing.Point(0, 0);
			this.pnlDatabaseOptions.Name = "pnlDatabaseOptions";
			this.pnlDatabaseOptions.Size = new System.Drawing.Size(608, 321);
			this.pnlDatabaseOptions.TabIndex = 4;
			// 
			// mnuMain
			// 
			this.mnuMain.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
																					this.mnuFile,
																					this.mnuTables});
			// 
			// mnuFile
			// 
			this.mnuFile.Index = 0;
			this.mnuFile.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
																					this.mnuFileOpen,
																					this.mnuFileClose,
																					this.mnuFileLine1,
																					this.mnuFileSave,
																					this.mnuFileSaveAs});
			this.mnuFile.Text = "&File";
			// 
			// mnuFileOpen
			// 
			this.mnuFileOpen.Index = 0;
			this.mnuFileOpen.Text = "&Open";
			// 
			// mnuFileClose
			// 
			this.mnuFileClose.Index = 1;
			this.mnuFileClose.Text = "&Close";
			// 
			// mnuFileLine1
			// 
			this.mnuFileLine1.Index = 2;
			this.mnuFileLine1.Text = "-";
			// 
			// mnuFileSave
			// 
			this.mnuFileSave.Index = 3;
			this.mnuFileSave.Text = "&Save";
			// 
			// mnuFileSaveAs
			// 
			this.mnuFileSaveAs.Index = 4;
			this.mnuFileSaveAs.Text = "Save &As";
			// 
			// mnuTables
			// 
			this.mnuTables.Index = 1;
			this.mnuTables.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
																					  this.mnuTablesAllOff,
																					  this.mnuTablesLine1,
																					  this.mnuTablesBaseOn,
																					  this.mnuTablesUserOn,
																					  this.mnuTablesLine2,
																					  this.mnuTablesCollectionOn,
																					  this.mnuTablesCollectionOff,
																					  this.mnuTablesLine3,
																					  this.mnuTablesSelectAll});
			this.mnuTables.Text = "&Tables";
			// 
			// mnuTablesAllOff
			// 
			this.mnuTablesAllOff.Index = 0;
			this.mnuTablesAllOff.Text = "Set All Options Off";
			// 
			// mnuTablesLine1
			// 
			this.mnuTablesLine1.Index = 1;
			this.mnuTablesLine1.Text = "-";
			// 
			// mnuTablesBaseOn
			// 
			this.mnuTablesBaseOn.Index = 2;
			this.mnuTablesBaseOn.Text = "Set Base Classes On";
			// 
			// mnuTablesUserOn
			// 
			this.mnuTablesUserOn.Index = 3;
			this.mnuTablesUserOn.Text = "Set User Classes On";
			// 
			// mnuTablesLine2
			// 
			this.mnuTablesLine2.Index = 4;
			this.mnuTablesLine2.Text = "-";
			// 
			// mnuTablesCollectionOn
			// 
			this.mnuTablesCollectionOn.Index = 5;
			this.mnuTablesCollectionOn.Text = "Set Collections On";
			// 
			// mnuTablesCollectionOff
			// 
			this.mnuTablesCollectionOff.Index = 6;
			this.mnuTablesCollectionOff.Text = "Set Collections Off";
			// 
			// mnuTablesLine3
			// 
			this.mnuTablesLine3.Index = 7;
			this.mnuTablesLine3.Text = "-";
			// 
			// mnuTablesSelectAll
			// 
			this.mnuTablesSelectAll.Index = 8;
			this.mnuTablesSelectAll.Text = "Select &All Rows";
			this.mnuTablesSelectAll.Click += new System.EventHandler(this.mnuGrid_SelectAll);
			// 
			// tbctlMain
			// 
			this.tbctlMain.Controls.Add(this.tabDatabaseOptions);
			this.tbctlMain.Controls.Add(this.tabCodeOptions);
			this.tbctlMain.Controls.Add(this.tabStoredProcs);
			this.tbctlMain.Controls.Add(this.tabOutput);
			this.tbctlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tbctlMain.Location = new System.Drawing.Point(0, 0);
			this.tbctlMain.Name = "tbctlMain";
			this.tbctlMain.SelectedIndex = 0;
			this.tbctlMain.Size = new System.Drawing.Size(616, 347);
			this.tbctlMain.TabIndex = 5;
			// 
			// tabDatabaseOptions
			// 
			this.tabDatabaseOptions.Controls.Add(this.pnlDatabaseOptions);
			this.tabDatabaseOptions.Location = new System.Drawing.Point(4, 22);
			this.tabDatabaseOptions.Name = "tabDatabaseOptions";
			this.tabDatabaseOptions.Size = new System.Drawing.Size(608, 321);
			this.tabDatabaseOptions.TabIndex = 0;
			this.tabDatabaseOptions.Text = "Database";
			// 
			// tabCodeOptions
			// 
			this.tabCodeOptions.Controls.Add(this.pnlCodeOptions);
			this.tabCodeOptions.Location = new System.Drawing.Point(4, 22);
			this.tabCodeOptions.Name = "tabCodeOptions";
			this.tabCodeOptions.Size = new System.Drawing.Size(604, 318);
			this.tabCodeOptions.TabIndex = 1;
			this.tabCodeOptions.Text = "Coding Options";
			// 
			// pnlCodeOptions
			// 
			this.pnlCodeOptions.Controls.Add(this.gbCaching);
			this.pnlCodeOptions.Controls.Add(this.gbLanguages);
			this.pnlCodeOptions.Controls.Add(this.txtNamespace);
			this.pnlCodeOptions.Controls.Add(this.lblNamespace);
			this.pnlCodeOptions.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlCodeOptions.Location = new System.Drawing.Point(0, 0);
			this.pnlCodeOptions.Name = "pnlCodeOptions";
			this.pnlCodeOptions.Size = new System.Drawing.Size(604, 318);
			this.pnlCodeOptions.TabIndex = 0;
			// 
			// gbCaching
			// 
			this.gbCaching.Controls.Add(this.label1);
			this.gbCaching.Controls.Add(this.lblCacheMaxItems);
			this.gbCaching.Controls.Add(this.udCacheStaleInterval);
			this.gbCaching.Controls.Add(this.udCacheMaxItems);
			this.gbCaching.Controls.Add(this.cbUsePopularCaching);
			this.gbCaching.Controls.Add(this.cbUseCaching);
			this.gbCaching.Location = new System.Drawing.Point(10, 176);
			this.gbCaching.Name = "gbCaching";
			this.gbCaching.Size = new System.Drawing.Size(584, 136);
			this.gbCaching.TabIndex = 5;
			this.gbCaching.TabStop = false;
			this.gbCaching.Text = "Caching";
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(88, 96);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(400, 23);
			this.label1.TabIndex = 5;
			this.label1.Text = "The number of minutes an item will remain in the cache before it is refreshed.";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// lblCacheMaxItems
			// 
			this.lblCacheMaxItems.Location = new System.Drawing.Point(88, 72);
			this.lblCacheMaxItems.Name = "lblCacheMaxItems";
			this.lblCacheMaxItems.Size = new System.Drawing.Size(320, 23);
			this.lblCacheMaxItems.TabIndex = 4;
			this.lblCacheMaxItems.Text = "The maximum number of instances for each class in the cache";
			this.lblCacheMaxItems.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// udCacheStaleInterval
			// 
			this.udCacheStaleInterval.Location = new System.Drawing.Point(32, 98);
			this.udCacheStaleInterval.Name = "udCacheStaleInterval";
			this.udCacheStaleInterval.Size = new System.Drawing.Size(48, 20);
			this.udCacheStaleInterval.TabIndex = 3;
			// 
			// udCacheMaxItems
			// 
			this.udCacheMaxItems.Location = new System.Drawing.Point(32, 74);
			this.udCacheMaxItems.Maximum = new System.Decimal(new int[] {
																			500,
																			0,
																			0,
																			0});
			this.udCacheMaxItems.Name = "udCacheMaxItems";
			this.udCacheMaxItems.Size = new System.Drawing.Size(48, 20);
			this.udCacheMaxItems.TabIndex = 2;
			// 
			// cbUsePopularCaching
			// 
			this.cbUsePopularCaching.Checked = true;
			this.cbUsePopularCaching.CheckState = System.Windows.Forms.CheckState.Checked;
			this.cbUsePopularCaching.Location = new System.Drawing.Point(32, 46);
			this.cbUsePopularCaching.Name = "cbUsePopularCaching";
			this.cbUsePopularCaching.Size = new System.Drawing.Size(136, 24);
			this.cbUsePopularCaching.TabIndex = 1;
			this.cbUsePopularCaching.Text = "Use Popular Caching";
			// 
			// cbUseCaching
			// 
			this.cbUseCaching.Checked = true;
			this.cbUseCaching.CheckState = System.Windows.Forms.CheckState.Checked;
			this.cbUseCaching.Location = new System.Drawing.Point(32, 18);
			this.cbUseCaching.Name = "cbUseCaching";
			this.cbUseCaching.TabIndex = 0;
			this.cbUseCaching.Text = "Use Caching";
			this.cbUseCaching.CheckedChanged += new System.EventHandler(this.cbUseCaching_CheckedChanged);
			// 
			// gbLanguages
			// 
			this.gbLanguages.Controls.Add(this.cbCSharp);
			this.gbLanguages.Location = new System.Drawing.Point(100, 52);
			this.gbLanguages.Name = "gbLanguages";
			this.gbLanguages.Size = new System.Drawing.Size(204, 48);
			this.gbLanguages.TabIndex = 4;
			this.gbLanguages.TabStop = false;
			this.gbLanguages.Text = "Languages";
			// 
			// cbCSharp
			// 
			this.cbCSharp.Location = new System.Drawing.Point(8, 16);
			this.cbCSharp.Name = "cbCSharp";
			this.cbCSharp.Size = new System.Drawing.Size(88, 24);
			this.cbCSharp.TabIndex = 2;
			this.cbCSharp.Text = "C#";
			// 
			// txtNamespace
			// 
			this.txtNamespace.Location = new System.Drawing.Point(96, 17);
			this.txtNamespace.Name = "txtNamespace";
			this.txtNamespace.Size = new System.Drawing.Size(248, 20);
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
			// tabStoredProcs
			// 
			this.tabStoredProcs.Controls.Add(this.pnlStoredProcs);
			this.tabStoredProcs.Location = new System.Drawing.Point(4, 22);
			this.tabStoredProcs.Name = "tabStoredProcs";
			this.tabStoredProcs.Size = new System.Drawing.Size(604, 318);
			this.tabStoredProcs.TabIndex = 2;
			this.tabStoredProcs.Text = "Stored Procs";
			// 
			// pnlStoredProcs
			// 
			this.pnlStoredProcs.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlStoredProcs.Location = new System.Drawing.Point(0, 0);
			this.pnlStoredProcs.Name = "pnlStoredProcs";
			this.pnlStoredProcs.Size = new System.Drawing.Size(604, 318);
			this.pnlStoredProcs.TabIndex = 0;
			// 
			// tabOutput
			// 
			this.tabOutput.Controls.Add(this.pnlOutput);
			this.tabOutput.Location = new System.Drawing.Point(4, 22);
			this.tabOutput.Name = "tabOutput";
			this.tabOutput.Size = new System.Drawing.Size(604, 318);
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
			this.pnlOutput.Size = new System.Drawing.Size(604, 318);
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
			this.txtOutputResults.Size = new System.Drawing.Size(428, 318);
			this.txtOutputResults.TabIndex = 5;
			this.txtOutputResults.Text = "";
			// 
			// pnlOutputControls
			// 
			this.pnlOutputControls.Controls.Add(this.btnGenerateCode);
			this.pnlOutputControls.Controls.Add(this.lblOutputDirectory);
			this.pnlOutputControls.Controls.Add(this.panel1);
			this.pnlOutputControls.Dock = System.Windows.Forms.DockStyle.Left;
			this.pnlOutputControls.Location = new System.Drawing.Point(0, 0);
			this.pnlOutputControls.Name = "pnlOutputControls";
			this.pnlOutputControls.Size = new System.Drawing.Size(176, 318);
			this.pnlOutputControls.TabIndex = 4;
			// 
			// btnGenerateCode
			// 
			this.btnGenerateCode.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.btnGenerateCode.Location = new System.Drawing.Point(51, 64);
			this.btnGenerateCode.Name = "btnGenerateCode";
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
			this.sbMain.Location = new System.Drawing.Point(0, 347);
			this.sbMain.Name = "sbMain";
			this.sbMain.Size = new System.Drawing.Size(616, 22);
			this.sbMain.TabIndex = 6;
			// 
			// pnlMain
			// 
			this.pnlMain.Controls.Add(this.tbctlMain);
			this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlMain.Location = new System.Drawing.Point(0, 0);
			this.pnlMain.Name = "pnlMain";
			this.pnlMain.Size = new System.Drawing.Size(616, 347);
			this.pnlMain.TabIndex = 7;
			// 
			// TunaFishForm
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.ClientSize = new System.Drawing.Size(616, 369);
			this.Controls.Add(this.pnlMain);
			this.Controls.Add(this.sbMain);
			this.Menu = this.mnuMain;
			this.MinimumSize = new System.Drawing.Size(620, 400);
			this.Name = "TunaFishForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "TunaFish";
			this.tbctlServerTypes.ResumeLayout(false);
			this.tabSql2k.ResumeLayout(false);
			this.pnlSql2kTablesViews.ResumeLayout(false);
			this.pnlSql2kLoginOptions.ResumeLayout(false);
			this.pnlDatabaseOptionsLeft.ResumeLayout(false);
			this.pnlDatabaseOptionsRight.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
			this.pnlDatabaseOptions.ResumeLayout(false);
			this.tbctlMain.ResumeLayout(false);
			this.tabDatabaseOptions.ResumeLayout(false);
			this.tabCodeOptions.ResumeLayout(false);
			this.pnlCodeOptions.ResumeLayout(false);
			this.gbCaching.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.udCacheStaleInterval)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.udCacheMaxItems)).EndInit();
			this.gbLanguages.ResumeLayout(false);
			this.tabStoredProcs.ResumeLayout(false);
			this.tabOutput.ResumeLayout(false);
			this.pnlOutput.ResumeLayout(false);
			this.pnlOutputControls.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.pnlMain.ResumeLayout(false);
			this.ResumeLayout(false);

		}
		#endregion

		private void PopulateTableNames(string[] TableNames) {
			_dataTable.Rows.Clear();
			_dataView = new DataView(_dataTable);

			if (TableNames == null)	return;

			this._grid.SuspendLayout();

			foreach (string tbl in TableNames) {
				TableOptions to = new TableOptions(tbl);
				DataRow rw = _dataTable.NewRow();
				rw[_dataTable.Columns[COLUMN_FIELDNAME_TABLE]] = tbl;
				rw[_dataTable.Columns[COLUMN_FIELDNAME_CLASS]] = StringUtils.DBTableNameToTitleCase(tbl);
				rw[_dataTable.Columns[COLUMN_FIELDNAME_BASE]] = to.GenBaseClass;
				rw[_dataTable.Columns[COLUMN_FIELDNAME_USER]] = to.GenUserClass;
				rw[_dataTable.Columns[COLUMN_FIELDNAME_COLLECTION]] = to.GenCollectionClass;

				_dataTable.Rows.Add(rw);
			}

			sbMain.Text = _dataTable.Rows.Count + " tables loaded";

			_dataView.AllowNew = false;	//remove the "append" row at the end
			_dataView.AllowEdit = true;
			_grid.DataSource=_dataView;
			_grid.ReadOnly = false;
			_grid.RowHeadersVisible = false;  //remove that first grey column
			setGridTableStyle();

			this._grid.ResumeLayout();

			if (_dataTable.Rows.Count > 0){
				this._grid.Select(0) ;
				this.chkAllBases.Enabled = true;
				this.chkAllExtended.Enabled = true;
				this.chkAllCollections.Enabled = true;
				this.chkAllBases.Checked = false;
				this.chkAllExtended.Checked = false;
				this.chkAllCollections.Checked = false;
			}else{
				this.chkAllBases.Enabled = false;
				this.chkAllExtended.Enabled = false;
				this.chkAllCollections.Enabled = false;
				this.chkAllBases.Checked = false;
				this.chkAllExtended.Checked = false;
				this.chkAllCollections.Checked = false;
			}

		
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
				}
				catch (SqlException Ex) {
					MessageBox.Show
						(this, Ex.ToString(),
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
			sbMain.Text = "Finding MS-SQL 2000 servers";
			ArrayList svrsFound = new ArrayList(Sql2k.EnumerateServers());

			foreach (Sql2k.KnownServer kSvr in _knownServers) {
				string svrName = null;
			
				foreach (string lSvr in svrsFound) {
					if (lSvr.ToLower() == kSvr.Name.ToLower())
						svrName = lSvr;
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
				}
				catch (SqlException Ex) {
					MessageBox.Show(
						this,
						Ex.ToString(),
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

			string[] tableNames = GetSQL2KTableNames();
			this.PopulateTableNames(tableNames);

			_dbType = DBType.SQL2K;

			Cursor.Current = originalCursor;
		}

		private String[] GetSQL2KTableNames(Sql2kManager Sql2kMgr){
			string[] tableNames = null;

			bool getTables = rbSql2kTables.Checked || rbSql2kTablesAndViews.Checked;
			bool getViews = rbSql2kViews.Checked || rbSql2kTablesAndViews.Checked;

			if(chkIgnoreSQL2KReplicationObjects.Checked!=true){
				tableNames = Sql2kMgr.EnumerateTables(getTables, getViews, null, null);
			}else{
				tableNames = Sql2kMgr.EnumerateTables(getTables, getViews);
			}
			return tableNames;
		}

		private String[] GetSQL2KTableNames(){
			Sql2kManager Sql2kMgr = GetSql2kManager();
			return GetSQL2KTableNames(Sql2kMgr);
		}

		private Sql2kTableInfoCollection GetSQL2KTableInfoCollection(){
			Sql2kManager Sql2kMgr = GetSql2kManager();
			//			string[] tableNames = GetSQL2KTableNames(Sql2kMgr);
			ArrayList tableNames = GetSelectedTableNames();
			return Sql2kMgr.GetTableInfos(tableNames);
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
				if ( (bool) _grid[i,COLUMN_INDEX_BASE] == true){
					enabled = true;
				}
				if ( (bool) _grid[i,COLUMN_INDEX_USER] == true){
					enabled = true;
				}
				if ( (bool) _grid[i,COLUMN_INDEX_COLLECTION] == true){
					enabled = true;
				}
				if(enabled){
					tables.Add( _grid[i,COLUMN_INDEX_TABLE]);
				}
			}
			

			return tables;
		}

		private void _grid_DataRowsChanged(object sender, System.EventArgs e) {
			if (_dataTable.Rows.Count > 0) {
				//enable all of the table option menus
				SetGridMenus(true);
			}
			else {
				//disable all of the table option menus
				SetGridMenus(false);
			}
		}

		private void SetGridMenus(bool Enable) {
			this.mnuGridBaseOn.Enabled = Enable;
			this.mnuGridUserOn.Enabled = Enable;
			this.mnuGridCollectionOn.Enabled = Enable;
			this.mnuGridCollectionOff.Enabled = Enable;
			this.mnuGridSelectAll.Enabled = Enable;

			this.mnuTables.Enabled = Enable;
		}

		private void mnuGrid_SelectAll(object sender, System.EventArgs e) {
			/*foreach (DataRow dr in _dataTable.Rows) {
				if (!this._grid.SelectedRows.Contains(dr))
					this._grid.SelectedRows.Add(dr);
			}*/
		}

		private void btnChooseDirectory_Click(object sender, System.EventArgs e) {
			if(txtOutputDirectory.Text.Trim().Length<1) txtOutputDirectory.Text = "c:\\" ;
			folderBrowserDialog1.SelectedPath = txtOutputDirectory.Text;
			if(folderBrowserDialog1.ShowDialog() == DialogResult.OK)
				txtOutputDirectory.Text = folderBrowserDialog1.SelectedPath ;
		}

		private TableOptionsCollection buildTOCollectionFromGrid() {
			TableOptionsCollection toCol = new TableOptionsCollection();

			for(int i=0; i<_dataTable.Rows.Count; i++){
				TableOptions to = new TableOptions((string) _grid[i,COLUMN_INDEX_TABLE] );
				to.ClassName			= (string) _grid[i,COLUMN_INDEX_CLASS];
				to.GenCollectionClass	= (bool) _grid[i,COLUMN_INDEX_COLLECTION];
				to.GenBaseClass			= (bool) _grid[i,COLUMN_INDEX_BASE] ;
				to.GenUserClass			= (bool) _grid[i,COLUMN_INDEX_USER];
				toCol.Add((string)_grid[i,COLUMN_INDEX_TABLE], to);
			}
			return toCol;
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
			if(!cbCSharp.Checked) {
				tabCodeOptions.Show();
				MessageBox.Show(this,"You must specify at least one language to output.","Error",MessageBoxButtons.OK, MessageBoxIcon.Stop);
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

		private void GenerateCodeSQL2k(){
			try{
				txtOutputResults.Clear();
				AppendResultsText("Starting code generation against a SQL2k database");
				AppendResultsText("Retrieving table information from the database");
				Sql2kTableInfoCollection tableInfoCol = GetSQL2KTableInfoCollection();
				AppendResultsText("Retrieved information for " + tableInfoCol.Count + " tables" );
				AppendResultsText("Retrieving options from the grid");
				TableOptionsCollection toCol = buildTOCollectionFromGrid();


				CodeGenerationManager coder = null;
				coder = new CodeGenerationManager(ref toCol, tableInfoCol, 
						(string)cmbSql2kDatabase.SelectedItem);	
				coder.NameSpace = txtNamespace.Text;
				coder.DBServer = cmbSql2kServer.Text;
				coder.OutputDirectory = txtOutputDirectory.Text;
				coder.GenerateCSharp = cbCSharp.Checked;
				coder.GenerateVBNet = false;

				AppendResultsText("Generating code...");
				coder.GenerateCode();



				AppendResultsText("Done!");
			}catch(Exception ex){
				MessageBox.Show(this,"An error occured while generating the code.  Details: " + ex.Message,"Error",MessageBoxButtons.OK, MessageBoxIcon.Stop);
			}finally{
				btnGenerateCode.Enabled = true;
			}
		}

		public void AppendResultsText(string s){
			if(txtOutputResults.Text.Length>1){
				txtOutputResults.Text = txtOutputResults.Text + "\r\n" + s ;
			}else{
				txtOutputResults.Text = s ;
			}
			Application.DoEvents();
		}
			


		private void cmbSql2kServer_SelectedIndexChanged(object sender, System.EventArgs e) {
			sbMain.Text= cmbSql2kServer.SelectedItem + " Selected";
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

		private void cbUseCaching_CheckedChanged(object sender, System.EventArgs e) {
			cbUsePopularCaching.Enabled = cbUseCaching.Checked;
			udCacheMaxItems.Enabled = cbUseCaching.Checked;
			udCacheStaleInterval.Enabled = cbUseCaching.Checked;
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

			return table;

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
			//_tableStyle.AlternatingBackColor = System.Drawing.SystemColors.Info;
			// System.Drawing.Color.AliceBlue, FloralWhite; Honeydew; 
			//Ivory; OldLace; WhiteSmoke; System.Drawing.SystemColors.Info;

			DataGridColumnStyle colStyle;
			DataGridColumnStyle boolCol;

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
			_tableStyle.GridColumnStyles.Add(colStyle); 

			boolCol = new MyDataGridBoolColumn(COLUMN_INDEX_BASE);
			boolCol.MappingName = COLUMN_FIELDNAME_BASE;
			boolCol.HeaderText = COLUMN_FIELDNAME_BASE;
			boolCol.Width = 85;
			((DataGridBoolColumn)boolCol).AllowNull = false;
			boolCol.ReadOnly = false;
			//hook the new event to our handler in the grid
			((MyDataGridBoolColumn)boolCol).BoolValueChanged += new BoolValueChangedEventHandler(HandleBoolChanges);
			_tableStyle.GridColumnStyles.Add(boolCol);

			boolCol = new MyDataGridBoolColumn(COLUMN_INDEX_USER);
			boolCol.MappingName = COLUMN_FIELDNAME_USER;
			boolCol.HeaderText = COLUMN_FIELDNAME_USER;
			boolCol.Width = 85;
			((DataGridBoolColumn)boolCol).AllowNull = false;
			boolCol.ReadOnly = false;
			//hook the new event to our handler in the grid
			((MyDataGridBoolColumn)boolCol).BoolValueChanged += new BoolValueChangedEventHandler(HandleBoolChanges);
			_tableStyle.GridColumnStyles.Add(boolCol);

			boolCol = new MyDataGridBoolColumn(COLUMN_INDEX_COLLECTION);
			boolCol.MappingName = COLUMN_FIELDNAME_COLLECTION;
			boolCol.HeaderText = COLUMN_FIELDNAME_COLLECTION;
			boolCol.Width = 85;
			((DataGridBoolColumn)boolCol).AllowNull = false;
			colStyle.ReadOnly = false;
			//hook the new event to our handler in the grid
			((MyDataGridBoolColumn)boolCol).BoolValueChanged += new BoolValueChangedEventHandler(HandleBoolChanges);
			_tableStyle.GridColumnStyles.Add(boolCol);

			_tableStyle.RowHeadersVisible = false;

			//Add the tablestyle to your datagrid's tablestlye collection
			_grid.TableStyles.Add(_tableStyle);

		}

		private void chkAllBases_CheckedChanged(object sender, System.EventArgs e) {
			_grid.SuspendLayout();
			for(int i=_dataTable.Rows.Count-1; i>=0; i--){
				_grid[i, COLUMN_INDEX_BASE] = chkAllBases.Checked;
				//uncheck dependents if needed
				if( ! chkAllBases.Checked){
					_grid[i, COLUMN_INDEX_USER] = false;
					_grid[i, COLUMN_INDEX_COLLECTION] = false;
					chkAllExtended.Checked = false;
					chkAllCollections.Checked = false;
				}
			}
			_grid.ResumeLayout();
		}

		private void chkAllExtended_CheckedChanged(object sender, System.EventArgs e) {
			_grid.SuspendLayout();
			for(int i=_dataTable.Rows.Count-1; i>=0; i--){
				_grid[i, COLUMN_INDEX_USER] = chkAllExtended.Checked;
				//check dependents if needed
				if(chkAllExtended.Checked){
					chkAllBases.Checked = true;
					_grid[i, COLUMN_INDEX_BASE] = true;
				}
				//uncheck dependents if needed
				if( ! chkAllExtended.Checked){
					_grid[i, COLUMN_INDEX_COLLECTION] = false;
					chkAllCollections.Checked = false;
				}
			}	
			_grid.ResumeLayout();
		}

		private void chkAllCollections_CheckedChanged(object sender, System.EventArgs e) {
			_grid.SuspendLayout();
			for(int i=_dataTable.Rows.Count-1; i>=0; i--){
				_grid[i, COLUMN_INDEX_COLLECTION] = chkAllCollections.Checked;
				//check dependents if needed
				if(chkAllCollections.Checked){
					_grid[i, COLUMN_INDEX_BASE] = true;
					_grid[i, COLUMN_INDEX_USER] = true;
					chkAllBases.Checked = true;
					chkAllExtended.Checked = true;
				}
			}		
			_grid.ResumeLayout();
		}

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
			}
			if(e.Column == COLUMN_INDEX_USER & ! e.BoolValue){
				_grid[e.Row, COLUMN_INDEX_COLLECTION] = false;
			}
		}
		#endregion
	}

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
}
