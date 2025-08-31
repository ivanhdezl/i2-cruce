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
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;

namespace i2;

[DesignerGenerated]
public class Form2 : Form
{
	private IContainer components;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("ElEntryBox1")]
	private ELEntryBox _ElEntryBox1;

	[AccessedThroughProperty("ElComboBox1")]
	private ELComboBox _ElComboBox1;

	[AccessedThroughProperty("ElComboBox2")]
	private ELComboBox _ElComboBox2;

	[AccessedThroughProperty("ElComboBox3")]
	private ELComboBox _ElComboBox3;

	[AccessedThroughProperty("ButtonX1")]
	private ButtonX _ButtonX1;

	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

	[AccessedThroughProperty("ButtonX2")]
	private ButtonX _ButtonX2;

	public string abonado;

	public object numero;

	public string edo;

	public MySqlDataReader dr1;

	public string abo;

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
			_ElEntryBox1 = value;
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
			EventHandler value2 = ElComboBox3_SelectedIndexChanged;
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

	public Form2()
	{
		base.FormClosing += Form2_FormClosing;
		base.Load += Form2_Load;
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
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles eLListBoxSelectionStyles = new Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles();
		Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles eLListBoxSelectionStyles2 = new Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles();
		Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles eLListBoxSelectionStyles3 = new Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(i2.Form2));
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.ElEntryBox1 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElComboBox1 = new Klik.Windows.Forms.v1.EntryLib.ELComboBox();
		this.ElComboBox2 = new Klik.Windows.Forms.v1.EntryLib.ELComboBox();
		this.ElComboBox3 = new Klik.Windows.Forms.v1.EntryLib.ELComboBox();
		this.ButtonX1 = new ButtonX();
		this.PictureBox2 = new System.Windows.Forms.PictureBox();
		this.ButtonX2 = new ButtonX();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
		this.SuspendLayout();
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.ElEntryBox1.CaptionStyle.CaptionSize = 140;
		this.ElEntryBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox1.CaptionStyle.TextStyle.Text = "NUMERO A GRAFICAR";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox = this.ElEntryBox1;
		System.Drawing.Point location = new System.Drawing.Point(61, 21);
		elEntryBox.Location = location;
		this.ElEntryBox1.Name = "ElEntryBox1";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox2 = this.ElEntryBox1;
		System.Drawing.Size size = new System.Drawing.Size(428, 25);
		elEntryBox2.Size = size;
		this.ElEntryBox1.TabIndex = 20;
		this.ElEntryBox1.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox1.Value = "";
		this.ElComboBox1.CaptionStyle.CaptionSize = 74;
		this.ElComboBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElComboBox1.CaptionStyle.TextStyle.Text = "ESTADO";
		this.ElComboBox1.CheckedDisplaySeparator = ',';
		this.ElComboBox1.DropDownBackgroundStyle.GradientAngle = 45f;
		this.ElComboBox1.DropDownBackgroundStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox1.DropDownBackgroundStyle.SolidColor = System.Drawing.SystemColors.Window;
		eLListBoxSelectionStyles.HotTrackStyle.BorderStyle.EdgeRadius = 4;
		eLListBoxSelectionStyles.SelectedStyle.BorderStyle.EdgeRadius = 4;
		this.ElComboBox1.DropDownItemSelectionStyle = eLListBoxSelectionStyles;
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox = this.ElComboBox1;
		location = new System.Drawing.Point(61, 66);
		elComboBox.Location = location;
		this.ElComboBox1.Name = "ElComboBox1";
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox2 = this.ElComboBox1;
		size = new System.Drawing.Size(428, 25);
		elComboBox2.Size = size;
		this.ElComboBox1.TabIndex = 21;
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
		location = new System.Drawing.Point(61, 153);
		elComboBox3.Location = location;
		this.ElComboBox2.Name = "ElComboBox2";
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox4 = this.ElComboBox2;
		size = new System.Drawing.Size(428, 25);
		elComboBox4.Size = size;
		this.ElComboBox2.TabIndex = 22;
		this.ElComboBox3.CaptionStyle.CaptionSize = 120;
		this.ElComboBox3.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox3.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElComboBox3.CaptionStyle.TextStyle.Text = "OFICIAL DE CASO";
		this.ElComboBox3.CheckedDisplaySeparator = ',';
		this.ElComboBox3.DropDownBackgroundStyle.GradientAngle = 45f;
		this.ElComboBox3.DropDownBackgroundStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox3.DropDownBackgroundStyle.SolidColor = System.Drawing.SystemColors.Window;
		eLListBoxSelectionStyles3.HotTrackStyle.BorderStyle.EdgeRadius = 4;
		eLListBoxSelectionStyles3.SelectedStyle.BorderStyle.EdgeRadius = 4;
		this.ElComboBox3.DropDownItemSelectionStyle = eLListBoxSelectionStyles3;
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox5 = this.ElComboBox3;
		location = new System.Drawing.Point(61, 108);
		elComboBox5.Location = location;
		this.ElComboBox3.Name = "ElComboBox3";
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox6 = this.ElComboBox3;
		size = new System.Drawing.Size(428, 25);
		elComboBox6.Size = size;
		this.ElComboBox3.TabIndex = 23;
		((System.Windows.Forms.Control)(object)this.ButtonX1).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX1.ColorTable = (eButtonColor)3;
		this.ButtonX1.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX1.HoverImage");
		this.ButtonX1.Image = i2.My.Resources.Resources.katomic;
		ButtonX buttonX = this.ButtonX1;
		size = new System.Drawing.Size(45, 45);
		buttonX.ImageFixedSize = size;
		ButtonX buttonX2 = this.ButtonX1;
		location = new System.Drawing.Point(138, 196);
		((System.Windows.Forms.Control)(object)buttonX2).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX1).Name = "ButtonX1";
		ButtonX buttonX3 = this.ButtonX1;
		size = new System.Drawing.Size(123, 57);
		((System.Windows.Forms.Control)(object)buttonX3).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX1).TabIndex = 24;
		this.ButtonX1.Text = "GENERAR";
		this.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.PictureBox2.Image = i2.My.Resources.Resources.fondo_mini;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox2;
		location = new System.Drawing.Point(0, 0);
		pictureBox.Location = location;
		this.PictureBox2.Name = "PictureBox2";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox2;
		size = new System.Drawing.Size(544, 276);
		pictureBox2.Size = size;
		this.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox2.TabIndex = 84;
		this.PictureBox2.TabStop = false;
		((System.Windows.Forms.Control)(object)this.ButtonX2).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX2.ColorTable = (eButtonColor)3;
		this.ButtonX2.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX2.HoverImage");
		this.ButtonX2.Image = i2.My.Resources.Resources.Vista__148_;
		ButtonX buttonX4 = this.ButtonX2;
		size = new System.Drawing.Size(45, 45);
		buttonX4.ImageFixedSize = size;
		ButtonX buttonX5 = this.ButtonX2;
		location = new System.Drawing.Point(305, 196);
		((System.Windows.Forms.Control)(object)buttonX5).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX2).Name = "ButtonX2";
		ButtonX buttonX6 = this.ButtonX2;
		size = new System.Drawing.Size(118, 57);
		((System.Windows.Forms.Control)(object)buttonX6).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX2).TabIndex = 25;
		this.ButtonX2.Text = "SALIR";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		this.BackgroundImage = i2.My.Resources.Resources.fondo_mini;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		size = new System.Drawing.Size(544, 275);
		this.ClientSize = size;
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX2);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX1);
		this.Controls.Add(this.ElComboBox3);
		this.Controls.Add(this.ElComboBox2);
		this.Controls.Add(this.ElComboBox1);
		this.Controls.Add(this.ElEntryBox1);
		this.Controls.Add(this.PictureBox2);
		this.DoubleBuffered = true;
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "Form2";
		this.Opacity = 0.8;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Form2";
		this.TransparencyKey = System.Drawing.Color.Gray;
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
		this.ResumeLayout(false);
	}

	private void abonar()
	{
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[3])))
		{
			abo = Strings.Trim(Conversions.ToString(dr1[3])) + " ";
		}
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[1])))
		{
			if (Operators.CompareString(abo, "", false) != 0)
			{
				abo = abo + " " + Strings.Trim(Conversions.ToString(dr1[1])) + " ";
			}
			else
			{
				abo = Strings.Trim(Conversions.ToString(dr1[1])) + " ";
			}
		}
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[2])))
		{
			if (Operators.CompareString(abo, "", false) != 0)
			{
				abo = abo + " " + Strings.Trim(Conversions.ToString(dr1[2])) + ", ";
			}
			else
			{
				abo = Strings.Trim(Conversions.ToString(dr1[2])) + ", ";
			}
		}
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[4])))
		{
			if (Operators.CompareString(abo, "", false) != 0)
			{
				abo = abo + " " + Strings.Trim(Conversions.ToString(dr1[4])) + ", ";
			}
			else
			{
				abo = Strings.Trim(Conversions.ToString(dr1[4])) + ", ";
			}
		}
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[6])))
		{
			if (Operators.CompareString(abo, "", false) != 0)
			{
				abo = abo + " " + Strings.Trim(Conversions.ToString(dr1[6])) + ", ";
			}
			else
			{
				abo = Strings.Trim(Conversions.ToString(dr1[6])) + ", ";
			}
		}
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[7])))
		{
			if (Operators.CompareString(abo, "", false) != 0)
			{
				abo = abo + " " + Strings.Trim(Conversions.ToString(dr1[7])) + ", ";
			}
			else
			{
				abo = Strings.Trim(Conversions.ToString(dr1[7])) + ", ";
			}
		}
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[5])))
		{
			if (Operators.CompareString(abo, "", false) != 0)
			{
				abo = abo + " " + Strings.Trim(Conversions.ToString(dr1[5])) + ", ";
			}
			else
			{
				abo = Strings.Trim(Conversions.ToString(dr1[5])) + ", ";
			}
		}
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[8])))
		{
			if (Operators.CompareString(abo, "", false) != 0)
			{
				abo = abo + " " + Strings.Trim(Conversions.ToString(dr1[8]));
			}
			else
			{
				abo = Strings.Trim(Conversions.ToString(dr1[8]));
			}
		}
	}

	private void ButtonX1_Click(object sender, EventArgs e)
	{
		//IL_151e: Unknown result type (might be due to invalid IL or missing references)
		//IL_300d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_1901: Unknown result type (might be due to invalid IL or missing references)
		//IL_1908: Expected O, but got Unknown
		//IL_1912: Unknown result type (might be due to invalid IL or missing references)
		//IL_1919: Expected O, but got Unknown
		//IL_19a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a9: Expected O, but got Unknown
		//IL_1299: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a0: Expected O, but got Unknown
		//IL_1394: Unknown result type (might be due to invalid IL or missing references)
		//IL_139b: Expected O, but got Unknown
		//IL_1a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a8c: Expected O, but got Unknown
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Expected O, but got Unknown
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Expected O, but got Unknown
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Expected O, but got Unknown
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Expected O, but got Unknown
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Expected O, but got Unknown
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Expected O, but got Unknown
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Expected O, but got Unknown
		//IL_24d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_24da: Expected O, but got Unknown
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Expected O, but got Unknown
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Expected O, but got Unknown
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Expected O, but got Unknown
		//IL_2f18: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f1f: Expected O, but got Unknown
		//IL_0a50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a57: Expected O, but got Unknown
		//IL_0c81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c88: Expected O, but got Unknown
		//IL_1d8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d93: Expected O, but got Unknown
		//IL_1e30: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e37: Expected O, but got Unknown
		//IL_2622: Unknown result type (might be due to invalid IL or missing references)
		//IL_2629: Expected O, but got Unknown
		//IL_2674: Unknown result type (might be due to invalid IL or missing references)
		//IL_267b: Expected O, but got Unknown
		//IL_1f27: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f2e: Expected O, but got Unknown
		//IL_2ad5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2adc: Expected O, but got Unknown
		//IL_2b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b63: Expected O, but got Unknown
		//IL_2952: Unknown result type (might be due to invalid IL or missing references)
		//IL_2959: Expected O, but got Unknown
		//IL_2977: Unknown result type (might be due to invalid IL or missing references)
		//IL_297e: Expected O, but got Unknown
		//IL_2c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c3d: Expected O, but got Unknown
		if ((Operators.CompareString(ElEntryBox1.Text, "", false) == 0) | (Operators.CompareString(ElComboBox1.Text, "", false) == 0) | (Operators.CompareString(ElComboBox2.Text, "", false) == 0) | (Operators.CompareString(ElComboBox3.Text, "", false) == 0))
		{
			MessageBox.Show("ALGUNO DE LOS CAMPOS SE ENCUENTRA VACIO", "GRAFICAR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
			return;
		}
		OpenFileDialog1.InitialDirectory = "C:\\";
		OpenFileDialog1.Filter = "Archivos Excel 2003|*.xls| Archivos Excel 2007|*.xlsx";
		OpenFileDialog1.Title = "ABRIR ARCHIVO DE EXCEL";
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.ShowDialog();
		if (Operators.CompareString(OpenFileDialog1.FileName, "", false) == 0)
		{
			MessageBox.Show("NO SELECCIONO NINGUN ARCHIVO", "CAPTURA DE INTEGRADAS", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
			return;
		}
		Application val = (Application)new ApplicationClass();
		Workbook val2 = ((_Application)val).Workbooks.Open(OpenFileDialog1.FileName, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value);
		checked
		{
			try
			{
				Worksheet val3 = (Worksheet)((_Workbook)val2).Worksheets.Add((object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value);
				((_Worksheet)val3).Name = "GENERAL";
				Range usedRange = ((_Worksheet)val3).UsedRange;
				Range usedRange2 = ((_Worksheet)val3).UsedRange;
				VARIABLES.Path = Path.GetDirectoryName(OpenFileDialog1.FileName) + "\\" + Path.GetFileNameWithoutExtension(OpenFileDialog1.FileName) + ".txt";
				VARIABLES.Pat = Path.GetDirectoryName(OpenFileDialog1.FileName) + "\\NUMEROS.txt";
				VARIABLES.Phat = Path.GetDirectoryName(OpenFileDialog1.FileName) + "\\CRUCE NUMEROS.txt";
				VARIABLES.carpeta = Path.GetDirectoryName(OpenFileDialog1.FileName) + "\\RDB.txt";
				VARIABLES.contrdb = Path.GetDirectoryName(OpenFileDialog1.FileName) + "\\CONTEORDB.txt";
				VARIABLES.PATHR = Path.GetDirectoryName(OpenFileDialog1.FileName) + "\\CRUCE RDB.txt";
				if (File.Exists(VARIABLES.Path))
				{
					File.Delete(VARIABLES.Path);
				}
				if (File.Exists(VARIABLES.Pat))
				{
					File.Delete(VARIABLES.Pat);
				}
				if (File.Exists(VARIABLES.Phat))
				{
					File.Delete(VARIABLES.Phat);
				}
				if (File.Exists(VARIABLES.carpeta))
				{
					File.Delete(VARIABLES.carpeta);
				}
				if (File.Exists(VARIABLES.PATHR))
				{
					File.Delete(VARIABLES.PATHR);
				}
				if (File.Exists(VARIABLES.contrdb))
				{
					File.Delete(VARIABLES.contrdb);
				}
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(OpenFileDialog1.FileName);
				((_Application)val).Visible = true;
				int count = ((_Application)val).Worksheets.Count;
				for (int i = 1; i <= count; i++)
				{
					Worksheet val4 = (Worksheet)((_Application)val).Worksheets[(object)i];
					((WindowsFormsApplicationBase)MyProject.Application).DoEvents();
					string name = ((_Worksheet)val4).Name;
					if (Operators.CompareString(name, "ENTRANTES", false) == 0)
					{
						((_Worksheet)val4).Select((object)Missing.Value);
						if (Operators.CompareString(Conversions.ToString(((_Worksheet)val4)[(object)"A1", (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
						{
							((_Worksheet)val4)[(object)"A:F", (object)Missing.Value].Select();
							usedRange = (Range)((_Application)val).Selection;
							usedRange.Sort((object)usedRange[(object)"A1", (object)Missing.Value], (XlSortOrder)1, (object)Missing.Value, (object)Missing.Value, (XlSortOrder)1, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
							int num = (int)Math.Round(Conversion.Val((object)usedRange[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row));
							((_Worksheet)val4)[(object)"F:F", (object)Missing.Value].Select();
							usedRange = (Range)((_Application)val).Selection;
							usedRange.Insert((object)Missing.Value, (object)Missing.Value);
							((_Worksheet)val4)[(object)"F1", (object)Missing.Value][(object)Missing.Value] = "TIPO";
							((_Worksheet)val4)[(object)("F2:F" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = "E";
						}
					}
					else if (Operators.CompareString(name, "SALIENTES", false) == 0)
					{
						((_Worksheet)val4).Select((object)Missing.Value);
						if (Operators.CompareString(Conversions.ToString(((_Worksheet)val4)[(object)"A1", (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
						{
							((_Worksheet)val4)[(object)"A:F", (object)Missing.Value].Select();
							usedRange = (Range)((_Application)val).Selection;
							usedRange.Sort((object)usedRange[(object)"A1", (object)Missing.Value], (XlSortOrder)1, (object)Missing.Value, (object)Missing.Value, (XlSortOrder)1, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
							int num = (int)Math.Round(Conversion.Val((object)usedRange[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row));
							((_Worksheet)val4)[(object)"F:F", (object)Missing.Value].Select();
							usedRange = (Range)((_Application)val).Selection;
							usedRange.Insert((object)Missing.Value, (object)Missing.Value);
							((_Worksheet)val4)[(object)"F1", (object)Missing.Value][(object)Missing.Value] = "TIPO";
							((_Worksheet)val4)[(object)("F2:F" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = "S";
						}
					}
				}
				Worksheet val5 = (Worksheet)((_Application)val).Worksheets[(object)"GENERAL"];
				Worksheet val6 = (Worksheet)((_Application)val).Worksheets[(object)"ENTRANTES"];
				Worksheet val7 = (Worksheet)((_Application)val).Worksheets[(object)"SALIENTES"];
				((_Worksheet)val7).Select((object)Missing.Value);
				int num2 = default(int);
				if (Operators.CompareString(Conversions.ToString(((_Worksheet)val7)[(object)"A1", (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
				{
					((_Worksheet)val7)[(object)"A1", (object)Missing.Value].Select();
					usedRange2 = (Range)((_Application)val).Selection;
					num2 = (int)Math.Round(Conversion.Val((object)usedRange2[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row));
					((_Worksheet)val7)[(object)("A2:G" + Conversions.ToString(num2)), (object)Missing.Value].Select();
					((_Worksheet)val7)[(object)("A2:G" + Conversions.ToString(num2)), (object)Missing.Value].Copy((object)Missing.Value);
					((_Worksheet)val5).Select((object)Missing.Value);
					((_Worksheet)val5)[(object)"A2", (object)Missing.Value].Select();
					((_Worksheet)val5)[(object)"A2", (object)Missing.Value].PasteSpecial((XlPasteType)(-4104), (XlPasteSpecialOperation)(-4142), (object)Missing.Value, (object)Missing.Value);
				}
				else
				{
					((_Worksheet)val5).Select((object)Missing.Value);
				}
				((_Worksheet)val6).Select((object)Missing.Value);
				if (Operators.CompareString(Conversions.ToString(((_Worksheet)val6)[(object)"A1", (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
				{
					((_Worksheet)val6)[(object)"A1", (object)Missing.Value].Select();
					usedRange = (Range)((_Application)val).Selection;
					int num = (int)Math.Round(Conversion.Val((object)usedRange[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row));
					usedRange[(object)("A2:G" + Conversions.ToString(num)), (object)Missing.Value].Select();
					usedRange[(object)("A2:G" + Conversions.ToString(num)), (object)Missing.Value].Copy((object)Missing.Value);
					((_Worksheet)val5).Select((object)Missing.Value);
					((_Worksheet)val5)[(object)("A" + Conversions.ToString(num2 + 1)), (object)Missing.Value].Select();
					((_Worksheet)val5)[(object)("A" + Conversions.ToString(num2 + 1)), (object)Missing.Value].PasteSpecial((XlPasteType)(-4104), (XlPasteSpecialOperation)(-4142), (object)Missing.Value, (object)Missing.Value);
				}
				else
				{
					((_Worksheet)val5).Select((object)Missing.Value);
				}
				((_Worksheet)val5)[(object)"A1", (object)Missing.Value][(object)Missing.Value] = "NUM_A";
				((_Worksheet)val5)[(object)"B1", (object)Missing.Value][(object)Missing.Value] = "NUM_B";
				((_Worksheet)val5)[(object)"C1", (object)Missing.Value][(object)Missing.Value] = "FECHA";
				((_Worksheet)val5)[(object)"D1", (object)Missing.Value][(object)Missing.Value] = "HORA";
				((_Worksheet)val5)[(object)"E1", (object)Missing.Value][(object)Missing.Value] = "DURACION";
				((_Worksheet)val5)[(object)"F1", (object)Missing.Value][(object)Missing.Value] = "TIPO";
				((_Worksheet)val5)[(object)"G1", (object)Missing.Value][(object)Missing.Value] = "RDB";
				((_Worksheet)val5)[(object)"H1", (object)Missing.Value][(object)Missing.Value] = "ABONADO";
				((_Worksheet)val5)[(object)"I1", (object)Missing.Value][(object)Missing.Value] = "TELEFONO";
				((_Worksheet)val5)[(object)"J1", (object)Missing.Value][(object)Missing.Value] = "CON";
				((_Worksheet)val5)[(object)"A1", (object)Missing.Value].Select();
				usedRange = (Range)((_Application)val).Selection;
				int num3 = (int)Math.Round(Conversion.Val((object)usedRange[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row));
				if (Operators.CompareString(Conversions.ToString(((_Worksheet)val5)[(object)"B2", (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
				{
					((_Worksheet)val5)[(object)"F:F", (object)Missing.Value].Select();
					((_Worksheet)val5)[(object)"F:F", (object)Missing.Value].Insert((object)Missing.Value, (object)Missing.Value);
					((_Worksheet)val5)[(object)("F2:F" + Conversions.ToString(num3)), (object)Missing.Value].Select();
					((_Application)val)[(object)("F2:F" + Conversions.ToString(num3)), (object)Missing.Value].FormulaR1C1 = "=(FC[-1])/(60*60*24)";
					((_Worksheet)val5)[(object)("F2:F" + Conversions.ToString(num3)), (object)Missing.Value].Copy((object)Missing.Value);
					((_Application)val)[(object)("F2:F" + Conversions.ToString(num3)), (object)Missing.Value].PasteSpecial((XlPasteType)(-4163), (XlPasteSpecialOperation)(-4142), (object)false, (object)false);
					((_Application)((_Application)val).Application).CutCopyMode = (XlCutCopyMode)0;
					((_Worksheet)val5)[(object)"F:F", (object)Missing.Value].Select();
					((_Worksheet)val5)[(object)("F2:F" + Conversions.ToString(num3)), (object)Missing.Value].NumberFormat = "hh:mm:ss";
					((_Worksheet)val5)[(object)"E:E", (object)Missing.Value].Select();
					((_Worksheet)val5)[(object)"E:E", (object)Missing.Value].Delete((object)Missing.Value);
					((_Worksheet)val5)[(object)"E1", (object)Missing.Value].Select();
					((_Worksheet)val5)[(object)"E1", (object)Missing.Value][(object)Missing.Value] = "DURACION";
					Range usedRange3 = ((_Worksheet)val5).UsedRange;
					usedRange3[(object)("A1:J" + Conversions.ToString(num3)), (object)Missing.Value].Select();
					usedRange3 = (Range)((_Application)val).Selection;
					usedRange3.Sort((object)usedRange3[(object)"E1", (object)Missing.Value], (XlSortOrder)1, (object)Missing.Value, (object)Missing.Value, (XlSortOrder)1, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
					usedRange3.AutoFilter((object)5, (object)"00:00:00", (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					int num4 = (int)Math.Round(Conversion.Val((object)((double)usedRange3[(object)"E1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 10.0 - 1.0)));
					int num;
					if (num4 > 1)
					{
						num = Conversions.ToInteger(Conversions.ToString(usedRange3[(object)"E1", (object)Missing.Value][(XlDirection)(-4121)].Row));
						usedRange3[(object)("E2:E" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = "*";
						((_Application)val)[(object)("J2:J" + Conversions.ToString(num)), (object)Missing.Value].FormulaR1C1 = "=TEXTO(FC[-4],\"#\")& \" \" & TEXTO(FC[-7],\"dd/mm/aaaa\")& \" \" & TEXTO(FC[-6],\"hh:mm:ss\") & TEXTO(FC[-5],\"mm:ss\")";
					}
					else
					{
						num = 1;
					}
					usedRange3.AutoFilter((object)5, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					if (num3 != num4 + 1)
					{
						((_Application)val)[(object)("J" + Conversions.ToString(num + 1) + ":J" + Conversions.ToString(num3)), (object)Missing.Value].FormulaR1C1 = "=TEXTO(FC[-4],\"#\")& \" \" & TEXTO(FC[-7],\"dd/mm/aaaa\")& \" \" & TEXTO(FC[-6],\"hh:mm:ss\") & \" dur \" & TEXTO(FC[-5],\"mm:ss\")";
					}
					usedRange3[(object)"B:B", (object)Missing.Value].NumberFormat = "0";
					usedRange3.Sort((object)usedRange3[(object)"B1", (object)Missing.Value], (XlSortOrder)1, (object)Missing.Value, (object)Missing.Value, (XlSortOrder)1, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
					usedRange3[(object)"B1", (object)Missing.Value].Select();
					num = 2;
					VARIABLES.contenido = "";
					string text = "";
					((WindowsFormsApplicationBase)MyProject.Application).DoEvents();
					string text5 = default(string);
					while (Operators.CompareString(Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
					{
						usedRange3.AutoFilter((object)2, RuntimeHelpers.GetObjectValue(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])))
						{
							int num5 = Strings.Len(Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]));
							if (num5 <= 6)
							{
								if (Operators.CompareString(Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), "*333", false) != 0)
								{
									VARIABLES.contenido = Conversions.ToString(0);
								}
							}
							else
							{
								switch (num5)
								{
								case 11:
								{
									string text3 = Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(0, 1);
									if (Operators.CompareString(text3, Conversions.ToString(1), false) == 0)
									{
										VARIABLES.contenido = Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(1, 10);
									}
									break;
								}
								case 12:
								{
									string text2 = Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(0, 2);
									if (Operators.CompareString(text2, Conversions.ToString(52), false) == 0)
									{
										VARIABLES.contenido = Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
									}
									else if (Operators.CompareString(text2, Conversions.ToString(44), false) == 0)
									{
										VARIABLES.contenido = Conversions.ToString(usedRange[(object)("B" + Conversions.ToString(num2)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
									}
									else if (Operators.CompareString(text2, Conversions.ToString(45), false) == 0)
									{
										VARIABLES.contenido = Conversions.ToString(usedRange[(object)("B" + Conversions.ToString(num2)), (object)Missing.Value][(object)Missing.Value]).Substring(2, 10);
									}
									break;
								}
								}
							}
						}
						else if ((Operators.CompareString(Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), "*333", false) != 0) | (Operators.CompareString(Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), "*333#", false) != 0))
						{
							VARIABLES.contenido = Conversions.ToString(0);
						}
						int num6 = num;
						num = Conversions.ToInteger(Conversions.ToString(usedRange3[(object)"B1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
						if (Operators.CompareString(VARIABLES.contenido, "", false) != 0)
						{
							usedRange3[(object)("B" + Conversions.ToString(num6) + ":B" + Conversions.ToString(num - 1)), (object)Missing.Value][(object)Missing.Value] = VARIABLES.contenido;
							VARIABLES.contenido = "";
						}
						if (Strings.Len(Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num6)), (object)Missing.Value][(object)Missing.Value])) == 10)
						{
							MySqlConnection val8 = new MySqlConnection(VARIABLES.conn_string);
							string text4 = "SELECT * FROM NUMEROS WHERE NUMERO =  '" + Strings.Trim(Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num6)), (object)Missing.Value][(object)Missing.Value])).Substring(0, 6) + "' AND '" + Strings.Trim(Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num6)), (object)Missing.Value][(object)Missing.Value])).Substring(6, 4) + "' >= NUM_INI AND '" + Strings.Trim(Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num6)), (object)Missing.Value][(object)Missing.Value])).Substring(6, 4) + "' <= NUM_FIN";
							try
							{
								val8.Open();
								MySqlCommand val9 = new MySqlCommand(text4, val8);
								val9.CommandType = CommandType.Text;
								MySqlDataReader val10 = val9.ExecuteReader();
								while (val10.Read())
								{
									text = Conversions.ToString(val10[3]);
									if (Operators.CompareString(Conversions.ToString(usedRange3[(object)("H" + Conversions.ToString(num6)), (object)Missing.Value][(object)Missing.Value]), "", false) == 0)
									{
										abonado = Conversions.ToString(val10[4]);
									}
									else
									{
										abonado = Conversions.ToString(Operators.ConcatenateObject((object)(Conversions.ToString(usedRange3[(object)("H" + Conversions.ToString(num6)), (object)Missing.Value][(object)Missing.Value]) + " "), val10[4]));
									}
									text5 = Conversions.ToString(val10[5]);
									edo = Conversions.ToString(val10[6]);
								}
								((Component)(object)val9).Dispose();
								val10.Close();
								((DbDataReader)(object)val10).Dispose();
								val8.Close();
								((Component)(object)val8).Dispose();
								if (Operators.CompareString(text5, "TELMEX", false) == 0)
								{
									numero = Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num6)), (object)Missing.Value][(object)Missing.Value]);
									((WindowsFormsApplicationBase)MyProject.Application).DoEvents();
									dbtelmex();
								}
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
								val8.Close();
								((Component)(object)val8).Dispose();
								Close();
								ProjectData.ClearProjectError();
							}
							finally
							{
							}
							if ((Operators.CompareString(text, "", false) != 0) & (Operators.CompareString(abonado, "", false) != 0))
							{
								usedRange3[(object)("I" + Conversions.ToString(num6) + ":I" + Conversions.ToString(num - 1)), (object)Missing.Value][(object)Missing.Value] = text;
								usedRange3[(object)("H" + Conversions.ToString(num6) + ":H" + Conversions.ToString(num - 1)), (object)Missing.Value][(object)Missing.Value] = abonado;
								text = "";
								abonado = "";
							}
						}
						usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value].Select();
					}
					usedRange3.AutoFilter((object)2, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					usedRange3.Sort((object)usedRange3[(object)"B1", (object)Missing.Value], (XlSortOrder)1, (object)usedRange3[(object)"C1", (object)Missing.Value], (object)Missing.Value, (XlSortOrder)2, (object)usedRange3[(object)"D1", (object)Missing.Value], (XlSortOrder)2, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
					usedRange3.AutoFilter((object)2, (object)0, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					usedRange3[(object)"B1", (object)Missing.Value].Select();
					num2 = (int)Math.Round(Conversion.Val((object)((double)usedRange3[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 10.0 - 1.0)));
					if (num2 >= 1)
					{
						NewLateBinding.LateCall(((_Worksheet)val5).Rows[(object)("2:" + Conversions.ToString(num2 + 1)), (object)Missing.Value], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
						NewLateBinding.LateCall(((_Worksheet)val5).Rows[(object)("2:" + Conversions.ToString(num2 + 1)), (object)Missing.Value], (Type)null, "Delete", new object[0], (string[])null, (Type[])null, (bool[])null, true);
					}
					usedRange3.AutoFilter((object)2, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					usedRange3[(object)"B2", (object)Missing.Value].Select();
					if (Operators.CompareString(Conversions.ToString(usedRange3[(object)"B2", (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
					{
						((_Worksheet)val5)[(object)"J:J", (object)Missing.Value].Select();
						((_Worksheet)val5)[(object)"J:J", (object)Missing.Value].Copy((object)Missing.Value);
						((_Application)val)[(object)"J:J", (object)Missing.Value].PasteSpecial((XlPasteType)(-4163), (XlPasteSpecialOperation)(-4142), (object)false, (object)false);
						((_Application)((_Application)val).Application).CutCopyMode = (XlCutCopyMode)0;
						((WindowsFormsApplicationBase)MyProject.Application).DoEvents();
						usedRange3[(object)"B1", (object)Missing.Value].Select();
						num = Conversions.ToInteger(Conversions.ToString(usedRange3[(object)"B1", (object)Missing.Value][(XlDirection)(-4121)].Row));
						usedRange3[(object)("A1:J" + Conversions.ToString(num)), (object)Missing.Value].Select();
						usedRange3 = (Range)((_Application)val).Selection;
						int num6 = 0;
						num = 2;
						MySqlConnection val11 = new MySqlConnection(VARIABLES.conn_string);
						string text6 = "SELECT COUNT(*) FROM SABANAS WHERE NO = '" + ElEntryBox1.Text + "' AND  NC = '" + ElComboBox2.Text + "' AND OF = '" + ElComboBox3.Text + "' AND NI = '" + ElEntryBox1.Text + "'";
						val11.Open();
						int num7 = 0;
						MySqlCommand val12 = new MySqlCommand(text6, val11);
						val12.CommandType = CommandType.Text;
						MySqlDataReader val13 = val12.ExecuteReader();
						while (val13.Read())
						{
							num7 = Conversions.ToInteger(val13[0]);
						}
						((Component)(object)val12).Dispose();
						val13.Close();
						((DbDataReader)(object)val13).Dispose();
						val11.Close();
						((Component)(object)val11).Dispose();
						if (num7 == 0)
						{
							text6 = "INSERT INTO SABANAS (NO,NC,OF,NI) VALUES ('" + ElEntryBox1.Text + "','" + ElComboBox2.Text + "','" + ElComboBox3.Text + "','" + ElEntryBox1.Text + "')";
							val11.Open();
							MySqlCommand val14 = new MySqlCommand(text6, val11);
							val14.CommandType = CommandType.Text;
							val14.ExecuteNonQuery();
							((Component)(object)val14).Dispose();
							val11.Close();
							((Component)(object)val11).Dispose();
						}
						object obj;
						if (!File.Exists(VARIABLES.Pat))
						{
							obj = File.CreateText(VARIABLES.Pat);
							object obj2 = obj;
							object[] array = new object[1];
							object[] array2 = array;
							ELEntryBox elEntryBox = ElEntryBox1;
							array2[0] = elEntryBox.Text;
							object[] array3 = array;
							object[] array4 = array3;
							bool[] array5 = new bool[1] { true };
							NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", array4, (string[])null, (Type[])null, array5, true);
							if (array5[0])
							{
								elEntryBox.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
							}
						}
						else
						{
							obj = File.AppendText(VARIABLES.Pat);
							object obj3 = obj;
							object[] array3 = new object[1];
							object[] array6 = array3;
							ELEntryBox elEntryBox = ElEntryBox1;
							array6[0] = elEntryBox.Text;
							object[] array = array3;
							object[] array7 = array;
							bool[] array5 = new bool[1] { true };
							NewLateBinding.LateCall(obj3, (Type)null, "WriteLine", array7, (string[])null, (Type[])null, array5, true);
							if (array5[0])
							{
								elEntryBox.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
							}
						}
						NewLateBinding.LateCall(obj, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
						int num8 = 1;
						int num9 = 1;
						int num12 = default(int);
						while (Operators.CompareString(Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
						{
							usedRange3.AutoFilter((object)2, RuntimeHelpers.GetObjectValue(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
							string text7 = fileNameWithoutExtension + " " + Conversions.ToString(num9);
							if (num8 == 60)
							{
								num9++;
								num8 = 1;
							}
							num8++;
							if (!File.Exists(VARIABLES.Pat))
							{
								obj = File.CreateText(VARIABLES.Pat);
								object obj4 = obj;
								object[] array3 = new object[1];
								object[] array8 = array3;
								Range val15 = usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value];
								array8[0] = RuntimeHelpers.GetObjectValue(val15[(object)Missing.Value]);
								object[] array = array3;
								object[] array9 = array;
								bool[] array5 = new bool[1] { true };
								NewLateBinding.LateCall(obj4, (Type)null, "WriteLine", array9, (string[])null, (Type[])null, array5, true);
								if (array5[0])
								{
									val15[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array[0]);
								}
							}
							else
							{
								obj = File.AppendText(VARIABLES.Pat);
								object obj5 = obj;
								object[] array3 = new object[1];
								object[] array10 = array3;
								Range val15 = usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value];
								array10[0] = RuntimeHelpers.GetObjectValue(val15[(object)Missing.Value]);
								object[] array = array3;
								object[] array11 = array;
								bool[] array5 = new bool[1] { true };
								NewLateBinding.LateCall(obj5, (Type)null, "WriteLine", array11, (string[])null, (Type[])null, array5, true);
								if (array5[0])
								{
									val15[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array[0]);
								}
							}
							NewLateBinding.LateCall(obj, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							text = "";
							MySqlConnection val16 = new MySqlConnection(VARIABLES.conn_string);
							text6 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT COUNT(*) FROM SABANAS WHERE NO = '" + ElEntryBox1.Text, "' AND  NC = '"), ElComboBox2.Text), "' AND OF = '"), ElComboBox3.Text), "' AND NI = '"), usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), (object)"'"));
							val16.Open();
							int num10 = 0;
							MySqlCommand val17 = new MySqlCommand(text6, val16);
							val17.CommandType = CommandType.Text;
							MySqlDataReader val18 = val17.ExecuteReader();
							while (val18.Read())
							{
								num10 = Conversions.ToInteger(val18[0]);
							}
							((Component)(object)val17).Dispose();
							val18.Close();
							((DbDataReader)(object)val18).Dispose();
							val16.Close();
							((Component)(object)val16).Dispose();
							if (num10 == 0)
							{
								text6 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO SABANAS (NO,NC,OF,NI) VALUES ('" + ElEntryBox1.Text, "','"), ElComboBox2.Text), "','"), ElComboBox3.Text), "','"), usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), (object)"')"));
								val16.Open();
								MySqlCommand val19 = new MySqlCommand(text6, val16);
								val19.CommandType = CommandType.Text;
								val19.ExecuteNonQuery();
								((Component)(object)val19).Dispose();
								val16.Close();
								((Component)(object)val16).Dispose();
							}
							text = "";
							object obj6 = usedRange3[(object)("I" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value];
							text = (Operators.ConditionalCompareObjectEqual(obj6, (object)"MOVIL", false) ? "Celular" : ((!Operators.ConditionalCompareObjectEqual(obj6, (object)"FIJO", false)) ? "Entidad" : "Suscriptor"));
							num2 = 0;
							num2 = (int)Math.Round(Conversion.Val((object)((double)usedRange3[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 10.0 - 1.0)));
							num6 = num2;
							int j = num;
							usedRange3.AutoFilter((object)6, (object)"S", (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
							num2 = 0;
							num2 = (int)Math.Round(Conversion.Val((object)((double)usedRange3[(object)"F1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 10.0 - 1.0)));
							usedRange3.AutoFilter((object)6, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
							num = Conversions.ToInteger(Conversions.ToString(usedRange3[(object)"B1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
							int num11 = num2;
							if (num11 == num6)
							{
								num12 = 2;
							}
							else if (num11 < (num6 & unchecked(0 - ((num2 > 0) ? 1 : 0))))
							{
								num12 = 3;
							}
							else if (num11 == 0)
							{
								num12 = 1;
							}
							for (; j <= num - 1; j++)
							{
								VARIABLES.contenido = Conversions.ToString(usedRange3[(object)("H" + Conversions.ToString(j)), (object)Missing.Value][(object)Missing.Value]);
								if (Operators.CompareString(VARIABLES.contenido, "", false) != 0)
								{
									VARIABLES.ABONADOS();
								}
								else
								{
									VARIABLES.direccion = " \t \t \t \t \t ";
								}
								if (!File.Exists(VARIABLES.Path))
								{
									obj = File.CreateText(VARIABLES.Path);
									NewLateBinding.LateCall(obj, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(text + "\t", Conversions.ToString(num12)), "\t"), usedRange3[(object)("J" + Conversions.ToString(j)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), (object)text7), (object)'\t'), usedRange3[(object)("B" + Conversions.ToString(j)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), (object)VARIABLES.direccion) }, (string[])null, (Type[])null, (bool[])null, true);
								}
								else
								{
									obj = File.AppendText(VARIABLES.Path);
									NewLateBinding.LateCall(obj, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(text + "\t", Conversions.ToString(num12)), "\t"), usedRange3[(object)("J" + Conversions.ToString(j)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), (object)text7), (object)'\t'), usedRange3[(object)("B" + Conversions.ToString(j)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), (object)VARIABLES.direccion) }, (string[])null, (Type[])null, (bool[])null, true);
								}
								NewLateBinding.LateCall(obj, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
								VARIABLES.direccion = "";
							}
							usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value].Select();
						}
						usedRange3.AutoFilter((object)2, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						usedRange3[(object)"B1", (object)Missing.Value].Select();
						((WindowsFormsApplicationBase)MyProject.Application).DoEvents();
						((_Application)val)[(object)"A:J", (object)Missing.Value].Select();
						NewLateBinding.LateCall(((_Application)val).Selection, (Type)null, "Autofilter", new object[0], (string[])null, (Type[])null, (bool[])null, true);
						num = Conversions.ToInteger(Conversions.ToString(usedRange3[(object)"B1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
						usedRange3[(object)("J1:J" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = "";
						((_Worksheet)val5)[(object)"J1", (object)Missing.Value][(object)Missing.Value] = "RDB";
						((_Worksheet)val5)[(object)"K1", (object)Missing.Value][(object)Missing.Value] = "DRDB";
						usedRange3[(object)"A:K", (object)Missing.Value].Select();
						usedRange3 = (Range)((_Application)val).Selection;
						usedRange3.Sort((object)usedRange3[(object)"G1", (object)Missing.Value], (XlSortOrder)1, (object)Missing.Value, (object)Missing.Value, (XlSortOrder)1, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
						usedRange3[(object)"G1", (object)Missing.Value].Select();
						num = 2;
						if (Strings.Len(RuntimeHelpers.GetObjectValue(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) != 0)
						{
							string text8 = "";
							string text10 = default(string);
							int num14 = default(int);
							while (Operators.CompareString(Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
							{
								string text9 = Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]);
								usedRange3.AutoFilter((object)7, RuntimeHelpers.GetObjectValue(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
								int num13 = Strings.Len(Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]));
								if (num13 > 1)
								{
									MySqlConnection val20 = new MySqlConnection(VARIABLES.conn_string);
									text10 = Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]);
									text6 = "SELECT * FROM RDB WHERE NEMONICO = '" + text10 + "'";
									val20.Open();
									MySqlCommand val21 = new MySqlCommand(text6, val20);
									val21.CommandType = CommandType.Text;
									MySqlDataReader val22 = val21.ExecuteReader();
									string text11 = Conversions.ToString(0);
									while (val22.Read())
									{
										text8 = Conversions.ToString(Operators.ConcatenateObject((object)(text8 + " "), val22[2]));
										text11 = Conversions.ToString(Conversions.ToDouble(text11) + 1.0);
										num14 = num;
									}
									((Component)(object)val21).Dispose();
									val22.Close();
									((DbDataReader)(object)val22).Dispose();
									val20.Close();
									((Component)(object)val20).Dispose();
									if (Conversions.ToDouble(text11) == 0.0)
									{
										switch (Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(num13 - 1, 1))
										{
										case "A":
											text10 = Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(0, num13 - 1);
											num14 = num;
											break;
										case "B":
											text10 = Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(0, num13 - 1);
											num14 = num;
											break;
										case "C":
											text10 = Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(0, num13 - 1);
											num14 = num;
											break;
										case "X":
											text10 = Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(0, num13 - 1);
											num14 = num;
											break;
										case "Y":
											text10 = Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(0, num13 - 1);
											num14 = num;
											break;
										case "Z":
											text10 = Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]).Substring(0, num13 - 1);
											num14 = num;
											break;
										default:
											text10 = Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]);
											num14 = num;
											break;
										}
										MySqlConnection val23 = new MySqlConnection(VARIABLES.conn_string);
										text6 = "SELECT * FROM RDB WHERE NEMONICO = '" + text10 + "'";
										val23.Open();
										MySqlCommand val24 = new MySqlCommand(text6, val23);
										val24.CommandType = CommandType.Text;
										MySqlDataReader val25 = val24.ExecuteReader();
										while (val25.Read())
										{
											text8 = Conversions.ToString(Operators.ConcatenateObject((object)(text8 + " "), val25[2]));
										}
										((Component)(object)val24).Dispose();
										val25.Close();
										((DbDataReader)(object)val25).Dispose();
										val23.Close();
										((Component)(object)val23).Dispose();
									}
									if (!File.Exists(VARIABLES.carpeta))
									{
										obj = File.CreateText(VARIABLES.carpeta);
										object obj7 = obj;
										object[] array = new object[1] { text10 };
										object[] array12 = array;
										bool[] array5 = new bool[1] { true };
										NewLateBinding.LateCall(obj7, (Type)null, "WriteLine", array12, (string[])null, (Type[])null, array5, true);
										if (array5[0])
										{
											text10 = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
										}
									}
									else
									{
										obj = File.AppendText(VARIABLES.carpeta);
										object obj8 = obj;
										object[] array = new object[1] { text10 };
										object[] array13 = array;
										bool[] array5 = new bool[1] { true };
										NewLateBinding.LateCall(obj8, (Type)null, "WriteLine", array13, (string[])null, (Type[])null, array5, true);
										if (array5[0])
										{
											text10 = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
										}
									}
									NewLateBinding.LateCall(obj, (Type)null, "close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
									MySqlConnection val26 = new MySqlConnection(VARIABLES.conn_string);
									text6 = "SELECT COUNT(*) FROM CRDB WHERE NO = '" + ElEntryBox1.Text + "' AND  NC = '" + ElComboBox2.Text + "' AND OF = '" + ElComboBox3.Text + "' AND RD = '" + text10 + "'";
									val26.Open();
									int num15 = 0;
									MySqlCommand val27 = new MySqlCommand(text6, val26);
									val27.CommandType = CommandType.Text;
									MySqlDataReader val28 = val27.ExecuteReader();
									while (val28.Read())
									{
										num15 = Conversions.ToInteger(val28[0]);
									}
									((Component)(object)val27).Dispose();
									val28.Close();
									((DbDataReader)(object)val28).Dispose();
									val26.Close();
									((Component)(object)val26).Dispose();
									if (num15 == 0)
									{
										text6 = "INSERT INTO CRDB (NO,NC,OF,RD) VALUES ('" + ElEntryBox1.Text + "','" + ElComboBox2.Text + "','" + ElComboBox3.Text + "','" + text10 + "')";
										val26.Open();
										MySqlCommand val29 = new MySqlCommand(text6, val26);
										val29.CommandType = CommandType.Text;
										val29.ExecuteNonQuery();
										((Component)(object)val29).Dispose();
										val26.Close();
										((Component)(object)val26).Dispose();
									}
								}
								int num16 = num;
								num = Conversions.ToInteger(Conversions.ToString(usedRange3[(object)"G1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
								int num17 = ((num16 != 2) ? (num - num16) : (num - num16));
								string text12 = text8;
								if (num14 != 0)
								{
									usedRange3[(object)("J" + Conversions.ToString(num14) + ":J" + Conversions.ToString(num - 1)), (object)Missing.Value][(object)Missing.Value] = text10;
									usedRange3[(object)("K" + Conversions.ToString(num14) + ":K" + Conversions.ToString(num - 1)), (object)Missing.Value][(object)Missing.Value] = text8;
									num14 = 0;
									text8 = "";
								}
								if (!File.Exists(VARIABLES.contrdb))
								{
									obj = File.CreateText(VARIABLES.contrdb);
									NewLateBinding.LateCall(obj, (Type)null, "WriteLine", new object[1] { text9 + "\t" + Conversions.ToString(num17) + "\t" + text12 }, (string[])null, (Type[])null, (bool[])null, true);
								}
								else
								{
									obj = File.AppendText(VARIABLES.contrdb);
									NewLateBinding.LateCall(obj, (Type)null, "WriteLine", new object[1] { text9 + "\t" + Conversions.ToString(num17) + "\t" + text12 }, (string[])null, (Type[])null, (bool[])null, true);
								}
								NewLateBinding.LateCall(obj, (Type)null, "close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
								usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value].Select();
							}
							usedRange3.AutoFilter((object)7, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						}
						NewLateBinding.LateCall(((_Application)val).Rows[(object)"1", (object)Missing.Value], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
						NewLateBinding.LateCall(((_Application)val).Rows[(object)"1", (object)Missing.Value], (Type)null, "Delete", new object[0], (string[])null, (Type[])null, (bool[])null, true);
						usedRange3[(object)"B1", (object)Missing.Value].Select();
						usedRange3[(object)"A:K", (object)Missing.Value].Select();
						usedRange3 = (Range)((_Application)val).Selection;
						usedRange3.Sort((object)usedRange3[(object)"C1", (object)Missing.Value], (XlSortOrder)2, (object)usedRange3[(object)"D1", (object)Missing.Value], (object)Missing.Value, (XlSortOrder)2, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)2, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
						usedRange3.Columns.AutoFit();
						usedRange3[(object)"A1", (object)Missing.Value].Select();
					}
				}
				((_Workbook)val2).Save();
				((_Workbook)val2).Close((object)false, (object)Missing.Value, (object)Missing.Value);
				val2 = null;
				((_Application)val).Quit();
				val = null;
				VARIABLES.CERRAREXCEL();
				VARIABLES.CRUCES();
				((WindowsFormsApplicationBase)MyProject.Application).DoEvents();
				VARIABLES.CRUCESRDB();
				((WindowsFormsApplicationBase)MyProject.Application).DoEvents();
				VARIABLES.CERRAREXCEL();
				Close();
				MyProject.Forms.Form1.Refresh();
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
				VARIABLES.CERRAREXCEL();
				Close();
				ProjectData.ClearProjectError();
			}
			finally
			{
			}
		}
	}

	private void Form2_FormClosing(object sender, FormClosingEventArgs e)
	{
		decimal num = default(decimal);
		while (decimal.Compare(num, 1m) <= 0)
		{
			num = new decimal(Convert.ToDouble(num) + 0.05);
			MyProject.Forms.Form1.Opacity = Convert.ToDouble(num);
			MyProject.Forms.Form1.Refresh();
		}
	}

	private void Form2_Load(object sender, EventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ElComboBox1.Items.Clear();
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
				ElComboBox1.Items.Add(RuntimeHelpers.GetObjectValue(val3[0]));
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

	private void dbtelmex()
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0970: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f60: Unknown result type (might be due to invalid IL or missing references)
		//IL_106f: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1342: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_17dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1940: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b64: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c76: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d88: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fac: Unknown result type (might be due to invalid IL or missing references)
		//IL_20be: Unknown result type (might be due to invalid IL or missing references)
		//IL_21d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_22df: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_2500: Unknown result type (might be due to invalid IL or missing references)
		//IL_260f: Unknown result type (might be due to invalid IL or missing references)
		//IL_271e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2830: Unknown result type (might be due to invalid IL or missing references)
		//IL_2942: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a54: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b66: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c78: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d87: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_3044: Unknown result type (might be due to invalid IL or missing references)
		//IL_3156: Unknown result type (might be due to invalid IL or missing references)
		//IL_3268: Unknown result type (might be due to invalid IL or missing references)
		//IL_337a: Unknown result type (might be due to invalid IL or missing references)
		//IL_348c: Unknown result type (might be due to invalid IL or missing references)
		//IL_359b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3722: Unknown result type (might be due to invalid IL or missing references)
		//IL_3834: Unknown result type (might be due to invalid IL or missing references)
		//IL_3946: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_415a: Unknown result type (might be due to invalid IL or missing references)
		//IL_426c: Unknown result type (might be due to invalid IL or missing references)
		//IL_43d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4534: Unknown result type (might be due to invalid IL or missing references)
		//IL_4646: Unknown result type (might be due to invalid IL or missing references)
		//IL_4758: Unknown result type (might be due to invalid IL or missing references)
		//IL_486a: Unknown result type (might be due to invalid IL or missing references)
		//IL_497c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4caf: Unknown result type (might be due to invalid IL or missing references)
		//IL_4dbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4eca: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_50ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_5200: Unknown result type (might be due to invalid IL or missing references)
		//IL_5312: Unknown result type (might be due to invalid IL or missing references)
		//IL_5424: Unknown result type (might be due to invalid IL or missing references)
		//IL_5536: Unknown result type (might be due to invalid IL or missing references)
		//IL_5648: Unknown result type (might be due to invalid IL or missing references)
		//IL_575a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5869: Unknown result type (might be due to invalid IL or missing references)
		//IL_59f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c14: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d26: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e38: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_605c: Unknown result type (might be due to invalid IL or missing references)
		//IL_617a: Unknown result type (might be due to invalid IL or missing references)
		//IL_629c: Unknown result type (might be due to invalid IL or missing references)
		//IL_63be: Unknown result type (might be due to invalid IL or missing references)
		//IL_64e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_6602: Unknown result type (might be due to invalid IL or missing references)
		//IL_6724: Unknown result type (might be due to invalid IL or missing references)
		//IL_6843: Unknown result type (might be due to invalid IL or missing references)
		//IL_69e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c40: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6eb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_7060: Unknown result type (might be due to invalid IL or missing references)
		//IL_71e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_730e: Unknown result type (might be due to invalid IL or missing references)
		//IL_743c: Unknown result type (might be due to invalid IL or missing references)
		//IL_756a: Unknown result type (might be due to invalid IL or missing references)
		//IL_7695: Unknown result type (might be due to invalid IL or missing references)
		//IL_77c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_78ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_7a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_7b47: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c94: Unknown result type (might be due to invalid IL or missing references)
		//IL_7e3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_7f6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_8098: Unknown result type (might be due to invalid IL or missing references)
		//IL_81c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_82f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_8422: Unknown result type (might be due to invalid IL or missing references)
		//IL_8550: Unknown result type (might be due to invalid IL or missing references)
		//IL_867e: Unknown result type (might be due to invalid IL or missing references)
		//IL_87ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_88d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_8a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_8baa: Unknown result type (might be due to invalid IL or missing references)
		//IL_8cd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_8e03: Unknown result type (might be due to invalid IL or missing references)
		//IL_8f50: Unknown result type (might be due to invalid IL or missing references)
		//IL_90f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_9226: Unknown result type (might be due to invalid IL or missing references)
		//IL_9354: Unknown result type (might be due to invalid IL or missing references)
		//IL_947f: Unknown result type (might be due to invalid IL or missing references)
		//IL_9624: Unknown result type (might be due to invalid IL or missing references)
		//IL_9752: Unknown result type (might be due to invalid IL or missing references)
		//IL_9880: Unknown result type (might be due to invalid IL or missing references)
		//IL_99ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_9ad9: Unknown result type (might be due to invalid IL or missing references)
		//IL_9c7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_9dac: Unknown result type (might be due to invalid IL or missing references)
		//IL_9eda: Unknown result type (might be due to invalid IL or missing references)
		//IL_a005: Unknown result type (might be due to invalid IL or missing references)
		//IL_a152: Unknown result type (might be due to invalid IL or missing references)
		//IL_a2fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_a428: Unknown result type (might be due to invalid IL or missing references)
		//IL_a556: Unknown result type (might be due to invalid IL or missing references)
		//IL_a684: Unknown result type (might be due to invalid IL or missing references)
		//IL_a7af: Unknown result type (might be due to invalid IL or missing references)
		//IL_a8fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_aaa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_abd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_ad00: Unknown result type (might be due to invalid IL or missing references)
		//IL_ae2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_af5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_b08a: Unknown result type (might be due to invalid IL or missing references)
		//IL_b1b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_b2e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_b414: Unknown result type (might be due to invalid IL or missing references)
		//IL_b542: Unknown result type (might be due to invalid IL or missing references)
		//IL_b670: Unknown result type (might be due to invalid IL or missing references)
		//IL_b79e: Unknown result type (might be due to invalid IL or missing references)
		//IL_b8c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_ba6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_bb9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_bcc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_be11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected O, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected O, but got Unknown
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Expected O, but got Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Expected O, but got Unknown
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Expected O, but got Unknown
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected O, but got Unknown
		//IL_0ad9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Expected O, but got Unknown
		//IL_0c0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c16: Expected O, but got Unknown
		//IL_0b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b11: Expected O, but got Unknown
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Expected O, but got Unknown
		//IL_10c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d0: Expected O, but got Unknown
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Expected O, but got Unknown
		//IL_1215: Unknown result type (might be due to invalid IL or missing references)
		//IL_121c: Expected O, but got Unknown
		//IL_10fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1101: Expected O, but got Unknown
		//IL_0c94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9b: Expected O, but got Unknown
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Expected O, but got Unknown
		//IL_0da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dad: Expected O, but got Unknown
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cf: Expected O, but got Unknown
		//IL_129a: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a1: Expected O, but got Unknown
		//IL_2de1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2de8: Expected O, but got Unknown
		//IL_0eb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebf: Expected O, but got Unknown
		//IL_09da: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Expected O, but got Unknown
		//IL_2f17: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f1e: Expected O, but got Unknown
		//IL_2e12: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e19: Expected O, but got Unknown
		//IL_0fca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd1: Expected O, but got Unknown
		//IL_2676: Unknown result type (might be due to invalid IL or missing references)
		//IL_267d: Expected O, but got Unknown
		//IL_13fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1405: Expected O, but got Unknown
		//IL_35f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_35fc: Expected O, but got Unknown
		//IL_2788: Unknown result type (might be due to invalid IL or missing references)
		//IL_278f: Expected O, but got Unknown
		//IL_1510: Unknown result type (might be due to invalid IL or missing references)
		//IL_1517: Expected O, but got Unknown
		//IL_3ef7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3efe: Expected O, but got Unknown
		//IL_2f9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fa3: Expected O, but got Unknown
		//IL_289a: Unknown result type (might be due to invalid IL or missing references)
		//IL_28a1: Expected O, but got Unknown
		//IL_1622: Unknown result type (might be due to invalid IL or missing references)
		//IL_1629: Expected O, but got Unknown
		//IL_402d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4034: Expected O, but got Unknown
		//IL_3f28: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f2f: Expected O, but got Unknown
		//IL_367a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3681: Expected O, but got Unknown
		//IL_30ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_30b5: Expected O, but got Unknown
		//IL_29ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_29b3: Expected O, but got Unknown
		//IL_1734: Unknown result type (might be due to invalid IL or missing references)
		//IL_173b: Expected O, but got Unknown
		//IL_58c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_58ca: Expected O, but got Unknown
		//IL_378c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3793: Expected O, but got Unknown
		//IL_31c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_31c7: Expected O, but got Unknown
		//IL_2abe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ac5: Expected O, but got Unknown
		//IL_689d: Unknown result type (might be due to invalid IL or missing references)
		//IL_68a6: Expected O, but got Unknown
		//IL_40b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_40b9: Expected O, but got Unknown
		//IL_389e: Unknown result type (might be due to invalid IL or missing references)
		//IL_38a5: Expected O, but got Unknown
		//IL_32d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_32d9: Expected O, but got Unknown
		//IL_2bd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bd7: Expected O, but got Unknown
		//IL_2346: Unknown result type (might be due to invalid IL or missing references)
		//IL_234d: Expected O, but got Unknown
		//IL_1898: Unknown result type (might be due to invalid IL or missing references)
		//IL_189f: Expected O, but got Unknown
		//IL_6dc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_6dd2: Expected O, but got Unknown
		//IL_5948: Unknown result type (might be due to invalid IL or missing references)
		//IL_594f: Expected O, but got Unknown
		//IL_41c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_41cb: Expected O, but got Unknown
		//IL_39b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_39b7: Expected O, but got Unknown
		//IL_33e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_33eb: Expected O, but got Unknown
		//IL_2ce2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ce9: Expected O, but got Unknown
		//IL_2458: Unknown result type (might be due to invalid IL or missing references)
		//IL_245f: Expected O, but got Unknown
		//IL_19aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b1: Expected O, but got Unknown
		//IL_6f19: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f22: Expected O, but got Unknown
		//IL_6e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e09: Expected O, but got Unknown
		//IL_692c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6935: Expected O, but got Unknown
		//IL_5a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a61: Expected O, but got Unknown
		//IL_3ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ac9: Expected O, but got Unknown
		//IL_34f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_34fd: Expected O, but got Unknown
		//IL_256a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2571: Expected O, but got Unknown
		//IL_1abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac3: Expected O, but got Unknown
		//IL_7ba5: Unknown result type (might be due to invalid IL or missing references)
		//IL_7bae: Expected O, but got Unknown
		//IL_6a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a63: Expected O, but got Unknown
		//IL_5b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b73: Expected O, but got Unknown
		//IL_4e22: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e29: Expected O, but got Unknown
		//IL_4328: Unknown result type (might be due to invalid IL or missing references)
		//IL_432f: Expected O, but got Unknown
		//IL_3bd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bdb: Expected O, but got Unknown
		//IL_1bce: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd5: Expected O, but got Unknown
		//IL_7cf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_7cfe: Expected O, but got Unknown
		//IL_7bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_7be5: Expected O, but got Unknown
		//IL_6fa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_6fb1: Expected O, but got Unknown
		//IL_6b88: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b91: Expected O, but got Unknown
		//IL_5c7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c85: Expected O, but got Unknown
		//IL_4f34: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f3b: Expected O, but got Unknown
		//IL_3ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ced: Expected O, but got Unknown
		//IL_1ce0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce7: Expected O, but got Unknown
		//IL_8935: Unknown result type (might be due to invalid IL or missing references)
		//IL_893e: Expected O, but got Unknown
		//IL_6cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_6cbf: Expected O, but got Unknown
		//IL_5d90: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d97: Expected O, but got Unknown
		//IL_5046: Unknown result type (might be due to invalid IL or missing references)
		//IL_504d: Expected O, but got Unknown
		//IL_4d16: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d1d: Expected O, but got Unknown
		//IL_448c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4493: Expected O, but got Unknown
		//IL_3df8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dff: Expected O, but got Unknown
		//IL_1df2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df9: Expected O, but got Unknown
		//IL_8e61: Unknown result type (might be due to invalid IL or missing references)
		//IL_8e6a: Expected O, but got Unknown
		//IL_7d84: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d8d: Expected O, but got Unknown
		//IL_7708: Unknown result type (might be due to invalid IL or missing references)
		//IL_7711: Expected O, but got Unknown
		//IL_7128: Unknown result type (might be due to invalid IL or missing references)
		//IL_7131: Expected O, but got Unknown
		//IL_5ea2: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ea9: Expected O, but got Unknown
		//IL_5158: Unknown result type (might be due to invalid IL or missing references)
		//IL_515f: Expected O, but got Unknown
		//IL_459e: Unknown result type (might be due to invalid IL or missing references)
		//IL_45a5: Expected O, but got Unknown
		//IL_1f04: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f0b: Expected O, but got Unknown
		//IL_8fb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_8fba: Expected O, but got Unknown
		//IL_8e98: Unknown result type (might be due to invalid IL or missing references)
		//IL_8ea1: Expected O, but got Unknown
		//IL_89c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_89cd: Expected O, but got Unknown
		//IL_7eb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_7ebb: Expected O, but got Unknown
		//IL_7836: Unknown result type (might be due to invalid IL or missing references)
		//IL_783f: Expected O, but got Unknown
		//IL_7256: Unknown result type (might be due to invalid IL or missing references)
		//IL_725f: Expected O, but got Unknown
		//IL_5fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fbb: Expected O, but got Unknown
		//IL_526a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5271: Expected O, but got Unknown
		//IL_46b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_46b7: Expected O, but got Unknown
		//IL_2016: Unknown result type (might be due to invalid IL or missing references)
		//IL_201d: Expected O, but got Unknown
		//IL_94dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_94e6: Expected O, but got Unknown
		//IL_8af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_8afb: Expected O, but got Unknown
		//IL_7fe0: Unknown result type (might be due to invalid IL or missing references)
		//IL_7fe9: Expected O, but got Unknown
		//IL_7964: Unknown result type (might be due to invalid IL or missing references)
		//IL_796d: Expected O, but got Unknown
		//IL_7384: Unknown result type (might be due to invalid IL or missing references)
		//IL_738d: Expected O, but got Unknown
		//IL_60c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_60cf: Expected O, but got Unknown
		//IL_537c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5383: Expected O, but got Unknown
		//IL_47c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_47c9: Expected O, but got Unknown
		//IL_2128: Unknown result type (might be due to invalid IL or missing references)
		//IL_212f: Expected O, but got Unknown
		//IL_9b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_9b40: Expected O, but got Unknown
		//IL_9040: Unknown result type (might be due to invalid IL or missing references)
		//IL_9049: Expected O, but got Unknown
		//IL_8c20: Unknown result type (might be due to invalid IL or missing references)
		//IL_8c29: Expected O, but got Unknown
		//IL_810e: Unknown result type (might be due to invalid IL or missing references)
		//IL_8117: Expected O, but got Unknown
		//IL_7a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_7a9b: Expected O, but got Unknown
		//IL_74b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_74bb: Expected O, but got Unknown
		//IL_61e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_61f1: Expected O, but got Unknown
		//IL_548e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5495: Expected O, but got Unknown
		//IL_48d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_48db: Expected O, but got Unknown
		//IL_223a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2241: Expected O, but got Unknown
		//IL_a063: Unknown result type (might be due to invalid IL or missing references)
		//IL_a06c: Expected O, but got Unknown
		//IL_956c: Unknown result type (might be due to invalid IL or missing references)
		//IL_9575: Expected O, but got Unknown
		//IL_916e: Unknown result type (might be due to invalid IL or missing references)
		//IL_9177: Expected O, but got Unknown
		//IL_8d4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_8d57: Expected O, but got Unknown
		//IL_823c: Unknown result type (might be due to invalid IL or missing references)
		//IL_8245: Expected O, but got Unknown
		//IL_75e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_75e9: Expected O, but got Unknown
		//IL_630a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6313: Expected O, but got Unknown
		//IL_55a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_55a7: Expected O, but got Unknown
		//IL_49e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_49ed: Expected O, but got Unknown
		//IL_a1b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_a1bc: Expected O, but got Unknown
		//IL_a09a: Unknown result type (might be due to invalid IL or missing references)
		//IL_a0a3: Expected O, but got Unknown
		//IL_9bc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_9bcf: Expected O, but got Unknown
		//IL_969a: Unknown result type (might be due to invalid IL or missing references)
		//IL_96a3: Expected O, but got Unknown
		//IL_929c: Unknown result type (might be due to invalid IL or missing references)
		//IL_92a5: Expected O, but got Unknown
		//IL_836a: Unknown result type (might be due to invalid IL or missing references)
		//IL_8373: Expected O, but got Unknown
		//IL_642c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6435: Expected O, but got Unknown
		//IL_56b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_56b9: Expected O, but got Unknown
		//IL_4af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_4aff: Expected O, but got Unknown
		//IL_a80d: Unknown result type (might be due to invalid IL or missing references)
		//IL_a816: Expected O, but got Unknown
		//IL_9cf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_9cfd: Expected O, but got Unknown
		//IL_97c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_97d1: Expected O, but got Unknown
		//IL_93ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_93d3: Expected O, but got Unknown
		//IL_8498: Unknown result type (might be due to invalid IL or missing references)
		//IL_84a1: Expected O, but got Unknown
		//IL_654e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6557: Expected O, but got Unknown
		//IL_57c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_57cb: Expected O, but got Unknown
		//IL_4c0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c11: Expected O, but got Unknown
		//IL_a95d: Unknown result type (might be due to invalid IL or missing references)
		//IL_a966: Expected O, but got Unknown
		//IL_a844: Unknown result type (might be due to invalid IL or missing references)
		//IL_a84d: Expected O, but got Unknown
		//IL_a242: Unknown result type (might be due to invalid IL or missing references)
		//IL_a24b: Expected O, but got Unknown
		//IL_9e22: Unknown result type (might be due to invalid IL or missing references)
		//IL_9e2b: Expected O, but got Unknown
		//IL_98f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_98ff: Expected O, but got Unknown
		//IL_85c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_85cf: Expected O, but got Unknown
		//IL_6670: Unknown result type (might be due to invalid IL or missing references)
		//IL_6679: Expected O, but got Unknown
		//IL_b927: Unknown result type (might be due to invalid IL or missing references)
		//IL_b930: Expected O, but got Unknown
		//IL_a370: Unknown result type (might be due to invalid IL or missing references)
		//IL_a379: Expected O, but got Unknown
		//IL_9f50: Unknown result type (might be due to invalid IL or missing references)
		//IL_9f59: Expected O, but got Unknown
		//IL_9a24: Unknown result type (might be due to invalid IL or missing references)
		//IL_9a2d: Expected O, but got Unknown
		//IL_86f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_86fd: Expected O, but got Unknown
		//IL_6792: Unknown result type (might be due to invalid IL or missing references)
		//IL_679b: Expected O, but got Unknown
		//IL_bd25: Unknown result type (might be due to invalid IL or missing references)
		//IL_bd2e: Expected O, but got Unknown
		//IL_a9ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_a9f5: Expected O, but got Unknown
		//IL_a49e: Unknown result type (might be due to invalid IL or missing references)
		//IL_a4a7: Expected O, but got Unknown
		//IL_8822: Unknown result type (might be due to invalid IL or missing references)
		//IL_882b: Expected O, but got Unknown
		//IL_bd5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_bd65: Expected O, but got Unknown
		//IL_b9b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_b9bf: Expected O, but got Unknown
		//IL_ab1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_ab23: Expected O, but got Unknown
		//IL_a5cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_a5d5: Expected O, but got Unknown
		//IL_bae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_baed: Expected O, but got Unknown
		//IL_ac48: Unknown result type (might be due to invalid IL or missing references)
		//IL_ac51: Expected O, but got Unknown
		//IL_a6fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_a703: Expected O, but got Unknown
		//IL_bc12: Unknown result type (might be due to invalid IL or missing references)
		//IL_bc1b: Expected O, but got Unknown
		//IL_ad76: Unknown result type (might be due to invalid IL or missing references)
		//IL_ad7f: Expected O, but got Unknown
		//IL_aea4: Unknown result type (might be due to invalid IL or missing references)
		//IL_aead: Expected O, but got Unknown
		//IL_afd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_afdb: Expected O, but got Unknown
		//IL_b100: Unknown result type (might be due to invalid IL or missing references)
		//IL_b109: Expected O, but got Unknown
		//IL_b22e: Unknown result type (might be due to invalid IL or missing references)
		//IL_b237: Expected O, but got Unknown
		//IL_b35c: Unknown result type (might be due to invalid IL or missing references)
		//IL_b365: Expected O, but got Unknown
		//IL_b48a: Unknown result type (might be due to invalid IL or missing references)
		//IL_b493: Expected O, but got Unknown
		//IL_b5b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_b5c1: Expected O, but got Unknown
		//IL_b6e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_b6ef: Expected O, but got Unknown
		//IL_b814: Unknown result type (might be due to invalid IL or missing references)
		//IL_b81d: Expected O, but got Unknown
		switch (Strings.Trim(edo))
		{
		case "AGS":
		{
			MySqlConnection val169 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=AGS;User Id=root;Password=anubis")));
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM AGS WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val169.Open();
				MySqlCommand val170 = new MySqlCommand(text, val169);
				val170.CommandType = CommandType.Text;
				abo = "";
				dr1 = val170.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val170).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val169.Close();
				((Component)(object)val169).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex285)
			{
				ProjectData.SetProjectError(ex285);
				Exception ex286 = ex285;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex286.Message), (MsgBoxStyle)16, (object)null);
				val169.Close();
				((Component)(object)val169).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "BC":
		{
			MySqlConnection val79 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=BC;User Id=root;Password=anubis")));
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM BC WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val79.Open();
				MySqlCommand val80 = new MySqlCommand(text, val79);
				val80.CommandType = CommandType.Text;
				abo = "";
				dr1 = val80.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val80).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val79.Close();
				((Component)(object)val79).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex127)
			{
				ProjectData.SetProjectError(ex127);
				Exception ex128 = ex127;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex128.Message), (MsgBoxStyle)16, (object)null);
				val79.Close();
				((Component)(object)val79).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "BCS":
		{
			MySqlConnection val44 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=BCS;User Id=root;Password=anubis")));
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM BCS WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val44.Open();
				MySqlCommand val45 = new MySqlCommand(text, val44);
				val45.CommandType = CommandType.Text;
				abo = "";
				dr1 = val45.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val45).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val44.Close();
				((Component)(object)val44).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex71)
			{
				ProjectData.SetProjectError(ex71);
				Exception ex72 = ex71;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex72.Message), (MsgBoxStyle)16, (object)null);
				val44.Close();
				((Component)(object)val44).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "CAMP":
		{
			MySqlConnection val28 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=CAMP;User Id=root;Password=anubis")));
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CAMP WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val28.Open();
				MySqlCommand val29 = new MySqlCommand(text, val28);
				val29.CommandType = CommandType.Text;
				abo = "";
				dr1 = val29.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val29).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val28.Close();
				((Component)(object)val28).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex43)
			{
				ProjectData.SetProjectError(ex43);
				Exception ex44 = ex43;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex44.Message), (MsgBoxStyle)16, (object)null);
				val28.Close();
				((Component)(object)val28).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "CHIH":
		{
			MySqlConnection val173 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=CHIH;User Id=root;Password=anubis")));
			object obj21 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj21, (object)"61", false))
			{
				string text125 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SU WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val173.Open();
					MySqlCommand val174 = new MySqlCommand(text125, val173);
					val174.CommandType = CommandType.Text;
					abo = "";
					dr1 = val174.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val174).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val173.Close();
					((Component)(object)val173).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex289)
				{
					ProjectData.SetProjectError(ex289);
					Exception ex290 = ex289;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex290.Message), (MsgBoxStyle)16, (object)null);
					val173.Close();
					((Component)(object)val173).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj21, (object)"62", false))
			{
				string text126 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SD WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val173.Open();
					MySqlCommand val175 = new MySqlCommand(text126, val173);
					val175.CommandType = CommandType.Text;
					abo = "";
					dr1 = val175.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val175).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val173.Close();
					((Component)(object)val173).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex291)
				{
					ProjectData.SetProjectError(ex291);
					Exception ex292 = ex291;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex292.Message), (MsgBoxStyle)16, (object)null);
					val173.Close();
					((Component)(object)val173).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj21, (object)"63", false))
			{
				string text127 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM ST WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val173.Open();
					MySqlCommand val176 = new MySqlCommand(text127, val173);
					val176.CommandType = CommandType.Text;
					abo = "";
					dr1 = val176.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val176).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val173.Close();
					((Component)(object)val173).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex293)
				{
					ProjectData.SetProjectError(ex293);
					Exception ex294 = ex293;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex294.Message), (MsgBoxStyle)16, (object)null);
					val173.Close();
					((Component)(object)val173).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj21, (object)"64", false))
			{
				string text128 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val173.Open();
					MySqlCommand val177 = new MySqlCommand(text128, val173);
					val177.CommandType = CommandType.Text;
					abo = "";
					dr1 = val177.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val177).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val173.Close();
					((Component)(object)val173).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex295)
				{
					ProjectData.SetProjectError(ex295);
					Exception ex296 = ex295;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex296.Message), (MsgBoxStyle)16, (object)null);
					val173.Close();
					((Component)(object)val173).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj21, (object)"65", false))
			{
				break;
			}
			string text129 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SI WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val173.Open();
				MySqlCommand val178 = new MySqlCommand(text129, val173);
				val178.CommandType = CommandType.Text;
				abo = "";
				dr1 = val178.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val178).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val173.Close();
				((Component)(object)val173).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex297)
			{
				ProjectData.SetProjectError(ex297);
				Exception ex298 = ex297;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex298.Message), (MsgBoxStyle)16, (object)null);
				val173.Close();
				((Component)(object)val173).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "CHIS":
		{
			MySqlConnection val171 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=CHIS;User Id=root;Password=anubis")));
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CHIS WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val171.Open();
				MySqlCommand val172 = new MySqlCommand(text, val171);
				val172.CommandType = CommandType.Text;
				abo = "";
				dr1 = val172.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val172).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val171.Close();
				((Component)(object)val171).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex287)
			{
				ProjectData.SetProjectError(ex287);
				Exception ex288 = ex287;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex288.Message), (MsgBoxStyle)16, (object)null);
				val171.Close();
				((Component)(object)val171).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "COAH":
		{
			MySqlConnection val58 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=COAH;User Id=root;Password=anubis")));
			object obj8 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj8, (object)"67", false))
			{
				string text41 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val58.Open();
					MySqlCommand val59 = new MySqlCommand(text41, val58);
					val59.CommandType = CommandType.Text;
					abo = "";
					dr1 = val59.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val59).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val58.Close();
					((Component)(object)val58).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex91)
				{
					ProjectData.SetProjectError(ex91);
					Exception ex92 = ex91;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex92.Message), (MsgBoxStyle)16, (object)null);
					val58.Close();
					((Component)(object)val58).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj8, (object)"84", false))
			{
				string text42 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val58.Open();
					MySqlCommand val60 = new MySqlCommand(text42, val58);
					val60.CommandType = CommandType.Text;
					abo = "";
					dr1 = val60.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val60).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val58.Close();
					((Component)(object)val58).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex93)
				{
					ProjectData.SetProjectError(ex93);
					Exception ex94 = ex93;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex94.Message), (MsgBoxStyle)16, (object)null);
					val58.Close();
					((Component)(object)val58).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj8, (object)"86", false))
			{
				string text43 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val58.Open();
					MySqlCommand val61 = new MySqlCommand(text43, val58);
					val61.CommandType = CommandType.Text;
					abo = "";
					dr1 = val61.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val61).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val58.Close();
					((Component)(object)val58).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex95)
				{
					ProjectData.SetProjectError(ex95);
					Exception ex96 = ex95;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex96.Message), (MsgBoxStyle)16, (object)null);
					val58.Close();
					((Component)(object)val58).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj8, (object)"87", false))
			{
				break;
			}
			string text44 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OI WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val58.Open();
				MySqlCommand val62 = new MySqlCommand(text44, val58);
				val62.CommandType = CommandType.Text;
				abo = "";
				dr1 = val62.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val62).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val58.Close();
				((Component)(object)val58).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex97)
			{
				ProjectData.SetProjectError(ex97);
				Exception ex98 = ex97;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex98.Message), (MsgBoxStyle)16, (object)null);
				val58.Close();
				((Component)(object)val58).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "COL":
		{
			MySqlConnection val56 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=COL;User Id=root;Password=anubis")));
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM COL WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val56.Open();
				MySqlCommand val57 = new MySqlCommand(text, val56);
				val57.CommandType = CommandType.Text;
				abo = "";
				dr1 = val57.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val57).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val56.Close();
				((Component)(object)val56).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex89)
			{
				ProjectData.SetProjectError(ex89);
				Exception ex90 = ex89;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex90.Message), (MsgBoxStyle)16, (object)null);
				val56.Close();
				((Component)(object)val56).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "DF":
		case "MEX":
		{
			string text103 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source='", VARIABLES.IPS), (object)"';Database=metropolitano;User Id=root;Password=anubis"));
			MySqlConnection val137 = new MySqlConnection(text103);
			object obj17 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj17, (object)"42", false))
			{
				string text104 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CD WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val137.Open();
					MySqlCommand val138 = new MySqlCommand(text104, val137);
					val138.CommandType = CommandType.Text;
					abo = "";
					dr1 = val138.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val138).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val137.Close();
					((Component)(object)val137).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex225)
				{
					ProjectData.SetProjectError(ex225);
					Exception ex226 = ex225;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex226.Message), (MsgBoxStyle)16, (object)null);
					val137.Close();
					((Component)(object)val137).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj17, (object)"55", false))
			{
				object obj18 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 3 }, (string[])null, (Type[])null, (bool[])null);
				if (Operators.ConditionalCompareObjectEqual(obj18, (object)"551", false))
				{
					string text105 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCU WHERE TELEFONO LIKE '", numero), (object)"'"));
					try
					{
						val137.Open();
						MySqlCommand val139 = new MySqlCommand(text105, val137);
						val139.CommandType = CommandType.Text;
						abo = "";
						dr1 = val139.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val139).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val137.Close();
						((Component)(object)val137).Dispose();
						if (Operators.CompareString(abo, "", false) != 0)
						{
							abonado = abo;
						}
						break;
					}
					catch (Exception ex227)
					{
						ProjectData.SetProjectError(ex227);
						Exception ex228 = ex227;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex228.Message), (MsgBoxStyle)16, (object)null);
						val137.Close();
						((Component)(object)val137).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				if (Operators.ConditionalCompareObjectEqual(obj18, (object)"552", false))
				{
					string text106 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCD WHERE TELEFONO = '", numero), (object)"'"));
					try
					{
						val137.Open();
						MySqlCommand val140 = new MySqlCommand(text106, val137);
						val140.CommandType = CommandType.Text;
						abo = "";
						dr1 = val140.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val140).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val137.Close();
						((Component)(object)val137).Dispose();
						if (Operators.CompareString(abo, "", false) != 0)
						{
							abonado = abo;
						}
						break;
					}
					catch (Exception ex229)
					{
						ProjectData.SetProjectError(ex229);
						Exception ex230 = ex229;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex230.Message), (MsgBoxStyle)16, (object)null);
						val137.Close();
						((Component)(object)val137).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				if (Operators.ConditionalCompareObjectEqual(obj18, (object)"553", false))
				{
					string text107 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCT WHERE TELEFONO = '", numero), (object)"'"));
					try
					{
						val137.Open();
						MySqlCommand val141 = new MySqlCommand(text107, val137);
						val141.CommandType = CommandType.Text;
						abo = "";
						dr1 = val141.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val141).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val137.Close();
						((Component)(object)val137).Dispose();
						if (Operators.CompareString(abo, "", false) != 0)
						{
							abonado = abo;
						}
						break;
					}
					catch (Exception ex231)
					{
						ProjectData.SetProjectError(ex231);
						Exception ex232 = ex231;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex232.Message), (MsgBoxStyle)16, (object)null);
						val137.Close();
						((Component)(object)val137).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				if (Operators.ConditionalCompareObjectEqual(obj18, (object)"554", false))
				{
					string text108 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCC WHERE TELEFONO = '", numero), (object)"'"));
					try
					{
						val137.Open();
						MySqlCommand val142 = new MySqlCommand(text108, val137);
						val142.CommandType = CommandType.Text;
						abo = "";
						dr1 = val142.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val142).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val137.Close();
						((Component)(object)val137).Dispose();
						if (Operators.CompareString(abo, "", false) != 0)
						{
							abonado = abo;
						}
						break;
					}
					catch (Exception ex233)
					{
						ProjectData.SetProjectError(ex233);
						Exception ex234 = ex233;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex234.Message), (MsgBoxStyle)16, (object)null);
						val137.Close();
						((Component)(object)val137).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				if (Operators.ConditionalCompareObjectEqual(obj18, (object)"555", false))
				{
					object obj19 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 4 }, (string[])null, (Type[])null, (bool[])null);
					string text109;
					if (Operators.ConditionalCompareObjectEqual(obj19, (object)"5550", false))
					{
						text109 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCCC WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val137.Open();
							MySqlCommand val143 = new MySqlCommand(text109, val137);
							val143.CommandType = CommandType.Text;
							abo = "";
							dr1 = val143.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val143).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val137.Close();
							((Component)(object)val137).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex235)
						{
							ProjectData.SetProjectError(ex235);
							Exception ex236 = ex235;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex236.Message), (MsgBoxStyle)16, (object)null);
							val137.Close();
							((Component)(object)val137).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (Operators.ConditionalCompareObjectEqual(obj19, (object)"5551", false))
					{
						text109 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCCU WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val137.Open();
							MySqlCommand val144 = new MySqlCommand(text109, val137);
							val144.CommandType = CommandType.Text;
							abo = "";
							dr1 = val144.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val144).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val137.Close();
							((Component)(object)val137).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex237)
						{
							ProjectData.SetProjectError(ex237);
							Exception ex238 = ex237;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex238.Message), (MsgBoxStyle)16, (object)null);
							val137.Close();
							((Component)(object)val137).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (Operators.ConditionalCompareObjectEqual(obj19, (object)"5552", false))
					{
						text109 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCCD WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val137.Open();
							MySqlCommand val145 = new MySqlCommand(text109, val137);
							val145.CommandType = CommandType.Text;
							abo = "";
							dr1 = val145.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val145).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val137.Close();
							((Component)(object)val137).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex239)
						{
							ProjectData.SetProjectError(ex239);
							Exception ex240 = ex239;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex240.Message), (MsgBoxStyle)16, (object)null);
							val137.Close();
							((Component)(object)val137).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (Operators.ConditionalCompareObjectEqual(obj19, (object)"5553", false))
					{
						text109 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCCT WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val137.Open();
							MySqlCommand val146 = new MySqlCommand(text109, val137);
							val146.CommandType = CommandType.Text;
							abo = "";
							dr1 = val146.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val146).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val137.Close();
							((Component)(object)val137).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex241)
						{
							ProjectData.SetProjectError(ex241);
							Exception ex242 = ex241;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex242.Message), (MsgBoxStyle)16, (object)null);
							val137.Close();
							((Component)(object)val137).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (Operators.ConditionalCompareObjectEqual(obj19, (object)"5554", false))
					{
						text109 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCCA WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val137.Open();
							MySqlCommand val147 = new MySqlCommand(text109, val137);
							val147.CommandType = CommandType.Text;
							abo = "";
							dr1 = val147.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val147).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val137.Close();
							((Component)(object)val137).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex243)
						{
							ProjectData.SetProjectError(ex243);
							Exception ex244 = ex243;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex244.Message), (MsgBoxStyle)16, (object)null);
							val137.Close();
							((Component)(object)val137).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (Operators.ConditionalCompareObjectEqual(obj19, (object)"5555", false))
					{
						text109 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCCO WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val137.Open();
							MySqlCommand val148 = new MySqlCommand(text109, val137);
							val148.CommandType = CommandType.Text;
							abo = "";
							dr1 = val148.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val148).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val137.Close();
							((Component)(object)val137).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex245)
						{
							ProjectData.SetProjectError(ex245);
							Exception ex246 = ex245;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex246.Message), (MsgBoxStyle)16, (object)null);
							val137.Close();
							((Component)(object)val137).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (Operators.ConditionalCompareObjectEqual(obj19, (object)"5556", false))
					{
						text109 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCCS WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val137.Open();
							MySqlCommand val149 = new MySqlCommand(text109, val137);
							val149.CommandType = CommandType.Text;
							abo = "";
							dr1 = val149.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val149).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val137.Close();
							((Component)(object)val137).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex247)
						{
							ProjectData.SetProjectError(ex247);
							Exception ex248 = ex247;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex248.Message), (MsgBoxStyle)16, (object)null);
							val137.Close();
							((Component)(object)val137).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (Operators.ConditionalCompareObjectEqual(obj19, (object)"5557", false))
					{
						text109 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCCI WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val137.Open();
							MySqlCommand val150 = new MySqlCommand(text109, val137);
							val150.CommandType = CommandType.Text;
							abo = "";
							dr1 = val150.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val150).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val137.Close();
							((Component)(object)val137).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex249)
						{
							ProjectData.SetProjectError(ex249);
							Exception ex250 = ex249;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex250.Message), (MsgBoxStyle)16, (object)null);
							val137.Close();
							((Component)(object)val137).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (Operators.ConditionalCompareObjectEqual(obj19, (object)"5558", false))
					{
						text109 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCCH WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val137.Open();
							MySqlCommand val151 = new MySqlCommand(text109, val137);
							val151.CommandType = CommandType.Text;
							abo = "";
							dr1 = val151.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val151).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val137.Close();
							((Component)(object)val137).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex251)
						{
							ProjectData.SetProjectError(ex251);
							Exception ex252 = ex251;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex252.Message), (MsgBoxStyle)16, (object)null);
							val137.Close();
							((Component)(object)val137).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (!Operators.ConditionalCompareObjectEqual(obj19, (object)"5559", false))
					{
						break;
					}
					text109 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCCN WHERE TELEFONO = '", numero), (object)"'"));
					try
					{
						val137.Open();
						MySqlCommand val152 = new MySqlCommand(text109, val137);
						val152.CommandType = CommandType.Text;
						abo = "";
						dr1 = val152.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val152).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val137.Close();
						((Component)(object)val137).Dispose();
						if (Operators.CompareString(abo, "", false) != 0)
						{
							abonado = abo;
						}
						break;
					}
					catch (Exception ex253)
					{
						ProjectData.SetProjectError(ex253);
						Exception ex254 = ex253;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex254.Message), (MsgBoxStyle)16, (object)null);
						val137.Close();
						((Component)(object)val137).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				if (Operators.ConditionalCompareObjectEqual(obj18, (object)"556", false))
				{
					string text110 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCS WHERE TELEFONO = '", numero), (object)"'"));
					try
					{
						val137.Open();
						MySqlCommand val153 = new MySqlCommand(text110, val137);
						val153.CommandType = CommandType.Text;
						abo = "";
						dr1 = val153.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val153).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val137.Close();
						((Component)(object)val137).Dispose();
						if (Operators.CompareString(abo, "", false) != 0)
						{
							abonado = abo;
						}
						break;
					}
					catch (Exception ex255)
					{
						ProjectData.SetProjectError(ex255);
						Exception ex256 = ex255;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex256.Message), (MsgBoxStyle)16, (object)null);
						val137.Close();
						((Component)(object)val137).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				if (Operators.ConditionalCompareObjectEqual(obj18, (object)"558", false))
				{
					string text111 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCH WHERE TELEFONO = '", numero), (object)"'"));
					try
					{
						val137.Open();
						MySqlCommand val154 = new MySqlCommand(text111, val137);
						val154.CommandType = CommandType.Text;
						abo = "";
						dr1 = val154.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val154).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val137.Close();
						((Component)(object)val137).Dispose();
						if (Operators.CompareString(abo, "", false) != 0)
						{
							abonado = abo;
						}
						break;
					}
					catch (Exception ex257)
					{
						ProjectData.SetProjectError(ex257);
						Exception ex258 = ex257;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex258.Message), (MsgBoxStyle)16, (object)null);
						val137.Close();
						((Component)(object)val137).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				if (!Operators.ConditionalCompareObjectEqual(obj18, (object)"559", false))
				{
					break;
				}
				string text112 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CCN WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val137.Open();
					MySqlCommand val155 = new MySqlCommand(text112, val137);
					val155.CommandType = CommandType.Text;
					abo = "";
					dr1 = val155.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val155).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val137.Close();
					((Component)(object)val137).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex259)
				{
					ProjectData.SetProjectError(ex259);
					Exception ex260 = ex259;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex260.Message), (MsgBoxStyle)16, (object)null);
					val137.Close();
					((Component)(object)val137).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj17, (object)"58", false))
			{
				string text113 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CH WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val137.Open();
					MySqlCommand val156 = new MySqlCommand(text113, val137);
					val156.CommandType = CommandType.Text;
					abo = "";
					dr1 = val156.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val156).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val137.Close();
					((Component)(object)val137).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex261)
				{
					ProjectData.SetProjectError(ex261);
					Exception ex262 = ex261;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex262.Message), (MsgBoxStyle)16, (object)null);
					val137.Close();
					((Component)(object)val137).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj17, (object)"59", false))
			{
				string text114 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CN WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val137.Open();
					MySqlCommand val157 = new MySqlCommand(text114, val137);
					val157.CommandType = CommandType.Text;
					abo = "";
					dr1 = val157.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val157).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val137.Close();
					((Component)(object)val137).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex263)
				{
					ProjectData.SetProjectError(ex263);
					Exception ex264 = ex263;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex264.Message), (MsgBoxStyle)16, (object)null);
					val137.Close();
					((Component)(object)val137).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj17, (object)"71", false))
			{
				string text115 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SU WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val137.Open();
					MySqlCommand val158 = new MySqlCommand(text115, val137);
					val158.CommandType = CommandType.Text;
					abo = "";
					dr1 = val158.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val158).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val137.Close();
					((Component)(object)val137).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex265)
				{
					ProjectData.SetProjectError(ex265);
					Exception ex266 = ex265;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex266.Message), (MsgBoxStyle)16, (object)null);
					val137.Close();
					((Component)(object)val137).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj17, (object)"72", false))
			{
				string text116 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SD WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val137.Open();
					MySqlCommand val159 = new MySqlCommand(text116, val137);
					val159.CommandType = CommandType.Text;
					abo = "";
					dr1 = val159.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val159).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val137.Close();
					((Component)(object)val137).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex267)
				{
					ProjectData.SetProjectError(ex267);
					Exception ex268 = ex267;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex268.Message), (MsgBoxStyle)16, (object)null);
					val137.Close();
					((Component)(object)val137).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj17, (object)"74", false))
			{
				string text117 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val137.Open();
					MySqlCommand val160 = new MySqlCommand(text117, val137);
					val160.CommandType = CommandType.Text;
					abo = "";
					dr1 = val160.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val160).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val137.Close();
					((Component)(object)val137).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex269)
				{
					ProjectData.SetProjectError(ex269);
					Exception ex270 = ex269;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex270.Message), (MsgBoxStyle)16, (object)null);
					val137.Close();
					((Component)(object)val137).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj17, (object)"75", false))
			{
				string text118 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SI WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val137.Open();
					MySqlCommand val161 = new MySqlCommand(text118, val137);
					val161.CommandType = CommandType.Text;
					abo = "";
					dr1 = val161.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val161).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val137.Close();
					((Component)(object)val137).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex271)
				{
					ProjectData.SetProjectError(ex271);
					Exception ex272 = ex271;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex272.Message), (MsgBoxStyle)16, (object)null);
					val137.Close();
					((Component)(object)val137).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj17, (object)"76", false))
			{
				break;
			}
			string text119 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SS WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val137.Open();
				MySqlCommand val162 = new MySqlCommand(text119, val137);
				val162.CommandType = CommandType.Text;
				abo = "";
				dr1 = val162.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val162).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val137.Close();
				((Component)(object)val137).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex273)
			{
				ProjectData.SetProjectError(ex273);
				Exception ex274 = ex273;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex274.Message), (MsgBoxStyle)16, (object)null);
				val137.Close();
				((Component)(object)val137).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "DGO":
		{
			MySqlConnection val88 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=DGO;User Id=root;Password=anubis")));
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM DGO WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val88.Open();
				MySqlCommand val89 = new MySqlCommand(text, val88);
				val89.CommandType = CommandType.Text;
				abo = "";
				dr1 = val89.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val89).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val88.Close();
				((Component)(object)val88).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex139)
			{
				ProjectData.SetProjectError(ex139);
				Exception ex140 = ex139;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex140.Message), (MsgBoxStyle)16, (object)null);
				val88.Close();
				((Component)(object)val88).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "GRO":
		{
			MySqlConnection val63 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=GRO;User Id=root;Password=anubis")));
			object obj9 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj9, (object)"72", false))
			{
				string text45 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SD WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val63.Open();
					MySqlCommand val64 = new MySqlCommand(text45, val63);
					val64.CommandType = CommandType.Text;
					abo = "";
					dr1 = val64.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val64).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val63.Close();
					((Component)(object)val63).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex99)
				{
					ProjectData.SetProjectError(ex99);
					Exception ex100 = ex99;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex100.Message), (MsgBoxStyle)16, (object)null);
					val63.Close();
					((Component)(object)val63).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj9, (object)"73", false))
			{
				string text46 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM ST WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val63.Open();
					MySqlCommand val65 = new MySqlCommand(text46, val63);
					val65.CommandType = CommandType.Text;
					abo = "";
					dr1 = val65.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val65).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val63.Close();
					((Component)(object)val63).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex101)
				{
					ProjectData.SetProjectError(ex101);
					Exception ex102 = ex101;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex102.Message), (MsgBoxStyle)16, (object)null);
					val63.Close();
					((Component)(object)val63).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj9, (object)"74", false))
			{
				string text47 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val63.Open();
					MySqlCommand val66 = new MySqlCommand(text47, val63);
					val66.CommandType = CommandType.Text;
					abo = "";
					dr1 = val66.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val66).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val63.Close();
					((Component)(object)val63).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex103)
				{
					ProjectData.SetProjectError(ex103);
					Exception ex104 = ex103;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex104.Message), (MsgBoxStyle)16, (object)null);
					val63.Close();
					((Component)(object)val63).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj9, (object)"75", false))
			{
				string text48 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SI WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val63.Open();
					MySqlCommand val67 = new MySqlCommand(text48, val63);
					val67.CommandType = CommandType.Text;
					abo = "";
					dr1 = val67.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val67).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val63.Close();
					((Component)(object)val63).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex105)
				{
					ProjectData.SetProjectError(ex105);
					Exception ex106 = ex105;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex106.Message), (MsgBoxStyle)16, (object)null);
					val63.Close();
					((Component)(object)val63).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj9, (object)"76", false))
			{
				string text49 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val63.Open();
					MySqlCommand val68 = new MySqlCommand(text49, val63);
					val68.CommandType = CommandType.Text;
					abo = "";
					dr1 = val68.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val68).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val63.Close();
					((Component)(object)val63).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex107)
				{
					ProjectData.SetProjectError(ex107);
					Exception ex108 = ex107;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex108.Message), (MsgBoxStyle)16, (object)null);
					val63.Close();
					((Component)(object)val63).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj9, (object)"78", false))
			{
				break;
			}
			string text50 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SO WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val63.Open();
				MySqlCommand val69 = new MySqlCommand(text50, val63);
				val69.CommandType = CommandType.Text;
				abo = "";
				dr1 = val69.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val69).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val63.Close();
				((Component)(object)val63).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex109)
			{
				ProjectData.SetProjectError(ex109);
				Exception ex110 = ex109;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex110.Message), (MsgBoxStyle)16, (object)null);
				val63.Close();
				((Component)(object)val63).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "GTO":
		{
			MySqlConnection val70 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=GTO;User Id=root;Password=anubis")));
			object obj10 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj10, (object)"35", false))
			{
				string text51 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val70.Open();
					MySqlCommand val71 = new MySqlCommand(text51, val70);
					val71.CommandType = CommandType.Text;
					abo = "";
					dr1 = val71.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val71).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val70.Close();
					((Component)(object)val70).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex111)
				{
					ProjectData.SetProjectError(ex111);
					Exception ex112 = ex111;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex112.Message), (MsgBoxStyle)16, (object)null);
					val70.Close();
					((Component)(object)val70).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj10, (object)"41", false))
			{
				string text52 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CU WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val70.Open();
					MySqlCommand val72 = new MySqlCommand(text52, val70);
					val72.CommandType = CommandType.Text;
					abo = "";
					dr1 = val72.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val72).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val70.Close();
					((Component)(object)val70).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex113)
				{
					ProjectData.SetProjectError(ex113);
					Exception ex114 = ex113;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex114.Message), (MsgBoxStyle)16, (object)null);
					val70.Close();
					((Component)(object)val70).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj10, (object)"42", false))
			{
				string text53 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CD WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val70.Open();
					MySqlCommand val73 = new MySqlCommand(text53, val70);
					val73.CommandType = CommandType.Text;
					abo = "";
					dr1 = val73.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val73).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val70.Close();
					((Component)(object)val70).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex115)
				{
					ProjectData.SetProjectError(ex115);
					Exception ex116 = ex115;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex116.Message), (MsgBoxStyle)16, (object)null);
					val70.Close();
					((Component)(object)val70).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj10, (object)"43", false))
			{
				string text54 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CT WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val70.Open();
					MySqlCommand val74 = new MySqlCommand(text54, val70);
					val74.CommandType = CommandType.Text;
					abo = "";
					dr1 = val74.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val74).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val70.Close();
					((Component)(object)val70).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex117)
				{
					ProjectData.SetProjectError(ex117);
					Exception ex118 = ex117;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex118.Message), (MsgBoxStyle)16, (object)null);
					val70.Close();
					((Component)(object)val70).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj10, (object)"44", false))
			{
				string text55 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val70.Open();
					MySqlCommand val75 = new MySqlCommand(text55, val70);
					val75.CommandType = CommandType.Text;
					abo = "";
					dr1 = val75.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val75).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val70.Close();
					((Component)(object)val70).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex119)
				{
					ProjectData.SetProjectError(ex119);
					Exception ex120 = ex119;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex120.Message), (MsgBoxStyle)16, (object)null);
					val70.Close();
					((Component)(object)val70).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj10, (object)"45", false))
			{
				string text56 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CI WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val70.Open();
					MySqlCommand val76 = new MySqlCommand(text56, val70);
					val76.CommandType = CommandType.Text;
					abo = "";
					dr1 = val76.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val76).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val70.Close();
					((Component)(object)val70).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex121)
				{
					ProjectData.SetProjectError(ex121);
					Exception ex122 = ex121;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex122.Message), (MsgBoxStyle)16, (object)null);
					val70.Close();
					((Component)(object)val70).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj10, (object)"46", false))
			{
				string text57 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val70.Open();
					MySqlCommand val77 = new MySqlCommand(text57, val70);
					val77.CommandType = CommandType.Text;
					abo = "";
					dr1 = val77.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val77).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val70.Close();
					((Component)(object)val70).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex123)
				{
					ProjectData.SetProjectError(ex123);
					Exception ex124 = ex123;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex124.Message), (MsgBoxStyle)16, (object)null);
					val70.Close();
					((Component)(object)val70).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj10, (object)"47", false))
			{
				break;
			}
			string text58 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CE WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val70.Open();
				MySqlCommand val78 = new MySqlCommand(text58, val70);
				val78.CommandType = CommandType.Text;
				abo = "";
				dr1 = val78.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val78).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val70.Close();
				((Component)(object)val70).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex125)
			{
				ProjectData.SetProjectError(ex125);
				Exception ex126 = ex125;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex126.Message), (MsgBoxStyle)16, (object)null);
				val70.Close();
				((Component)(object)val70).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "HGO":
		{
			MySqlConnection val18 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=HGO;User Id=root;Password=anubis")));
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM HGO WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val18.Open();
				MySqlCommand val19 = new MySqlCommand(text, val18);
				val19.CommandType = CommandType.Text;
				abo = "";
				dr1 = val19.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val19).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val18.Close();
				((Component)(object)val18).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex29)
			{
				ProjectData.SetProjectError(ex29);
				Exception ex30 = ex29;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex30.Message), (MsgBoxStyle)16, (object)null);
				val18.Close();
				((Component)(object)val18).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "JAL":
		{
			MySqlConnection val97 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=JAL;User Id=root;Password=anubis")));
			object obj13 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj13, (object)"31", false))
			{
				string text67 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TU WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val97.Open();
					MySqlCommand val98 = new MySqlCommand(text67, val97);
					val98.CommandType = CommandType.Text;
					abo = "";
					dr1 = val98.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val98).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val97.Close();
					((Component)(object)val97).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex151)
				{
					ProjectData.SetProjectError(ex151);
					Exception ex152 = ex151;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex152.Message), (MsgBoxStyle)16, (object)null);
					val97.Close();
					((Component)(object)val97).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj13, (object)"32", false))
			{
				string text68 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TD WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val97.Open();
					MySqlCommand val99 = new MySqlCommand(text68, val97);
					val99.CommandType = CommandType.Text;
					abo = "";
					dr1 = val99.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val99).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val97.Close();
					((Component)(object)val97).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex153)
				{
					ProjectData.SetProjectError(ex153);
					Exception ex154 = ex153;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex154.Message), (MsgBoxStyle)16, (object)null);
					val97.Close();
					((Component)(object)val97).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj13, (object)"33", false))
			{
				object obj14 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 3 }, (string[])null, (Type[])null, (bool[])null);
				if (Operators.ConditionalCompareObjectEqual(obj14, (object)"331", false))
				{
					string text69 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TTU WHERE TELEFONO = '", numero), (object)"'"));
					try
					{
						val97.Open();
						MySqlCommand val100 = new MySqlCommand(text69, val97);
						val100.CommandType = CommandType.Text;
						abo = "";
						dr1 = val100.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val100).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val97.Close();
						((Component)(object)val97).Dispose();
						if (Operators.CompareString(abo, "", false) != 0)
						{
							abonado = abo;
						}
						break;
					}
					catch (Exception ex155)
					{
						ProjectData.SetProjectError(ex155);
						Exception ex156 = ex155;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex156.Message), (MsgBoxStyle)16, (object)null);
						val97.Close();
						((Component)(object)val97).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				if (Operators.ConditionalCompareObjectEqual(obj14, (object)"333", false))
				{
					object obj15 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 4 }, (string[])null, (Type[])null, (bool[])null);
					if (Operators.ConditionalCompareObjectEqual(obj15, (object)"3331", false))
					{
						string text70 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TTTU WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val97.Open();
							MySqlCommand val101 = new MySqlCommand(text70, val97);
							val101.CommandType = CommandType.Text;
							abo = "";
							dr1 = val101.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val101).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val97.Close();
							((Component)(object)val97).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex157)
						{
							ProjectData.SetProjectError(ex157);
							Exception ex158 = ex157;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex158.Message), (MsgBoxStyle)16, (object)null);
							val97.Close();
							((Component)(object)val97).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (Operators.ConditionalCompareObjectEqual(obj15, (object)"3332", false))
					{
						string text71 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TTTD WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val97.Open();
							MySqlCommand val102 = new MySqlCommand(text71, val97);
							val102.CommandType = CommandType.Text;
							abo = "";
							dr1 = val102.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val102).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val97.Close();
							((Component)(object)val97).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex159)
						{
							ProjectData.SetProjectError(ex159);
							Exception ex160 = ex159;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex160.Message), (MsgBoxStyle)16, (object)null);
							val97.Close();
							((Component)(object)val97).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (Operators.ConditionalCompareObjectEqual(obj15, (object)"3333", false))
					{
						string text72 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TTTT WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val97.Open();
							MySqlCommand val103 = new MySqlCommand(text72, val97);
							val103.CommandType = CommandType.Text;
							abo = "";
							dr1 = val103.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val103).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val97.Close();
							((Component)(object)val97).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex161)
						{
							ProjectData.SetProjectError(ex161);
							Exception ex162 = ex161;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex162.Message), (MsgBoxStyle)16, (object)null);
							val97.Close();
							((Component)(object)val97).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (Operators.ConditionalCompareObjectEqual(obj15, (object)"3334", false))
					{
						string text73 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TTTC WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val97.Open();
							MySqlCommand val104 = new MySqlCommand(text73, val97);
							val104.CommandType = CommandType.Text;
							abo = "";
							dr1 = val104.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val104).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val97.Close();
							((Component)(object)val97).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex163)
						{
							ProjectData.SetProjectError(ex163);
							Exception ex164 = ex163;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex164.Message), (MsgBoxStyle)16, (object)null);
							val97.Close();
							((Component)(object)val97).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (Operators.ConditionalCompareObjectEqual(obj15, (object)"3336", false))
					{
						string text74 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TTTS WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val97.Open();
							MySqlCommand val105 = new MySqlCommand(text74, val97);
							val105.CommandType = CommandType.Text;
							abo = "";
							dr1 = val105.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val105).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val97.Close();
							((Component)(object)val97).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex165)
						{
							ProjectData.SetProjectError(ex165);
							Exception ex166 = ex165;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex166.Message), (MsgBoxStyle)16, (object)null);
							val97.Close();
							((Component)(object)val97).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (Operators.ConditionalCompareObjectEqual(obj15, (object)"3337", false))
					{
						string text75 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TTTI WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val97.Open();
							MySqlCommand val106 = new MySqlCommand(text75, val97);
							val106.CommandType = CommandType.Text;
							abo = "";
							dr1 = val106.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val106).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val97.Close();
							((Component)(object)val97).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex167)
						{
							ProjectData.SetProjectError(ex167);
							Exception ex168 = ex167;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex168.Message), (MsgBoxStyle)16, (object)null);
							val97.Close();
							((Component)(object)val97).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (Operators.ConditionalCompareObjectEqual(obj15, (object)"3338", false))
					{
						string text76 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TTTO WHERE TELEFONO = '", numero), (object)"'"));
						try
						{
							val97.Open();
							MySqlCommand val107 = new MySqlCommand(text76, val97);
							val107.CommandType = CommandType.Text;
							abo = "";
							dr1 = val107.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val107).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val97.Close();
							((Component)(object)val97).Dispose();
							if (Operators.CompareString(abo, "", false) != 0)
							{
								abonado = abo;
							}
							break;
						}
						catch (Exception ex169)
						{
							ProjectData.SetProjectError(ex169);
							Exception ex170 = ex169;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex170.Message), (MsgBoxStyle)16, (object)null);
							val97.Close();
							((Component)(object)val97).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					if (!Operators.ConditionalCompareObjectEqual(obj15, (object)"3339", false))
					{
						break;
					}
					string text77 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TTTN WHERE TELEFONO = '", numero), (object)"'"));
					try
					{
						val97.Open();
						MySqlCommand val108 = new MySqlCommand(text77, val97);
						val108.CommandType = CommandType.Text;
						abo = "";
						dr1 = val108.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val108).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val97.Close();
						((Component)(object)val97).Dispose();
						if (Operators.CompareString(abo, "", false) != 0)
						{
							abonado = abo;
						}
						break;
					}
					catch (Exception ex171)
					{
						ProjectData.SetProjectError(ex171);
						Exception ex172 = ex171;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex172.Message), (MsgBoxStyle)16, (object)null);
						val97.Close();
						((Component)(object)val97).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				if (!Operators.ConditionalCompareObjectEqual(obj14, (object)"339", false))
				{
					break;
				}
				string text78 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TTN WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val97.Open();
					MySqlCommand val109 = new MySqlCommand(text78, val97);
					val109.CommandType = CommandType.Text;
					abo = "";
					dr1 = val109.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val109).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val97.Close();
					((Component)(object)val97).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex173)
				{
					ProjectData.SetProjectError(ex173);
					Exception ex174 = ex173;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex174.Message), (MsgBoxStyle)16, (object)null);
					val97.Close();
					((Component)(object)val97).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj13, (object)"34", false))
			{
				string text79 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val97.Open();
					MySqlCommand val110 = new MySqlCommand(text79, val97);
					val110.CommandType = CommandType.Text;
					abo = "";
					dr1 = val110.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val110).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val97.Close();
					((Component)(object)val97).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex175)
				{
					ProjectData.SetProjectError(ex175);
					Exception ex176 = ex175;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex176.Message), (MsgBoxStyle)16, (object)null);
					val97.Close();
					((Component)(object)val97).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj13, (object)"35", false))
			{
				string text80 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TI WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val97.Open();
					MySqlCommand val111 = new MySqlCommand(text80, val97);
					val111.CommandType = CommandType.Text;
					abo = "";
					dr1 = val111.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val111).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val97.Close();
					((Component)(object)val97).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex177)
				{
					ProjectData.SetProjectError(ex177);
					Exception ex178 = ex177;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex178.Message), (MsgBoxStyle)16, (object)null);
					val97.Close();
					((Component)(object)val97).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj13, (object)"37", false))
			{
				string text81 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val97.Open();
					MySqlCommand val112 = new MySqlCommand(text81, val97);
					val112.CommandType = CommandType.Text;
					abo = "";
					dr1 = val112.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val112).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val97.Close();
					((Component)(object)val97).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex179)
				{
					ProjectData.SetProjectError(ex179);
					Exception ex180 = ex179;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex180.Message), (MsgBoxStyle)16, (object)null);
					val97.Close();
					((Component)(object)val97).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj13, (object)"38", false))
			{
				string text82 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TH WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val97.Open();
					MySqlCommand val113 = new MySqlCommand(text82, val97);
					val113.CommandType = CommandType.Text;
					abo = "";
					dr1 = val113.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val113).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val97.Close();
					((Component)(object)val97).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex181)
				{
					ProjectData.SetProjectError(ex181);
					Exception ex182 = ex181;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex182.Message), (MsgBoxStyle)16, (object)null);
					val97.Close();
					((Component)(object)val97).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj13, (object)"39", false))
			{
				string text83 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TN WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val97.Open();
					MySqlCommand val114 = new MySqlCommand(text83, val97);
					val114.CommandType = CommandType.Text;
					abo = "";
					dr1 = val114.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val114).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val97.Close();
					((Component)(object)val97).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex183)
				{
					ProjectData.SetProjectError(ex183);
					Exception ex184 = ex183;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex184.Message), (MsgBoxStyle)16, (object)null);
					val97.Close();
					((Component)(object)val97).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj13, (object)"42", false))
			{
				string text84 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CD WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val97.Open();
					MySqlCommand val115 = new MySqlCommand(text84, val97);
					val115.CommandType = CommandType.Text;
					abo = "";
					dr1 = val115.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val115).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val97.Close();
					((Component)(object)val97).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex185)
				{
					ProjectData.SetProjectError(ex185);
					Exception ex186 = ex185;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex186.Message), (MsgBoxStyle)16, (object)null);
					val97.Close();
					((Component)(object)val97).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj13, (object)"43", false))
			{
				string text85 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CT WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val97.Open();
					MySqlCommand val116 = new MySqlCommand(text85, val97);
					val116.CommandType = CommandType.Text;
					abo = "";
					dr1 = val116.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val116).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val97.Close();
					((Component)(object)val97).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex187)
				{
					ProjectData.SetProjectError(ex187);
					Exception ex188 = ex187;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex188.Message), (MsgBoxStyle)16, (object)null);
					val97.Close();
					((Component)(object)val97).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj13, (object)"45", false))
			{
				string text86 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CI WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val97.Open();
					MySqlCommand val117 = new MySqlCommand(text86, val97);
					val117.CommandType = CommandType.Text;
					abo = "";
					dr1 = val117.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val117).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val97.Close();
					((Component)(object)val97).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex189)
				{
					ProjectData.SetProjectError(ex189);
					Exception ex190 = ex189;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex190.Message), (MsgBoxStyle)16, (object)null);
					val97.Close();
					((Component)(object)val97).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj13, (object)"47", false))
			{
				string text87 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val97.Open();
					MySqlCommand val118 = new MySqlCommand(text87, val97);
					val118.CommandType = CommandType.Text;
					abo = "";
					dr1 = val118.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val118).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val97.Close();
					((Component)(object)val97).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex191)
				{
					ProjectData.SetProjectError(ex191);
					Exception ex192 = ex191;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex192.Message), (MsgBoxStyle)16, (object)null);
					val97.Close();
					((Component)(object)val97).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj13, (object)"49", false))
			{
				break;
			}
			string text88 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CN WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val97.Open();
				MySqlCommand val119 = new MySqlCommand(text88, val97);
				val119.CommandType = CommandType.Text;
				abo = "";
				dr1 = val119.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val119).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val97.Close();
				((Component)(object)val97).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex193)
			{
				ProjectData.SetProjectError(ex193);
				Exception ex194 = ex193;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex194.Message), (MsgBoxStyle)16, (object)null);
				val97.Close();
				((Component)(object)val97).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "MICH":
		{
			MySqlConnection val120 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=MICH;User Id=root;Password=anubis")));
			object obj16 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj16, (object)"31", false))
			{
				string text89 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TU WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val120.Open();
					MySqlCommand val121 = new MySqlCommand(text89, val120);
					val121.CommandType = CommandType.Text;
					abo = "";
					dr1 = val121.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val121).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val120.Close();
					((Component)(object)val120).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex195)
				{
					ProjectData.SetProjectError(ex195);
					Exception ex196 = ex195;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex196.Message), (MsgBoxStyle)16, (object)null);
					val120.Close();
					((Component)(object)val120).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj16, (object)"32", false))
			{
				string text90 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TD WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val120.Open();
					MySqlCommand val122 = new MySqlCommand(text90, val120);
					val122.CommandType = CommandType.Text;
					abo = "";
					dr1 = val122.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val122).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val120.Close();
					((Component)(object)val120).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex197)
				{
					ProjectData.SetProjectError(ex197);
					Exception ex198 = ex197;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex198.Message), (MsgBoxStyle)16, (object)null);
					val120.Close();
					((Component)(object)val120).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj16, (object)"35", false))
			{
				string text91 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val120.Open();
					MySqlCommand val123 = new MySqlCommand(text91, val120);
					val123.CommandType = CommandType.Text;
					abo = "";
					dr1 = val123.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val123).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val120.Close();
					((Component)(object)val120).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex199)
				{
					ProjectData.SetProjectError(ex199);
					Exception ex200 = ex199;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex200.Message), (MsgBoxStyle)16, (object)null);
					val120.Close();
					((Component)(object)val120).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj16, (object)"38", false))
			{
				string text92 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TH WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val120.Open();
					MySqlCommand val124 = new MySqlCommand(text92, val120);
					val124.CommandType = CommandType.Text;
					abo = "";
					dr1 = val124.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val124).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val120.Close();
					((Component)(object)val120).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex201)
				{
					ProjectData.SetProjectError(ex201);
					Exception ex202 = ex201;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex202.Message), (MsgBoxStyle)16, (object)null);
					val120.Close();
					((Component)(object)val120).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj16, (object)"39", false))
			{
				string text93 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TN WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val120.Open();
					MySqlCommand val125 = new MySqlCommand(text93, val120);
					val125.CommandType = CommandType.Text;
					abo = "";
					dr1 = val125.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val125).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val120.Close();
					((Component)(object)val120).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex203)
				{
					ProjectData.SetProjectError(ex203);
					Exception ex204 = ex203;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex204.Message), (MsgBoxStyle)16, (object)null);
					val120.Close();
					((Component)(object)val120).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj16, (object)"42", false))
			{
				string text94 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CD WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val120.Open();
					MySqlCommand val126 = new MySqlCommand(text94, val120);
					val126.CommandType = CommandType.Text;
					abo = "";
					dr1 = val126.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val126).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val120.Close();
					((Component)(object)val120).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex205)
				{
					ProjectData.SetProjectError(ex205);
					Exception ex206 = ex205;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex206.Message), (MsgBoxStyle)16, (object)null);
					val120.Close();
					((Component)(object)val120).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj16, (object)"43", false))
			{
				string text95 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CT WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val120.Open();
					MySqlCommand val127 = new MySqlCommand(text95, val120);
					val127.CommandType = CommandType.Text;
					abo = "";
					dr1 = val127.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val127).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val120.Close();
					((Component)(object)val120).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex207)
				{
					ProjectData.SetProjectError(ex207);
					Exception ex208 = ex207;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex208.Message), (MsgBoxStyle)16, (object)null);
					val120.Close();
					((Component)(object)val120).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj16, (object)"44", false))
			{
				string text96 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val120.Open();
					MySqlCommand val128 = new MySqlCommand(text96, val120);
					val128.CommandType = CommandType.Text;
					abo = "";
					dr1 = val128.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val128).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val120.Close();
					((Component)(object)val120).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex209)
				{
					ProjectData.SetProjectError(ex209);
					Exception ex210 = ex209;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex210.Message), (MsgBoxStyle)16, (object)null);
					val120.Close();
					((Component)(object)val120).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj16, (object)"45", false))
			{
				string text97 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CI WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val120.Open();
					MySqlCommand val129 = new MySqlCommand(text97, val120);
					val129.CommandType = CommandType.Text;
					abo = "";
					dr1 = val129.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val129).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val120.Close();
					((Component)(object)val120).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex211)
				{
					ProjectData.SetProjectError(ex211);
					Exception ex212 = ex211;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex212.Message), (MsgBoxStyle)16, (object)null);
					val120.Close();
					((Component)(object)val120).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj16, (object)"47", false))
			{
				string text98 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val120.Open();
					MySqlCommand val130 = new MySqlCommand(text98, val120);
					val130.CommandType = CommandType.Text;
					abo = "";
					dr1 = val130.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val130).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val120.Close();
					((Component)(object)val120).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex213)
				{
					ProjectData.SetProjectError(ex213);
					Exception ex214 = ex213;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex214.Message), (MsgBoxStyle)16, (object)null);
					val120.Close();
					((Component)(object)val120).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj16, (object)"71", false))
			{
				string text99 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SU WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val120.Open();
					MySqlCommand val131 = new MySqlCommand(text99, val120);
					val131.CommandType = CommandType.Text;
					abo = "";
					dr1 = val131.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val131).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val120.Close();
					((Component)(object)val120).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex215)
				{
					ProjectData.SetProjectError(ex215);
					Exception ex216 = ex215;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex216.Message), (MsgBoxStyle)16, (object)null);
					val120.Close();
					((Component)(object)val120).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj16, (object)"75", false))
			{
				string text100 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val120.Open();
					MySqlCommand val132 = new MySqlCommand(text100, val120);
					val132.CommandType = CommandType.Text;
					abo = "";
					dr1 = val132.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val132).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val120.Close();
					((Component)(object)val120).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex217)
				{
					ProjectData.SetProjectError(ex217);
					Exception ex218 = ex217;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex218.Message), (MsgBoxStyle)16, (object)null);
					val120.Close();
					((Component)(object)val120).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj16, (object)"76", false))
			{
				string text101 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val120.Open();
					MySqlCommand val133 = new MySqlCommand(text101, val120);
					val133.CommandType = CommandType.Text;
					abo = "";
					dr1 = val133.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val133).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val120.Close();
					((Component)(object)val120).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex219)
				{
					ProjectData.SetProjectError(ex219);
					Exception ex220 = ex219;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex220.Message), (MsgBoxStyle)16, (object)null);
					val120.Close();
					((Component)(object)val120).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj16, (object)"78", false))
			{
				break;
			}
			string text102 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SO WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val120.Open();
				MySqlCommand val134 = new MySqlCommand(text102, val120);
				val134.CommandType = CommandType.Text;
				abo = "";
				dr1 = val134.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val134).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val120.Close();
				((Component)(object)val120).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex221)
			{
				ProjectData.SetProjectError(ex221);
				Exception ex222 = ex221;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex222.Message), (MsgBoxStyle)16, (object)null);
				val120.Close();
				((Component)(object)val120).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "MOR":
		{
			MySqlConnection val51 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=MOR;User Id=root;Password=anubis")));
			object obj7 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj7, (object)"73", false))
			{
				string text37 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM ST WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val51.Open();
					MySqlCommand val52 = new MySqlCommand(text37, val51);
					val52.CommandType = CommandType.Text;
					abo = "";
					dr1 = val52.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val52).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val51.Close();
					((Component)(object)val51).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex81)
				{
					ProjectData.SetProjectError(ex81);
					Exception ex82 = ex81;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex82.Message), (MsgBoxStyle)16, (object)null);
					val51.Close();
					((Component)(object)val51).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj7, (object)"75", false))
			{
				string text38 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val51.Open();
					MySqlCommand val53 = new MySqlCommand(text38, val51);
					val53.CommandType = CommandType.Text;
					abo = "";
					dr1 = val53.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val53).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val51.Close();
					((Component)(object)val51).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex83)
				{
					ProjectData.SetProjectError(ex83);
					Exception ex84 = ex83;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex84.Message), (MsgBoxStyle)16, (object)null);
					val51.Close();
					((Component)(object)val51).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj7, (object)"76", false))
			{
				string text39 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val51.Open();
					MySqlCommand val54 = new MySqlCommand(text39, val51);
					val54.CommandType = CommandType.Text;
					abo = "";
					dr1 = val54.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val54).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val51.Close();
					((Component)(object)val51).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex85)
				{
					ProjectData.SetProjectError(ex85);
					Exception ex86 = ex85;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex86.Message), (MsgBoxStyle)16, (object)null);
					val51.Close();
					((Component)(object)val51).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj7, (object)"77", false))
			{
				break;
			}
			string text40 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SI WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val51.Open();
				MySqlCommand val55 = new MySqlCommand(text40, val51);
				val55.CommandType = CommandType.Text;
				abo = "";
				dr1 = val55.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val55).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val51.Close();
				((Component)(object)val51).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex87)
			{
				ProjectData.SetProjectError(ex87);
				Exception ex88 = ex87;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex88.Message), (MsgBoxStyle)16, (object)null);
				val51.Close();
				((Component)(object)val51).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "NAY":
		{
			MySqlConnection val135 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=NAY;User Id=root;Password=anubis")));
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM NAY WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val135.Open();
				MySqlCommand val136 = new MySqlCommand(text, val135);
				val136.CommandType = CommandType.Text;
				abo = "";
				dr1 = val136.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val136).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val135.Close();
				((Component)(object)val135).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex223)
			{
				ProjectData.SetProjectError(ex223);
				Exception ex224 = ex223;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex224.Message), (MsgBoxStyle)16, (object)null);
				val135.Close();
				((Component)(object)val135).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "NL":
		{
			MySqlConnection val7 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=NL;User Id=root;Password=anubis")));
			object obj2 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj2, (object)"48", false))
			{
				string text5 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CO WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val7.Open();
					MySqlCommand val8 = new MySqlCommand(text5, val7);
					val8.CommandType = CommandType.Text;
					abo = "";
					dr1 = val8.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val8).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val7.Close();
					((Component)(object)val7).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex9)
				{
					ProjectData.SetProjectError(ex9);
					Exception ex10 = ex9;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex10.Message), (MsgBoxStyle)16, (object)null);
					val7.Close();
					((Component)(object)val7).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj2, (object)"81", false))
			{
				object obj3 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 3 }, (string[])null, (Type[])null, (bool[])null);
				if (Operators.ConditionalCompareObjectEqual(obj3, (object)"811", false))
				{
					string text6 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OUU WHERE TELEFONO = '", numero), (object)"'"));
					try
					{
						val7.Open();
						MySqlCommand val9 = new MySqlCommand(text6, val7);
						val9.CommandType = CommandType.Text;
						abo = "";
						dr1 = val9.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val9).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val7.Close();
						((Component)(object)val7).Dispose();
						if (Operators.CompareString(abo, "", false) != 0)
						{
							abonado = abo;
						}
						break;
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex12.Message), (MsgBoxStyle)16, (object)null);
						val7.Close();
						((Component)(object)val7).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				if (Operators.ConditionalCompareObjectEqual(obj3, (object)"812", false))
				{
					string text7 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OUD WHERE TELEFONO = '", numero), (object)"'"));
					try
					{
						val7.Open();
						MySqlCommand val10 = new MySqlCommand(text7, val7);
						val10.CommandType = CommandType.Text;
						abo = "";
						dr1 = val10.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val10).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val7.Close();
						((Component)(object)val7).Dispose();
						if (Operators.CompareString(abo, "", false) != 0)
						{
							abonado = abo;
						}
						break;
					}
					catch (Exception ex13)
					{
						ProjectData.SetProjectError(ex13);
						Exception ex14 = ex13;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex14.Message), (MsgBoxStyle)16, (object)null);
						val7.Close();
						((Component)(object)val7).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				if (Operators.ConditionalCompareObjectEqual(obj3, (object)"813", false))
				{
					string text8 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OUS WHERE TELEFONO = '", numero), (object)"'"));
					try
					{
						val7.Open();
						MySqlCommand val11 = new MySqlCommand(text8, val7);
						val11.CommandType = CommandType.Text;
						abo = "";
						dr1 = val11.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val11).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val7.Close();
						((Component)(object)val7).Dispose();
						if (Operators.CompareString(abo, "", false) != 0)
						{
							abonado = abo;
						}
						break;
					}
					catch (Exception ex15)
					{
						ProjectData.SetProjectError(ex15);
						Exception ex16 = ex15;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex16.Message), (MsgBoxStyle)16, (object)null);
						val7.Close();
						((Component)(object)val7).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				if (Operators.ConditionalCompareObjectEqual(obj3, (object)"818", false))
				{
					string text9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OUO WHERE TELEFONO = '", numero), (object)"'"));
					try
					{
						val7.Open();
						MySqlCommand val12 = new MySqlCommand(text9, val7);
						val12.CommandType = CommandType.Text;
						abo = "";
						dr1 = val12.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val12).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val7.Close();
						((Component)(object)val7).Dispose();
						if (Operators.CompareString(abo, "", false) != 0)
						{
							abonado = abo;
						}
						break;
					}
					catch (Exception ex17)
					{
						ProjectData.SetProjectError(ex17);
						Exception ex18 = ex17;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex18.Message), (MsgBoxStyle)16, (object)null);
						val7.Close();
						((Component)(object)val7).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				if (!Operators.ConditionalCompareObjectEqual(obj3, (object)"819", false))
				{
					break;
				}
				string text10 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OUN WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val7.Open();
					MySqlCommand val13 = new MySqlCommand(text10, val7);
					val13.CommandType = CommandType.Text;
					abo = "";
					dr1 = val13.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val13).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val7.Close();
					((Component)(object)val7).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex19)
				{
					ProjectData.SetProjectError(ex19);
					Exception ex20 = ex19;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex20.Message), (MsgBoxStyle)16, (object)null);
					val7.Close();
					((Component)(object)val7).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj2, (object)"82", false))
			{
				string text11 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OD WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val7.Open();
					MySqlCommand val14 = new MySqlCommand(text11, val7);
					val14.CommandType = CommandType.Text;
					abo = "";
					dr1 = val14.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val14).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val7.Close();
					((Component)(object)val7).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex21)
				{
					ProjectData.SetProjectError(ex21);
					Exception ex22 = ex21;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex22.Message), (MsgBoxStyle)16, (object)null);
					val7.Close();
					((Component)(object)val7).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj2, (object)"86", false))
			{
				string text12 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val7.Open();
					MySqlCommand val15 = new MySqlCommand(text12, val7);
					val15.CommandType = CommandType.Text;
					abo = "";
					dr1 = val15.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val15).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val7.Close();
					((Component)(object)val7).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex23)
				{
					ProjectData.SetProjectError(ex23);
					Exception ex24 = ex23;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex24.Message), (MsgBoxStyle)16, (object)null);
					val7.Close();
					((Component)(object)val7).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj2, (object)"87", false))
			{
				string text13 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OI WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val7.Open();
					MySqlCommand val16 = new MySqlCommand(text13, val7);
					val16.CommandType = CommandType.Text;
					abo = "";
					dr1 = val16.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val16).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val7.Close();
					((Component)(object)val7).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex25)
				{
					ProjectData.SetProjectError(ex25);
					Exception ex26 = ex25;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex26.Message), (MsgBoxStyle)16, (object)null);
					val7.Close();
					((Component)(object)val7).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj2, (object)"89", false))
			{
				break;
			}
			string text14 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OE WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val7.Open();
				MySqlCommand val17 = new MySqlCommand(text14, val7);
				val17.CommandType = CommandType.Text;
				abo = "";
				dr1 = val17.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val17).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val7.Close();
				((Component)(object)val7).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex27)
			{
				ProjectData.SetProjectError(ex27);
				Exception ex28 = ex27;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex28.Message), (MsgBoxStyle)16, (object)null);
				val7.Close();
				((Component)(object)val7).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "OAX":
		{
			MySqlConnection val190 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=OAX;User Id=root;Password=anubis")));
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OAX WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val190.Open();
				MySqlCommand val191 = new MySqlCommand(text, val190);
				val191.CommandType = CommandType.Text;
				abo = "";
				dr1 = val191.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val191).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val190.Close();
				((Component)(object)val190).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex319)
			{
				ProjectData.SetProjectError(ex319);
				Exception ex320 = ex319;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex320.Message), (MsgBoxStyle)16, (object)null);
				val190.Close();
				((Component)(object)val190).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "PUE":
		{
			MySqlConnection val179 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=PUE;User Id=root;Password=anubis")));
			object obj22 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj22, (object)"22", false))
			{
				string text130 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM DD WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val179.Open();
					MySqlCommand val180 = new MySqlCommand(text130, val179);
					val180.CommandType = CommandType.Text;
					abo = "";
					dr1 = val180.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val180).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val179.Close();
					((Component)(object)val179).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex299)
				{
					ProjectData.SetProjectError(ex299);
					Exception ex300 = ex299;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex300.Message), (MsgBoxStyle)16, (object)null);
					val179.Close();
					((Component)(object)val179).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj22, (object)"23", false))
			{
				string text131 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM DT WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val179.Open();
					MySqlCommand val181 = new MySqlCommand(text131, val179);
					val181.CommandType = CommandType.Text;
					abo = "";
					dr1 = val181.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val181).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val179.Close();
					((Component)(object)val179).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex301)
				{
					ProjectData.SetProjectError(ex301);
					Exception ex302 = ex301;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex302.Message), (MsgBoxStyle)16, (object)null);
					val179.Close();
					((Component)(object)val179).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj22, (object)"24", false))
			{
				string text132 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM DC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val179.Open();
					MySqlCommand val182 = new MySqlCommand(text132, val179);
					val182.CommandType = CommandType.Text;
					abo = "";
					dr1 = val182.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val182).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val179.Close();
					((Component)(object)val179).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex303)
				{
					ProjectData.SetProjectError(ex303);
					Exception ex304 = ex303;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex304.Message), (MsgBoxStyle)16, (object)null);
					val179.Close();
					((Component)(object)val179).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj22, (object)"27", false))
			{
				string text133 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM DS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val179.Open();
					MySqlCommand val183 = new MySqlCommand(text133, val179);
					val183.CommandType = CommandType.Text;
					abo = "";
					dr1 = val183.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val183).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val179.Close();
					((Component)(object)val179).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex305)
				{
					ProjectData.SetProjectError(ex305);
					Exception ex306 = ex305;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex306.Message), (MsgBoxStyle)16, (object)null);
					val179.Close();
					((Component)(object)val179).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj22, (object)"28", false))
			{
				string text134 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM DO WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val179.Open();
					MySqlCommand val184 = new MySqlCommand(text134, val179);
					val184.CommandType = CommandType.Text;
					abo = "";
					dr1 = val184.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val184).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val179.Close();
					((Component)(object)val179).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex307)
				{
					ProjectData.SetProjectError(ex307);
					Exception ex308 = ex307;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex308.Message), (MsgBoxStyle)16, (object)null);
					val179.Close();
					((Component)(object)val179).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj22, (object)"74", false))
			{
				string text135 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val179.Open();
					MySqlCommand val185 = new MySqlCommand(text135, val179);
					val185.CommandType = CommandType.Text;
					abo = "";
					dr1 = val185.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val185).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val179.Close();
					((Component)(object)val179).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex309)
				{
					ProjectData.SetProjectError(ex309);
					Exception ex310 = ex309;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex310.Message), (MsgBoxStyle)16, (object)null);
					val179.Close();
					((Component)(object)val179).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj22, (object)"76", false))
			{
				string text136 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val179.Open();
					MySqlCommand val186 = new MySqlCommand(text136, val179);
					val186.CommandType = CommandType.Text;
					abo = "";
					dr1 = val186.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val186).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val179.Close();
					((Component)(object)val179).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex311)
				{
					ProjectData.SetProjectError(ex311);
					Exception ex312 = ex311;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex312.Message), (MsgBoxStyle)16, (object)null);
					val179.Close();
					((Component)(object)val179).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj22, (object)"77", false))
			{
				string text137 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SI WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val179.Open();
					MySqlCommand val187 = new MySqlCommand(text137, val179);
					val187.CommandType = CommandType.Text;
					abo = "";
					dr1 = val187.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val187).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val179.Close();
					((Component)(object)val179).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex313)
				{
					ProjectData.SetProjectError(ex313);
					Exception ex314 = ex313;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex314.Message), (MsgBoxStyle)16, (object)null);
					val179.Close();
					((Component)(object)val179).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj22, (object)"79", false))
			{
				string text138 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SN WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val179.Open();
					MySqlCommand val188 = new MySqlCommand(text138, val179);
					val188.CommandType = CommandType.Text;
					abo = "";
					dr1 = val188.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val188).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val179.Close();
					((Component)(object)val179).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex315)
				{
					ProjectData.SetProjectError(ex315);
					Exception ex316 = ex315;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex316.Message), (MsgBoxStyle)16, (object)null);
					val179.Close();
					((Component)(object)val179).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj22, (object)"95", false))
			{
				break;
			}
			string text139 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM NC WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val179.Open();
				MySqlCommand val189 = new MySqlCommand(text139, val179);
				val189.CommandType = CommandType.Text;
				abo = "";
				dr1 = val189.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val189).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val179.Close();
				((Component)(object)val179).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex317)
			{
				ProjectData.SetProjectError(ex317);
				Exception ex318 = ex317;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex318.Message), (MsgBoxStyle)16, (object)null);
				val179.Close();
				((Component)(object)val179).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "QRO":
		{
			MySqlConnection val92 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=QRO;User Id=root;Password=anubis")));
			object obj12 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj12, (object)"41", false))
			{
				string text63 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CU WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val92.Open();
					MySqlCommand val93 = new MySqlCommand(text63, val92);
					val93.CommandType = CommandType.Text;
					abo = "";
					dr1 = val93.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val93).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val92.Close();
					((Component)(object)val92).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex143)
				{
					ProjectData.SetProjectError(ex143);
					Exception ex144 = ex143;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex144.Message), (MsgBoxStyle)16, (object)null);
					val92.Close();
					((Component)(object)val92).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj12, (object)"42", false))
			{
				string text64 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CD WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val92.Open();
					MySqlCommand val94 = new MySqlCommand(text64, val92);
					val94.CommandType = CommandType.Text;
					abo = "";
					dr1 = val94.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val94).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val92.Close();
					((Component)(object)val92).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex145)
				{
					ProjectData.SetProjectError(ex145);
					Exception ex146 = ex145;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex146.Message), (MsgBoxStyle)16, (object)null);
					val92.Close();
					((Component)(object)val92).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj12, (object)"44", false))
			{
				string text65 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val92.Open();
					MySqlCommand val95 = new MySqlCommand(text65, val92);
					val95.CommandType = CommandType.Text;
					abo = "";
					dr1 = val95.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val95).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val92.Close();
					((Component)(object)val92).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex147)
				{
					ProjectData.SetProjectError(ex147);
					Exception ex148 = ex147;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex148.Message), (MsgBoxStyle)16, (object)null);
					val92.Close();
					((Component)(object)val92).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj12, (object)"48", false))
			{
				break;
			}
			string text66 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CO WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val92.Open();
				MySqlCommand val96 = new MySqlCommand(text66, val92);
				val96.CommandType = CommandType.Text;
				abo = "";
				dr1 = val96.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val96).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val92.Close();
				((Component)(object)val92).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex149)
			{
				ProjectData.SetProjectError(ex149);
				Exception ex150 = ex149;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex150.Message), (MsgBoxStyle)16, (object)null);
				val92.Close();
				((Component)(object)val92).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "QROO":
		{
			MySqlConnection val90 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=QROO;User Id=root;Password=anubis")));
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM QROO WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val90.Open();
				MySqlCommand val91 = new MySqlCommand(text, val90);
				val91.CommandType = CommandType.Text;
				abo = "";
				dr1 = val91.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val91).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val90.Close();
				((Component)(object)val90).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex141)
			{
				ProjectData.SetProjectError(ex141);
				Exception ex142 = ex141;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex142.Message), (MsgBoxStyle)16, (object)null);
				val90.Close();
				((Component)(object)val90).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "SIN":
		{
			MySqlConnection val46 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=SIN;User Id=root;Password=anubis")));
			object obj6 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj6, (object)"66", false))
			{
				string text33 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val46.Open();
					MySqlCommand val47 = new MySqlCommand(text33, val46);
					val47.CommandType = CommandType.Text;
					abo = "";
					dr1 = val47.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val47).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val46.Close();
					((Component)(object)val46).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex73)
				{
					ProjectData.SetProjectError(ex73);
					Exception ex74 = ex73;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex74.Message), (MsgBoxStyle)16, (object)null);
					val46.Close();
					((Component)(object)val46).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj6, (object)"67", false))
			{
				string text34 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SI WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val46.Open();
					MySqlCommand val48 = new MySqlCommand(text34, val46);
					val48.CommandType = CommandType.Text;
					abo = "";
					dr1 = val48.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val48).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val46.Close();
					((Component)(object)val46).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex75)
				{
					ProjectData.SetProjectError(ex75);
					Exception ex76 = ex75;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex76.Message), (MsgBoxStyle)16, (object)null);
					val46.Close();
					((Component)(object)val46).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj6, (object)"68", false))
			{
				string text35 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SO WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val46.Open();
					MySqlCommand val49 = new MySqlCommand(text35, val46);
					val49.CommandType = CommandType.Text;
					abo = "";
					dr1 = val49.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val49).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val46.Close();
					((Component)(object)val46).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex77)
				{
					ProjectData.SetProjectError(ex77);
					Exception ex78 = ex77;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex78.Message), (MsgBoxStyle)16, (object)null);
					val46.Close();
					((Component)(object)val46).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj6, (object)"69", false))
			{
				break;
			}
			string text36 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SN WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val46.Open();
				MySqlCommand val50 = new MySqlCommand(text36, val46);
				val50.CommandType = CommandType.Text;
				abo = "";
				dr1 = val50.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val50).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val46.Close();
				((Component)(object)val46).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex79)
			{
				ProjectData.SetProjectError(ex79);
				Exception ex80 = ex79;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex80.Message), (MsgBoxStyle)16, (object)null);
				val46.Close();
				((Component)(object)val46).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "SLP":
		{
			MySqlConnection val163 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=SLP;User Id=root;Password=anubis")));
			object obj20 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj20, (object)"44", false))
			{
				string text120 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val163.Open();
					MySqlCommand val164 = new MySqlCommand(text120, val163);
					val164.CommandType = CommandType.Text;
					abo = "";
					dr1 = val164.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val164).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val163.Close();
					((Component)(object)val163).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex275)
				{
					ProjectData.SetProjectError(ex275);
					Exception ex276 = ex275;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex276.Message), (MsgBoxStyle)16, (object)null);
					val163.Close();
					((Component)(object)val163).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj20, (object)"45", false))
			{
				string text121 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CI WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val163.Open();
					MySqlCommand val165 = new MySqlCommand(text121, val163);
					val165.CommandType = CommandType.Text;
					abo = "";
					dr1 = val165.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val165).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val163.Close();
					((Component)(object)val163).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex277)
				{
					ProjectData.SetProjectError(ex277);
					Exception ex278 = ex277;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex278.Message), (MsgBoxStyle)16, (object)null);
					val163.Close();
					((Component)(object)val163).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj20, (object)"48", false))
			{
				string text122 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CO WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val163.Open();
					MySqlCommand val166 = new MySqlCommand(text122, val163);
					val166.CommandType = CommandType.Text;
					abo = "";
					dr1 = val166.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val166).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val163.Close();
					((Component)(object)val163).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex279)
				{
					ProjectData.SetProjectError(ex279);
					Exception ex280 = ex279;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex280.Message), (MsgBoxStyle)16, (object)null);
					val163.Close();
					((Component)(object)val163).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj20, (object)"49", false))
			{
				string text123 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CN WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val163.Open();
					MySqlCommand val167 = new MySqlCommand(text123, val163);
					val167.CommandType = CommandType.Text;
					abo = "";
					dr1 = val167.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val167).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val163.Close();
					((Component)(object)val163).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex281)
				{
					ProjectData.SetProjectError(ex281);
					Exception ex282 = ex281;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex282.Message), (MsgBoxStyle)16, (object)null);
					val163.Close();
					((Component)(object)val163).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj20, (object)"84", false))
			{
				break;
			}
			string text124 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OC WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val163.Open();
				MySqlCommand val168 = new MySqlCommand(text124, val163);
				val168.CommandType = CommandType.Text;
				abo = "";
				dr1 = val168.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val168).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val163.Close();
				((Component)(object)val163).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex283)
			{
				ProjectData.SetProjectError(ex283);
				Exception ex284 = ex283;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex284.Message), (MsgBoxStyle)16, (object)null);
				val163.Close();
				((Component)(object)val163).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "SON":
		{
			MySqlConnection val83 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=SON;User Id=root;Password=anubis")));
			object obj11 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj11, (object)"62", false))
			{
				string text59 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SD WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val83.Open();
					MySqlCommand val84 = new MySqlCommand(text59, val83);
					val84.CommandType = CommandType.Text;
					abo = "";
					dr1 = val84.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val84).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val83.Close();
					((Component)(object)val83).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex131)
				{
					ProjectData.SetProjectError(ex131);
					Exception ex132 = ex131;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex132.Message), (MsgBoxStyle)16, (object)null);
					val83.Close();
					((Component)(object)val83).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj11, (object)"63", false))
			{
				string text60 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM ST WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val83.Open();
					MySqlCommand val85 = new MySqlCommand(text60, val83);
					val85.CommandType = CommandType.Text;
					abo = "";
					dr1 = val85.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val85).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val83.Close();
					((Component)(object)val83).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex133)
				{
					ProjectData.SetProjectError(ex133);
					Exception ex134 = ex133;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex134.Message), (MsgBoxStyle)16, (object)null);
					val83.Close();
					((Component)(object)val83).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj11, (object)"64", false))
			{
				string text61 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val83.Open();
					MySqlCommand val86 = new MySqlCommand(text61, val83);
					val86.CommandType = CommandType.Text;
					abo = "";
					dr1 = val86.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val86).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val83.Close();
					((Component)(object)val83).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex135)
				{
					ProjectData.SetProjectError(ex135);
					Exception ex136 = ex135;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex136.Message), (MsgBoxStyle)16, (object)null);
					val83.Close();
					((Component)(object)val83).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj11, (object)"66", false))
			{
				break;
			}
			string text62 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SS WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val83.Open();
				MySqlCommand val87 = new MySqlCommand(text62, val83);
				val87.CommandType = CommandType.Text;
				abo = "";
				dr1 = val87.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val87).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val83.Close();
				((Component)(object)val83).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex137)
			{
				ProjectData.SetProjectError(ex137);
				Exception ex138 = ex137;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex138.Message), (MsgBoxStyle)16, (object)null);
				val83.Close();
				((Component)(object)val83).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "TAB":
		{
			MySqlConnection val81 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=TAB;User Id=root;Password=anubis")));
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TAB WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val81.Open();
				MySqlCommand val82 = new MySqlCommand(text, val81);
				val82.CommandType = CommandType.Text;
				abo = "";
				dr1 = val82.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val82).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val81.Close();
				((Component)(object)val81).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex129)
			{
				ProjectData.SetProjectError(ex129);
				Exception ex130 = ex129;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex130.Message), (MsgBoxStyle)16, (object)null);
				val81.Close();
				((Component)(object)val81).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "TAMPS":
		{
			MySqlConnection val22 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=TAMPS;User Id=root;Password=anubis")));
			object obj4 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj4, (object)"48", false))
			{
				string text15 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CO WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val22.Open();
					MySqlCommand val23 = new MySqlCommand(text15, val22);
					val23.CommandType = CommandType.Text;
					abo = "";
					dr1 = val23.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val23).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val22.Close();
					((Component)(object)val22).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex33)
				{
					ProjectData.SetProjectError(ex33);
					Exception ex34 = ex33;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex34.Message), (MsgBoxStyle)16, (object)null);
					val22.Close();
					((Component)(object)val22).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj4, (object)"83", false))
			{
				string text16 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OT WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val22.Open();
					MySqlCommand val24 = new MySqlCommand(text16, val22);
					val24.CommandType = CommandType.Text;
					abo = "";
					dr1 = val24.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val24).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val22.Close();
					((Component)(object)val22).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex35)
				{
					ProjectData.SetProjectError(ex35);
					Exception ex36 = ex35;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex36.Message), (MsgBoxStyle)16, (object)null);
					val22.Close();
					((Component)(object)val22).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj4, (object)"84", false))
			{
				string text17 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val22.Open();
					MySqlCommand val25 = new MySqlCommand(text17, val22);
					val25.CommandType = CommandType.Text;
					abo = "";
					dr1 = val25.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val25).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val22.Close();
					((Component)(object)val22).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex37)
				{
					ProjectData.SetProjectError(ex37);
					Exception ex38 = ex37;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex38.Message), (MsgBoxStyle)16, (object)null);
					val22.Close();
					((Component)(object)val22).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj4, (object)"86", false))
			{
				string text18 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val22.Open();
					MySqlCommand val26 = new MySqlCommand(text18, val22);
					val26.CommandType = CommandType.Text;
					abo = "";
					dr1 = val26.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val26).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val22.Close();
					((Component)(object)val22).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex39)
				{
					ProjectData.SetProjectError(ex39);
					Exception ex40 = ex39;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex40.Message), (MsgBoxStyle)16, (object)null);
					val22.Close();
					((Component)(object)val22).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj4, (object)"89", false))
			{
				break;
			}
			string text19 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OE WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val22.Open();
				MySqlCommand val27 = new MySqlCommand(text19, val22);
				val27.CommandType = CommandType.Text;
				abo = "";
				dr1 = val27.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val27).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val22.Close();
				((Component)(object)val22).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex41)
			{
				ProjectData.SetProjectError(ex41);
				Exception ex42 = ex41;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex42.Message), (MsgBoxStyle)16, (object)null);
				val22.Close();
				((Component)(object)val22).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "TLAX":
		{
			MySqlConnection val20 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=TLAX;User Id=root;Password=anubis")));
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM TLAX WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val20.Open();
				MySqlCommand val21 = new MySqlCommand(text, val20);
				val21.CommandType = CommandType.Text;
				abo = "";
				dr1 = val21.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val21).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val20.Close();
				((Component)(object)val20).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex31)
			{
				ProjectData.SetProjectError(ex31);
				Exception ex32 = ex31;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex32.Message), (MsgBoxStyle)16, (object)null);
				val20.Close();
				((Component)(object)val20).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "VER":
		{
			MySqlConnection val30 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=VER;User Id=root;Password=anubis")));
			object obj5 = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj5, (object)"22", false))
			{
				string text20 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM DD WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val30.Open();
					MySqlCommand val31 = new MySqlCommand(text20, val30);
					val31.CommandType = CommandType.Text;
					abo = "";
					dr1 = val31.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val31).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val30.Close();
					((Component)(object)val30).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex45)
				{
					ProjectData.SetProjectError(ex45);
					Exception ex46 = ex45;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex46.Message), (MsgBoxStyle)16, (object)null);
					val30.Close();
					((Component)(object)val30).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj5, (object)"23", false))
			{
				string text21 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM DT WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val30.Open();
					MySqlCommand val32 = new MySqlCommand(text21, val30);
					val32.CommandType = CommandType.Text;
					abo = "";
					dr1 = val32.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val32).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val30.Close();
					((Component)(object)val30).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex47)
				{
					ProjectData.SetProjectError(ex47);
					Exception ex48 = ex47;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex48.Message), (MsgBoxStyle)16, (object)null);
					val30.Close();
					((Component)(object)val30).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj5, (object)"27", false))
			{
				string text22 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM DS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val30.Open();
					MySqlCommand val33 = new MySqlCommand(text22, val30);
					val33.CommandType = CommandType.Text;
					abo = "";
					dr1 = val33.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val33).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val30.Close();
					((Component)(object)val30).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex49)
				{
					ProjectData.SetProjectError(ex49);
					Exception ex50 = ex49;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex50.Message), (MsgBoxStyle)16, (object)null);
					val30.Close();
					((Component)(object)val30).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj5, (object)"28", false))
			{
				string text23 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM DO WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val30.Open();
					MySqlCommand val34 = new MySqlCommand(text23, val30);
					val34.CommandType = CommandType.Text;
					abo = "";
					dr1 = val34.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val34).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val30.Close();
					((Component)(object)val30).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex51)
				{
					ProjectData.SetProjectError(ex51);
					Exception ex52 = ex51;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex52.Message), (MsgBoxStyle)16, (object)null);
					val30.Close();
					((Component)(object)val30).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj5, (object)"29", false))
			{
				string text24 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM DN WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val30.Open();
					MySqlCommand val35 = new MySqlCommand(text24, val30);
					val35.CommandType = CommandType.Text;
					abo = "";
					dr1 = val35.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val35).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val30.Close();
					((Component)(object)val30).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex53)
				{
					ProjectData.SetProjectError(ex53);
					Exception ex54 = ex53;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex54.Message), (MsgBoxStyle)16, (object)null);
					val30.Close();
					((Component)(object)val30).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj5, (object)"48", false))
			{
				string text25 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CO WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val30.Open();
					MySqlCommand val36 = new MySqlCommand(text25, val30);
					val36.CommandType = CommandType.Text;
					abo = "";
					dr1 = val36.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val36).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val30.Close();
					((Component)(object)val30).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex55)
				{
					ProjectData.SetProjectError(ex55);
					Exception ex56 = ex55;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex56.Message), (MsgBoxStyle)16, (object)null);
					val30.Close();
					((Component)(object)val30).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj5, (object)"74", false))
			{
				string text26 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val30.Open();
					MySqlCommand val37 = new MySqlCommand(text26, val30);
					val37.CommandType = CommandType.Text;
					abo = "";
					dr1 = val37.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val37).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val30.Close();
					((Component)(object)val30).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex57)
				{
					ProjectData.SetProjectError(ex57);
					Exception ex58 = ex57;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex58.Message), (MsgBoxStyle)16, (object)null);
					val30.Close();
					((Component)(object)val30).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj5, (object)"76", false))
			{
				string text27 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SI WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val30.Open();
					MySqlCommand val38 = new MySqlCommand(text27, val30);
					val38.CommandType = CommandType.Text;
					abo = "";
					dr1 = val38.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val38).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val30.Close();
					((Component)(object)val30).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex59)
				{
					ProjectData.SetProjectError(ex59);
					Exception ex60 = ex59;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex60.Message), (MsgBoxStyle)16, (object)null);
					val30.Close();
					((Component)(object)val30).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj5, (object)"77", false))
			{
				string text28 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val30.Open();
					MySqlCommand val39 = new MySqlCommand(text28, val30);
					val39.CommandType = CommandType.Text;
					abo = "";
					dr1 = val39.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val39).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val30.Close();
					((Component)(object)val30).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex61)
				{
					ProjectData.SetProjectError(ex61);
					Exception ex62 = ex61;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex62.Message), (MsgBoxStyle)16, (object)null);
					val30.Close();
					((Component)(object)val30).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj5, (object)"78", false))
			{
				string text29 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SO WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val30.Open();
					MySqlCommand val40 = new MySqlCommand(text29, val30);
					val40.CommandType = CommandType.Text;
					abo = "";
					dr1 = val40.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val40).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val30.Close();
					((Component)(object)val30).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex63)
				{
					ProjectData.SetProjectError(ex63);
					Exception ex64 = ex63;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex64.Message), (MsgBoxStyle)16, (object)null);
					val30.Close();
					((Component)(object)val30).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj5, (object)"83", false))
			{
				string text30 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OT WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val30.Open();
					MySqlCommand val41 = new MySqlCommand(text30, val30);
					val41.CommandType = CommandType.Text;
					abo = "";
					dr1 = val41.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val41).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val30.Close();
					((Component)(object)val30).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex65)
				{
					ProjectData.SetProjectError(ex65);
					Exception ex66 = ex65;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex66.Message), (MsgBoxStyle)16, (object)null);
					val30.Close();
					((Component)(object)val30).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj5, (object)"84", false))
			{
				string text31 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM OC WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val30.Open();
					MySqlCommand val42 = new MySqlCommand(text31, val30);
					val42.CommandType = CommandType.Text;
					abo = "";
					dr1 = val42.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val42).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val30.Close();
					((Component)(object)val30).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex67)
				{
					ProjectData.SetProjectError(ex67);
					Exception ex68 = ex67;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex68.Message), (MsgBoxStyle)16, (object)null);
					val30.Close();
					((Component)(object)val30).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj5, (object)"92", false))
			{
				break;
			}
			string text32 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM ND WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val30.Open();
				MySqlCommand val43 = new MySqlCommand(text32, val30);
				val43.CommandType = CommandType.Text;
				abo = "";
				dr1 = val43.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val43).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val30.Close();
				((Component)(object)val30).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex69)
			{
				ProjectData.SetProjectError(ex69);
				Exception ex70 = ex69;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex70.Message), (MsgBoxStyle)16, (object)null);
				val30.Close();
				((Component)(object)val30).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "YUC":
		{
			MySqlConnection val3 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=YUC;User Id=root;Password=anubis")));
			object obj = NewLateBinding.LateGet(numero, (Type)null, "Substring", new object[2] { 0, 2 }, (string[])null, (Type[])null, (bool[])null);
			if (Operators.ConditionalCompareObjectEqual(obj, (object)"96", false))
			{
				string text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM NS WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val3.Open();
					MySqlCommand val4 = new MySqlCommand(text2, val3);
					val4.CommandType = CommandType.Text;
					abo = "";
					dr1 = val4.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val4).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val3.Close();
					((Component)(object)val3).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex4.Message), (MsgBoxStyle)16, (object)null);
					val3.Close();
					((Component)(object)val3).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (Operators.ConditionalCompareObjectEqual(obj, (object)"98", false))
			{
				string text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM NO WHERE TELEFONO = '", numero), (object)"'"));
				try
				{
					val3.Open();
					MySqlCommand val5 = new MySqlCommand(text3, val3);
					val5.CommandType = CommandType.Text;
					abo = "";
					dr1 = val5.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val5).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val3.Close();
					((Component)(object)val3).Dispose();
					if (Operators.CompareString(abo, "", false) != 0)
					{
						abonado = abo;
					}
					break;
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex6.Message), (MsgBoxStyle)16, (object)null);
					val3.Close();
					((Component)(object)val3).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			if (!Operators.ConditionalCompareObjectEqual(obj, (object)"99", false))
			{
				break;
			}
			string text4 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM NN WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val3.Open();
				MySqlCommand val6 = new MySqlCommand(text4, val3);
				val6.CommandType = CommandType.Text;
				abo = "";
				dr1 = val6.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val6).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val3.Close();
				((Component)(object)val3).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex8.Message), (MsgBoxStyle)16, (object)null);
				val3.Close();
				((Component)(object)val3).Dispose();
				Close();
				ProjectData.ClearProjectError();
				break;
			}
			finally
			{
			}
		}
		case "ZAC":
		{
			MySqlConnection val = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=ZAC;User Id=root;Password=anubis")));
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM ZAC WHERE TELEFONO = '", numero), (object)"'"));
			try
			{
				val.Open();
				MySqlCommand val2 = new MySqlCommand(text, val);
				val2.CommandType = CommandType.Text;
				abo = "";
				dr1 = val2.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val2).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val.Close();
				((Component)(object)val).Dispose();
				if (Operators.CompareString(abo, "", false) != 0)
				{
					abonado = abo;
				}
				break;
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
				break;
			}
			finally
			{
			}
		}
		}
	}

	private void ButtonX2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void ElComboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		ElComboBox2.Text = "";
		ElComboBox2.Items.Clear();
		ElComboBox3.Items.Clear();
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "SELECT DISTINCT(NOC) FROM CASOS WHERE EDO = '" + ElComboBox1.Text + "' ORDER BY NOC";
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

	private void ElComboBox3_SelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ElComboBox2.Text = "";
		ElComboBox2.Items.Clear();
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "SELECT * FROM CASOS WHERE EDO = '" + ElComboBox1.Text + "' AND NOC = '" + ElComboBox3.Text + "' ORDER BY NC";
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
}
