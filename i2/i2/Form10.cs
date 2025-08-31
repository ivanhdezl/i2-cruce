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
public class Form10 : Form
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

	[AccessedThroughProperty("ElEntryBox5")]
	private ELEntryBox _ElEntryBox5;

	[AccessedThroughProperty("ElEntryBox6")]
	private ELEntryBox _ElEntryBox6;

	[AccessedThroughProperty("ElEntryBox7")]
	private ELEntryBox _ElEntryBox7;

	[AccessedThroughProperty("ElEntryBox8")]
	private ELEntryBox _ElEntryBox8;

	[AccessedThroughProperty("ElEntryBox9")]
	private ELEntryBox _ElEntryBox9;

	[AccessedThroughProperty("ButtonX1")]
	private ButtonX _ButtonX1;

	[AccessedThroughProperty("ButtonX2")]
	private ButtonX _ButtonX2;

	[AccessedThroughProperty("ButtonX3")]
	private ButtonX _ButtonX3;

	[AccessedThroughProperty("ButtonX4")]
	private ButtonX _ButtonX4;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

	private string NUI;

	private string NOCA;

	private string CAT;

	private string GEN;

	private string MUN;

	private string ESTADO;

	private string NOFI;

	private string NOIN;

	private string NOAS;

	internal virtual ELEntryBox ElEntryBox1
	{
		get
		{
			return _ElEntryBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ElEntryBox1_Click;
			KeyPressEventHandler value3 = ElEntryBox1_KeyPress;
			EventHandler value4 = ElEntryBox1_LostFocus;
			if (_ElEntryBox1 != null)
			{
				_ElEntryBox1.Click -= value2;
				_ElEntryBox1.KeyPress -= value3;
				_ElEntryBox1.LostFocus -= value4;
			}
			_ElEntryBox1 = value;
			if (_ElEntryBox1 != null)
			{
				_ElEntryBox1.Click += value2;
				_ElEntryBox1.KeyPress += value3;
				_ElEntryBox1.LostFocus += value4;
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

	internal virtual ELEntryBox ElEntryBox7
	{
		get
		{
			return _ElEntryBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ElEntryBox7_LostFocus;
			if (_ElEntryBox7 != null)
			{
				_ElEntryBox7.LostFocus -= value2;
			}
			_ElEntryBox7 = value;
			if (_ElEntryBox7 != null)
			{
				_ElEntryBox7.LostFocus += value2;
			}
		}
	}

	internal virtual ELEntryBox ElEntryBox8
	{
		get
		{
			return _ElEntryBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ElEntryBox8_LostFocus;
			if (_ElEntryBox8 != null)
			{
				_ElEntryBox8.LostFocus -= value2;
			}
			_ElEntryBox8 = value;
			if (_ElEntryBox8 != null)
			{
				_ElEntryBox8.LostFocus += value2;
			}
		}
	}

	internal virtual ELEntryBox ElEntryBox9
	{
		get
		{
			return _ElEntryBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ElEntryBox9_LostFocus;
			if (_ElEntryBox9 != null)
			{
				_ElEntryBox9.LostFocus -= value2;
			}
			_ElEntryBox9 = value;
			if (_ElEntryBox9 != null)
			{
				_ElEntryBox9.LostFocus += value2;
			}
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

	internal virtual Label Label1
	{
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_Label1 = value;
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
			EventHandler value2 = PictureBox2_Click;
			if (_PictureBox2 != null)
			{
				_PictureBox2.Click -= value2;
			}
			_PictureBox2 = value;
			if (_PictureBox2 != null)
			{
				_PictureBox2.Click += value2;
			}
		}
	}

	public Form10()
	{
		base.FormClosing += Form10_FormClosing;
		base.Load += Form10_Load;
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
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(i2.Form10));
		this.ElEntryBox1 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox2 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox3 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox4 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox5 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox6 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox7 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox8 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox9 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ButtonX1 = new ButtonX();
		this.ButtonX2 = new ButtonX();
		this.ButtonX3 = new ButtonX();
		this.ButtonX4 = new ButtonX();
		this.Label1 = new System.Windows.Forms.Label();
		this.PictureBox2 = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox9).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
		this.SuspendLayout();
		this.ElEntryBox1.CaptionStyle.CaptionSize = 120;
		this.ElEntryBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox1.CaptionStyle.TextStyle.Text = "No. DE INVENTARIO";
		this.ElEntryBox1.EditBoxStyle.FlashBackColor = System.Drawing.Color.Purple;
		this.ElEntryBox1.EditBoxStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox = this.ElEntryBox1;
		System.Drawing.Point location = new System.Drawing.Point(29, 42);
		elEntryBox.Location = location;
		this.ElEntryBox1.Name = "ElEntryBox1";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox2 = this.ElEntryBox1;
		System.Drawing.Size size = new System.Drawing.Size(299, 25);
		elEntryBox2.Size = size;
		this.ElEntryBox1.TabIndex = 69;
		this.ElEntryBox1.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox1.Value = "";
		this.ElEntryBox2.CaptionStyle.CaptionSize = 120;
		this.ElEntryBox2.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox2.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox2.CaptionStyle.TextStyle.Text = "NOMBRE DEL CASO";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox3 = this.ElEntryBox2;
		location = new System.Drawing.Point(348, 42);
		elEntryBox3.Location = location;
		this.ElEntryBox2.Name = "ElEntryBox2";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox4 = this.ElEntryBox2;
		size = new System.Drawing.Size(434, 25);
		elEntryBox4.Size = size;
		this.ElEntryBox2.TabIndex = 70;
		this.ElEntryBox2.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox2.Value = "";
		this.ElEntryBox3.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox3.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox3.CaptionStyle.TextStyle.Text = "CATEGORIA";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox5 = this.ElEntryBox3;
		location = new System.Drawing.Point(29, 90);
		elEntryBox5.Location = location;
		this.ElEntryBox3.Name = "ElEntryBox3";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox6 = this.ElEntryBox3;
		size = new System.Drawing.Size(268, 25);
		elEntryBox6.Size = size;
		this.ElEntryBox3.TabIndex = 71;
		this.ElEntryBox3.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox3.Value = "";
		this.ElEntryBox4.CaptionStyle.CaptionSize = 65;
		this.ElEntryBox4.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox4.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox4.CaptionStyle.TextStyle.Text = "GENERAL";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox7 = this.ElEntryBox4;
		location = new System.Drawing.Point(314, 90);
		elEntryBox7.Location = location;
		this.ElEntryBox4.Name = "ElEntryBox4";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox8 = this.ElEntryBox4;
		size = new System.Drawing.Size(205, 25);
		elEntryBox8.Size = size;
		this.ElEntryBox4.TabIndex = 72;
		this.ElEntryBox4.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox4.Value = "";
		this.ElEntryBox5.CaptionStyle.CaptionSize = 68;
		this.ElEntryBox5.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox5.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox5.CaptionStyle.TextStyle.Text = "MUNICIPIO";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox9 = this.ElEntryBox5;
		location = new System.Drawing.Point(536, 90);
		elEntryBox9.Location = location;
		this.ElEntryBox5.Name = "ElEntryBox5";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox10 = this.ElEntryBox5;
		size = new System.Drawing.Size(246, 25);
		elEntryBox10.Size = size;
		this.ElEntryBox5.TabIndex = 73;
		this.ElEntryBox5.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox5.Value = "";
		this.ElEntryBox6.CaptionStyle.CaptionSize = 58;
		this.ElEntryBox6.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox6.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox6.CaptionStyle.TextStyle.Text = "ESTADO";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox11 = this.ElEntryBox6;
		location = new System.Drawing.Point(29, 145);
		elEntryBox11.Location = location;
		this.ElEntryBox6.Name = "ElEntryBox6";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox12 = this.ElEntryBox6;
		size = new System.Drawing.Size(265, 25);
		elEntryBox12.Size = size;
		this.ElEntryBox6.TabIndex = 74;
		this.ElEntryBox6.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox6.Value = "";
		this.ElEntryBox7.CaptionStyle.CaptionSize = 175;
		this.ElEntryBox7.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox7.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox7.CaptionStyle.TextStyle.Text = "NOMBRE DEL OFIAL DE CASO";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox13 = this.ElEntryBox7;
		location = new System.Drawing.Point(320, 145);
		elEntryBox13.Location = location;
		this.ElEntryBox7.Name = "ElEntryBox7";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox14 = this.ElEntryBox7;
		size = new System.Drawing.Size(462, 25);
		elEntryBox14.Size = size;
		this.ElEntryBox7.TabIndex = 75;
		this.ElEntryBox7.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox7.Value = "";
		this.ElEntryBox8.CaptionStyle.CaptionSize = 175;
		this.ElEntryBox8.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox8.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox8.CaptionStyle.TextStyle.Text = "NOMBRE DEL INVESTIGADOR";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox15 = this.ElEntryBox8;
		location = new System.Drawing.Point(30, 198);
		elEntryBox15.Location = location;
		this.ElEntryBox8.Name = "ElEntryBox8";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox16 = this.ElEntryBox8;
		size = new System.Drawing.Size(406, 25);
		elEntryBox16.Size = size;
		this.ElEntryBox8.TabIndex = 76;
		this.ElEntryBox8.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox8.Value = "";
		this.ElEntryBox9.CaptionStyle.CaptionSize = 160;
		this.ElEntryBox9.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox9.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox9.CaptionStyle.TextStyle.Text = "NOMBRE DE NEGOCIADOR";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox17 = this.ElEntryBox9;
		location = new System.Drawing.Point(462, 198);
		elEntryBox17.Location = location;
		this.ElEntryBox9.Name = "ElEntryBox9";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox18 = this.ElEntryBox9;
		size = new System.Drawing.Size(320, 25);
		elEntryBox18.Size = size;
		this.ElEntryBox9.TabIndex = 77;
		this.ElEntryBox9.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox9.Value = "";
		((System.Windows.Forms.Control)(object)this.ButtonX1).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX1.ColorTable = (eButtonColor)3;
		((System.Windows.Forms.Control)(object)this.ButtonX1).Enabled = false;
		this.ButtonX1.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX1.HoverImage");
		this.ButtonX1.Image = i2.My.Resources.Resources.Metapackage;
		ButtonX buttonX = this.ButtonX1;
		size = new System.Drawing.Size(45, 45);
		buttonX.ImageFixedSize = size;
		ButtonX buttonX2 = this.ButtonX1;
		location = new System.Drawing.Point(92, 245);
		((System.Windows.Forms.Control)(object)buttonX2).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX1).Name = "ButtonX1";
		ButtonX buttonX3 = this.ButtonX1;
		size = new System.Drawing.Size(145, 52);
		((System.Windows.Forms.Control)(object)buttonX3).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX1).TabIndex = 78;
		this.ButtonX1.Text = "&GUARDAR";
		((System.Windows.Forms.Control)(object)this.ButtonX2).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX2.ColorTable = (eButtonColor)3;
		((System.Windows.Forms.Control)(object)this.ButtonX2).Enabled = false;
		this.ButtonX2.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX2.HoverImage");
		this.ButtonX2.Image = i2.My.Resources.Resources.Explosion;
		ButtonX buttonX4 = this.ButtonX2;
		size = new System.Drawing.Size(45, 45);
		buttonX4.ImageFixedSize = size;
		ButtonX buttonX5 = this.ButtonX2;
		location = new System.Drawing.Point(257, 244);
		((System.Windows.Forms.Control)(object)buttonX5).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX2).Name = "ButtonX2";
		ButtonX buttonX6 = this.ButtonX2;
		size = new System.Drawing.Size(141, 53);
		((System.Windows.Forms.Control)(object)buttonX6).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX2).TabIndex = 79;
		this.ButtonX2.Text = "ELIMINAR";
		((System.Windows.Forms.Control)(object)this.ButtonX3).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX3.ColorTable = (eButtonColor)3;
		((System.Windows.Forms.Control)(object)this.ButtonX3).Enabled = false;
		this.ButtonX3.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX3.HoverImage");
		this.ButtonX3.Image = i2.My.Resources.Resources.goma;
		ButtonX buttonX7 = this.ButtonX3;
		size = new System.Drawing.Size(45, 40);
		buttonX7.ImageFixedSize = size;
		ButtonX buttonX8 = this.ButtonX3;
		location = new System.Drawing.Point(417, 244);
		((System.Windows.Forms.Control)(object)buttonX8).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX3).Name = "ButtonX3";
		ButtonX buttonX9 = this.ButtonX3;
		size = new System.Drawing.Size(141, 53);
		((System.Windows.Forms.Control)(object)buttonX9).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX3).TabIndex = 80;
		this.ButtonX3.Text = "LIMPIAR";
		((System.Windows.Forms.Control)(object)this.ButtonX4).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX4.ColorTable = (eButtonColor)3;
		this.ButtonX4.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX4.HoverImage");
		this.ButtonX4.Image = i2.My.Resources.Resources.Vista__148_;
		ButtonX buttonX10 = this.ButtonX4;
		size = new System.Drawing.Size(45, 45);
		buttonX10.ImageFixedSize = size;
		ButtonX buttonX11 = this.ButtonX4;
		location = new System.Drawing.Point(578, 245);
		((System.Windows.Forms.Control)(object)buttonX11).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX4).Name = "ButtonX4";
		ButtonX buttonX12 = this.ButtonX4;
		size = new System.Drawing.Size(141, 52);
		((System.Windows.Forms.Control)(object)buttonX12).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX4).TabIndex = 81;
		this.ButtonX4.Text = "SALIR";
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		this.Label1.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(345, 13);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(160, 19);
		label2.Size = size;
		this.Label1.TabIndex = 82;
		this.Label1.Text = "CONSULTA CASOS";
		this.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.PictureBox2.Image = i2.My.Resources.Resources.fondo_mini;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox2;
		location = new System.Drawing.Point(-4, -1);
		pictureBox.Location = location;
		this.PictureBox2.Name = "PictureBox2";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox2;
		size = new System.Drawing.Size(830, 321);
		pictureBox2.Size = size;
		this.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox2.TabIndex = 83;
		this.PictureBox2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		this.BackgroundImage = i2.My.Resources.Resources.fondo_max;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		size = new System.Drawing.Size(824, 320);
		this.ClientSize = size;
		this.Controls.Add(this.Label1);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX4);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX3);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX2);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX1);
		this.Controls.Add(this.ElEntryBox9);
		this.Controls.Add(this.ElEntryBox8);
		this.Controls.Add(this.ElEntryBox7);
		this.Controls.Add(this.ElEntryBox6);
		this.Controls.Add(this.ElEntryBox5);
		this.Controls.Add(this.ElEntryBox4);
		this.Controls.Add(this.ElEntryBox3);
		this.Controls.Add(this.ElEntryBox2);
		this.Controls.Add(this.ElEntryBox1);
		this.Controls.Add(this.PictureBox2);
		this.DoubleBuffered = true;
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "Form10";
		this.Opacity = 0.8;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Form10";
		this.TransparencyKey = System.Drawing.Color.Gray;
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox9).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ElEntryBox1_KeyPress(object sender, KeyPressEventArgs e)
	{
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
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
		string text = "SELECT * FROM CASOS WHERE NI =  '" + ElEntryBox1.Text + "' ";
		try
		{
			val.Open();
			MySqlCommand val2 = new MySqlCommand(text, val);
			val2.CommandType = CommandType.Text;
			MySqlDataReader val3 = val2.ExecuteReader();
			if (val3.Read().GetHashCode() >= 1)
			{
				ElEntryBox2.Enabled = true;
				ElEntryBox3.Enabled = true;
				ElEntryBox4.Enabled = true;
				ElEntryBox7.Enabled = true;
				ElEntryBox9.Enabled = true;
				ElEntryBox8.Enabled = true;
				ElEntryBox5.Enabled = true;
				ElEntryBox6.Enabled = true;
				ElEntryBox2.Text = Conversions.ToString(val3[1]);
				ElEntryBox3.Text = Conversions.ToString(val3[2]);
				ElEntryBox4.Text = Conversions.ToString(val3[3]);
				ElEntryBox7.Text = Conversions.ToString(val3[5]);
				ElEntryBox9.Text = Conversions.ToString(val3[6]);
				ElEntryBox8.Text = Conversions.ToString(val3[7]);
				ElEntryBox5.Text = Conversions.ToString(val3[4]);
				ElEntryBox6.Text = Conversions.ToString(val3[8]);
				((Control)(object)ButtonX1).Enabled = true;
				((Control)(object)ButtonX2).Enabled = true;
				((Control)(object)ButtonX3).Enabled = true;
				NUI = ElEntryBox1.Text;
				NOCA = ElEntryBox2.Text;
				CAT = ElEntryBox3.Text;
				GEN = ElEntryBox4.Text;
				MUN = ElEntryBox5.Text;
				ESTADO = ElEntryBox6.Text;
				NOFI = ElEntryBox7.Text;
				NOIN = ElEntryBox8.Text;
				NOAS = ElEntryBox9.Text;
			}
			else
			{
				MessageBox.Show("EL NUMERO DE INVESTIGACION NO EXISTE", "DESIGNACION DE CASOS", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
				ElEntryBox1.Text = "";
				ElEntryBox1.Select();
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

	private void borrado()
	{
		ElEntryBox1.Text = "";
		ElEntryBox1.Select();
		ElEntryBox2.Text = "";
		ElEntryBox3.Text = "";
		ElEntryBox4.Text = "";
		ElEntryBox5.Text = "";
		ElEntryBox6.Text = "";
		ElEntryBox7.Text = "";
		ElEntryBox9.Text = "";
		ElEntryBox8.Text = "";
		ElEntryBox5.Text = "";
		ElEntryBox2.Enabled = false;
		ElEntryBox3.Enabled = false;
		ElEntryBox4.Enabled = false;
		ElEntryBox7.Enabled = false;
		ElEntryBox9.Enabled = false;
		ElEntryBox8.Enabled = false;
		ElEntryBox5.Enabled = false;
		ElEntryBox6.Enabled = false;
		((Control)(object)ButtonX1).Enabled = false;
		((Control)(object)ButtonX2).Enabled = false;
		((Control)(object)ButtonX3).Enabled = false;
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

	private void ElEntryBox7_LostFocus(object sender, EventArgs e)
	{
		ElEntryBox7.Text = Strings.UCase(ElEntryBox7.Text);
	}

	private void ElEntryBox9_LostFocus(object sender, EventArgs e)
	{
		ElEntryBox9.Text = Strings.UCase(ElEntryBox9.Text);
	}

	private void ElEntryBox8_LostFocus(object sender, EventArgs e)
	{
		ElEntryBox8.Text = Strings.UCase(ElEntryBox8.Text);
	}

	private void ElEntryBox5_LostFocus(object sender, EventArgs e)
	{
		ElEntryBox5.Text = Strings.UCase(ElEntryBox5.Text);
	}

	private void ElEntryBox6_LostFocus(object sender, EventArgs e)
	{
		ElEntryBox6.Text = Strings.UCase(ElEntryBox6.Text);
	}

	private void Form10_FormClosing(object sender, FormClosingEventArgs e)
	{
		decimal num = default(decimal);
		while (decimal.Compare(num, 1m) <= 0)
		{
			num = new decimal(Convert.ToDouble(num) + 0.05);
			MyProject.Forms.Form1.Opacity = Convert.ToDouble(num);
			MyProject.Forms.Form1.Refresh();
		}
	}

	private void Form10_Load(object sender, EventArgs e)
	{
		ElEntryBox2.Enabled = false;
		ElEntryBox3.Enabled = false;
		ElEntryBox4.Enabled = false;
		ElEntryBox7.Enabled = false;
		ElEntryBox9.Enabled = false;
		ElEntryBox8.Enabled = false;
		ElEntryBox5.Enabled = false;
		ElEntryBox6.Enabled = false;
	}

	private void ButtonX1_Click(object sender, EventArgs e)
	{
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected O, but got Unknown
		if (MessageBox.Show("¿DESEA REALIZAR LOS CAMBIOS A LA BASE DE DATOS?", "DESIGNACION DE CASOS", MessageBoxButtons.YesNo) != DialogResult.Yes)
		{
			return;
		}
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "UPDATE CASOS SET NC =  '" + ElEntryBox2.Text + "',CATE =  '" + ElEntryBox3.Text + "',GENE =  '" + ElEntryBox4.Text + "',MUNI =  '" + ElEntryBox5.Text + "',NOC =  '" + ElEntryBox7.Text + "',NAC =  '" + ElEntryBox9.Text + "',NIC =  '" + ElEntryBox8.Text + "',EDO =  '" + ElEntryBox6.Text + "' WHERE NI = '" + NUI + "' AND NC =  '" + NOCA + "' AND CATE =  '" + CAT + "' AND GENE =  '" + GEN + "' AND MUNI =  '" + MUN + "' AND NOC =  '" + NOFI + "' AND NAC =  '" + NOAS + "' AND NIC =  '" + NOIN + "' AND EDO =  '" + ESTADO + "'";
		try
		{
			val.Open();
			MySqlCommand val2 = new MySqlCommand(text, val);
			val2.ExecuteNonQuery();
			borrado();
			((Component)(object)val2).Dispose();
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
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		if (MessageBox.Show("¿DESEA ELIMINAR EL REGISTRO EN LA BASE DE DATOS?", "DESIGNACION DE CASOS", MessageBoxButtons.YesNo) != DialogResult.Yes)
		{
			return;
		}
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "DELETE FROM CASOS WHERE NI =  '" + ElEntryBox1.Text + "'";
		try
		{
			val.Open();
			MySqlCommand val2 = new MySqlCommand(text, val);
			val2.CommandType = CommandType.Text;
			MySqlDataReader val3 = val2.ExecuteReader();
			borrado();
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
		val.Close();
	}

	private void ButtonX3_Click(object sender, EventArgs e)
	{
		borrado();
	}

	private void ButtonX4_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void PictureBox2_Click(object sender, EventArgs e)
	{
	}

	private void ElEntryBox1_Click(object sender, EventArgs e)
	{
	}
}
