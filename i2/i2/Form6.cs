using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using i2.My;
using i2.My.Resources;
using Klik.Windows.Forms.v1.Common;
using Klik.Windows.Forms.v1.EntryLib;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;

namespace i2;

[DesignerGenerated]
public class Form6 : Form
{
	private IContainer components;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("ElEntryBox1")]
	private ELEntryBox _ElEntryBox1;

	[AccessedThroughProperty("ElEntryBox2")]
	private ELEntryBox _ElEntryBox2;

	[AccessedThroughProperty("ElEntryBox3")]
	private ELEntryBox _ElEntryBox3;

	[AccessedThroughProperty("ElEntryBox4")]
	private ELEntryBox _ElEntryBox4;

	[AccessedThroughProperty("ElEntryBox5")]
	private ELEntryBox _ElEntryBox5;

	[AccessedThroughProperty("ElComboBox1")]
	private ELComboBox _ElComboBox1;

	[AccessedThroughProperty("ElComboBox2")]
	private ELComboBox _ElComboBox2;

	[AccessedThroughProperty("ElComboBox3")]
	private ELComboBox _ElComboBox3;

	[AccessedThroughProperty("ElEntryBox6")]
	private ELEntryBox _ElEntryBox6;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("ButtonX1")]
	private ButtonX _ButtonX1;

	[AccessedThroughProperty("ButtonX2")]
	private ButtonX _ButtonX2;

	[AccessedThroughProperty("ButtonX3")]
	private ButtonX _ButtonX3;

	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

	[AccessedThroughProperty("ButtonX4")]
	private ButtonX _ButtonX4;

	private string sq;

	internal virtual OpenFileDialog OpenFileDialog1
	{
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	internal virtual ELEntryBox ElEntryBox1
	{
		get
		{
			return _ElEntryBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ElEntryBox1_LostFocus;
			if (_ElEntryBox1 != null)
			{
				_ElEntryBox1.LostFocus -= value2;
			}
			_ElEntryBox1 = value;
			if (_ElEntryBox1 != null)
			{
				_ElEntryBox1.LostFocus += value2;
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

	internal virtual ELComboBox ElComboBox1
	{
		get
		{
			return _ElComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ElComboBox1_SelectedIndexChanged;
			if (_ElComboBox1 != null)
			{
				_ElComboBox1.SelectedIndexChanged -= value2;
			}
			_ElComboBox1 = value;
			if (_ElComboBox1 != null)
			{
				_ElComboBox1.SelectedIndexChanged += value2;
			}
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
			EventHandler value2 = ElComboBox2_SelectedIndexChanged;
			if (_ElComboBox2 != null)
			{
				_ElComboBox2.SelectedIndexChanged -= value2;
			}
			_ElComboBox2 = value;
			if (_ElComboBox2 != null)
			{
				_ElComboBox2.SelectedIndexChanged += value2;
			}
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
			EventHandler value2 = ElComboBox3_PaddingChanged;
			EventHandler value3 = ElComboBox3_SelectedIndexChanged;
			if (_ElComboBox3 != null)
			{
				_ElComboBox3.PaddingChanged -= value2;
				_ElComboBox3.SelectedIndexChanged -= value3;
			}
			_ElComboBox3 = value;
			if (_ElComboBox3 != null)
			{
				_ElComboBox3.PaddingChanged += value2;
				_ElComboBox3.SelectedIndexChanged += value3;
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
			_ElEntryBox6 = value;
		}
	}

	internal virtual Label Label8
	{
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_Label8 = value;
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

	internal virtual ButtonX ButtonX4
	{
		get
		{
			return _ButtonX4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ButtonX4_Click;
			if (_ButtonX4 != null)
			{
				((Control)(object)_ButtonX4).Click -= value2;
			}
			_ButtonX4 = value;
			if (_ButtonX4 != null)
			{
				((Control)(object)_ButtonX4).Click += value2;
			}
		}
	}

	public Form6()
	{
		base.FormClosing += Form6_FormClosing;
		base.Load += Form1_Load;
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
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles eLListBoxSelectionStyles = new Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles();
		Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles eLListBoxSelectionStyles2 = new Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles();
		Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles eLListBoxSelectionStyles3 = new Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(i2.Form6));
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.ElEntryBox1 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox2 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox3 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox4 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox5 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElComboBox1 = new Klik.Windows.Forms.v1.EntryLib.ELComboBox();
		this.ElComboBox2 = new Klik.Windows.Forms.v1.EntryLib.ELComboBox();
		this.ElComboBox3 = new Klik.Windows.Forms.v1.EntryLib.ELComboBox();
		this.ElEntryBox6 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.ButtonX1 = new ButtonX();
		this.ButtonX2 = new ButtonX();
		this.ButtonX3 = new ButtonX();
		this.PictureBox2 = new System.Windows.Forms.PictureBox();
		this.ButtonX4 = new ButtonX();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
		this.SuspendLayout();
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.ElEntryBox1.CaptionStyle.CaptionSize = 140;
		this.ElEntryBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox1.CaptionStyle.TextStyle.Text = "MARCA DEL TELEFONO";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox = this.ElEntryBox1;
		System.Drawing.Point location = new System.Drawing.Point(36, 39);
		elEntryBox.Location = location;
		this.ElEntryBox1.Name = "ElEntryBox1";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox2 = this.ElEntryBox1;
		System.Drawing.Size size = new System.Drawing.Size(276, 25);
		elEntryBox2.Size = size;
		this.ElEntryBox1.TabIndex = 33;
		this.ElEntryBox1.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox1.Value = "";
		this.ElEntryBox2.CaptionStyle.CaptionSize = 70;
		this.ElEntryBox2.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox2.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox2.CaptionStyle.TextStyle.Text = "MODELO";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox3 = this.ElEntryBox2;
		location = new System.Drawing.Point(331, 39);
		elEntryBox3.Location = location;
		this.ElEntryBox2.Name = "ElEntryBox2";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox4 = this.ElEntryBox2;
		size = new System.Drawing.Size(213, 25);
		elEntryBox4.Size = size;
		this.ElEntryBox2.TabIndex = 34;
		this.ElEntryBox2.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox2.Value = "";
		this.ElEntryBox3.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox3.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox3.CaptionStyle.TextStyle.Text = "COMPAÑIA";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox5 = this.ElEntryBox3;
		location = new System.Drawing.Point(562, 39);
		elEntryBox5.Location = location;
		this.ElEntryBox3.Name = "ElEntryBox3";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox6 = this.ElEntryBox3;
		size = new System.Drawing.Size(220, 25);
		elEntryBox6.Size = size;
		this.ElEntryBox3.TabIndex = 35;
		this.ElEntryBox3.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox3.Value = "";
		this.ElEntryBox4.CaptionStyle.CaptionSize = 35;
		this.ElEntryBox4.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox4.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox4.CaptionStyle.TextStyle.Text = "IMEI";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox7 = this.ElEntryBox4;
		location = new System.Drawing.Point(36, 92);
		elEntryBox7.Location = location;
		this.ElEntryBox4.Name = "ElEntryBox4";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox8 = this.ElEntryBox4;
		size = new System.Drawing.Size(383, 25);
		elEntryBox8.Size = size;
		this.ElEntryBox4.TabIndex = 36;
		this.ElEntryBox4.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox4.Value = "";
		this.ElEntryBox5.CaptionStyle.CaptionSize = 40;
		this.ElEntryBox5.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox5.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox5.CaptionStyle.TextStyle.Text = "IMSI";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox9 = this.ElEntryBox5;
		location = new System.Drawing.Point(435, 94);
		elEntryBox9.Location = location;
		this.ElEntryBox5.Name = "ElEntryBox5";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox10 = this.ElEntryBox5;
		size = new System.Drawing.Size(347, 25);
		elEntryBox10.Size = size;
		this.ElEntryBox5.TabIndex = 37;
		this.ElEntryBox5.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox5.Value = "";
		this.ElComboBox1.CaptionStyle.CaptionSize = 120;
		this.ElComboBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElComboBox1.CaptionStyle.TextStyle.Text = "OFICIAL DEL CASO";
		this.ElComboBox1.CheckedDisplaySeparator = ',';
		this.ElComboBox1.DropDownBackgroundStyle.GradientAngle = 45f;
		this.ElComboBox1.DropDownBackgroundStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox1.DropDownBackgroundStyle.SolidColor = System.Drawing.SystemColors.Window;
		eLListBoxSelectionStyles.HotTrackStyle.BorderStyle.EdgeRadius = 4;
		eLListBoxSelectionStyles.SelectedStyle.BorderStyle.EdgeRadius = 4;
		this.ElComboBox1.DropDownItemSelectionStyle = eLListBoxSelectionStyles;
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox = this.ElComboBox1;
		location = new System.Drawing.Point(378, 143);
		elComboBox.Location = location;
		this.ElComboBox1.Name = "ElComboBox1";
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox2 = this.ElComboBox1;
		size = new System.Drawing.Size(403, 25);
		elComboBox2.Size = size;
		this.ElComboBox1.TabIndex = 38;
		this.ElComboBox2.CaptionStyle.CaptionSize = 120;
		this.ElComboBox2.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox2.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElComboBox2.CaptionStyle.TextStyle.Text = "NOMBRE DEL CASO";
		this.ElComboBox2.CheckedDisplaySeparator = ',';
		this.ElComboBox2.DropDownBackgroundStyle.GradientAngle = 45f;
		this.ElComboBox2.DropDownBackgroundStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox2.DropDownBackgroundStyle.SolidColor = System.Drawing.SystemColors.Window;
		eLListBoxSelectionStyles2.HotTrackStyle.BorderStyle.EdgeRadius = 4;
		eLListBoxSelectionStyles2.SelectedStyle.BorderStyle.EdgeRadius = 4;
		this.ElComboBox2.DropDownItemSelectionStyle = eLListBoxSelectionStyles2;
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox3 = this.ElComboBox2;
		location = new System.Drawing.Point(36, 189);
		elComboBox3.Location = location;
		this.ElComboBox2.Name = "ElComboBox2";
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox4 = this.ElComboBox2;
		size = new System.Drawing.Size(383, 25);
		elComboBox4.Size = size;
		this.ElComboBox2.TabIndex = 39;
		this.ElComboBox3.CaptionStyle.CaptionSize = 70;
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
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox5 = this.ElComboBox3;
		location = new System.Drawing.Point(36, 143);
		elComboBox5.Location = location;
		this.ElComboBox3.Name = "ElComboBox3";
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox6 = this.ElComboBox3;
		size = new System.Drawing.Size(315, 25);
		elComboBox6.Size = size;
		this.ElComboBox3.TabIndex = 40;
		this.ElEntryBox6.CaptionStyle.CaptionSize = 50;
		this.ElEntryBox6.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox6.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox6.CaptionStyle.TextStyle.Text = "FECHA";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox11 = this.ElEntryBox6;
		location = new System.Drawing.Point(436, 189);
		elEntryBox11.Location = location;
		this.ElEntryBox6.Name = "ElEntryBox6";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox12 = this.ElEntryBox6;
		size = new System.Drawing.Size(130, 25);
		elEntryBox12.Size = size;
		this.ElEntryBox6.TabIndex = 41;
		this.ElEntryBox6.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox6.Value = "";
		this.Label8.AutoSize = true;
		this.Label8.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label8;
		location = new System.Drawing.Point(279, 16);
		label.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label2 = this.Label8;
		size = new System.Drawing.Size(128, 13);
		label2.Size = size;
		this.Label8.TabIndex = 42;
		this.Label8.Text = "DATOS DEL TELEFONO";
		((System.Windows.Forms.Control)(object)this.ButtonX1).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX1.ColorTable = (eButtonColor)3;
		this.ButtonX1.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX1.HoverImage");
		this.ButtonX1.Image = i2.My.Resources.Resources.Metapackage;
		ButtonX buttonX = this.ButtonX1;
		size = new System.Drawing.Size(45, 45);
		buttonX.ImageFixedSize = size;
		ButtonX buttonX2 = this.ButtonX1;
		location = new System.Drawing.Point(265, 251);
		((System.Windows.Forms.Control)(object)buttonX2).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX1).Name = "ButtonX1";
		ButtonX buttonX3 = this.ButtonX1;
		size = new System.Drawing.Size(142, 57);
		((System.Windows.Forms.Control)(object)buttonX3).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX1).TabIndex = 43;
		this.ButtonX1.Text = "ALMACENAR";
		((System.Windows.Forms.Control)(object)this.ButtonX2).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX2.ColorTable = (eButtonColor)3;
		this.ButtonX2.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX2.HoverImage");
		this.ButtonX2.Image = i2.My.Resources.Resources.goma;
		ButtonX buttonX4 = this.ButtonX2;
		size = new System.Drawing.Size(45, 40);
		buttonX4.ImageFixedSize = size;
		ButtonX buttonX5 = this.ButtonX2;
		location = new System.Drawing.Point(436, 252);
		((System.Windows.Forms.Control)(object)buttonX5).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX2).Name = "ButtonX2";
		ButtonX buttonX6 = this.ButtonX2;
		size = new System.Drawing.Size(142, 56);
		((System.Windows.Forms.Control)(object)buttonX6).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX2).TabIndex = 44;
		this.ButtonX2.Text = "LIMPIAR";
		((System.Windows.Forms.Control)(object)this.ButtonX3).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX3.ColorTable = (eButtonColor)3;
		this.ButtonX3.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX3.HoverImage");
		this.ButtonX3.Image = i2.My.Resources.Resources.Vista__148_;
		ButtonX buttonX7 = this.ButtonX3;
		size = new System.Drawing.Size(45, 45);
		buttonX7.ImageFixedSize = size;
		ButtonX buttonX8 = this.ButtonX3;
		location = new System.Drawing.Point(602, 252);
		((System.Windows.Forms.Control)(object)buttonX8).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX3).Name = "ButtonX3";
		ButtonX buttonX9 = this.ButtonX3;
		size = new System.Drawing.Size(144, 57);
		((System.Windows.Forms.Control)(object)buttonX9).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX3).TabIndex = 45;
		this.ButtonX3.Text = "SALIR";
		this.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.PictureBox2.Image = i2.My.Resources.Resources.fondo_mini;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox2;
		location = new System.Drawing.Point(-2, 0);
		pictureBox.Location = location;
		this.PictureBox2.Name = "PictureBox2";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox2;
		size = new System.Drawing.Size(828, 321);
		pictureBox2.Size = size;
		this.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox2.TabIndex = 84;
		this.PictureBox2.TabStop = false;
		((System.Windows.Forms.Control)(object)this.ButtonX4).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX4.ColorTable = (eButtonColor)3;
		this.ButtonX4.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX4.HoverImage");
		this.ButtonX4.Image = i2.My.Resources.Resources.Metapackage;
		ButtonX buttonX10 = this.ButtonX4;
		size = new System.Drawing.Size(45, 45);
		buttonX10.ImageFixedSize = size;
		ButtonX buttonX11 = this.ButtonX4;
		location = new System.Drawing.Point(97, 251);
		((System.Windows.Forms.Control)(object)buttonX11).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX4).Name = "ButtonX4";
		ButtonX buttonX12 = this.ButtonX4;
		size = new System.Drawing.Size(142, 57);
		((System.Windows.Forms.Control)(object)buttonX12).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX4).TabIndex = 85;
		this.ButtonX4.Text = "FACTURAS";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		this.BackgroundImage = i2.My.Resources.Resources.fondo_max;
		size = new System.Drawing.Size(824, 320);
		this.ClientSize = size;
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX4);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX3);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX2);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX1);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.ElEntryBox6);
		this.Controls.Add(this.ElComboBox3);
		this.Controls.Add(this.ElComboBox2);
		this.Controls.Add(this.ElComboBox1);
		this.Controls.Add(this.ElEntryBox5);
		this.Controls.Add(this.ElEntryBox4);
		this.Controls.Add(this.ElEntryBox3);
		this.Controls.Add(this.ElEntryBox2);
		this.Controls.Add(this.ElEntryBox1);
		this.Controls.Add(this.PictureBox2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "Form6";
		this.Opacity = 0.8;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Form6";
		this.TransparencyKey = System.Drawing.Color.Gray;
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Form6_FormClosing(object sender, FormClosingEventArgs e)
	{
		decimal num = default(decimal);
		while (decimal.Compare(num, 1m) <= 0)
		{
			num = new decimal(Convert.ToDouble(num) + 0.05);
			MyProject.Forms.Form1.Opacity = Convert.ToDouble(num);
			MyProject.Forms.Form1.Refresh();
		}
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		ElEntryBox6.Text = Strings.Format((object)DateTime.Now.Date, "yyyy/MM/dd");
		ElEntryBox1.Select();
		datos();
	}

	private void datos()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ElComboBox3.Items.Clear();
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "SELECT DISTINCT(EDO) FROM CASOS ORDER BY EDO";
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

	private void ElEntryBox1_LostFocus(object sender, EventArgs e)
	{
		ElEntryBox1.Text = Strings.UCase(ElEntryBox1.Text);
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

	private void CERRAREXCEL()
	{
		Process[] processesByName = Process.GetProcessesByName("EXCEL");
		Process[] array = processesByName;
		foreach (Process process in array)
		{
			if (DateTime.Compare(process.StartTime, DateTime.Now.Date) >= 0)
			{
				process.Kill();
			}
		}
	}

	private void ButtonX1_Click(object sender, EventArgs e)
	{
		//IL_0cd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1830: Unknown result type (might be due to invalid IL or missing references)
		//IL_238d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eea: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		//IL_1316: Unknown result type (might be due to invalid IL or missing references)
		//IL_131d: Expected O, but got Unknown
		//IL_1e73: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e7a: Expected O, but got Unknown
		//IL_29d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_29d7: Expected O, but got Unknown
		//IL_352d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3534: Expected O, but got Unknown
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b9: Expected O, but got Unknown
		//IL_14b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bb: Expected O, but got Unknown
		//IL_2011: Unknown result type (might be due to invalid IL or missing references)
		//IL_2018: Expected O, but got Unknown
		//IL_2b6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b75: Expected O, but got Unknown
		//IL_36cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_36d2: Expected O, but got Unknown
		//IL_0950: Unknown result type (might be due to invalid IL or missing references)
		//IL_0957: Expected O, but got Unknown
		//IL_1682: Unknown result type (might be due to invalid IL or missing references)
		//IL_1689: Expected O, but got Unknown
		//IL_21df: Unknown result type (might be due to invalid IL or missing references)
		//IL_21e6: Expected O, but got Unknown
		//IL_2d3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d43: Expected O, but got Unknown
		//IL_3899: Unknown result type (might be due to invalid IL or missing references)
		//IL_38a0: Expected O, but got Unknown
		//IL_0b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b25: Expected O, but got Unknown
		checked
		{
			if ((Operators.CompareString(ElComboBox1.Text, "", false) != 0) & (Operators.CompareString(ElComboBox2.Text, "", false) != 0))
			{
				OpenFileDialog1.InitialDirectory = "C:\\";
				OpenFileDialog1.Filter = "Archivos Excel 2003|*.xls| Archivos Excel 2007|*.xlsx";
				OpenFileDialog1.Title = "ABRIR ARCHIVO DE EXCEL";
				OpenFileDialog1.FileName = "";
				OpenFileDialog1.ShowDialog();
				if (Operators.CompareString(OpenFileDialog1.FileName, "", false) != 0)
				{
					Application val = (Application)new ApplicationClass();
					Workbook val2 = ((_Application)val).Workbooks.Open(OpenFileDialog1.FileName, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value);
					VARIABLES.Pat = Path.GetDirectoryName(OpenFileDialog1.FileName) + "\\NUMEROS.txt";
					VARIABLES.Phat = Path.GetDirectoryName(OpenFileDialog1.FileName) + "\\CRUCES NUMEROS.txt";
					if (File.Exists(VARIABLES.Pat))
					{
						File.Delete(VARIABLES.Pat);
					}
					if (File.Exists(VARIABLES.Phat))
					{
						File.Delete(VARIABLES.Phat);
					}
					try
					{
						((_Application)val).Visible = true;
						int count = ((_Application)val).Worksheets.Count;
						for (int i = 1; i <= count; i++)
						{
							Worksheet val3 = (Worksheet)((_Application)val).Worksheets[(object)i];
							switch (((_Worksheet)val3).Name)
							{
							case "AGENDA":
							{
								int num5 = 2;
								((_Worksheet)val3).Select((object)Missing.Value);
								((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value].Select();
								while (Operators.CompareString(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
								{
									string text4 = Strings.Replace(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]), "'", "", 1, -1, (CompareMethod)0);
									if (Strings.Len(text4) > 30)
									{
										((_Worksheet)val3)[(object)("B" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value] = text4.Substring(0, 29);
									}
									else
									{
										((_Worksheet)val3)[(object)("B" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value] = text4;
									}
									if (Strings.Len(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value])) > 5)
									{
										int num6 = Strings.Len(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]));
										if (num6 == 11)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num6 == 12)
										{
											double num7 = Conversion.Val(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]).Substring(0, 2));
											if (num7 == 44.0)
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
											}
											else if (num7 == 45.0)
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
											}
											else if (num7 == 52.0)
											{
												if (Operators.CompareString(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 1), "*", false) == 0)
												{
													((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]);
												}
												else
												{
													((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
												}
											}
											else
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]);
											}
										}
										else if (num6 == 13)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num6 == 14)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num6 == 15)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num6 == 16)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num6 > 16)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]).Substring(0, 16);
										}
										MySqlConnection val9 = new MySqlConnection(VARIABLES.conn_string);
										sq = "";
										sq = "TEL =  '" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value])) + "' AND MT =  '" + ElEntryBox1.Text + "' AND NOC =  '" + ElComboBox1.Text + "' AND  NC =  '" + ElComboBox2.Text + "'";
										if (Operators.CompareString(Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value])), "", false) != 0)
										{
											sq = sq + " AND CONTACTO =  '" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value])) + "'";
										}
										if (Operators.CompareString(ElEntryBox2.Text, "", false) != 0)
										{
											sq = sq + " AND MODE =  '" + ElEntryBox2.Text + "'";
										}
										string text5 = "SELECT COUNT(*) FROM AGENDA WHERE " + sq;
										try
										{
											val9.Open();
											int num8 = 0;
											MySqlCommand val10 = new MySqlCommand(text5, val9);
											val10.CommandType = CommandType.Text;
											MySqlDataReader val11 = val10.ExecuteReader();
											while (val11.Read())
											{
												num8 = Conversions.ToInteger(val11[0]);
											}
											((Component)(object)val10).Dispose();
											val11.Close();
											((DbDataReader)(object)val11).Dispose();
											val9.Close();
											((Component)(object)val9).Dispose();
											if (num8 == 0)
											{
												string text6 = "INSERT INTO AGENDA (TEL,CONTACTO,MT,MODE,EMPRESA,IMEI,IMSI,NOC,NC,FECHA,ORIGEN) VALUES ('" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value])) + "','" + Strings.Trim(Strings.UCase(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num5)), (object)Missing.Value][(object)Missing.Value]))) + "','" + ElEntryBox1.Text + "','" + ElEntryBox2.Text + "','" + ElEntryBox3.Text + "','" + ElEntryBox4.Text + "','" + ElEntryBox5.Text + "','" + ElComboBox1.Text + "','" + ElComboBox2.Text + "','" + ElEntryBox6.Text + "','AGENDA')";
												val9.Open();
												MySqlCommand val12 = new MySqlCommand(text6, val9);
												val12.CommandType = CommandType.Text;
												val12.ExecuteNonQuery();
												object obj4;
												if (!File.Exists(VARIABLES.Pat))
												{
													obj4 = File.CreateText(VARIABLES.Pat);
													NewLateBinding.LateCall(obj4, (Type)null, "WriteLine", new object[1] { "NUMEROS" }, (string[])null, (Type[])null, (bool[])null, true);
													object obj5 = obj4;
													object[] array3 = new object[1];
													object[] array8 = array3;
													Range val8 = ((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value];
													array8[0] = RuntimeHelpers.GetObjectValue(val8[(object)Missing.Value]);
													object[] array = array3;
													object[] array9 = array;
													bool[] array5 = new bool[1] { true };
													NewLateBinding.LateCall(obj5, (Type)null, "WriteLine", array9, (string[])null, (Type[])null, array5, true);
													if (array5[0])
													{
														val8[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array[0]);
													}
												}
												else
												{
													obj4 = File.AppendText(VARIABLES.Pat);
													object obj6 = obj4;
													object[] array = new object[1];
													object[] array10 = array;
													Range val8 = ((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value];
													array10[0] = RuntimeHelpers.GetObjectValue(val8[(object)Missing.Value]);
													object[] array3 = array;
													object[] array11 = array3;
													bool[] array5 = new bool[1] { true };
													NewLateBinding.LateCall(obj6, (Type)null, "WriteLine", array11, (string[])null, (Type[])null, array5, true);
													if (array5[0])
													{
														val8[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array3[0]);
													}
												}
												NewLateBinding.LateCall(obj4, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
												((Component)(object)val12).Dispose();
											}
											((Component)(object)val10).Dispose();
											val9.Close();
											((Component)(object)val9).Dispose();
										}
										catch (Exception ex3)
										{
											ProjectData.SetProjectError(ex3);
											Exception ex4 = ex3;
											Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex4.Message), (MsgBoxStyle)16, (object)null);
											val9.Close();
											((Component)(object)val9).Dispose();
											Close();
											ProjectData.ClearProjectError();
										}
										finally
										{
										}
									}
									num5++;
									((_Worksheet)val3)[(object)("A" + Conversions.ToString(num5)), (object)Missing.Value].Select();
								}
								val3 = null;
								break;
							}
							case "LLE":
							{
								int num17 = 2;
								((_Worksheet)val3).Select((object)Missing.Value);
								((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value].Select();
								while (Operators.CompareString(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
								{
									string text13 = Strings.Replace(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]), "'", "", 1, -1, (CompareMethod)0);
									((_Worksheet)val3)[(object)("B" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value] = text13;
									if (Strings.Len(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value])) > 5)
									{
										int num18 = Strings.Len(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]));
										if (num18 == 11)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num18 == 12)
										{
											double num19 = Conversion.Val(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]).Substring(0, 2));
											if (num19 == 44.0)
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
											}
											else if (num19 == 45.0)
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
											}
											else if (num19 == 52.0)
											{
												if (Operators.CompareString(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 1), "*", false) == 0)
												{
													((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]);
												}
												else
												{
													((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
												}
											}
											else
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]);
											}
										}
										else if (num18 == 13)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num18 == 14)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num18 == 15)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num18 == 16)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num18 > 16)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]).Substring(0, 16);
										}
										MySqlConnection val21 = new MySqlConnection(VARIABLES.conn_string);
										sq = "";
										sq = "TEL =  '" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value])) + "' AND MT =  '" + ElEntryBox1.Text + "' AND NOC =  '" + ElComboBox1.Text + "' AND  NC =  '" + ElComboBox2.Text + "'";
										if (Operators.CompareString(Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value])), "", false) != 0)
										{
											sq = sq + " AND CONTACTO =  '" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value])) + "'";
										}
										if (Operators.CompareString(ElEntryBox2.Text, "", false) != 0)
										{
											sq = sq + " AND MODE =  '" + ElEntryBox2.Text + "'";
										}
										string text14 = "SELECT COUNT(*) FROM AGENDA WHERE " + sq;
										try
										{
											val21.Open();
											int num20 = 0;
											MySqlCommand val22 = new MySqlCommand(text14, val21);
											val22.CommandType = CommandType.Text;
											MySqlDataReader val23 = val22.ExecuteReader();
											while (val23.Read())
											{
												num20 = Conversions.ToInteger(val23[0]);
											}
											((Component)(object)val22).Dispose();
											val23.Close();
											((DbDataReader)(object)val23).Dispose();
											val21.Close();
											((Component)(object)val21).Dispose();
											if (num20 == 0)
											{
												string text15 = "INSERT INTO AGENDA (TEL,CONTACTO,MT,MODE,EMPRESA,IMEI,IMSI,NOC,NC,FECHA,ORIGEN) VALUES ('" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value])) + "','" + Strings.Trim(Strings.UCase(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num17)), (object)Missing.Value][(object)Missing.Value]))) + "','" + ElEntryBox1.Text + "','" + ElEntryBox2.Text + "','" + ElEntryBox3.Text + "','" + ElEntryBox4.Text + "','" + ElEntryBox5.Text + "','" + ElComboBox1.Text + "','" + ElComboBox2.Text + "','" + ElEntryBox6.Text + "','LLAMADA_E')";
												val21.Open();
												MySqlCommand val24 = new MySqlCommand(text15, val21);
												val24.CommandType = CommandType.Text;
												val24.ExecuteNonQuery();
												object obj13;
												if (!File.Exists(VARIABLES.Pat))
												{
													obj13 = File.CreateText(VARIABLES.Pat);
													NewLateBinding.LateCall(obj13, (Type)null, "WriteLine", new object[1] { "NUMEROS" }, (string[])null, (Type[])null, (bool[])null, true);
													object obj14 = obj13;
													object[] array = new object[1];
													object[] array20 = array;
													Range val8 = ((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value];
													array20[0] = RuntimeHelpers.GetObjectValue(val8[(object)Missing.Value]);
													object[] array3 = array;
													object[] array21 = array3;
													bool[] array5 = new bool[1] { true };
													NewLateBinding.LateCall(obj14, (Type)null, "WriteLine", array21, (string[])null, (Type[])null, array5, true);
													if (array5[0])
													{
														val8[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array3[0]);
													}
												}
												else
												{
													obj13 = File.AppendText(VARIABLES.Pat);
													object obj15 = obj13;
													object[] array = new object[1];
													object[] array22 = array;
													Range val8 = ((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value];
													array22[0] = RuntimeHelpers.GetObjectValue(val8[(object)Missing.Value]);
													object[] array3 = array;
													object[] array23 = array3;
													bool[] array5 = new bool[1] { true };
													NewLateBinding.LateCall(obj15, (Type)null, "WriteLine", array23, (string[])null, (Type[])null, array5, true);
													if (array5[0])
													{
														val8[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array3[0]);
													}
												}
												NewLateBinding.LateCall(obj13, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
												((Component)(object)val24).Dispose();
												val21.Close();
												((Component)(object)val21).Dispose();
											}
										}
										catch (Exception ex9)
										{
											ProjectData.SetProjectError(ex9);
											Exception ex10 = ex9;
											Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex10.Message), (MsgBoxStyle)16, (object)null);
											val21.Close();
											((Component)(object)val21).Dispose();
											Close();
											ProjectData.ClearProjectError();
										}
										finally
										{
										}
									}
									num17++;
									((_Worksheet)val3)[(object)("A" + Conversions.ToString(num17)), (object)Missing.Value].Select();
								}
								val3 = null;
								break;
							}
							case "LLS":
							{
								int num9 = 2;
								((_Worksheet)val3).Select((object)Missing.Value);
								((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value].Select();
								while (Operators.CompareString(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
								{
									string text7 = Strings.Replace(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]), "'", "", 1, -1, (CompareMethod)0);
									((_Worksheet)val3)[(object)("B" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value] = text7;
									if (Strings.Len(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value])) > 5)
									{
										int num10 = Strings.Len(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]));
										if (num10 == 11)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num10 == 12)
										{
											double num11 = Conversion.Val(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]).Substring(0, 2));
											if (num11 == 44.0)
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
											}
											else if (num11 == 45.0)
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
											}
											else if (num11 == 52.0)
											{
												if (Operators.CompareString(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 1), "*", false) == 0)
												{
													((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]);
												}
												else
												{
													((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
												}
											}
											else
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]);
											}
										}
										else if (num10 == 13)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num10 == 14)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num10 == 15)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num10 == 16)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num10 > 16)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]).Substring(0, 16);
										}
										MySqlConnection val13 = new MySqlConnection(VARIABLES.conn_string);
										sq = "";
										sq = "TEL =  '" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value])) + "' AND MT =  '" + ElEntryBox1.Text + "' AND NOC =  '" + ElComboBox1.Text + "' AND  NC =  '" + ElComboBox2.Text + "'";
										if (Operators.CompareString(Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value])), "", false) != 0)
										{
											sq = sq + " AND CONTACTO =  '" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value])) + "'";
										}
										if (Operators.CompareString(ElEntryBox2.Text, "", false) != 0)
										{
											sq = sq + " AND MODE =  '" + ElEntryBox2.Text + "'";
										}
										string text8 = "SELECT COUNT(*) FROM AGENDA WHERE " + sq;
										try
										{
											val13.Open();
											int num12 = 0;
											MySqlCommand val14 = new MySqlCommand(text8, val13);
											val14.CommandType = CommandType.Text;
											MySqlDataReader val15 = val14.ExecuteReader();
											while (val15.Read())
											{
												num12 = Conversions.ToInteger(val15[0]);
											}
											((Component)(object)val14).Dispose();
											val15.Close();
											((DbDataReader)(object)val15).Dispose();
											val13.Close();
											((Component)(object)val13).Dispose();
											if (num12 == 0)
											{
												string text9 = "INSERT INTO AGENDA (TEL,CONTACTO,MT,MODE,EMPRESA,IMEI,IMSI,NOC,NC,FECHA,ORIGEN) VALUES ('" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value])) + "','" + Strings.Trim(Strings.UCase(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num9)), (object)Missing.Value][(object)Missing.Value]))) + "','" + ElEntryBox1.Text + "','" + ElEntryBox2.Text + "','" + ElEntryBox3.Text + "','" + ElEntryBox4.Text + "','" + ElEntryBox5.Text + "','" + ElComboBox1.Text + "','" + ElComboBox2.Text + "','" + ElEntryBox6.Text + "','LLAMADA_S')";
												val13.Open();
												MySqlCommand val16 = new MySqlCommand(text9, val13);
												val16.CommandType = CommandType.Text;
												val16.ExecuteNonQuery();
												object obj7;
												if (!File.Exists(VARIABLES.Pat))
												{
													obj7 = File.CreateText(VARIABLES.Pat);
													NewLateBinding.LateCall(obj7, (Type)null, "WriteLine", new object[1] { "NUMEROS" }, (string[])null, (Type[])null, (bool[])null, true);
													object obj8 = obj7;
													object[] array = new object[1];
													object[] array12 = array;
													Range val8 = ((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value];
													array12[0] = RuntimeHelpers.GetObjectValue(val8[(object)Missing.Value]);
													object[] array3 = array;
													object[] array13 = array3;
													bool[] array5 = new bool[1] { true };
													NewLateBinding.LateCall(obj8, (Type)null, "WriteLine", array13, (string[])null, (Type[])null, array5, true);
													if (array5[0])
													{
														val8[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array3[0]);
													}
												}
												else
												{
													obj7 = File.AppendText(VARIABLES.Pat);
													object obj9 = obj7;
													object[] array = new object[1];
													object[] array14 = array;
													Range val8 = ((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value];
													array14[0] = RuntimeHelpers.GetObjectValue(val8[(object)Missing.Value]);
													object[] array3 = array;
													object[] array15 = array3;
													bool[] array5 = new bool[1] { true };
													NewLateBinding.LateCall(obj9, (Type)null, "WriteLine", array15, (string[])null, (Type[])null, array5, true);
													if (array5[0])
													{
														val8[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array3[0]);
													}
												}
												NewLateBinding.LateCall(obj7, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
												((Component)(object)val16).Dispose();
												val13.Close();
												((Component)(object)val13).Dispose();
											}
										}
										catch (Exception ex5)
										{
											ProjectData.SetProjectError(ex5);
											Exception ex6 = ex5;
											Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex6.Message), (MsgBoxStyle)16, (object)null);
											val13.Close();
											((Component)(object)val13).Dispose();
											Close();
											ProjectData.ClearProjectError();
										}
										finally
										{
										}
									}
									num9++;
									((_Worksheet)val3)[(object)("A" + Conversions.ToString(num9)), (object)Missing.Value].Select();
								}
								val3 = null;
								break;
							}
							case "ME":
							{
								int num13 = 2;
								((_Worksheet)val3).Select((object)Missing.Value);
								((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value].Select();
								while (Operators.CompareString(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
								{
									string text10 = Strings.Replace(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]), "'", "", 1, -1, (CompareMethod)0);
									((_Worksheet)val3)[(object)("B" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value] = text10;
									if (Strings.Len(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value])) > 5)
									{
										int num14 = Strings.Len(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]));
										if (num14 == 11)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num14 == 12)
										{
											double num15 = Conversion.Val(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]).Substring(0, 2));
											if (num15 == 44.0)
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
											}
											else if (num15 == 45.0)
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
											}
											else if (num15 == 52.0)
											{
												if (Operators.CompareString(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 1), "*", false) == 0)
												{
													((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]);
												}
												else
												{
													((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
												}
											}
											else
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]);
											}
										}
										else if (num14 == 13)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num14 == 14)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num14 == 15)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num14 == 16)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num14 > 16)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]).Substring(0, 16);
										}
										MySqlConnection val17 = new MySqlConnection(VARIABLES.conn_string);
										sq = "";
										sq = "TEL =  '" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value])) + "' AND MT =  '" + ElEntryBox1.Text + "' AND NOC =  '" + ElComboBox1.Text + "' AND  NC =  '" + ElComboBox2.Text + "'";
										if (Operators.CompareString(Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value])), "", false) != 0)
										{
											sq = sq + " AND CONTACTO =  '" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value])) + "'";
										}
										if (Operators.CompareString(ElEntryBox2.Text, "", false) != 0)
										{
											sq = sq + " AND MODE =  '" + ElEntryBox2.Text + "'";
										}
										string text11 = "SELECT COUNT(*) FROM AGENDA WHERE " + sq;
										try
										{
											val17.Open();
											int num16 = 0;
											MySqlCommand val18 = new MySqlCommand(text11, val17);
											val18.CommandType = CommandType.Text;
											MySqlDataReader val19 = val18.ExecuteReader();
											while (val19.Read())
											{
												num16 = Conversions.ToInteger(val19[0]);
											}
											((Component)(object)val18).Dispose();
											val19.Close();
											((DbDataReader)(object)val19).Dispose();
											val17.Close();
											((Component)(object)val17).Dispose();
											if (num16 == 0)
											{
												string text12 = "INSERT INTO AGENDA (TEL,CONTACTO,MT,MODE,EMPRESA,IMEI,IMSI,NOC,NC,FECHA,ORIGEN) VALUES ('" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value])) + "','" + Strings.Trim(Strings.UCase(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num13)), (object)Missing.Value][(object)Missing.Value]))) + "','" + ElEntryBox1.Text + "','" + ElEntryBox2.Text + "','" + ElEntryBox3.Text + "','" + ElEntryBox4.Text + "','" + ElEntryBox5.Text + "','" + ElComboBox1.Text + "','" + ElComboBox2.Text + "','" + ElEntryBox6.Text + "','MENSAJE_E')";
												val17.Open();
												MySqlCommand val20 = new MySqlCommand(text12, val17);
												val20.CommandType = CommandType.Text;
												val20.ExecuteNonQuery();
												object obj10;
												if (!File.Exists(VARIABLES.Pat))
												{
													obj10 = File.CreateText(VARIABLES.Pat);
													NewLateBinding.LateCall(obj10, (Type)null, "WriteLine", new object[1] { "NUMEROS" }, (string[])null, (Type[])null, (bool[])null, true);
													object obj11 = obj10;
													object[] array = new object[1];
													object[] array16 = array;
													Range val8 = ((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value];
													array16[0] = RuntimeHelpers.GetObjectValue(val8[(object)Missing.Value]);
													object[] array3 = array;
													object[] array17 = array3;
													bool[] array5 = new bool[1] { true };
													NewLateBinding.LateCall(obj11, (Type)null, "WriteLine", array17, (string[])null, (Type[])null, array5, true);
													if (array5[0])
													{
														val8[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array3[0]);
													}
												}
												else
												{
													obj10 = File.AppendText(VARIABLES.Pat);
													object obj12 = obj10;
													object[] array = new object[1];
													object[] array18 = array;
													Range val8 = ((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value];
													array18[0] = RuntimeHelpers.GetObjectValue(val8[(object)Missing.Value]);
													object[] array3 = array;
													object[] array19 = array3;
													bool[] array5 = new bool[1] { true };
													NewLateBinding.LateCall(obj12, (Type)null, "WriteLine", array19, (string[])null, (Type[])null, array5, true);
													if (array5[0])
													{
														val8[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array3[0]);
													}
												}
												NewLateBinding.LateCall(obj10, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
												((Component)(object)val20).Dispose();
												val17.Close();
												((Component)(object)val17).Dispose();
											}
										}
										catch (Exception ex7)
										{
											ProjectData.SetProjectError(ex7);
											Exception ex8 = ex7;
											Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex8.Message), (MsgBoxStyle)16, (object)null);
											val17.Close();
											((Component)(object)val17).Dispose();
											Close();
											ProjectData.ClearProjectError();
										}
										finally
										{
										}
									}
									num13++;
									((_Worksheet)val3)[(object)("A" + Conversions.ToString(num13)), (object)Missing.Value].Select();
								}
								val3 = null;
								break;
							}
							case "MS":
							{
								int num = 2;
								((_Worksheet)val3).Select((object)Missing.Value);
								((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value].Select();
								while (Operators.CompareString(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
								{
									string text = Strings.Replace(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), "'", "", 1, -1, (CompareMethod)0);
									((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = text;
									if (Strings.Len(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) > 5)
									{
										int num2 = Strings.Len(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]));
										if (num2 == 11)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num2 == 12)
										{
											double num3 = Conversion.Val(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(0, 2));
											if (num3 == 44.0)
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
											}
											else if (num3 == 45.0)
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
											}
											else if (num3 == 52.0)
											{
												if (Operators.CompareString(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 1), "*", false) == 0)
												{
													((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]);
												}
												else
												{
													((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
												}
											}
											else
											{
												((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = RuntimeHelpers.GetObjectValue(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]);
											}
										}
										else if (num2 == 13)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num2 == 14)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num2 == 15)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num2 == 16)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]);
										}
										else if (num2 > 16)
										{
											((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(0, 16);
										}
										MySqlConnection val4 = new MySqlConnection(VARIABLES.conn_string);
										sq = "";
										sq = "TEL =  '" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) + "' AND MT =  '" + ElEntryBox1.Text + "' AND NOC =  '" + ElComboBox1.Text + "' AND  NC =  '" + ElComboBox2.Text + "'";
										if (Operators.CompareString(Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])), "", false) != 0)
										{
											sq = sq + " AND CONTACTO =  '" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) + "'";
										}
										if (Operators.CompareString(ElEntryBox2.Text, "", false) != 0)
										{
											sq = sq + " AND MODE =  '" + ElEntryBox2.Text + "'";
										}
										string text2 = "SELECT COUNT(*) FROM AGENDA WHERE " + sq;
										try
										{
											val4.Open();
											int num4 = 0;
											MySqlCommand val5 = new MySqlCommand(text2, val4);
											val5.CommandType = CommandType.Text;
											MySqlDataReader val6 = val5.ExecuteReader();
											while (val6.Read())
											{
												num4 = Conversions.ToInteger(val6[0]);
											}
											((Component)(object)val5).Dispose();
											val6.Close();
											((DbDataReader)(object)val6).Dispose();
											val4.Close();
											((Component)(object)val4).Dispose();
											if (num4 == 0)
											{
												string text3 = "INSERT INTO AGENDA (TEL,CONTACTO,MT,MODE,EMPRESA,IMEI,IMSI,NOC,NC,FECHA,ORIGEN) VALUES ('" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) + "','" + Strings.Trim(Strings.UCase(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]))) + "','" + ElEntryBox1.Text + "','" + ElEntryBox2.Text + "','" + ElEntryBox3.Text + "','" + ElEntryBox4.Text + "','" + ElEntryBox5.Text + "','" + ElComboBox1.Text + "','" + ElComboBox2.Text + "','" + ElEntryBox6.Text + "','MENSAJE_S')";
												val4.Open();
												MySqlCommand val7 = new MySqlCommand(text3, val4);
												val7.CommandType = CommandType.Text;
												val7.ExecuteNonQuery();
												object obj;
												if (!File.Exists(VARIABLES.Pat))
												{
													obj = File.CreateText(VARIABLES.Pat);
													NewLateBinding.LateCall(obj, (Type)null, "WriteLine", new object[1] { "NUMEROS" }, (string[])null, (Type[])null, (bool[])null, true);
													object obj2 = obj;
													object[] array = new object[1];
													object[] array2 = array;
													Range val8 = ((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value];
													array2[0] = RuntimeHelpers.GetObjectValue(val8[(object)Missing.Value]);
													object[] array3 = array;
													object[] array4 = array3;
													bool[] array5 = new bool[1] { true };
													NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", array4, (string[])null, (Type[])null, array5, true);
													if (array5[0])
													{
														val8[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array3[0]);
													}
												}
												else
												{
													obj = File.AppendText(VARIABLES.Pat);
													object obj3 = obj;
													object[] array = new object[1];
													object[] array6 = array;
													Range val8 = ((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value];
													array6[0] = RuntimeHelpers.GetObjectValue(val8[(object)Missing.Value]);
													object[] array3 = array;
													object[] array7 = array3;
													bool[] array5 = new bool[1] { true };
													NewLateBinding.LateCall(obj3, (Type)null, "WriteLine", array7, (string[])null, (Type[])null, array5, true);
													if (array5[0])
													{
														val8[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array3[0]);
													}
												}
												NewLateBinding.LateCall(obj, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
												((Component)(object)val7).Dispose();
												val4.Close();
												((Component)(object)val4).Dispose();
											}
										}
										catch (Exception ex)
										{
											ProjectData.SetProjectError(ex);
											Exception ex2 = ex;
											Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
											val4.Close();
											((Component)(object)val4).Dispose();
											Close();
											ProjectData.ClearProjectError();
										}
										finally
										{
										}
									}
									num++;
									((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value].Select();
								}
								val3 = null;
								break;
							}
							}
						}
						((_Workbook)val2).Close((object)false, (object)Missing.Value, (object)Missing.Value);
						val2 = null;
						((_Application)val).Quit();
						val = null;
						ElEntryBox5.Text = "";
						ElEntryBox5.Select();
						ElComboBox1.Items.Clear();
						ElComboBox1.Enabled = false;
						ElComboBox2.Items.Clear();
						ElComboBox2.DropDownStyle = (DropDownStyles)2;
						ElComboBox2.Enabled = false;
						ElEntryBox1.Enabled = false;
						((Control)(object)ButtonX1).Enabled = false;
						((Control)(object)ButtonX2).Enabled = false;
						VARIABLES.CRUCES();
						CERRAREXCEL();
						Close();
						return;
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex12.Message), (MsgBoxStyle)16, (object)null);
						((_Workbook)val2).Close((object)false, (object)Missing.Value, (object)Missing.Value);
						val2 = null;
						((_Application)val).Quit();
						val = null;
						CERRAREXCEL();
						Close();
						ProjectData.ClearProjectError();
						return;
					}
					finally
					{
					}
				}
				MessageBox.Show("NO SELECCIONO NINGUN ARCHIVO", "CAPTURA DE INTEGRADAS", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
			}
			else
			{
				MessageBox.Show("NO HA SELECCIONADO EL OFICIAL DEL CASO Y/O NOMBRE DEL CASO", "CAPTURA DE AGENDA", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
			}
		}
	}

	private void ElComboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ElComboBox2.Text = "";
		ElComboBox2.Items.Clear();
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "SELECT * FROM CASOS WHERE EDO = '" + ElComboBox3.Text + "' AND NOC = '" + ElComboBox1.Text + "' ORDER BY NC";
		try
		{
			val.Open();
			MySqlCommand val2 = new MySqlCommand(text, val);
			val2.CommandType = CommandType.Text;
			MySqlDataReader val3 = val2.ExecuteReader();
			while (val3.Read())
			{
				ElComboBox2.Items.Add(RuntimeHelpers.GetObjectValue(val3[1]));
			}
			ElComboBox2.Items.Add("OTRO CASO Y/O EVENTO");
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

	private void ButtonX2_Click(object sender, EventArgs e)
	{
		ElEntryBox1.Text = "";
		ElEntryBox2.Text = "";
		ElEntryBox3.Text = "";
		ElEntryBox4.Text = "";
		ElEntryBox5.Text = "";
		ElComboBox1.Items.Clear();
		ElComboBox2.Items.Clear();
		ElComboBox3.Items.Clear();
		ElComboBox2.DropDownStyle = (DropDownStyles)2;
		datos();
	}

	private void ElComboBox2_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(ElComboBox2.Text, "OTRO CASO Y/O EVENTO", false) == 0)
		{
			ElComboBox2.Items.Clear();
			ElComboBox2.Text = "";
			ElComboBox2.Select();
		}
	}

	private void ElComboBox3_PaddingChanged(object sender, EventArgs e)
	{
	}

	private void ElComboBox3_SelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		ElComboBox1.Items.Clear();
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "SELECT DISTINCT(NOC) FROM CASOS WHERE EDO = '" + ElComboBox3.Text + "' ORDER BY NOC";
		try
		{
			val.Open();
			MySqlCommand val2 = new MySqlCommand(text, val);
			val2.CommandType = CommandType.Text;
			MySqlDataReader val3 = val2.ExecuteReader();
			while (val3.Read())
			{
				ElComboBox1.Items.Add(RuntimeHelpers.GetObjectValue(val3[0]));
			}
			ElComboBox1.Items.Add("SIN OFICIAL DE CASO");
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

	private void ButtonX3_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void ButtonX4_Click(object sender, EventArgs e)
	{
		//IL_0db3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e96: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected O, but got Unknown
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Expected O, but got Unknown
		//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a41: Expected O, but got Unknown
		OpenFileDialog1.InitialDirectory = "C:\\";
		OpenFileDialog1.Filter = "Archivos Excel 2003|*.xls| Archivos Excel 2007|*.xlsx";
		OpenFileDialog1.Title = "ABRIR ARCHIVO DE EXCEL";
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.ShowDialog();
		if (Operators.CompareString(OpenFileDialog1.FileName, "", false) == 0)
		{
			MessageBox.Show("NO SELECCIONO NINGUN ARCHIVO", "CAPTURA DE FACTURAS", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
			return;
		}
		Application val = (Application)new ApplicationClass();
		Workbook val2 = ((_Application)val).Workbooks.Open(OpenFileDialog1.FileName, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value);
		VARIABLES.Pat = Path.GetDirectoryName(OpenFileDialog1.FileName) + "\\NUMEROS.txt";
		VARIABLES.Phat = Path.GetDirectoryName(OpenFileDialog1.FileName) + "\\CRUCES FACTURAS.txt";
		if (File.Exists(VARIABLES.Pat))
		{
			File.Delete(VARIABLES.Pat);
		}
		if (File.Exists(VARIABLES.Phat))
		{
			File.Delete(VARIABLES.Phat);
		}
		checked
		{
			try
			{
				((_Application)val).Visible = true;
				int count = ((_Application)val).Worksheets.Count;
				for (int i = 1; i <= count; i++)
				{
					Worksheet val3 = (Worksheet)((_Application)val).Worksheets[(object)i];
					string name = ((_Worksheet)val3).Name;
					if (Operators.CompareString(name, "FACTURAS", false) != 0)
					{
						continue;
					}
					int num = 2;
					((_Worksheet)val3).Select((object)Missing.Value);
					((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value].Select();
					while (Operators.CompareString(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
					{
						MySqlConnection val4 = new MySqlConnection(VARIABLES.conn_string);
						string text = "";
						string text2 = "";
						((_Worksheet)val3)[(object)("F" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("F" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]));
						string text3 = Strings.Mid(Conversions.ToString(((_Worksheet)val3)[(object)("E" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), 1, 2);
						string text4 = Strings.Mid(Conversions.ToString(((_Worksheet)val3)[(object)("E" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), 4, 2);
						string text5 = Strings.Mid(Conversions.ToString(((_Worksheet)val3)[(object)("E" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), 7, 4);
						string text6 = text5 + "/" + text4 + "/" + text3;
						((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]));
						if (Operators.ConditionalCompareObjectNotEqual(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value], (object)"", false))
						{
							((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]));
						}
						if (Operators.CompareString(Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("F" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])), "", false) != 0)
						{
							DateTime dateTime = DateTime.FromOADate(Conversions.ToDouble(Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("F" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]))));
							text2 = Strings.Format((object)dateTime, "HH:mm:ss");
							text = "ID_1 =  '" + Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]) + "' AND ALIAS =  '" + Conversions.ToString(((_Worksheet)val3)[(object)("D" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]) + "' AND  FECHA =  '" + text6 + "' AND  HORA =  '" + text2 + "' AND  RESUMEN =  '" + Conversions.ToString(((_Worksheet)val3)[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]) + "'";
						}
						else
						{
							text = "ID_1 =  '" + Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]) + "' AND ALIAS =  '" + Conversions.ToString(((_Worksheet)val3)[(object)("D" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]) + "' AND  FECHA =  '" + text6 + "' AND  RESUMEN =  '" + Conversions.ToString(((_Worksheet)val3)[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]) + "'";
						}
						if (Operators.CompareString(Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("C" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])), "", false) != 0)
						{
							text = text + " AND ID_2 =  '" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("C" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) + "'";
						}
						string text7 = "SELECT COUNT(*) FROM FACTURAS WHERE " + text;
						try
						{
							val4.Open();
							int num2 = 0;
							MySqlCommand val5 = new MySqlCommand(text7, val4);
							val5.CommandType = CommandType.Text;
							MySqlDataReader val6 = val5.ExecuteReader();
							while (val6.Read())
							{
								num2 = Conversions.ToInteger(val6[0]);
							}
							((Component)(object)val5).Dispose();
							val6.Close();
							((DbDataReader)(object)val6).Dispose();
							val4.Close();
							((Component)(object)val4).Dispose();
							if (num2 == 0)
							{
								string text8 = "";
								text8 = ((Operators.CompareString(text2, "", false) == 0) ? ("INSERT INTO FACTURAS (NUMERO,ID_1,ID_2,ALIAS,FECHA,RESUMEN) VALUES ('" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) + "','" + Strings.Trim(Strings.UCase(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]))) + "','" + Strings.Trim(Strings.UCase(Conversions.ToString(((_Worksheet)val3)[(object)("C" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]))) + "','" + Strings.UCase(Conversions.ToString(((_Worksheet)val3)[(object)("D" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) + "','" + text6 + "','" + Strings.UCase(Conversions.ToString(((_Worksheet)val3)[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) + "')") : ("INSERT INTO FACTURAS (NUMERO,ID_1,ID_2,ALIAS,FECHA,HORA,RESUMEN) VALUES ('" + Strings.Trim(Conversions.ToString(((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) + "','" + Strings.Trim(Strings.UCase(Conversions.ToString(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]))) + "','" + Strings.Trim(Strings.UCase(Conversions.ToString(((_Worksheet)val3)[(object)("C" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]))) + "','" + Strings.UCase(Conversions.ToString(((_Worksheet)val3)[(object)("D" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) + "','" + text6 + "','" + text2 + "','" + Strings.UCase(Conversions.ToString(((_Worksheet)val3)[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) + "')"));
								val4.Open();
								MySqlCommand val7 = new MySqlCommand(text8, val4);
								val7.CommandType = CommandType.Text;
								val7.ExecuteNonQuery();
								object obj;
								if (!File.Exists(VARIABLES.Pat))
								{
									obj = File.CreateText(VARIABLES.Pat);
									NewLateBinding.LateCall(obj, (Type)null, "WriteLine", new object[1] { "NUMEROS" }, (string[])null, (Type[])null, (bool[])null, true);
									if (Operators.ConditionalCompareObjectNotEqual(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value], (object)"", false))
									{
										object obj2 = obj;
										object[] array = new object[1];
										object[] array2 = array;
										Range val8 = ((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value];
										array2[0] = RuntimeHelpers.GetObjectValue(val8[(object)Missing.Value]);
										object[] array3 = array;
										object[] array4 = array3;
										bool[] array5 = new bool[1] { true };
										NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", array4, (string[])null, (Type[])null, array5, true);
										if (array5[0])
										{
											val8[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array3[0]);
										}
									}
									if (Operators.ConditionalCompareObjectNotEqual(((_Worksheet)val3)[(object)("C" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value], (object)"", false))
									{
										object obj3 = obj;
										object[] array3 = new object[1];
										object[] array6 = array3;
										Range val8 = ((_Worksheet)val3)[(object)("C" + Conversions.ToString(num)), (object)Missing.Value];
										array6[0] = RuntimeHelpers.GetObjectValue(val8[(object)Missing.Value]);
										object[] array = array3;
										object[] array7 = array;
										bool[] array5 = new bool[1] { true };
										NewLateBinding.LateCall(obj3, (Type)null, "WriteLine", array7, (string[])null, (Type[])null, array5, true);
										if (array5[0])
										{
											val8[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array[0]);
										}
									}
								}
								else
								{
									obj = File.AppendText(VARIABLES.Pat);
									if (Operators.ConditionalCompareObjectNotEqual(((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value], (object)"", false))
									{
										object obj4 = obj;
										object[] array3 = new object[1];
										object[] array8 = array3;
										Range val8 = ((_Worksheet)val3)[(object)("B" + Conversions.ToString(num)), (object)Missing.Value];
										array8[0] = RuntimeHelpers.GetObjectValue(val8[(object)Missing.Value]);
										object[] array = array3;
										object[] array9 = array;
										bool[] array5 = new bool[1] { true };
										NewLateBinding.LateCall(obj4, (Type)null, "WriteLine", array9, (string[])null, (Type[])null, array5, true);
										if (array5[0])
										{
											val8[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array[0]);
										}
									}
									if (Operators.ConditionalCompareObjectNotEqual(((_Worksheet)val3)[(object)("C" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value], (object)"", false))
									{
										object obj5 = obj;
										object[] array3 = new object[1];
										object[] array10 = array3;
										Range val8 = ((_Worksheet)val3)[(object)("C" + Conversions.ToString(num)), (object)Missing.Value];
										array10[0] = RuntimeHelpers.GetObjectValue(val8[(object)Missing.Value]);
										object[] array = array3;
										object[] array11 = array;
										bool[] array5 = new bool[1] { true };
										NewLateBinding.LateCall(obj5, (Type)null, "WriteLine", array11, (string[])null, (Type[])null, array5, true);
										if (array5[0])
										{
											val8[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array[0]);
										}
									}
								}
								NewLateBinding.LateCall(obj, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
								((Component)(object)val7).Dispose();
							}
							((Component)(object)val5).Dispose();
							val4.Close();
							((Component)(object)val4).Dispose();
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
							val4.Close();
							((Component)(object)val4).Dispose();
							Close();
							ProjectData.ClearProjectError();
						}
						finally
						{
						}
						num++;
						((_Worksheet)val3)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value].Select();
					}
					val3 = null;
				}
				((_Workbook)val2).Close((object)false, (object)Missing.Value, (object)Missing.Value);
				val2 = null;
				((_Application)val).Quit();
				val = null;
				VARIABLES.CRUCES();
				CERRAREXCEL();
				Close();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex4.Message), (MsgBoxStyle)16, (object)null);
				((_Workbook)val2).Close((object)false, (object)Missing.Value, (object)Missing.Value);
				val2 = null;
				((_Application)val).Quit();
				val = null;
				CERRAREXCEL();
				Close();
				ProjectData.ClearProjectError();
			}
			finally
			{
			}
		}
	}

	private string TesttSr()
	{
		throw new NotImplementedException();
	}
}
