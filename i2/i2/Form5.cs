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
public class Form5 : Form
{
	private IContainer components;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("ButtonX2")]
	private ButtonX _ButtonX2;

	[AccessedThroughProperty("ButtonX1")]
	private ButtonX _ButtonX1;

	[AccessedThroughProperty("ElComboBox3")]
	private ELComboBox _ElComboBox3;

	[AccessedThroughProperty("ElComboBox2")]
	private ELComboBox _ElComboBox2;

	[AccessedThroughProperty("ElComboBox1")]
	private ELComboBox _ElComboBox1;

	[AccessedThroughProperty("ElEntryBox1")]
	private ELEntryBox _ElEntryBox1;

	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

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

	public Form5()
	{
		base.Load += GRAFICA_Load;
		base.FormClosing += Form5_FormClosing;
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
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(i2.Form5));
		Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles eLListBoxSelectionStyles = new Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles();
		Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles eLListBoxSelectionStyles2 = new Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles();
		Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles eLListBoxSelectionStyles3 = new Klik.Windows.Forms.v1.EntryLib.ELListBoxSelectionStyles();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.ButtonX2 = new ButtonX();
		this.ButtonX1 = new ButtonX();
		this.ElComboBox3 = new Klik.Windows.Forms.v1.EntryLib.ELComboBox();
		this.ElComboBox2 = new Klik.Windows.Forms.v1.EntryLib.ELComboBox();
		this.ElComboBox1 = new Klik.Windows.Forms.v1.EntryLib.ELComboBox();
		this.ElEntryBox1 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.PictureBox2 = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
		this.SuspendLayout();
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		((System.Windows.Forms.Control)(object)this.ButtonX2).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX2.ColorTable = (eButtonColor)3;
		this.ButtonX2.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX2.HoverImage");
		this.ButtonX2.Image = i2.My.Resources.Resources.Vista__148_;
		ButtonX buttonX = this.ButtonX2;
		System.Drawing.Size imageFixedSize = new System.Drawing.Size(45, 45);
		buttonX.ImageFixedSize = imageFixedSize;
		ButtonX buttonX2 = this.ButtonX2;
		System.Drawing.Point location = new System.Drawing.Point(206, 196);
		((System.Windows.Forms.Control)(object)buttonX2).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX2).Name = "ButtonX2";
		ButtonX buttonX3 = this.ButtonX2;
		imageFixedSize = new System.Drawing.Size(124, 58);
		((System.Windows.Forms.Control)(object)buttonX3).Size = imageFixedSize;
		((System.Windows.Forms.Control)(object)this.ButtonX2).TabIndex = 34;
		this.ButtonX2.Text = "SALIR";
		((System.Windows.Forms.Control)(object)this.ButtonX1).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX1.ColorTable = (eButtonColor)3;
		this.ButtonX1.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX1.HoverImage");
		this.ButtonX1.Image = i2.My.Resources.Resources.katomic;
		ButtonX buttonX4 = this.ButtonX1;
		imageFixedSize = new System.Drawing.Size(45, 45);
		buttonX4.ImageFixedSize = imageFixedSize;
		ButtonX buttonX5 = this.ButtonX1;
		location = new System.Drawing.Point(45, 196);
		((System.Windows.Forms.Control)(object)buttonX5).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX1).Name = "ButtonX1";
		ButtonX buttonX6 = this.ButtonX1;
		imageFixedSize = new System.Drawing.Size(123, 58);
		((System.Windows.Forms.Control)(object)buttonX6).Size = imageFixedSize;
		((System.Windows.Forms.Control)(object)this.ButtonX1).TabIndex = 33;
		this.ButtonX1.Text = "GENERAR";
		this.ElComboBox3.CaptionStyle.CaptionSize = 120;
		this.ElComboBox3.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox3.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElComboBox3.CaptionStyle.TextStyle.Text = "OFICIAL DE CASO";
		this.ElComboBox3.CheckedDisplaySeparator = ',';
		this.ElComboBox3.DropDownBackgroundStyle.GradientAngle = 45f;
		this.ElComboBox3.DropDownBackgroundStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox3.DropDownBackgroundStyle.SolidColor = System.Drawing.SystemColors.Window;
		eLListBoxSelectionStyles.HotTrackStyle.BorderStyle.EdgeRadius = 4;
		eLListBoxSelectionStyles.SelectedStyle.BorderStyle.EdgeRadius = 4;
		this.ElComboBox3.DropDownItemSelectionStyle = eLListBoxSelectionStyles;
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox = this.ElComboBox3;
		location = new System.Drawing.Point(24, 108);
		elComboBox.Location = location;
		this.ElComboBox3.Name = "ElComboBox3";
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox2 = this.ElComboBox3;
		imageFixedSize = new System.Drawing.Size(332, 25);
		elComboBox2.Size = imageFixedSize;
		this.ElComboBox3.TabIndex = 32;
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
		location = new System.Drawing.Point(24, 153);
		elComboBox3.Location = location;
		this.ElComboBox2.Name = "ElComboBox2";
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox4 = this.ElComboBox2;
		imageFixedSize = new System.Drawing.Size(332, 25);
		elComboBox4.Size = imageFixedSize;
		this.ElComboBox2.TabIndex = 31;
		this.ElComboBox1.CaptionStyle.CaptionSize = 74;
		this.ElComboBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElComboBox1.CaptionStyle.TextStyle.Text = "ESTADO";
		this.ElComboBox1.CheckedDisplaySeparator = ',';
		this.ElComboBox1.DropDownBackgroundStyle.GradientAngle = 45f;
		this.ElComboBox1.DropDownBackgroundStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElComboBox1.DropDownBackgroundStyle.SolidColor = System.Drawing.SystemColors.Window;
		eLListBoxSelectionStyles3.HotTrackStyle.BorderStyle.EdgeRadius = 4;
		eLListBoxSelectionStyles3.SelectedStyle.BorderStyle.EdgeRadius = 4;
		this.ElComboBox1.DropDownItemSelectionStyle = eLListBoxSelectionStyles3;
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox5 = this.ElComboBox1;
		location = new System.Drawing.Point(24, 66);
		elComboBox5.Location = location;
		this.ElComboBox1.Name = "ElComboBox1";
		Klik.Windows.Forms.v1.EntryLib.ELComboBox elComboBox6 = this.ElComboBox1;
		imageFixedSize = new System.Drawing.Size(332, 25);
		elComboBox6.Size = imageFixedSize;
		this.ElComboBox1.TabIndex = 30;
		this.ElEntryBox1.CaptionStyle.CaptionSize = 140;
		this.ElEntryBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox1.CaptionStyle.TextStyle.Text = "NUMERO A GRAFICAR";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox = this.ElEntryBox1;
		location = new System.Drawing.Point(24, 21);
		elEntryBox.Location = location;
		this.ElEntryBox1.Name = "ElEntryBox1";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox2 = this.ElEntryBox1;
		imageFixedSize = new System.Drawing.Size(332, 25);
		elEntryBox2.Size = imageFixedSize;
		this.ElEntryBox1.TabIndex = 29;
		this.ElEntryBox1.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox1.Value = "";
		this.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.PictureBox2.Image = i2.My.Resources.Resources.fondo_mini;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox2;
		location = new System.Drawing.Point(-1, -2);
		pictureBox.Location = location;
		this.PictureBox2.Name = "PictureBox2";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox2;
		imageFixedSize = new System.Drawing.Size(383, 276);
		pictureBox2.Size = imageFixedSize;
		this.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox2.TabIndex = 84;
		this.PictureBox2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		this.BackgroundImage = i2.My.Resources.Resources.fondo_mini;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		imageFixedSize = new System.Drawing.Size(381, 274);
		this.ClientSize = imageFixedSize;
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX2);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX1);
		this.Controls.Add(this.ElComboBox3);
		this.Controls.Add(this.ElComboBox2);
		this.Controls.Add(this.ElComboBox1);
		this.Controls.Add(this.ElEntryBox1);
		this.Controls.Add(this.PictureBox2);
		this.DoubleBuffered = true;
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "Form5";
		this.Opacity = 0.8;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Form5";
		this.TransparencyKey = System.Drawing.Color.Gray;
		((System.ComponentModel.ISupportInitialize)this.ElComboBox3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElComboBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
		this.ResumeLayout(false);
	}

	private void ButtonX1_Click(object sender, EventArgs e)
	{
		//IL_27ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Expected O, but got Unknown
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0665: Expected O, but got Unknown
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Expected O, but got Unknown
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Expected O, but got Unknown
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Expected O, but got Unknown
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Expected O, but got Unknown
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Expected O, but got Unknown
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Expected O, but got Unknown
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Expected O, but got Unknown
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_082b: Expected O, but got Unknown
		//IL_0a78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7f: Expected O, but got Unknown
		//IL_0ca9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb0: Expected O, but got Unknown
		//IL_114b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1152: Expected O, but got Unknown
		//IL_115c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1163: Expected O, but got Unknown
		//IL_11ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f3: Expected O, but got Unknown
		//IL_12cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d6: Expected O, but got Unknown
		//IL_1bb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb7: Expected O, but got Unknown
		//IL_2329: Unknown result type (might be due to invalid IL or missing references)
		//IL_2330: Expected O, but got Unknown
		//IL_15dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e3: Expected O, but got Unknown
		//IL_1680: Unknown result type (might be due to invalid IL or missing references)
		//IL_1687: Expected O, but got Unknown
		//IL_26fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2704: Expected O, but got Unknown
		//IL_1777: Unknown result type (might be due to invalid IL or missing references)
		//IL_177e: Expected O, but got Unknown
		//IL_1d52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d59: Expected O, but got Unknown
		//IL_1d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d85: Expected O, but got Unknown
		//IL_1e52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e59: Expected O, but got Unknown
		//IL_1e77: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e7e: Expected O, but got Unknown
		//IL_1ff0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff7: Expected O, but got Unknown
		//IL_2077: Unknown result type (might be due to invalid IL or missing references)
		//IL_207e: Expected O, but got Unknown
		//IL_2151: Unknown result type (might be due to invalid IL or missing references)
		//IL_2158: Expected O, but got Unknown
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
		ElEntryBox1.Text = Strings.Replace(ElEntryBox1.Text, "_", "*", 1, -1, (CompareMethod)0);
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
				VARIABLES.contrdb = Path.GetDirectoryName(OpenFileDialog1.FileName) + "\\CONTEORDB.txt";
				VARIABLES.PATHR = Path.GetDirectoryName(OpenFileDialog1.FileName) + "\\CRUCE RDB.txt";
				VARIABLES.carpeta = Path.GetDirectoryName(OpenFileDialog1.FileName) + "\\RDB.txt";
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
					((_Worksheet)val7)[(object)("A2:H" + Conversions.ToString(num2)), (object)Missing.Value].Select();
					((_Worksheet)val7)[(object)("A2:H" + Conversions.ToString(num2)), (object)Missing.Value].Copy((object)Missing.Value);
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
					usedRange[(object)("A2:H" + Conversions.ToString(num)), (object)Missing.Value].Select();
					usedRange[(object)("A2:H" + Conversions.ToString(num)), (object)Missing.Value].Copy((object)Missing.Value);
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
				((_Worksheet)val5)[(object)"H1", (object)Missing.Value][(object)Missing.Value] = "RDB";
				((_Worksheet)val5)[(object)"I1", (object)Missing.Value][(object)Missing.Value] = "DRDB";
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
					((_Worksheet)val5)[(object)"J:J", (object)Missing.Value].Select();
					((_Worksheet)val5)[(object)"J:J", (object)Missing.Value].Copy((object)Missing.Value);
					((_Application)val)[(object)"J:J", (object)Missing.Value].PasteSpecial((XlPasteType)(-4163), (XlPasteSpecialOperation)(-4142), (object)false, (object)false);
					((_Application)((_Application)val).Application).CutCopyMode = (XlCutCopyMode)0;
					usedRange3.Sort((object)usedRange3[(object)"B1", (object)Missing.Value], (XlSortOrder)1, (object)usedRange3[(object)"C1", (object)Missing.Value], (object)Missing.Value, (XlSortOrder)2, (object)usedRange3[(object)"D1", (object)Missing.Value], (XlSortOrder)2, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
					usedRange3.AutoFilter((object)2, (object)0, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					usedRange3[(object)"B2", (object)Missing.Value].Select();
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
						((WindowsFormsApplicationBase)MyProject.Application).DoEvents();
						usedRange3[(object)"B1", (object)Missing.Value].Select();
						num = Conversions.ToInteger(Conversions.ToString(usedRange3[(object)"B1", (object)Missing.Value][(XlDirection)(-4121)].Row));
						usedRange3[(object)("A1:J" + Conversions.ToString(num)), (object)Missing.Value].Select();
						usedRange3 = (Range)((_Application)val).Selection;
						int num5 = 0;
						num = 2;
						MySqlConnection val8 = new MySqlConnection(VARIABLES.conn_string);
						string text2 = "SELECT COUNT(*) FROM SABANAS WHERE NO = '" + ElEntryBox1.Text + "' AND  NC = '" + ElComboBox2.Text + "' AND OF = '" + ElComboBox3.Text + "' AND NI = '" + ElEntryBox1.Text + "'";
						val8.Open();
						int num6 = 0;
						MySqlCommand val9 = new MySqlCommand(text2, val8);
						val9.CommandType = CommandType.Text;
						MySqlDataReader val10 = val9.ExecuteReader();
						while (val10.Read())
						{
							num6 = Conversions.ToInteger(val10[0]);
						}
						((Component)(object)val9).Dispose();
						val10.Close();
						((DbDataReader)(object)val10).Dispose();
						val8.Close();
						((Component)(object)val8).Dispose();
						if (num6 == 0)
						{
							text2 = "INSERT INTO SABANAS (NO,NC,OF,NI) VALUES ('" + ElEntryBox1.Text + "','" + ElComboBox2.Text + "','" + ElComboBox3.Text + "','" + ElEntryBox1.Text + "')";
							val8.Open();
							MySqlCommand val11 = new MySqlCommand(text2, val8);
							val11.CommandType = CommandType.Text;
							val11.ExecuteNonQuery();
							((Component)(object)val11).Dispose();
							val8.Close();
							((Component)(object)val8).Dispose();
						}
						string text3 = Strings.Replace(ElEntryBox1.Text, "_", "*", 1, -1, (CompareMethod)0);
						object obj;
						if (!File.Exists(VARIABLES.Pat))
						{
							obj = File.CreateText(VARIABLES.Pat);
							object obj2 = obj;
							object[] array = new object[1] { text3 };
							object[] array2 = array;
							bool[] array3 = new bool[1] { true };
							NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", array2, (string[])null, (Type[])null, array3, true);
							if (array3[0])
							{
								text3 = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
							}
						}
						else
						{
							obj = File.AppendText(VARIABLES.Pat);
							object obj3 = obj;
							object[] array4 = new object[1] { text3 };
							object[] array5 = array4;
							bool[] array3 = new bool[1] { true };
							NewLateBinding.LateCall(obj3, (Type)null, "WriteLine", array5, (string[])null, (Type[])null, array3, true);
							if (array3[0])
							{
								text3 = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[0]), typeof(string));
							}
						}
						NewLateBinding.LateCall(obj, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
						int num7 = 0;
						int num8 = 1;
						int num11 = default(int);
						while (Operators.CompareString(Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
						{
							usedRange3.AutoFilter((object)2, (object)Strings.Replace(Conversions.ToString(usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), "*", "~*", 1, -1, (CompareMethod)0), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
							string text4 = fileNameWithoutExtension + " " + Conversions.ToString(num8);
							if (num7 == 60)
							{
								num8++;
								num7 = 1;
							}
							num7++;
							if (!File.Exists(VARIABLES.Pat))
							{
								obj = File.CreateText(VARIABLES.Pat);
								object obj4 = obj;
								object[] array = new object[1];
								object[] array6 = array;
								Range val12 = usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value];
								array6[0] = RuntimeHelpers.GetObjectValue(val12[(object)Missing.Value]);
								object[] array4 = array;
								object[] array7 = array4;
								bool[] array3 = new bool[1] { true };
								NewLateBinding.LateCall(obj4, (Type)null, "WriteLine", array7, (string[])null, (Type[])null, array3, true);
								if (array3[0])
								{
									val12[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array4[0]);
								}
							}
							else
							{
								obj = File.AppendText(VARIABLES.Pat);
								object obj5 = obj;
								object[] array = new object[1];
								object[] array8 = array;
								Range val12 = usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value];
								array8[0] = RuntimeHelpers.GetObjectValue(val12[(object)Missing.Value]);
								object[] array4 = array;
								object[] array9 = array4;
								bool[] array3 = new bool[1] { true };
								NewLateBinding.LateCall(obj5, (Type)null, "WriteLine", array9, (string[])null, (Type[])null, array3, true);
								if (array3[0])
								{
									val12[(object)Missing.Value] = RuntimeHelpers.GetObjectValue(array4[0]);
								}
							}
							NewLateBinding.LateCall(obj, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							MySqlConnection val13 = new MySqlConnection(VARIABLES.conn_string);
							text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT COUNT(*) FROM SABANAS WHERE NO = '" + ElEntryBox1.Text, "' AND  NC = '"), ElComboBox2.Text), "' AND OF = '"), ElComboBox3.Text), "' AND NI = '"), usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), (object)"'"));
							val13.Open();
							int num9 = 0;
							MySqlCommand val14 = new MySqlCommand(text2, val13);
							val14.CommandType = CommandType.Text;
							MySqlDataReader val15 = val14.ExecuteReader();
							while (val15.Read())
							{
								num9 = Conversions.ToInteger(val15[0]);
							}
							((Component)(object)val14).Dispose();
							val15.Close();
							((DbDataReader)(object)val15).Dispose();
							val13.Close();
							((Component)(object)val13).Dispose();
							if (num9 == 0)
							{
								text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO SABANAS (NO,NC,OF,NI) VALUES ('" + ElEntryBox1.Text, "','"), ElComboBox2.Text), "','"), ElComboBox3.Text), "','"), usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), (object)"')"));
								val13.Open();
								MySqlCommand val16 = new MySqlCommand(text2, val13);
								val16.CommandType = CommandType.Text;
								val16.ExecuteNonQuery();
								((Component)(object)val16).Dispose();
								val13.Close();
								((Component)(object)val13).Dispose();
							}
							text = "Celular";
							num2 = 0;
							num2 = (int)Math.Round(Conversion.Val((object)((double)usedRange3[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 10.0 - 1.0)));
							num5 = num2;
							int j = num;
							usedRange3.AutoFilter((object)6, (object)"S", (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
							num2 = 0;
							num2 = (int)Math.Round(Conversion.Val((object)((double)usedRange3[(object)"F1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 10.0 - 1.0)));
							usedRange3.AutoFilter((object)6, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
							num = Conversions.ToInteger(Conversions.ToString(usedRange3[(object)"B1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
							int num10 = num2;
							if (num10 == num5)
							{
								num11 = 1;
							}
							else if (num10 < (num5 & unchecked(0 - ((num2 > 0) ? 1 : 0))))
							{
								num11 = 3;
							}
							else if (num10 == 0)
							{
								num11 = 2;
							}
							for (; j <= num - 1; j++)
							{
								if (!File.Exists(VARIABLES.Path))
								{
									obj = File.CreateText(VARIABLES.Path);
									NewLateBinding.LateCall(obj, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(text + "\t", Conversions.ToString(num11)), "\t"), usedRange3[(object)("J" + Conversions.ToString(j)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), (object)text4), (object)'\t'), usedRange3[(object)("B" + Conversions.ToString(j)), (object)Missing.Value][(object)Missing.Value]) }, (string[])null, (Type[])null, (bool[])null, true);
								}
								else
								{
									obj = File.AppendText(VARIABLES.Path);
									NewLateBinding.LateCall(obj, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(text + "\t", Conversions.ToString(num11)), "\t"), usedRange3[(object)("J" + Conversions.ToString(j)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), (object)text4), (object)'\t'), usedRange3[(object)("B" + Conversions.ToString(j)), (object)Missing.Value][(object)Missing.Value]) }, (string[])null, (Type[])null, (bool[])null, true);
								}
								NewLateBinding.LateCall(obj, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							}
							usedRange3[(object)("B" + Conversions.ToString(num)), (object)Missing.Value].Select();
						}
						usedRange3.AutoFilter((object)2, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						((WindowsFormsApplicationBase)MyProject.Application).DoEvents();
						num = Conversions.ToInteger(Conversions.ToString(usedRange3[(object)"B1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
						usedRange3[(object)("J1:J" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value] = "";
						usedRange3[(object)"A:I", (object)Missing.Value].Select();
						usedRange3 = (Range)((_Application)val).Selection;
						usedRange3.Sort((object)usedRange3[(object)"G1", (object)Missing.Value], (XlSortOrder)1, (object)Missing.Value, (object)Missing.Value, (XlSortOrder)1, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
						usedRange3[(object)"G1", (object)Missing.Value].Select();
						num = 2;
						if (Strings.Len(RuntimeHelpers.GetObjectValue(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) != 0)
						{
							int num13 = default(int);
							while (Operators.CompareString(Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
							{
								usedRange3.AutoFilter((object)7, RuntimeHelpers.GetObjectValue(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
								int num12 = Strings.Len(Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]));
								string text5 = Conversions.ToString(usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]);
								int k = 1;
								string text6 = "";
								string text7 = "";
								for (; k <= num12; k++)
								{
									if (Operators.CompareString(text5.Substring(k - 1, 1), " ", false) == 0)
									{
										text6 = Strings.UCase(text5.Substring(0, k - 1));
										break;
									}
								}
								if (Operators.CompareString(text6, "", false) == 0)
								{
									text6 = text5;
								}
								MySqlConnection val17 = new MySqlConnection(VARIABLES.conn_string);
								text2 = "SELECT * FROM RDB WHERE NEMONICO = '" + text6 + "'";
								val17.Open();
								string text8 = "";
								MySqlCommand val18 = new MySqlCommand(text2, val17);
								val18.CommandType = CommandType.Text;
								MySqlDataReader val19 = val18.ExecuteReader();
								string text9 = Conversions.ToString(0);
								while (val19.Read())
								{
									text8 = Conversions.ToString(Operators.ConcatenateObject((object)(text8 + " "), val19[2]));
									text9 = Conversions.ToString(Conversions.ToDouble(text9) + 1.0);
									num13 = num;
								}
								((Component)(object)val18).Dispose();
								val19.Close();
								((DbDataReader)(object)val19).Dispose();
								val17.Close();
								((Component)(object)val17).Dispose();
								if (Conversions.ToDouble(text9) == 0.0)
								{
									text8 = "";
									k = Strings.Len(text6);
									text7 = text6.Substring(0, 2) + "1" + text6.Substring(2, k - 2);
									MySqlConnection val20 = new MySqlConnection(VARIABLES.conn_string);
									text2 = "SELECT * FROM RDB WHERE NEMONICO = '" + text7 + "'";
									val20.Open();
									MySqlCommand val21 = new MySqlCommand(text2, val20);
									val21.CommandType = CommandType.Text;
									MySqlDataReader val22 = val21.ExecuteReader();
									while (val22.Read())
									{
										text8 = Conversions.ToString(Operators.ConcatenateObject((object)(text8 + " "), val22[2]));
										text9 = Conversions.ToString(Conversions.ToDouble(text9) + 1.0);
									}
									num13 = num;
									((Component)(object)val21).Dispose();
									val22.Close();
									((DbDataReader)(object)val22).Dispose();
									val20.Close();
									((Component)(object)val20).Dispose();
								}
								if (!File.Exists(VARIABLES.carpeta))
								{
									obj = File.CreateText(VARIABLES.carpeta);
									object obj6 = obj;
									object[] array4 = new object[1] { text6 };
									object[] array10 = array4;
									bool[] array3 = new bool[1] { true };
									NewLateBinding.LateCall(obj6, (Type)null, "WriteLine", array10, (string[])null, (Type[])null, array3, true);
									if (array3[0])
									{
										text6 = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[0]), typeof(string));
									}
								}
								else
								{
									obj = File.AppendText(VARIABLES.carpeta);
									object obj7 = obj;
									object[] array4 = new object[1] { text6 };
									object[] array11 = array4;
									bool[] array3 = new bool[1] { true };
									NewLateBinding.LateCall(obj7, (Type)null, "WriteLine", array11, (string[])null, (Type[])null, array3, true);
									if (array3[0])
									{
										text6 = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[0]), typeof(string));
									}
								}
								NewLateBinding.LateCall(obj, (Type)null, "close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
								MySqlConnection val23 = new MySqlConnection(VARIABLES.conn_string);
								text2 = "SELECT COUNT(*) FROM CRDB WHERE NO = '" + ElEntryBox1.Text + "' AND  NC = '" + ElComboBox2.Text + "' AND OF = '" + ElComboBox3.Text + "' AND RD = '" + text6 + "'";
								val23.Open();
								int num14 = 0;
								MySqlCommand val24 = new MySqlCommand(text2, val23);
								val24.CommandType = CommandType.Text;
								MySqlDataReader val25 = val24.ExecuteReader();
								while (val25.Read())
								{
									num14 = Conversions.ToInteger(val25[0]);
								}
								((Component)(object)val24).Dispose();
								val25.Close();
								((DbDataReader)(object)val25).Dispose();
								val23.Close();
								((Component)(object)val23).Dispose();
								if (num14 == 0)
								{
									text2 = "INSERT INTO CRDB (NO,NC,OF,RD) VALUES ('" + ElEntryBox1.Text + "','" + ElComboBox2.Text + "','" + ElComboBox3.Text + "','" + text6 + "')";
									val23.Open();
									MySqlCommand val26 = new MySqlCommand(text2, val23);
									val26.CommandType = CommandType.Text;
									val26.ExecuteNonQuery();
									((Component)(object)val26).Dispose();
									val23.Close();
									((Component)(object)val23).Dispose();
								}
								num = Conversions.ToInteger(Conversions.ToString(usedRange3[(object)"G1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
								usedRange3[(object)("I" + Conversions.ToString(num13) + ":I" + Conversions.ToString(num - 1)), (object)Missing.Value][(object)Missing.Value] = text6;
								if (num13 != 0)
								{
									usedRange3[(object)("J" + Conversions.ToString(num13) + ":J" + Conversions.ToString(num - 1)), (object)Missing.Value][(object)Missing.Value] = text8;
									num13 = 0;
								}
								usedRange3[(object)("G" + Conversions.ToString(num)), (object)Missing.Value].Select();
							}
							usedRange3.AutoFilter((object)7, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						}
						usedRange3[(object)"I1", (object)Missing.Value][(object)Missing.Value] = "RDB";
						usedRange3[(object)"J1", (object)Missing.Value][(object)Missing.Value] = "DIRECCION";
						((_Application)val)[(object)"A:J", (object)Missing.Value].Select();
						NewLateBinding.LateCall(((_Application)val).Selection, (Type)null, "Autofilter", new object[0], (string[])null, (Type[])null, (bool[])null, true);
						usedRange3[(object)"A:J", (object)Missing.Value].Select();
						usedRange3 = (Range)((_Application)val).Selection;
						usedRange3.Sort((object)usedRange3[(object)"I1", (object)Missing.Value], (XlSortOrder)1, (object)Missing.Value, (object)Missing.Value, (XlSortOrder)1, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
						num = 2;
						while (Operators.CompareString(Conversions.ToString(usedRange3[(object)("I" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
						{
							usedRange3.AutoFilter((object)9, RuntimeHelpers.GetObjectValue(usedRange3[(object)("I" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
							int num15 = ((num != 2) ? ((int)Math.Round(Conversion.Val((object)((double)usedRange3[(object)"I1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 10.0 - 1.0)))) : ((int)Math.Round(Conversion.Val((object)((double)usedRange3[(object)"I1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 10.0 - 1.0)))));
							if (!File.Exists(VARIABLES.contrdb))
							{
								obj = File.CreateText(VARIABLES.contrdb);
								NewLateBinding.LateCall(obj, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(usedRange3[(object)("I" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value], (object)'\t'), (object)num15), (object)'\t'), usedRange3[(object)("J" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]) }, (string[])null, (Type[])null, (bool[])null, true);
							}
							else
							{
								obj = File.AppendText(VARIABLES.contrdb);
								NewLateBinding.LateCall(obj, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(usedRange3[(object)("I" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value], (object)'\t'), (object)num15), (object)'\t'), usedRange3[(object)("J" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]) }, (string[])null, (Type[])null, (bool[])null, true);
							}
							NewLateBinding.LateCall(obj, (Type)null, "close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							num = Conversions.ToInteger(Conversions.ToString(usedRange3[(object)"I1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
							usedRange3[(object)("I" + Conversions.ToString(num)), (object)Missing.Value].Select();
						}
						usedRange3.AutoFilter((object)9, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						NewLateBinding.LateCall(((_Application)val).Rows[(object)"1", (object)Missing.Value], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
						NewLateBinding.LateCall(((_Application)val).Rows[(object)"1", (object)Missing.Value], (Type)null, "Delete", new object[0], (string[])null, (Type[])null, (bool[])null, true);
						usedRange3[(object)"C1", (object)Missing.Value].Select();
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
				VARIABLES.CRUCES();
				((WindowsFormsApplicationBase)MyProject.Application).DoEvents();
				VARIABLES.CRUCESRDB();
				((WindowsFormsApplicationBase)MyProject.Application).DoEvents();
				VARIABLES.CERRAREXCEL();
				Close();
				MyProject.Forms.Form1.Refresh();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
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

	private void Form5_FormClosing(object sender, FormClosingEventArgs e)
	{
		decimal num = default(decimal);
		while (decimal.Compare(num, 1m) <= 0)
		{
			num = new decimal(Convert.ToDouble(num) + 0.05);
			MyProject.Forms.Form1.Opacity = Convert.ToDouble(num);
			MyProject.Forms.Form1.Refresh();
		}
	}

	private void GRAFICA_Load(object sender, EventArgs e)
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
