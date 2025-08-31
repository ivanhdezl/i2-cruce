using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using i2.My;
using i2.My.Resources;
using Klik.Windows.Forms.v1.Common;
using Klik.Windows.Forms.v1.EntryLib;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;

namespace i2;

[DesignerGenerated]
public class Form9 : Form
{
	private IContainer components;

	[AccessedThroughProperty("ElEntryBox1")]
	private ELEntryBox _ElEntryBox1;

	[AccessedThroughProperty("ElEntryBox2")]
	private ELEntryBox _ElEntryBox2;

	[AccessedThroughProperty("ElEntryBox3")]
	private ELEntryBox _ElEntryBox3;

	[AccessedThroughProperty("ElEntryBox4")]
	private ELEntryBox _ElEntryBox4;

	[AccessedThroughProperty("ElComboBox1")]
	private ELComboBox _ElComboBox1;

	[AccessedThroughProperty("ElComboBox2")]
	private ELComboBox _ElComboBox2;

	[AccessedThroughProperty("ElComboBox3")]
	private ELComboBox _ElComboBox3;

	[AccessedThroughProperty("ElEntryBox5")]
	private ELEntryBox _ElEntryBox5;

	[AccessedThroughProperty("ElEntryBox6")]
	private ELEntryBox _ElEntryBox6;

	[AccessedThroughProperty("ElDataGridView1")]
	private ELDataGridView _ElDataGridView1;

	[AccessedThroughProperty("ButtonX1")]
	private ButtonX _ButtonX1;

	[AccessedThroughProperty("ButtonX2")]
	private ButtonX _ButtonX2;

	[AccessedThroughProperty("ButtonX3")]
	private ButtonX _ButtonX3;

	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

	internal virtual ELEntryBox ElEntryBox1
	{
		get
		{
			return _ElEntryBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			KeyPressEventHandler value2 = ElEntryBox1_KeyPress;
			if (_ElEntryBox1 != null)
			{
				_ElEntryBox1.KeyPress -= value2;
			}
			_ElEntryBox1 = value;
			if (_ElEntryBox1 != null)
			{
				_ElEntryBox1.KeyPress += value2;
			}
		}
	}

	internal virtual ELEntryBox ElEntryBox2
	{
		get
		{
			return _ElEntryBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ElEntryBox2_LostFocus;
			if (_ElEntryBox2 != null)
			{
				_ElEntryBox2.LostFocus -= value2;
			}
			_ElEntryBox2 = value;
			if (_ElEntryBox2 != null)
			{
				_ElEntryBox2.LostFocus += value2;
			}
		}
	}

	internal virtual ELEntryBox ElEntryBox3
	{
		get
		{
			return _ElEntryBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ElEntryBox3_LostFocus;
			if (_ElEntryBox3 != null)
			{
				_ElEntryBox3.LostFocus -= value2;
			}
			_ElEntryBox3 = value;
			if (_ElEntryBox3 != null)
			{
				_ElEntryBox3.LostFocus += value2;
			}
		}
	}

	internal virtual ELEntryBox ElEntryBox4
	{
		get
		{
			return _ElEntryBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ElEntryBox4_LostFocus;
			if (_ElEntryBox4 != null)
			{
				_ElEntryBox4.LostFocus -= value2;
			}
			_ElEntryBox4 = value;
			if (_ElEntryBox4 != null)
			{
				_ElEntryBox4.LostFocus += value2;
			}
		}
	}

	internal virtual ELComboBox ElComboBox1
	{
		get
		{
			return _ElComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ElComboBox1 = value;
		}
	}

	internal virtual ELComboBox ElComboBox2
	{
		get
		{
			return _ElComboBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ElComboBox2 = value;
		}
	}

	internal virtual ELComboBox ElComboBox3
	{
		get
		{
			return _ElComboBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ELComboBox3_SelectedIndexChanged;
			if (_ElComboBox3 != null)
			{
				_ElComboBox3.SelectedIndexChanged -= value2;
			}
			_ElComboBox3 = value;
			if (_ElComboBox3 != null)
			{
				_ElComboBox3.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual ELEntryBox ElEntryBox5
	{
		get
		{
			return _ElEntryBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ElEntryBox5_LostFocus;
			if (_ElEntryBox5 != null)
			{
				_ElEntryBox5.LostFocus -= value2;
			}
			_ElEntryBox5 = value;
			if (_ElEntryBox5 != null)
			{
				_ElEntryBox5.LostFocus += value2;
			}
		}
	}

	internal virtual ELEntryBox ElEntryBox6
	{
		get
		{
			return _ElEntryBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ElEntryBox6_LostFocus;
			if (_ElEntryBox6 != null)
			{
				_ElEntryBox6.LostFocus -= value2;
			}
			_ElEntryBox6 = value;
			if (_ElEntryBox6 != null)
			{
				_ElEntryBox6.LostFocus += value2;
			}
		}
	}

	internal virtual ELDataGridView ElDataGridView1
	{
		get
		{
			return _ElDataGridView1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ElDataGridView1 = value;
		}
	}

	internal virtual ButtonX ButtonX1
	{
		get
		{
			return _ButtonX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ButtonX1_Click;
			if (_ButtonX1 != null)
			{
				((Control)(object)_ButtonX1).Click -= value2;
			}
			_ButtonX1 = value;
			if (_ButtonX1 != null)
			{
				((Control)(object)_ButtonX1).Click += value2;
			}
		}
	}

	internal virtual ButtonX ButtonX2
	{
		get
		{
			return _ButtonX2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ButtonX2_Click;
			if (_ButtonX2 != null)
			{
				((Control)(object)_ButtonX2).Click -= value2;
			}
			_ButtonX2 = value;
			if (_ButtonX2 != null)
			{
				((Control)(object)_ButtonX2).Click += value2;
			}
		}
	}

	internal virtual ButtonX ButtonX3
	{
		get
		{
			return _ButtonX3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ButtonX3_Click;
			if (_ButtonX3 != null)
			{
				((Control)(object)_ButtonX3).Click -= value2;
			}
			_ButtonX3 = value;
			if (_ButtonX3 != null)
			{
				((Control)(object)_ButtonX3).Click += value2;
			}
		}
	}

	internal virtual PictureBox PictureBox2
	{
		get
		{
			return _PictureBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_PictureBox2 = value;
		}
	}

	public Form9()
	{
		base.FormClosing += Form9_FormClosing;
		base.Load += Form9_Load;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles eLListBoxSelectionStyles = new Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles();
		Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles eLListBoxSelectionStyles2 = new Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles();
		Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles eLListBoxSelectionStyles3 = new Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(i2.Form9));
		this.ElEntryBox1 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox2 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox3 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox4 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElComboBox1 = new Klik.Windows.Forms.v1.EntryLib.ELComboBox();
		this.ElComboBox2 = new Klik.Windows.Forms.v1.EntryLib.ELComboBox();
		this.ElComboBox3 = new Klik.Windows.Forms.v1.EntryLib.ELComboBox();
		this.ElEntryBox5 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox6 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElDataGridView1 = new Klik.Windows.Forms.v1.EntryLib.ELDataGridView();
		this.ButtonX1 = new ButtonX();
		this.ButtonX2 = new ButtonX();
		this.ButtonX3 = new ButtonX();
		this.PictureBox2 = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElDataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
		this.SuspendLayout();
		this.ElEntryBox1.CaptionStyle.CaptionSize = 120;
		this.ElEntryBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox1.CaptionStyle.TextStyle.Text = "No. DE INVENTARIO";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox = this.ElEntryBox1;
		System.Drawing.Point location = new System.Drawing.Point(35, 17);
		elEntryBox.Location = location;
		this.ElEntryBox1.Name = "ElEntryBox1";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox2 = this.ElEntryBox1;
		System.Drawing.Size size = new System.Drawing.Size(313, 25);
		elEntryBox2.Size = size;
		this.ElEntryBox1.TabIndex = 61;
		this.ElEntryBox1.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox1.Value = "";
		this.ElEntryBox2.CaptionStyle.CaptionSize = 120;
		this.ElEntryBox2.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox2.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox2.CaptionStyle.TextStyle.Text = "NOMBREDEL CASO";
		this.ElEntryBox2.Enabled = false;
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox3 = this.ElEntryBox2;
		location = new System.Drawing.Point(373, 17);
		elEntryBox3.Location = location;
		this.ElEntryBox2.Name = "ElEntryBox2";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox4 = this.ElEntryBox2;
		size = new System.Drawing.Size(421, 25);
		elEntryBox4.Size = size;
		this.ElEntryBox2.TabIndex = 62;
		this.ElEntryBox2.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox2.Value = "";
		this.ElEntryBox3.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox3.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox3.CaptionStyle.TextStyle.Text = "CATEGORIA";
		this.ElEntryBox3.Enabled = false;
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox5 = this.ElEntryBox3;
		location = new System.Drawing.Point(35, 48);
		elEntryBox5.Location = location;
		this.ElEntryBox3.Name = "ElEntryBox3";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox6 = this.ElEntryBox3;
		size = new System.Drawing.Size(278, 25);
		elEntryBox6.Size = size;
		this.ElEntryBox3.TabIndex = 63;
		this.ElEntryBox3.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox3.Value = "";
		this.ElEntryBox4.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox4.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox4.CaptionStyle.TextStyle.Text = "GENERAL";
		this.ElEntryBox4.Enabled = false;
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox7 = this.ElEntryBox4;
		location = new System.Drawing.Point(340, 48);
		elEntryBox7.Location = location;
		this.ElEntryBox4.Name = "ElEntryBox4";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox8 = this.ElEntryBox4;
		size = new System.Drawing.Size(222, 25);
		elEntryBox8.Size = size;
		this.ElEntryBox4.TabIndex = 64;
		this.ElEntryBox4.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox4.Value = "";
		this.ElComboBox1.CaptionStyle.CaptionSize = 75;
		this.ElComboBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElComboBox1.CaptionStyle.TextStyle.Text = "MUNICIPIO";
		this.ElComboBox1.CheckedDisplaySeparator = ',';
		this.ElComboBox1.DropDownBackgroundStyle.GradientAngle = 45f;
		this.ElComboBox1.DropDownBackgroundStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox1.DropDownBackgroundStyle.SolidColor = System.Drawing.SystemColors.Window;
		eLListBoxSelectionStyles.HotTrackStyle.BorderStyle.EdgeRadius = 4;
		eLListBoxSelectionStyles.SelectedStyle.BorderStyle.EdgeRadius = 4;
		this.ElComboBox1.DropDownItemSelectionStyle = eLListBoxSelectionStyles;
		this.ElComboBox1.Enabled = false;
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox = this.ElComboBox1;
		location = new System.Drawing.Point(35, 79);
		elComboBox.Location = location;
		this.ElComboBox1.Name = "ElComboBox1";
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox2 = this.ElComboBox1;
		size = new System.Drawing.Size(288, 25);
		elComboBox2.Size = size;
		this.ElComboBox1.TabIndex = 65;
		this.ElComboBox2.CaptionStyle.CaptionSize = 180;
		this.ElComboBox2.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox2.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElComboBox2.CaptionStyle.TextStyle.Text = "NOMBRE DEL OFIAL DE CASO";
		this.ElComboBox2.CheckedDisplaySeparator = ',';
		this.ElComboBox2.DropDownBackgroundStyle.GradientAngle = 45f;
		this.ElComboBox2.DropDownBackgroundStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox2.DropDownBackgroundStyle.SolidColor = System.Drawing.SystemColors.Window;
		eLListBoxSelectionStyles2.HotTrackStyle.BorderStyle.EdgeRadius = 4;
		eLListBoxSelectionStyles2.SelectedStyle.BorderStyle.EdgeRadius = 4;
		this.ElComboBox2.DropDownItemSelectionStyle = eLListBoxSelectionStyles2;
		this.ElComboBox2.Enabled = false;
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox3 = this.ElComboBox2;
		location = new System.Drawing.Point(356, 79);
		elComboBox3.Location = location;
		this.ElComboBox2.Name = "ElComboBox2";
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox4 = this.ElComboBox2;
		size = new System.Drawing.Size(438, 25);
		elComboBox4.Size = size;
		this.ElComboBox2.TabIndex = 66;
		this.ElComboBox3.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox3.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElComboBox3.CaptionStyle.TextStyle.Text = "ESTADO";
		this.ElComboBox3.CheckedDisplaySeparator = ',';
		this.ElComboBox3.DropDownBackgroundStyle.GradientAngle = 45f;
		this.ElComboBox3.DropDownBackgroundStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox3.DropDownBackgroundStyle.SolidColor = System.Drawing.SystemColors.Window;
		eLListBoxSelectionStyles3.HotTrackStyle.BorderStyle.EdgeRadius = 4;
		eLListBoxSelectionStyles3.SelectedStyle.BorderStyle.EdgeRadius = 4;
		this.ElComboBox3.DropDownItemSelectionStyle = eLListBoxSelectionStyles3;
		this.ElComboBox3.Enabled = false;
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox5 = this.ElComboBox3;
		location = new System.Drawing.Point(586, 48);
		elComboBox5.Location = location;
		this.ElComboBox3.Name = "ElComboBox3";
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox6 = this.ElComboBox3;
		size = new System.Drawing.Size(208, 25);
		elComboBox6.Size = size;
		this.ElComboBox3.TabIndex = 67;
		this.ElEntryBox5.CaptionStyle.CaptionSize = 170;
		this.ElEntryBox5.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox5.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox5.CaptionStyle.TextStyle.Text = "NOMBRE DEL NEGOCIADOR";
		this.ElEntryBox5.Enabled = false;
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox9 = this.ElEntryBox5;
		location = new System.Drawing.Point(35, 110);
		elEntryBox9.Location = location;
		this.ElEntryBox5.Name = "ElEntryBox5";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox10 = this.ElEntryBox5;
		size = new System.Drawing.Size(340, 25);
		elEntryBox10.Size = size;
		this.ElEntryBox5.TabIndex = 68;
		this.ElEntryBox5.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox5.Value = "";
		this.ElEntryBox6.CaptionStyle.CaptionSize = 180;
		this.ElEntryBox6.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox6.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox6.CaptionStyle.TextStyle.Text = "NOMBRE DEL INVESTIGADOR";
		this.ElEntryBox6.Enabled = false;
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox11 = this.ElEntryBox6;
		location = new System.Drawing.Point(390, 110);
		elEntryBox11.Location = location;
		this.ElEntryBox6.Name = "ElEntryBox6";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox12 = this.ElEntryBox6;
		size = new System.Drawing.Size(404, 25);
		elEntryBox12.Size = size;
		this.ElEntryBox6.TabIndex = 69;
		this.ElEntryBox6.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox6.Value = "";
		this.ElDataGridView1.BackgroundStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElDataGridView1.BackgroundStyle.SolidColor = System.Drawing.SystemColors.Window;
		this.ElDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.ElDataGridView1.DefaultCellStyle = dataGridViewCellStyle;
		this.ElDataGridView1.GridColor = System.Drawing.Color.LightGray;
		Klik.Windows.Forms.v1.EntryLib.ELDataGridView elDataGridView = this.ElDataGridView1;
		location = new System.Drawing.Point(35, 141);
		elDataGridView.Location = location;
		this.ElDataGridView1.Name = "ElDataGridView1";
		Klik.Windows.Forms.v1.EntryLib.ELDataGridView elDataGridView2 = this.ElDataGridView1;
		size = new System.Drawing.Size(613, 163);
		elDataGridView2.Size = size;
		this.ElDataGridView1.TabIndex = 70;
		((System.Windows.Forms.Control)(object)this.ButtonX1).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX1.ColorTable = (eButtonColor)3;
		((System.Windows.Forms.Control)(object)this.ButtonX1).Enabled = false;
		this.ButtonX1.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX1.HoverImage");
		this.ButtonX1.Image = i2.My.Resources.Resources.Metapackage;
		ButtonX buttonX = this.ButtonX1;
		size = new System.Drawing.Size(45, 45);
		buttonX.ImageFixedSize = size;
		ButtonX buttonX2 = this.ButtonX1;
		location = new System.Drawing.Point(654, 141);
		((System.Windows.Forms.Control)(object)buttonX2).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX1).Name = "ButtonX1";
		ButtonX buttonX3 = this.ButtonX1;
		size = new System.Drawing.Size(129, 58);
		((System.Windows.Forms.Control)(object)buttonX3).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX1).TabIndex = 71;
		this.ButtonX1.Text = "GUARDAR";
		((System.Windows.Forms.Control)(object)this.ButtonX2).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX2.ColorTable = (eButtonColor)3;
		((System.Windows.Forms.Control)(object)this.ButtonX2).Enabled = false;
		this.ButtonX2.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX2.HoverImage");
		this.ButtonX2.Image = i2.My.Resources.Resources.goma;
		ButtonX buttonX4 = this.ButtonX2;
		size = new System.Drawing.Size(45, 40);
		buttonX4.ImageFixedSize = size;
		ButtonX buttonX5 = this.ButtonX2;
		location = new System.Drawing.Point(654, 205);
		((System.Windows.Forms.Control)(object)buttonX5).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX2).Name = "ButtonX2";
		ButtonX buttonX6 = this.ButtonX2;
		size = new System.Drawing.Size(129, 46);
		((System.Windows.Forms.Control)(object)buttonX6).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX2).TabIndex = 72;
		this.ButtonX2.Text = "LIMPIAR";
		((System.Windows.Forms.Control)(object)this.ButtonX3).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX3.ColorTable = (eButtonColor)3;
		this.ButtonX3.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX3.HoverImage");
		this.ButtonX3.Image = i2.My.Resources.Resources.Vista__148_;
		ButtonX buttonX7 = this.ButtonX3;
		size = new System.Drawing.Size(45, 45);
		buttonX7.ImageFixedSize = size;
		ButtonX buttonX8 = this.ButtonX3;
		location = new System.Drawing.Point(654, 257);
		((System.Windows.Forms.Control)(object)buttonX8).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX3).Name = "ButtonX3";
		ButtonX buttonX9 = this.ButtonX3;
		size = new System.Drawing.Size(129, 47);
		((System.Windows.Forms.Control)(object)buttonX9).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX3).TabIndex = 73;
		this.ButtonX3.Text = "SALIR";
		this.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.PictureBox2.Image = i2.My.Resources.Resources.fondo_mini;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox2;
		location = new System.Drawing.Point(0, 0);
		pictureBox.Location = location;
		this.PictureBox2.Name = "PictureBox2";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox2;
		size = new System.Drawing.Size(822, 321);
		pictureBox2.Size = size;
		this.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox2.TabIndex = 85;
		this.PictureBox2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		this.BackgroundImage = i2.My.Resources.Resources.fondo_max;
		size = new System.Drawing.Size(821, 320);
		this.ClientSize = size;
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX3);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX2);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX1);
		this.Controls.Add(this.ElDataGridView1);
		this.Controls.Add(this.ElEntryBox6);
		this.Controls.Add(this.ElEntryBox5);
		this.Controls.Add(this.ElComboBox3);
		this.Controls.Add(this.ElComboBox2);
		this.Controls.Add(this.ElComboBox1);
		this.Controls.Add(this.ElEntryBox4);
		this.Controls.Add(this.ElEntryBox3);
		this.Controls.Add(this.ElEntryBox2);
		this.Controls.Add(this.ElEntryBox1);
		this.Controls.Add(this.PictureBox2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "Form9";
		this.Opacity = 0.8;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Form9";
		this.TransparencyKey = System.Drawing.Color.Gray;
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElDataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
		this.ResumeLayout(false);
	}

	private void Form9_FormClosing(object sender, FormClosingEventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		if (((Control)(object)ButtonX1).Enabled & ((Control)(object)ButtonX2).Enabled)
		{
			if (MessageBox.Show("¿DESEA CERRAR LA VENTANA SIN TERMINAR LA CAPTURA DE LOS DATOS?", "DESIGNACION DE CASOS", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				e.Cancel = false;
				decimal num = default(decimal);
				while (decimal.Compare(num, 1m) <= 0)
				{
					num = new decimal(Convert.ToDouble(num) + 0.05);
					MyProject.Forms.Form1.Opacity = Convert.ToDouble(num);
					MyProject.Forms.Form1.Refresh();
				}
				val.Close();
			}
			else
			{
				e.Cancel = true;
			}
		}
		else
		{
			decimal num2 = default(decimal);
			while (decimal.Compare(num2, 1m) <= 0)
			{
				num2 = new decimal(Convert.ToDouble(num2) + 0.05);
				MyProject.Forms.Form1.Opacity = Convert.ToDouble(num2);
				MyProject.Forms.Form1.Refresh();
			}
		}
	}

	private void ElEntryBox1_KeyPress(object sender, KeyPressEventArgs e)
	{
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		if (e.KeyChar != '\r')
		{
			return;
		}
		e.Handled = true;
		ElEntryBox1.Text = Strings.UCase(ElEntryBox1.Text);
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "SELECT * FROM CASOS WHERE NI =  '" + ElEntryBox1.Text + "'";
		try
		{
			val.Open();
			MySqlCommand val2 = new MySqlCommand(text, val);
			val2.CommandType = CommandType.Text;
			MySqlDataReader val3 = val2.ExecuteReader();
			if (val3.Read().GetHashCode() >= 1)
			{
				MessageBox.Show("EL NUMERO DE INVESTIGACION YA EXISTE", "DESIGNACION DE CASOS", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
				ElEntryBox1.Text = "";
				ElEntryBox1.Select();
			}
			else if (MessageBox.Show("EL NUMERO DE INVESTIGACION NO EXISTE ¿DESEA DARLO DE ALTA?", "DESIGNACION DE CASOS", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				ElEntryBox1.Enabled = false;
				ElEntryBox2.Enabled = true;
				ElEntryBox2.Select();
				ElEntryBox3.Enabled = true;
				ElEntryBox4.Enabled = true;
				ElComboBox2.Enabled = true;
				ElComboBox3.Enabled = true;
				ElEntryBox5.Enabled = true;
				ElEntryBox6.Enabled = true;
				ElComboBox1.Enabled = true;
				EDO();
				OFICIALES();
				((Control)(object)ButtonX1).Enabled = true;
				((Control)(object)ButtonX2).Enabled = true;
			}
			else
			{
				ElEntryBox1.Text = "";
				ElEntryBox1.Select();
			}
			((Component)(object)val2).Dispose();
			val3.Close();
			((DbDataReader)(object)val3).Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
			val.Close();
			((Component)(object)val).Dispose();
			Close();
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
		val.Close();
		((Component)(object)val).Dispose();
	}

	private void EDO()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "SELECT DISTINCT(EDO) FROM MUNICIPIO ORDER BY EDO";
		try
		{
			val.Open();
			MySqlCommand val2 = new MySqlCommand(text, val);
			val2.CommandType = CommandType.Text;
			MySqlDataReader val3 = val2.ExecuteReader();
			while (val3.Read())
			{
				ElComboBox3.Items.Add(RuntimeHelpers.GetObjectValue(val3[0]));
			}
			ElComboBox3.Items.Add("ESTADO NO DEFINIDO");
			((Component)(object)val2).Dispose();
			val3.Close();
			((DbDataReader)(object)val3).Dispose();
			val.Close();
			((Component)(object)val).Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
			val.Close();
			((Component)(object)val).Dispose();
			Close();
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}

	private void ElEntryBox2_LostFocus(object sender, EventArgs e)
	{
		ElEntryBox2.Text = Strings.UCase(ElEntryBox2.Text);
	}

	private void ElEntryBox3_LostFocus(object sender, EventArgs e)
	{
		ElEntryBox3.Text = Strings.UCase(ElEntryBox3.Text);
	}

	private void ElEntryBox4_LostFocus(object sender, EventArgs e)
	{
		ElEntryBox4.Text = Strings.UCase(ElEntryBox4.Text);
	}

	private void ElEntryBox5_LostFocus(object sender, EventArgs e)
	{
		ElEntryBox5.Text = Strings.UCase(ElEntryBox5.Text);
	}

	private void ElEntryBox6_LostFocus(object sender, EventArgs e)
	{
		ElEntryBox6.Text = Strings.UCase(ElEntryBox6.Text);
	}

	private void borrar()
	{
		ElEntryBox2.Text = "";
		ElEntryBox2.Enabled = false;
		ElEntryBox3.Text = "";
		ElEntryBox3.Enabled = false;
		ElEntryBox4.Text = "";
		ElEntryBox4.Enabled = false;
		ElComboBox2.Items.Clear();
		ElComboBox3.Items.Clear();
		ElEntryBox5.Text = "";
		ElEntryBox5.Enabled = false;
		ElEntryBox6.Text = "";
		ElEntryBox6.Enabled = false;
		ElComboBox1.Items.Clear();
		ElComboBox1.Enabled = false;
		ElComboBox2.Items.Clear();
		ElComboBox2.Enabled = false;
		ElComboBox3.Items.Clear();
		ElComboBox3.Enabled = false;
		((Control)(object)ButtonX1).Enabled = false;
		((Control)(object)ButtonX2).Enabled = false;
		ElEntryBox1.Enabled = true;
		ElEntryBox1.Text = "";
		ElEntryBox1.Select();
	}

	private void Form9_Load(object sender, EventArgs e)
	{
		TABLA();
	}

	private void TABLA()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		ElDataGridView1.Columns.Clear();
		ElDataGridView1.Columns.Add("NI", "No. INVESTIGACION").ToString();
		ElDataGridView1.Columns.Add("NC", "NOMBRE DEL CASO").ToString();
		ElDataGridView1.Columns.Add("NOC", "OFICIAL DE CASO").ToString();
		ElDataGridView1.Columns[0].Width = 130;
		ElDataGridView1.Columns[1].Width = 220;
		ElDataGridView1.Columns[2].Width = 223;
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "SELECT NI,NC,NOC FROM CASOS ORDER BY NI";
		try
		{
			val.Open();
			MySqlCommand val2 = new MySqlCommand(text, val);
			val2.CommandType = CommandType.Text;
			MySqlDataReader val3 = val2.ExecuteReader();
			while (val3.Read())
			{
				if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.CompareObjectNotEqual(val3[0], (object)"", false), Operators.CompareObjectNotEqual(val3[1], (object)"", false)), Operators.CompareObjectNotEqual(val3[2], (object)"", false))))
				{
					ElDataGridView1.Rows.Add(RuntimeHelpers.GetObjectValue(val3[0]), RuntimeHelpers.GetObjectValue(val3[1]), RuntimeHelpers.GetObjectValue(val3[2]));
				}
			}
			((Component)(object)val2).Dispose();
			val3.Close();
			((DbDataReader)(object)val3).Dispose();
			val.Close();
			((Component)(object)val).Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
			val.Close();
			((Component)(object)val).Dispose();
			Close();
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}

	private void OFICIALES()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "SELECT * FROM CAOFI ORDER BY APATERNO ASC";
		try
		{
			val.Open();
			MySqlCommand val2 = new MySqlCommand(text, val);
			val2.CommandType = CommandType.Text;
			MySqlDataReader val3 = val2.ExecuteReader();
			while (val3.Read())
			{
				ElComboBox2.Items.Add(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(val3[1], (object)" "), val3[0]), (object)" "), val3[2]));
			}
			((Component)(object)val2).Dispose();
			val3.Close();
			((DbDataReader)(object)val3).Dispose();
			val.Close();
			((Component)(object)val).Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
			val.Close();
			((Component)(object)val).Dispose();
			Close();
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}

	private void ELComboBox3_SelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		ElComboBox1.Items.Clear();
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "SELECT * FROM MUNICIPIO WHERE EDO = '" + ElComboBox3.Text + "' ORDER BY EDO";
		try
		{
			val.Open();
			MySqlCommand val2 = new MySqlCommand(text, val);
			val2.CommandType = CommandType.Text;
			MySqlDataReader val3 = val2.ExecuteReader();
			while (val3.Read())
			{
				ElComboBox1.Items.Add(RuntimeHelpers.GetObjectValue(val3[1]));
			}
			ElComboBox1.Items.Add("MUNICIPIO NO DEFINIDO");
			((Component)(object)val2).Dispose();
			val3.Close();
			((DbDataReader)(object)val3).Dispose();
			val.Close();
			((Component)(object)val).Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
			val.Close();
			((Component)(object)val).Dispose();
			Close();
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}

	private void ButtonX1_Click(object sender, EventArgs e)
	{
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected O, but got Unknown
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Expected O, but got Unknown
		if ((Operators.CompareString(ElEntryBox1.Text, "", false) != 0) & (Operators.CompareString(ElEntryBox2.Text, "", false) != 0) & (Operators.CompareString(ElEntryBox3.Text, "", false) != 0) & (Operators.CompareString(ElEntryBox4.Text, "", false) != 0) & (Operators.CompareString(ElComboBox2.Text, "", false) != 0) & (Operators.CompareString(ElComboBox1.Text, "", false) != 0) & (Operators.CompareString(ElComboBox3.Text, "", false) != 0))
		{
			if ((Operators.CompareString(ElEntryBox5.Text, "", false) == 0) & (Operators.CompareString(ElEntryBox6.Text, "", false) == 0))
			{
				if (MessageBox.Show("¿DESEA ASIGNAR LOS NOMBRE DEL ASESOR Y EL INVESTIGACION PENDIENTES?", "DESIGNACION DE CASOS", MessageBoxButtons.YesNo) != DialogResult.Yes)
				{
					return;
				}
				ElEntryBox5.Text = "PENDIENTE";
				ElEntryBox6.Text = "PENDIENTE";
			}
			if (MessageBox.Show("¿LOS DATOS A GUARDAR SON CORRECTOS?", "DESIGNACION DE CASOS", MessageBoxButtons.YesNo) != DialogResult.Yes)
			{
				return;
			}
			ElEntryBox1.Enabled = true;
			MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
			string text = "INSERT INTO CASOS (NI,NC,CATE,GENE,MUNI,NOC,NAC,NIC,EDO) VALUES ('" + ElEntryBox1.Text + "','" + ElEntryBox2.Text + "','" + ElEntryBox3.Text + "','" + ElEntryBox4.Text + "','" + ElComboBox1.Text + "','" + ElComboBox2.Text + "','" + ElEntryBox5.Text + "','" + ElEntryBox6.Text + "','" + ElComboBox3.Text + "')";
			try
			{
				val.Open();
				MySqlCommand val2 = new MySqlCommand(text, val);
				val2.CommandType = CommandType.Text;
				val2.ExecuteNonQuery();
				((Component)(object)val2).Dispose();
				val.Close();
				((Component)(object)val).Dispose();
				TABLA();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
				val.Close();
				((Component)(object)val).Dispose();
				Close();
				ProjectData.ClearProjectError();
			}
			finally
			{
			}
			borrar();
		}
		else
		{
			MessageBox.Show("UNO O VARIOS CAMPOS NECESARIOS SE ENCUENTRAN VACIOS ", "DESIGNACION DE CASOS", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
		}
	}

	private void ButtonX2_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("¿DESEA CANCELAR LA CAPTURA DE LOS DATOS?", "DESIGNACION DE CASOS", MessageBoxButtons.YesNo) == DialogResult.Yes)
		{
			borrar();
		}
	}

	private void ButtonX3_Click(object sender, EventArgs e)
	{
		Close();
	}
}
