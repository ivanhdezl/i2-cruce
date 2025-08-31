using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Drawing;
using System.IO;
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
public class Form11 : Form
{
	private IContainer components;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("RichTextBox1")]
	private RichTextBox _RichTextBox1;

	[AccessedThroughProperty("ButtonX1")]
	private ButtonX _ButtonX1;

	[AccessedThroughProperty("ElEntryBox1")]
	private ELEntryBox _ElEntryBox1;

	[AccessedThroughProperty("ButtonX2")]
	private ButtonX _ButtonX2;

	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

	public string conection;

	public string @base;

	public string abonado;

	public string numero;

	public string edo;

	public MySqlDataReader dr1;

	private byte bndMov;

	private Point PuntoRef;

	internal virtual PictureBox PictureBox1
	{
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_PictureBox1 = value;
		}
	}

	internal virtual RichTextBox RichTextBox1
	{
		get
		{
			return _RichTextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_RichTextBox1 = value;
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

	internal virtual PictureBox PictureBox2
	{
		get
		{
			return _PictureBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			MouseEventHandler value2 = Form11_MouseMove;
			MouseEventHandler value3 = Form11_MouseDown;
			MouseEventHandler value4 = Form11_MouseUp;
			if (_PictureBox2 != null)
			{
				_PictureBox2.MouseMove -= value2;
				_PictureBox2.MouseDown -= value3;
				_PictureBox2.MouseUp -= value4;
			}
			_PictureBox2 = value;
			if (_PictureBox2 != null)
			{
				_PictureBox2.MouseMove += value2;
				_PictureBox2.MouseDown += value3;
				_PictureBox2.MouseUp += value4;
			}
		}
	}

	public Form11()
	{
		base.Load += Form11_Load;
		conection = new string(Conversions.ToCharArrayRankOne(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source='", VARIABLES.IPS), (object)"';Database=regional;User Id=root;Password=anubis")));
		bndMov = 0;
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
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(i2.Form11));
		this.RichTextBox1 = new System.Windows.Forms.RichTextBox();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.ButtonX1 = new ButtonX();
		this.ElEntryBox1 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ButtonX2 = new ButtonX();
		this.PictureBox2 = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
		this.SuspendLayout();
		this.RichTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		System.Windows.Forms.RichTextBox richTextBox = this.RichTextBox1;
		System.Drawing.Point location = new System.Drawing.Point(35, 73);
		richTextBox.Location = location;
		this.RichTextBox1.Name = "RichTextBox1";
		System.Windows.Forms.RichTextBox richTextBox2 = this.RichTextBox1;
		System.Drawing.Size size = new System.Drawing.Size(294, 120);
		richTextBox2.Size = size;
		this.RichTextBox1.TabIndex = 7;
		this.RichTextBox1.Text = "";
		this.PictureBox1.BackColor = System.Drawing.Color.Transparent;
		this.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.PictureBox1.Image = i2.My.Resources.Resources.TELMEX2;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(346, 87);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(91, 93);
		pictureBox2.Size = size;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox1.TabIndex = 0;
		this.PictureBox1.TabStop = false;
		((System.Windows.Forms.Control)(object)this.ButtonX1).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX1.ColorTable = (eButtonColor)3;
		this.ButtonX1.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX1.HoverImage");
		this.ButtonX1.Image = i2.My.Resources.Resources.goma;
		ButtonX buttonX = this.ButtonX1;
		size = new System.Drawing.Size(45, 40);
		buttonX.ImageFixedSize = size;
		ButtonX buttonX2 = this.ButtonX1;
		location = new System.Drawing.Point(60, 211);
		((System.Windows.Forms.Control)(object)buttonX2).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX1).Name = "ButtonX1";
		ButtonX buttonX3 = this.ButtonX1;
		size = new System.Drawing.Size(120, 51);
		((System.Windows.Forms.Control)(object)buttonX3).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX1).TabIndex = 9;
		this.ButtonX1.Text = "&LIMPIAR";
		this.ElEntryBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox1.CaptionStyle.TextStyle.Text = "ABONADO";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox = this.ElEntryBox1;
		location = new System.Drawing.Point(35, 28);
		elEntryBox.Location = location;
		this.ElEntryBox1.Name = "ElEntryBox1";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox2 = this.ElEntryBox1;
		size = new System.Drawing.Size(294, 25);
		elEntryBox2.Size = size;
		this.ElEntryBox1.TabIndex = 10;
		this.ElEntryBox1.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox1.Value = "";
		((System.Windows.Forms.Control)(object)this.ButtonX2).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX2.ColorTable = (eButtonColor)3;
		this.ButtonX2.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX2.HoverImage");
		this.ButtonX2.Image = i2.My.Resources.Resources.Vista__148_;
		ButtonX buttonX4 = this.ButtonX2;
		size = new System.Drawing.Size(45, 45);
		buttonX4.ImageFixedSize = size;
		ButtonX buttonX5 = this.ButtonX2;
		location = new System.Drawing.Point(200, 211);
		((System.Windows.Forms.Control)(object)buttonX5).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX2).Name = "ButtonX2";
		ButtonX buttonX6 = this.ButtonX2;
		size = new System.Drawing.Size(129, 51);
		((System.Windows.Forms.Control)(object)buttonX6).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX2).TabIndex = 11;
		this.ButtonX2.Text = "&SALIR";
		this.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.PictureBox2.Image = i2.My.Resources.Resources.fondo_mini;
		System.Windows.Forms.PictureBox pictureBox3 = this.PictureBox2;
		location = new System.Drawing.Point(-1, -1);
		pictureBox3.Location = location;
		this.PictureBox2.Name = "PictureBox2";
		System.Windows.Forms.PictureBox pictureBox4 = this.PictureBox2;
		size = new System.Drawing.Size(451, 276);
		pictureBox4.Size = size;
		this.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox2.TabIndex = 12;
		this.PictureBox2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		this.BackgroundImage = i2.My.Resources.Resources.fondo_mini;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		size = new System.Drawing.Size(450, 274);
		this.ClientSize = size;
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX2);
		this.Controls.Add(this.ElEntryBox1);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX1);
		this.Controls.Add(this.RichTextBox1);
		this.Controls.Add(this.PictureBox1);
		this.Controls.Add(this.PictureBox2);
		this.DoubleBuffered = true;
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "Form11";
		this.Opacity = 0.8;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "TELMEX";
		this.TransparencyKey = System.Drawing.Color.Gray;
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
		this.ResumeLayout(false);
	}

	private Image Bytes_Imagen(byte[] Imagen)
	{
		Image result;
		try
		{
			if (Imagen != null)
			{
				MemoryStream stream = new MemoryStream(Imagen);
				Image image = Image.FromStream(stream);
				result = image;
			}
			else
			{
				result = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void Form11_MouseDown(object sender, MouseEventArgs e)
	{
		bndMov = 1;
		PuntoRef = e.Location;
	}

	private void Form11_MouseMove(object sender, MouseEventArgs e)
	{
		checked
		{
			if (bndMov == 1)
			{
				if (e.Y > PuntoRef.Y)
				{
					Top = (int)Math.Round((double)Top + (double)(e.Y - PuntoRef.Y) / 2.0);
				}
				else if (e.Y < PuntoRef.Y)
				{
					Top = (int)Math.Round((double)Top - (double)(PuntoRef.Y - e.Y) / 2.0);
				}
				if (e.X > PuntoRef.X)
				{
					Left = (int)Math.Round((double)Left + (double)(e.X - PuntoRef.X) / 2.0);
				}
				else if (e.X < PuntoRef.X)
				{
					Left = (int)Math.Round((double)Left - (double)(PuntoRef.X - e.X) / 2.0);
				}
			}
		}
	}

	private void Form11_MouseUp(object sender, MouseEventArgs e)
	{
		bndMov = 0;
	}

	private void ElEntryBox1_KeyPress(object sender, KeyPressEventArgs e)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		if (e.KeyChar != '\r')
		{
			return;
		}
		e.Handled = true;
		if (Versioned.IsNumeric((object)ElEntryBox1.Text))
		{
			RichTextBox1.Text = "";
			Refresh();
			if (Strings.Len(ElEntryBox1.Text) == 10)
			{
				MySqlConnection val = new MySqlConnection(conection);
				string text = "SELECT * FROM NUMEROS WHERE NUMERO =  '" + ElEntryBox1.Text.Substring(0, 6) + "' AND '" + ElEntryBox1.Text.Substring(6, 4) + "' >= NUM_INI AND '" + ElEntryBox1.Text.Substring(6, 4) + "' <= NUM_FIN";
				try
				{
					val.Open();
					if (val.State == ConnectionState.Open)
					{
						MySqlCommand val2 = new MySqlCommand(text, val);
						val2.CommandType = CommandType.Text;
						@base = "";
						MySqlDataReader val3 = val2.ExecuteReader();
						string text2 = default(string);
						while (val3.Read())
						{
							abonado = Conversions.ToString(val3[4]);
							text2 = Conversions.ToString(val3[5]);
							edo = Conversions.ToString(val3[6]);
						}
						((Component)(object)val2).Dispose();
						val3.Close();
						((DbDataReader)(object)val3).Dispose();
						val.Close();
						((Component)(object)val).Dispose();
						if (Operators.CompareString(text2, "TELMEX", false) == 0)
						{
							numero = Conversions.ToString(Conversion.Val(ElEntryBox1.Text));
							dbtelmex();
							return;
						}
						MessageBox.Show("EL NUMERO NO ES TELMEX", "TELMEX", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
						ElEntryBox1.Text = "";
						ElEntryBox1.Select();
						RichTextBox1.Text = "";
					}
					else
					{
						MessageBox.Show("NO HAY CONEXION CON LA BASE DE DATOS", "TELMEX", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
						ElEntryBox1.Text = "";
						ElEntryBox1.Select();
						RichTextBox1.Text = "";
						val.Close();
						((Component)(object)val).Dispose();
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					MessageBox.Show(ex2.Message);
					val.Close();
					((Component)(object)val).Dispose();
					ProjectData.ClearProjectError();
					return;
				}
			}
			MessageBox.Show("LA CAPTURA DEBE SER DE 10 DIGITOS", "TELMEX", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
			ElEntryBox1.Text = "";
			ElEntryBox1.Select();
			RichTextBox1.Text = "";
			PictureBox1.Image = null;
			PictureBox1.Visible = false;
		}
		else
		{
			MessageBox.Show("SOLO SE ACEPTAN NUMEROS", "TELMEX", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
			ElEntryBox1.Text = "";
			ElEntryBox1.Select();
			RichTextBox1.Text = "";
			PictureBox1.Image = null;
			PictureBox1.Visible = false;
		}
	}

	private void PROCESO()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Expected O, but got Unknown
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Expected O, but got Unknown
		MySqlConnection val = new MySqlConnection(conection);
		string text = "SELECT * FROM " + @base + " WHERE TELEFONO =  '" + ElEntryBox1.Text + "'";
		try
		{
			val.Open();
			MySqlCommand val2 = new MySqlCommand(text, val);
			val2.CommandType = CommandType.Text;
			MySqlDataReader val3 = val2.ExecuteReader();
			while (val3.Read())
			{
				RichTextBox1.Text = "NOMBRE: " + Strings.Trim(Conversions.ToString(val3[3])) + " " + Strings.Trim(Conversions.ToString(val3[1])) + " " + Strings.Trim(Conversions.ToString(val3[2])) + "\r";
				RichTextBox1.Text = RichTextBox1.Text + "DOMICILIO: " + Strings.Trim(Conversions.ToString(val3[4])) + "\r";
				RichTextBox1.Text = RichTextBox1.Text + "COLONIA: " + Strings.Trim(Conversions.ToString(val3[5])) + "\r";
				RichTextBox1.Text = RichTextBox1.Text + "MUNICIPIO: " + Strings.Trim(Conversions.ToString(val3[6])) + "\r";
				RichTextBox1.Text = RichTextBox1.Text + "C.P: " + Strings.Trim(Conversions.ToString(val3[8])) + "\r";
				RichTextBox1.Text = RichTextBox1.Text + "ENTIDAD: " + Strings.Trim(Conversions.ToString(val3[7])) + "\r";
			}
			((Component)(object)val2).Dispose();
			val3.Close();
			val.Close();
			((Component)(object)val).Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			val.Close();
			((Component)(object)val).Dispose();
			ProjectData.ClearProjectError();
		}
		if (Operators.CompareString(RichTextBox1.Text, "", false) != 0)
		{
			return;
		}
		string text2 = @base;
		if (Operators.CompareString(text2, "TELMEXICO", false) == 0)
		{
			@base = "TELMETRO";
		}
		else if (Operators.CompareString(text2, "TELMETRO", false) == 0)
		{
			@base = "TELMEXICO";
		}
		MySqlConnection val4 = new MySqlConnection(conection);
		text = "SELECT * FROM " + @base + " WHERE TELEFONO =  '" + ElEntryBox1.Text + "'";
		try
		{
			val4.Open();
			MySqlCommand val5 = new MySqlCommand(text, val4);
			val5.CommandType = CommandType.Text;
			MySqlDataReader val6 = val5.ExecuteReader();
			while (val6.Read())
			{
				RichTextBox1.Text = "NOMBRE: " + Strings.Trim(Conversions.ToString(val6[3])) + " " + Strings.Trim(Conversions.ToString(val6[1])) + " " + Strings.Trim(Conversions.ToString(val6[2])) + "\r";
				RichTextBox1.Text = RichTextBox1.Text + "DOMICILIO: " + Strings.Trim(Conversions.ToString(val6[4])) + "\r";
				RichTextBox1.Text = RichTextBox1.Text + "COLONIA: " + Strings.Trim(Conversions.ToString(val6[5])) + "\r";
				RichTextBox1.Text = RichTextBox1.Text + "MUNICIPIO: " + Strings.Trim(Conversions.ToString(val6[6])) + "\r";
				RichTextBox1.Text = RichTextBox1.Text + "C.P: " + Strings.Trim(Conversions.ToString(val6[8])) + "\r";
				RichTextBox1.Text = RichTextBox1.Text + "ENTIDAD: " + Strings.Trim(Conversions.ToString(val6[7])) + "\r";
			}
			((Component)(object)val5).Dispose();
			val6.Close();
			val4.Close();
			((Component)(object)val4).Dispose();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show(ex4.Message);
			val4.Close();
			((Component)(object)val4).Dispose();
			ProjectData.ClearProjectError();
		}
		if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
		{
			MessageBox.Show("NO SE ENCONTRO EL REGISTRO EN LA BASE DE TELMEX", "TELMEX", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
		}
	}

	private void dbtelmex()
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f84: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_1215: Unknown result type (might be due to invalid IL or missing references)
		//IL_1343: Unknown result type (might be due to invalid IL or missing references)
		//IL_144b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1553: Unknown result type (might be due to invalid IL or missing references)
		//IL_165b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1789: Unknown result type (might be due to invalid IL or missing references)
		//IL_1891: Unknown result type (might be due to invalid IL or missing references)
		//IL_1999: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1db9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_21d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_22db: Unknown result type (might be due to invalid IL or missing references)
		//IL_23e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_24e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_25ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_26f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_27fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2905: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e95: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_30a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_31ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_32b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3402: Unknown result type (might be due to invalid IL or missing references)
		//IL_350a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3612: Unknown result type (might be due to invalid IL or missing references)
		//IL_371a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3822: Unknown result type (might be due to invalid IL or missing references)
		//IL_392a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3db2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fe8: Unknown result type (might be due to invalid IL or missing references)
		//IL_4116: Unknown result type (might be due to invalid IL or missing references)
		//IL_421e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4326: Unknown result type (might be due to invalid IL or missing references)
		//IL_442e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4536: Unknown result type (might be due to invalid IL or missing references)
		//IL_463e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4746: Unknown result type (might be due to invalid IL or missing references)
		//IL_484b: Unknown result type (might be due to invalid IL or missing references)
		//IL_494d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c62: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e72: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5082: Unknown result type (might be due to invalid IL or missing references)
		//IL_518a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5292: Unknown result type (might be due to invalid IL or missing references)
		//IL_5397: Unknown result type (might be due to invalid IL or missing references)
		//IL_54e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_55ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_56f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_57ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_5907: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d43: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f73: Unknown result type (might be due to invalid IL or missing references)
		//IL_608b: Unknown result type (might be due to invalid IL or missing references)
		//IL_61a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_62b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_6422: Unknown result type (might be due to invalid IL or missing references)
		//IL_6546: Unknown result type (might be due to invalid IL or missing references)
		//IL_666a: Unknown result type (might be due to invalid IL or missing references)
		//IL_678b: Unknown result type (might be due to invalid IL or missing references)
		//IL_68cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b88: Unknown result type (might be due to invalid IL or missing references)
		//IL_6cac: Unknown result type (might be due to invalid IL or missing references)
		//IL_6dd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_6eca: Unknown result type (might be due to invalid IL or missing references)
		//IL_6feb: Unknown result type (might be due to invalid IL or missing references)
		//IL_710c: Unknown result type (might be due to invalid IL or missing references)
		//IL_7230: Unknown result type (might be due to invalid IL or missing references)
		//IL_7354: Unknown result type (might be due to invalid IL or missing references)
		//IL_7475: Unknown result type (might be due to invalid IL or missing references)
		//IL_75b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_7728: Unknown result type (might be due to invalid IL or missing references)
		//IL_784c: Unknown result type (might be due to invalid IL or missing references)
		//IL_7970: Unknown result type (might be due to invalid IL or missing references)
		//IL_7a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_7bb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_7cdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_7e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_7f24: Unknown result type (might be due to invalid IL or missing references)
		//IL_8048: Unknown result type (might be due to invalid IL or missing references)
		//IL_8169: Unknown result type (might be due to invalid IL or missing references)
		//IL_82d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_83fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_851f: Unknown result type (might be due to invalid IL or missing references)
		//IL_8640: Unknown result type (might be due to invalid IL or missing references)
		//IL_8782: Unknown result type (might be due to invalid IL or missing references)
		//IL_88f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_8a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_8b3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_8c5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_8dca: Unknown result type (might be due to invalid IL or missing references)
		//IL_8eee: Unknown result type (might be due to invalid IL or missing references)
		//IL_9012: Unknown result type (might be due to invalid IL or missing references)
		//IL_9136: Unknown result type (might be due to invalid IL or missing references)
		//IL_9257: Unknown result type (might be due to invalid IL or missing references)
		//IL_93c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_94e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_960d: Unknown result type (might be due to invalid IL or missing references)
		//IL_972e: Unknown result type (might be due to invalid IL or missing references)
		//IL_9870: Unknown result type (might be due to invalid IL or missing references)
		//IL_99e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_9b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_9c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_9d4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_9e6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_9fb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_a121: Unknown result type (might be due to invalid IL or missing references)
		//IL_a245: Unknown result type (might be due to invalid IL or missing references)
		//IL_a369: Unknown result type (might be due to invalid IL or missing references)
		//IL_a48d: Unknown result type (might be due to invalid IL or missing references)
		//IL_a5b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_a6d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_a7f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_a91d: Unknown result type (might be due to invalid IL or missing references)
		//IL_aa41: Unknown result type (might be due to invalid IL or missing references)
		//IL_ab65: Unknown result type (might be due to invalid IL or missing references)
		//IL_ac89: Unknown result type (might be due to invalid IL or missing references)
		//IL_adad: Unknown result type (might be due to invalid IL or missing references)
		//IL_aece: Unknown result type (might be due to invalid IL or missing references)
		//IL_b03c: Unknown result type (might be due to invalid IL or missing references)
		//IL_b160: Unknown result type (might be due to invalid IL or missing references)
		//IL_b281: Unknown result type (might be due to invalid IL or missing references)
		//IL_b3c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected O, but got Unknown
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Expected O, but got Unknown
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Expected O, but got Unknown
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Expected O, but got Unknown
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Expected O, but got Unknown
		//IL_0a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a55: Expected O, but got Unknown
		//IL_0b79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b80: Expected O, but got Unknown
		//IL_0a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7c: Expected O, but got Unknown
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Expected O, but got Unknown
		//IL_0fde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe5: Expected O, but got Unknown
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Expected O, but got Unknown
		//IL_111f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1126: Expected O, but got Unknown
		//IL_1005: Unknown result type (might be due to invalid IL or missing references)
		//IL_100c: Expected O, but got Unknown
		//IL_0bc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcf: Expected O, but got Unknown
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Expected O, but got Unknown
		//IL_0cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd7: Expected O, but got Unknown
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Expected O, but got Unknown
		//IL_116e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1175: Expected O, but got Unknown
		//IL_2b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b73: Expected O, but got Unknown
		//IL_0dd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddf: Expected O, but got Unknown
		//IL_0950: Unknown result type (might be due to invalid IL or missing references)
		//IL_0957: Expected O, but got Unknown
		//IL_2c97: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c9e: Expected O, but got Unknown
		//IL_2b93: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b9a: Expected O, but got Unknown
		//IL_0ee0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee7: Expected O, but got Unknown
		//IL_243e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2445: Expected O, but got Unknown
		//IL_129c: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a3: Expected O, but got Unknown
		//IL_330c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3313: Expected O, but got Unknown
		//IL_2546: Unknown result type (might be due to invalid IL or missing references)
		//IL_254d: Expected O, but got Unknown
		//IL_13a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ab: Expected O, but got Unknown
		//IL_3b91: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b98: Expected O, but got Unknown
		//IL_2ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ced: Expected O, but got Unknown
		//IL_264e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2655: Expected O, but got Unknown
		//IL_14ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b3: Expected O, but got Unknown
		//IL_3cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cc3: Expected O, but got Unknown
		//IL_3bb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bbf: Expected O, but got Unknown
		//IL_335b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3362: Expected O, but got Unknown
		//IL_2dee: Unknown result type (might be due to invalid IL or missing references)
		//IL_2df5: Expected O, but got Unknown
		//IL_2756: Unknown result type (might be due to invalid IL or missing references)
		//IL_275d: Expected O, but got Unknown
		//IL_15b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bb: Expected O, but got Unknown
		//IL_53f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_53f8: Expected O, but got Unknown
		//IL_3463: Unknown result type (might be due to invalid IL or missing references)
		//IL_346a: Expected O, but got Unknown
		//IL_2ef6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2efd: Expected O, but got Unknown
		//IL_285e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2865: Expected O, but got Unknown
		//IL_6312: Unknown result type (might be due to invalid IL or missing references)
		//IL_631b: Expected O, but got Unknown
		//IL_3d0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d12: Expected O, but got Unknown
		//IL_356b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3572: Expected O, but got Unknown
		//IL_2ffe: Unknown result type (might be due to invalid IL or missing references)
		//IL_3005: Expected O, but got Unknown
		//IL_2966: Unknown result type (might be due to invalid IL or missing references)
		//IL_296d: Expected O, but got Unknown
		//IL_212c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2133: Expected O, but got Unknown
		//IL_16e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e9: Expected O, but got Unknown
		//IL_67e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_67f2: Expected O, but got Unknown
		//IL_5440: Unknown result type (might be due to invalid IL or missing references)
		//IL_5447: Expected O, but got Unknown
		//IL_3e13: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e1a: Expected O, but got Unknown
		//IL_3673: Unknown result type (might be due to invalid IL or missing references)
		//IL_367a: Expected O, but got Unknown
		//IL_3106: Unknown result type (might be due to invalid IL or missing references)
		//IL_310d: Expected O, but got Unknown
		//IL_2a6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a75: Expected O, but got Unknown
		//IL_2234: Unknown result type (might be due to invalid IL or missing references)
		//IL_223b: Expected O, but got Unknown
		//IL_17ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f1: Expected O, but got Unknown
		//IL_692e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6937: Expected O, but got Unknown
		//IL_6816: Unknown result type (might be due to invalid IL or missing references)
		//IL_681f: Expected O, but got Unknown
		//IL_636b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6374: Expected O, but got Unknown
		//IL_5548: Unknown result type (might be due to invalid IL or missing references)
		//IL_554f: Expected O, but got Unknown
		//IL_377b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3782: Expected O, but got Unknown
		//IL_320e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3215: Expected O, but got Unknown
		//IL_233c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2343: Expected O, but got Unknown
		//IL_18f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f9: Expected O, but got Unknown
		//IL_74d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_74dc: Expected O, but got Unknown
		//IL_648f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6498: Expected O, but got Unknown
		//IL_5650: Unknown result type (might be due to invalid IL or missing references)
		//IL_5657: Expected O, but got Unknown
		//IL_49ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_49b2: Expected O, but got Unknown
		//IL_3f41: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f48: Expected O, but got Unknown
		//IL_3883: Unknown result type (might be due to invalid IL or missing references)
		//IL_388a: Expected O, but got Unknown
		//IL_19fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a01: Expected O, but got Unknown
		//IL_7618: Unknown result type (might be due to invalid IL or missing references)
		//IL_7621: Expected O, but got Unknown
		//IL_7500: Unknown result type (might be due to invalid IL or missing references)
		//IL_7509: Expected O, but got Unknown
		//IL_6987: Unknown result type (might be due to invalid IL or missing references)
		//IL_6990: Expected O, but got Unknown
		//IL_65b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_65bc: Expected O, but got Unknown
		//IL_5758: Unknown result type (might be due to invalid IL or missing references)
		//IL_575f: Expected O, but got Unknown
		//IL_4ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4aba: Expected O, but got Unknown
		//IL_398b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3992: Expected O, but got Unknown
		//IL_1b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b09: Expected O, but got Unknown
		//IL_81c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_81d0: Expected O, but got Unknown
		//IL_66d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_66e0: Expected O, but got Unknown
		//IL_5860: Unknown result type (might be due to invalid IL or missing references)
		//IL_5867: Expected O, but got Unknown
		//IL_4bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bc2: Expected O, but got Unknown
		//IL_48a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_48b0: Expected O, but got Unknown
		//IL_406f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4076: Expected O, but got Unknown
		//IL_3a93: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a9a: Expected O, but got Unknown
		//IL_1c0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c11: Expected O, but got Unknown
		//IL_869e: Unknown result type (might be due to invalid IL or missing references)
		//IL_86a7: Expected O, but got Unknown
		//IL_7671: Unknown result type (might be due to invalid IL or missing references)
		//IL_767a: Expected O, but got Unknown
		//IL_7055: Unknown result type (might be due to invalid IL or missing references)
		//IL_705e: Expected O, but got Unknown
		//IL_6ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ada: Expected O, but got Unknown
		//IL_5968: Unknown result type (might be due to invalid IL or missing references)
		//IL_596f: Expected O, but got Unknown
		//IL_4cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4cca: Expected O, but got Unknown
		//IL_4177: Unknown result type (might be due to invalid IL or missing references)
		//IL_417e: Expected O, but got Unknown
		//IL_1d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d19: Expected O, but got Unknown
		//IL_87e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_87ec: Expected O, but got Unknown
		//IL_86cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_86d4: Expected O, but got Unknown
		//IL_8220: Unknown result type (might be due to invalid IL or missing references)
		//IL_8229: Expected O, but got Unknown
		//IL_7795: Unknown result type (might be due to invalid IL or missing references)
		//IL_779e: Expected O, but got Unknown
		//IL_7179: Unknown result type (might be due to invalid IL or missing references)
		//IL_7182: Expected O, but got Unknown
		//IL_6bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_6bfe: Expected O, but got Unknown
		//IL_5a70: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a77: Expected O, but got Unknown
		//IL_4dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4dd2: Expected O, but got Unknown
		//IL_427f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4286: Expected O, but got Unknown
		//IL_1e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e21: Expected O, but got Unknown
		//IL_8cba: Unknown result type (might be due to invalid IL or missing references)
		//IL_8cc3: Expected O, but got Unknown
		//IL_8344: Unknown result type (might be due to invalid IL or missing references)
		//IL_834d: Expected O, but got Unknown
		//IL_78b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_78c2: Expected O, but got Unknown
		//IL_729d: Unknown result type (might be due to invalid IL or missing references)
		//IL_72a6: Expected O, but got Unknown
		//IL_6d19: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d22: Expected O, but got Unknown
		//IL_5b78: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b81: Expected O, but got Unknown
		//IL_4ed3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4eda: Expected O, but got Unknown
		//IL_4387: Unknown result type (might be due to invalid IL or missing references)
		//IL_438e: Expected O, but got Unknown
		//IL_1f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f29: Expected O, but got Unknown
		//IL_92b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_92be: Expected O, but got Unknown
		//IL_883c: Unknown result type (might be due to invalid IL or missing references)
		//IL_8845: Expected O, but got Unknown
		//IL_8468: Unknown result type (might be due to invalid IL or missing references)
		//IL_8471: Expected O, but got Unknown
		//IL_79dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_79e6: Expected O, but got Unknown
		//IL_73c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_73ca: Expected O, but got Unknown
		//IL_6e3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e46: Expected O, but got Unknown
		//IL_5c90: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c99: Expected O, but got Unknown
		//IL_4fdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fe2: Expected O, but got Unknown
		//IL_448f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4496: Expected O, but got Unknown
		//IL_202a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2031: Expected O, but got Unknown
		//IL_978c: Unknown result type (might be due to invalid IL or missing references)
		//IL_9795: Expected O, but got Unknown
		//IL_8d13: Unknown result type (might be due to invalid IL or missing references)
		//IL_8d1c: Expected O, but got Unknown
		//IL_8960: Unknown result type (might be due to invalid IL or missing references)
		//IL_8969: Expected O, but got Unknown
		//IL_858c: Unknown result type (might be due to invalid IL or missing references)
		//IL_8595: Expected O, but got Unknown
		//IL_7b01: Unknown result type (might be due to invalid IL or missing references)
		//IL_7b0a: Expected O, but got Unknown
		//IL_6f37: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f40: Expected O, but got Unknown
		//IL_5da8: Unknown result type (might be due to invalid IL or missing references)
		//IL_5db1: Expected O, but got Unknown
		//IL_50e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_50ea: Expected O, but got Unknown
		//IL_4597: Unknown result type (might be due to invalid IL or missing references)
		//IL_459e: Expected O, but got Unknown
		//IL_98d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_98da: Expected O, but got Unknown
		//IL_97b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_97c2: Expected O, but got Unknown
		//IL_930e: Unknown result type (might be due to invalid IL or missing references)
		//IL_9317: Expected O, but got Unknown
		//IL_8e37: Unknown result type (might be due to invalid IL or missing references)
		//IL_8e40: Expected O, but got Unknown
		//IL_8a84: Unknown result type (might be due to invalid IL or missing references)
		//IL_8a8d: Expected O, but got Unknown
		//IL_7c25: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c2e: Expected O, but got Unknown
		//IL_5ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ec9: Expected O, but got Unknown
		//IL_51eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_51f2: Expected O, but got Unknown
		//IL_469f: Unknown result type (might be due to invalid IL or missing references)
		//IL_46a6: Expected O, but got Unknown
		//IL_9ecc: Unknown result type (might be due to invalid IL or missing references)
		//IL_9ed5: Expected O, but got Unknown
		//IL_9432: Unknown result type (might be due to invalid IL or missing references)
		//IL_943b: Expected O, but got Unknown
		//IL_8f5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_8f64: Expected O, but got Unknown
		//IL_8ba8: Unknown result type (might be due to invalid IL or missing references)
		//IL_8bb1: Expected O, but got Unknown
		//IL_7d49: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d52: Expected O, but got Unknown
		//IL_5fd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fe1: Expected O, but got Unknown
		//IL_52f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_52fa: Expected O, but got Unknown
		//IL_47a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_47ae: Expected O, but got Unknown
		//IL_a011: Unknown result type (might be due to invalid IL or missing references)
		//IL_a01a: Expected O, but got Unknown
		//IL_9ef9: Unknown result type (might be due to invalid IL or missing references)
		//IL_9f02: Expected O, but got Unknown
		//IL_992a: Unknown result type (might be due to invalid IL or missing references)
		//IL_9933: Expected O, but got Unknown
		//IL_9556: Unknown result type (might be due to invalid IL or missing references)
		//IL_955f: Expected O, but got Unknown
		//IL_907f: Unknown result type (might be due to invalid IL or missing references)
		//IL_9088: Expected O, but got Unknown
		//IL_7e6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7e76: Expected O, but got Unknown
		//IL_60f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_60f9: Expected O, but got Unknown
		//IL_af2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_af35: Expected O, but got Unknown
		//IL_9a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_9a57: Expected O, but got Unknown
		//IL_967a: Unknown result type (might be due to invalid IL or missing references)
		//IL_9683: Expected O, but got Unknown
		//IL_91a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_91ac: Expected O, but got Unknown
		//IL_7f91: Unknown result type (might be due to invalid IL or missing references)
		//IL_7f9a: Expected O, but got Unknown
		//IL_6208: Unknown result type (might be due to invalid IL or missing references)
		//IL_6211: Expected O, but got Unknown
		//IL_b2df: Unknown result type (might be due to invalid IL or missing references)
		//IL_b2e8: Expected O, but got Unknown
		//IL_a06a: Unknown result type (might be due to invalid IL or missing references)
		//IL_a073: Expected O, but got Unknown
		//IL_9b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_9b7b: Expected O, but got Unknown
		//IL_80b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_80be: Expected O, but got Unknown
		//IL_b30c: Unknown result type (might be due to invalid IL or missing references)
		//IL_b315: Expected O, but got Unknown
		//IL_af85: Unknown result type (might be due to invalid IL or missing references)
		//IL_af8e: Expected O, but got Unknown
		//IL_a18e: Unknown result type (might be due to invalid IL or missing references)
		//IL_a197: Expected O, but got Unknown
		//IL_9c96: Unknown result type (might be due to invalid IL or missing references)
		//IL_9c9f: Expected O, but got Unknown
		//IL_b0a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_b0b2: Expected O, but got Unknown
		//IL_a2b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_a2bb: Expected O, but got Unknown
		//IL_9dba: Unknown result type (might be due to invalid IL or missing references)
		//IL_9dc3: Expected O, but got Unknown
		//IL_b1cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_b1d6: Expected O, but got Unknown
		//IL_a3d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_a3df: Expected O, but got Unknown
		//IL_a4fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_a503: Expected O, but got Unknown
		//IL_a61e: Unknown result type (might be due to invalid IL or missing references)
		//IL_a627: Expected O, but got Unknown
		//IL_a742: Unknown result type (might be due to invalid IL or missing references)
		//IL_a74b: Expected O, but got Unknown
		//IL_a866: Unknown result type (might be due to invalid IL or missing references)
		//IL_a86f: Expected O, but got Unknown
		//IL_a98a: Unknown result type (might be due to invalid IL or missing references)
		//IL_a993: Expected O, but got Unknown
		//IL_aaae: Unknown result type (might be due to invalid IL or missing references)
		//IL_aab7: Expected O, but got Unknown
		//IL_abd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_abdb: Expected O, but got Unknown
		//IL_acf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_acff: Expected O, but got Unknown
		//IL_ae1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_ae23: Expected O, but got Unknown
		switch (Strings.Trim(edo))
		{
		case "AGS":
		{
			MySqlConnection val190 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=AGS;User Id=root;Password=anubis")));
			string text = "SELECT * FROM AGS WHERE TELEFONO = '" + numero + "'";
			try
			{
				val190.Open();
				MySqlCommand val191 = new MySqlCommand(text, val190);
				val191.CommandType = CommandType.Text;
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
				if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
				{
					RichTextBox1.Text = abonado;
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
		case "BC":
		{
			MySqlConnection val188 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=BC;User Id=root;Password=anubis")));
			string text = "SELECT * FROM BC WHERE TELEFONO = '" + numero + "'";
			try
			{
				val188.Open();
				MySqlCommand val189 = new MySqlCommand(text, val188);
				val189.CommandType = CommandType.Text;
				dr1 = val189.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val189).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val188.Close();
				((Component)(object)val188).Dispose();
				if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
				{
					RichTextBox1.Text = abonado;
				}
				break;
			}
			catch (Exception ex317)
			{
				ProjectData.SetProjectError(ex317);
				Exception ex318 = ex317;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex318.Message), (MsgBoxStyle)16, (object)null);
				val188.Close();
				((Component)(object)val188).Dispose();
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
			MySqlConnection val186 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=BCS;User Id=root;Password=anubis")));
			string text = "SELECT * FROM BCS WHERE TELEFONO = '" + numero + "'";
			try
			{
				val186.Open();
				MySqlCommand val187 = new MySqlCommand(text, val186);
				val187.CommandType = CommandType.Text;
				dr1 = val187.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val187).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val186.Close();
				((Component)(object)val186).Dispose();
				if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
				{
					RichTextBox1.Text = abonado;
				}
				break;
			}
			catch (Exception ex315)
			{
				ProjectData.SetProjectError(ex315);
				Exception ex316 = ex315;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex316.Message), (MsgBoxStyle)16, (object)null);
				val186.Close();
				((Component)(object)val186).Dispose();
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
			MySqlConnection val184 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=CAMP;User Id=root;Password=anubis")));
			string text = "SELECT * FROM CAMP WHERE TELEFONO = '" + numero + "'";
			try
			{
				val184.Open();
				MySqlCommand val185 = new MySqlCommand(text, val184);
				val185.CommandType = CommandType.Text;
				dr1 = val185.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val185).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val184.Close();
				((Component)(object)val184).Dispose();
				if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
				{
					RichTextBox1.Text = abonado;
				}
				break;
			}
			catch (Exception ex313)
			{
				ProjectData.SetProjectError(ex313);
				Exception ex314 = ex313;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex314.Message), (MsgBoxStyle)16, (object)null);
				val184.Close();
				((Component)(object)val184).Dispose();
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
			MySqlConnection val178 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=CHIH;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "61":
			{
				string text139 = "SELECT * FROM SU WHERE TELEFONO = '" + numero + "'";
				try
				{
					val178.Open();
					MySqlCommand val183 = new MySqlCommand(text139, val178);
					val183.CommandType = CommandType.Text;
					dr1 = val183.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val183).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val178.Close();
					((Component)(object)val178).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex311)
				{
					ProjectData.SetProjectError(ex311);
					Exception ex312 = ex311;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex312.Message), (MsgBoxStyle)16, (object)null);
					val178.Close();
					((Component)(object)val178).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "62":
			{
				string text138 = "SELECT * FROM SD WHERE TELEFONO = '" + numero + "'";
				try
				{
					val178.Open();
					MySqlCommand val182 = new MySqlCommand(text138, val178);
					val182.CommandType = CommandType.Text;
					dr1 = val182.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val182).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val178.Close();
					((Component)(object)val178).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex309)
				{
					ProjectData.SetProjectError(ex309);
					Exception ex310 = ex309;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex310.Message), (MsgBoxStyle)16, (object)null);
					val178.Close();
					((Component)(object)val178).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "63":
			{
				string text137 = "SELECT * FROM ST WHERE TELEFONO = '" + numero + "'";
				try
				{
					val178.Open();
					MySqlCommand val181 = new MySqlCommand(text137, val178);
					val181.CommandType = CommandType.Text;
					dr1 = val181.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val181).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val178.Close();
					((Component)(object)val178).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex307)
				{
					ProjectData.SetProjectError(ex307);
					Exception ex308 = ex307;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex308.Message), (MsgBoxStyle)16, (object)null);
					val178.Close();
					((Component)(object)val178).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "64":
			{
				string text136 = "SELECT * FROM SC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val178.Open();
					MySqlCommand val180 = new MySqlCommand(text136, val178);
					val180.CommandType = CommandType.Text;
					dr1 = val180.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val180).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val178.Close();
					((Component)(object)val178).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex305)
				{
					ProjectData.SetProjectError(ex305);
					Exception ex306 = ex305;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex306.Message), (MsgBoxStyle)16, (object)null);
					val178.Close();
					((Component)(object)val178).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "65":
			{
				string text135 = "SELECT * FROM SI WHERE TELEFONO = '" + numero + "'";
				try
				{
					val178.Open();
					MySqlCommand val179 = new MySqlCommand(text135, val178);
					val179.CommandType = CommandType.Text;
					dr1 = val179.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val179).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val178.Close();
					((Component)(object)val178).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex303)
				{
					ProjectData.SetProjectError(ex303);
					Exception ex304 = ex303;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex304.Message), (MsgBoxStyle)16, (object)null);
					val178.Close();
					((Component)(object)val178).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			}
			break;
		}
		case "CHIS":
		{
			MySqlConnection val176 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=CHIS;User Id=root;Password=anubis")));
			string text = "SELECT * FROM CHIS WHERE TELEFONO = '" + numero + "'";
			try
			{
				val176.Open();
				MySqlCommand val177 = new MySqlCommand(text, val176);
				val177.CommandType = CommandType.Text;
				dr1 = val177.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val177).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val176.Close();
				((Component)(object)val176).Dispose();
				if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
				{
					RichTextBox1.Text = abonado;
				}
				break;
			}
			catch (Exception ex301)
			{
				ProjectData.SetProjectError(ex301);
				Exception ex302 = ex301;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex302.Message), (MsgBoxStyle)16, (object)null);
				val176.Close();
				((Component)(object)val176).Dispose();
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
			MySqlConnection val171 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=COAH;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "67":
			{
				string text134 = "SELECT * FROM SS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val171.Open();
					MySqlCommand val175 = new MySqlCommand(text134, val171);
					val175.CommandType = CommandType.Text;
					dr1 = val175.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val175).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val171.Close();
					((Component)(object)val171).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex299)
				{
					ProjectData.SetProjectError(ex299);
					Exception ex300 = ex299;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex300.Message), (MsgBoxStyle)16, (object)null);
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
			case "84":
			{
				string text133 = "SELECT * FROM OC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val171.Open();
					MySqlCommand val174 = new MySqlCommand(text133, val171);
					val174.CommandType = CommandType.Text;
					dr1 = val174.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val174).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val171.Close();
					((Component)(object)val171).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex297)
				{
					ProjectData.SetProjectError(ex297);
					Exception ex298 = ex297;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex298.Message), (MsgBoxStyle)16, (object)null);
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
			case "86":
			{
				string text132 = "SELECT * FROM OS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val171.Open();
					MySqlCommand val173 = new MySqlCommand(text132, val171);
					val173.CommandType = CommandType.Text;
					dr1 = val173.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val173).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val171.Close();
					((Component)(object)val171).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex295)
				{
					ProjectData.SetProjectError(ex295);
					Exception ex296 = ex295;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex296.Message), (MsgBoxStyle)16, (object)null);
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
			case "87":
			{
				string text131 = "SELECT * FROM OI WHERE TELEFONO = '" + numero + "'";
				try
				{
					val171.Open();
					MySqlCommand val172 = new MySqlCommand(text131, val171);
					val172.CommandType = CommandType.Text;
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
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex293)
				{
					ProjectData.SetProjectError(ex293);
					Exception ex294 = ex293;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex294.Message), (MsgBoxStyle)16, (object)null);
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
			}
			break;
		}
		case "COL":
		{
			MySqlConnection val169 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=COL;User Id=root;Password=anubis")));
			string text = "SELECT * FROM COL WHERE TELEFONO = '" + numero + "'";
			try
			{
				val169.Open();
				MySqlCommand val170 = new MySqlCommand(text, val169);
				val170.CommandType = CommandType.Text;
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
				if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
				{
					RichTextBox1.Text = abonado;
				}
				break;
			}
			catch (Exception ex291)
			{
				ProjectData.SetProjectError(ex291);
				Exception ex292 = ex291;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex292.Message), (MsgBoxStyle)16, (object)null);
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
		case "DF":
		case "MEX":
		{
			string text114 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source='", VARIABLES.IPS), (object)"';Database=metropolitano;User Id=root;Password=anubis"));
			MySqlConnection val143 = new MySqlConnection(text114);
			switch (numero.Substring(0, 2))
			{
			case "42":
			{
				string text130 = "SELECT * FROM CD WHERE TELEFONO = '" + numero + "'";
				try
				{
					val143.Open();
					MySqlCommand val168 = new MySqlCommand(text130, val143);
					val168.CommandType = CommandType.Text;
					dr1 = val168.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val168).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val143.Close();
					((Component)(object)val143).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex289)
				{
					ProjectData.SetProjectError(ex289);
					Exception ex290 = ex289;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex290.Message), (MsgBoxStyle)16, (object)null);
					val143.Close();
					((Component)(object)val143).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "55":
				switch (numero.Substring(0, 3))
				{
				case "551":
				{
					string text129 = "SELECT * FROM CCU WHERE TELEFONO LIKE '" + numero + "'";
					try
					{
						val143.Open();
						MySqlCommand val167 = new MySqlCommand(text129, val143);
						val167.CommandType = CommandType.Text;
						dr1 = val167.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val167).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val143.Close();
						((Component)(object)val143).Dispose();
						if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
						{
							RichTextBox1.Text = abonado;
						}
						break;
					}
					catch (Exception ex287)
					{
						ProjectData.SetProjectError(ex287);
						Exception ex288 = ex287;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex288.Message), (MsgBoxStyle)16, (object)null);
						val143.Close();
						((Component)(object)val143).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				case "552":
				{
					string text128 = "SELECT * FROM CCD WHERE TELEFONO = '" + numero + "'";
					try
					{
						val143.Open();
						MySqlCommand val166 = new MySqlCommand(text128, val143);
						val166.CommandType = CommandType.Text;
						dr1 = val166.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val166).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val143.Close();
						((Component)(object)val143).Dispose();
						if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
						{
							RichTextBox1.Text = abonado;
						}
						break;
					}
					catch (Exception ex285)
					{
						ProjectData.SetProjectError(ex285);
						Exception ex286 = ex285;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex286.Message), (MsgBoxStyle)16, (object)null);
						val143.Close();
						((Component)(object)val143).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				case "553":
				{
					string text127 = "SELECT * FROM CCT WHERE TELEFONO = '" + numero + "'";
					try
					{
						val143.Open();
						MySqlCommand val165 = new MySqlCommand(text127, val143);
						val165.CommandType = CommandType.Text;
						dr1 = val165.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val165).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val143.Close();
						((Component)(object)val143).Dispose();
						if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
						{
							RichTextBox1.Text = abonado;
						}
						break;
					}
					catch (Exception ex283)
					{
						ProjectData.SetProjectError(ex283);
						Exception ex284 = ex283;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex284.Message), (MsgBoxStyle)16, (object)null);
						val143.Close();
						((Component)(object)val143).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				case "554":
				{
					string text126 = "SELECT * FROM CCC WHERE TELEFONO = '" + numero + "'";
					try
					{
						val143.Open();
						MySqlCommand val164 = new MySqlCommand(text126, val143);
						val164.CommandType = CommandType.Text;
						dr1 = val164.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val164).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val143.Close();
						((Component)(object)val143).Dispose();
						if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
						{
							RichTextBox1.Text = abonado;
						}
						break;
					}
					catch (Exception ex281)
					{
						ProjectData.SetProjectError(ex281);
						Exception ex282 = ex281;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex282.Message), (MsgBoxStyle)16, (object)null);
						val143.Close();
						((Component)(object)val143).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				case "555":
					switch (numero.Substring(0, 4))
					{
					case "5550":
					{
						string text125 = "SELECT * FROM CCCC WHERE TELEFONO = '" + numero + "'";
						try
						{
							val143.Open();
							MySqlCommand val163 = new MySqlCommand(text125, val143);
							val163.CommandType = CommandType.Text;
							dr1 = val163.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val163).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val143.Close();
							((Component)(object)val143).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex279)
						{
							ProjectData.SetProjectError(ex279);
							Exception ex280 = ex279;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex280.Message), (MsgBoxStyle)16, (object)null);
							val143.Close();
							((Component)(object)val143).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "5551":
					{
						string text125 = "SELECT * FROM CCCU WHERE TELEFONO = '" + numero + "'";
						try
						{
							val143.Open();
							MySqlCommand val162 = new MySqlCommand(text125, val143);
							val162.CommandType = CommandType.Text;
							dr1 = val162.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val162).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val143.Close();
							((Component)(object)val143).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex277)
						{
							ProjectData.SetProjectError(ex277);
							Exception ex278 = ex277;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex278.Message), (MsgBoxStyle)16, (object)null);
							val143.Close();
							((Component)(object)val143).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "5552":
					{
						string text125 = "SELECT * FROM CCCD WHERE TELEFONO = '" + numero + "'";
						try
						{
							val143.Open();
							MySqlCommand val161 = new MySqlCommand(text125, val143);
							val161.CommandType = CommandType.Text;
							dr1 = val161.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val161).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val143.Close();
							((Component)(object)val143).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex275)
						{
							ProjectData.SetProjectError(ex275);
							Exception ex276 = ex275;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex276.Message), (MsgBoxStyle)16, (object)null);
							val143.Close();
							((Component)(object)val143).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "5553":
					{
						string text125 = "SELECT * FROM CCCT WHERE TELEFONO = '" + numero + "'";
						try
						{
							val143.Open();
							MySqlCommand val160 = new MySqlCommand(text125, val143);
							val160.CommandType = CommandType.Text;
							dr1 = val160.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val160).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val143.Close();
							((Component)(object)val143).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex273)
						{
							ProjectData.SetProjectError(ex273);
							Exception ex274 = ex273;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex274.Message), (MsgBoxStyle)16, (object)null);
							val143.Close();
							((Component)(object)val143).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "5554":
					{
						string text125 = "SELECT * FROM CCCA WHERE TELEFONO = '" + numero + "'";
						try
						{
							val143.Open();
							MySqlCommand val159 = new MySqlCommand(text125, val143);
							val159.CommandType = CommandType.Text;
							dr1 = val159.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val159).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val143.Close();
							((Component)(object)val143).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex271)
						{
							ProjectData.SetProjectError(ex271);
							Exception ex272 = ex271;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex272.Message), (MsgBoxStyle)16, (object)null);
							val143.Close();
							((Component)(object)val143).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "5555":
					{
						string text125 = "SELECT * FROM CCCO WHERE TELEFONO = '" + numero + "'";
						try
						{
							val143.Open();
							MySqlCommand val158 = new MySqlCommand(text125, val143);
							val158.CommandType = CommandType.Text;
							dr1 = val158.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val158).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val143.Close();
							((Component)(object)val143).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex269)
						{
							ProjectData.SetProjectError(ex269);
							Exception ex270 = ex269;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex270.Message), (MsgBoxStyle)16, (object)null);
							val143.Close();
							((Component)(object)val143).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "5556":
					{
						string text125 = "SELECT * FROM CCCS WHERE TELEFONO = '" + numero + "'";
						try
						{
							val143.Open();
							MySqlCommand val157 = new MySqlCommand(text125, val143);
							val157.CommandType = CommandType.Text;
							dr1 = val157.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val157).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val143.Close();
							((Component)(object)val143).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex267)
						{
							ProjectData.SetProjectError(ex267);
							Exception ex268 = ex267;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex268.Message), (MsgBoxStyle)16, (object)null);
							val143.Close();
							((Component)(object)val143).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "5557":
					{
						string text125 = "SELECT * FROM CCCI WHERE TELEFONO = '" + numero + "'";
						try
						{
							val143.Open();
							MySqlCommand val156 = new MySqlCommand(text125, val143);
							val156.CommandType = CommandType.Text;
							dr1 = val156.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val156).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val143.Close();
							((Component)(object)val143).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex265)
						{
							ProjectData.SetProjectError(ex265);
							Exception ex266 = ex265;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex266.Message), (MsgBoxStyle)16, (object)null);
							val143.Close();
							((Component)(object)val143).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "5558":
					{
						string text125 = "SELECT * FROM CCCH WHERE TELEFONO = '" + numero + "'";
						try
						{
							val143.Open();
							MySqlCommand val155 = new MySqlCommand(text125, val143);
							val155.CommandType = CommandType.Text;
							dr1 = val155.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val155).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val143.Close();
							((Component)(object)val143).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex263)
						{
							ProjectData.SetProjectError(ex263);
							Exception ex264 = ex263;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex264.Message), (MsgBoxStyle)16, (object)null);
							val143.Close();
							((Component)(object)val143).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "5559":
					{
						string text125 = "SELECT * FROM CCCN WHERE TELEFONO = '" + numero + "'";
						try
						{
							val143.Open();
							MySqlCommand val154 = new MySqlCommand(text125, val143);
							val154.CommandType = CommandType.Text;
							dr1 = val154.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val154).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val143.Close();
							((Component)(object)val143).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex261)
						{
							ProjectData.SetProjectError(ex261);
							Exception ex262 = ex261;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex262.Message), (MsgBoxStyle)16, (object)null);
							val143.Close();
							((Component)(object)val143).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					}
					break;
				case "556":
				{
					string text124 = "SELECT * FROM CCS WHERE TELEFONO = '" + numero + "'";
					try
					{
						val143.Open();
						MySqlCommand val153 = new MySqlCommand(text124, val143);
						val153.CommandType = CommandType.Text;
						dr1 = val153.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val153).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val143.Close();
						((Component)(object)val143).Dispose();
						if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
						{
							RichTextBox1.Text = abonado;
						}
						break;
					}
					catch (Exception ex259)
					{
						ProjectData.SetProjectError(ex259);
						Exception ex260 = ex259;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex260.Message), (MsgBoxStyle)16, (object)null);
						val143.Close();
						((Component)(object)val143).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				case "558":
				{
					string text123 = "SELECT * FROM CCH WHERE TELEFONO = '" + numero + "'";
					try
					{
						val143.Open();
						MySqlCommand val152 = new MySqlCommand(text123, val143);
						val152.CommandType = CommandType.Text;
						dr1 = val152.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val152).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val143.Close();
						((Component)(object)val143).Dispose();
						if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
						{
							RichTextBox1.Text = abonado;
						}
						break;
					}
					catch (Exception ex257)
					{
						ProjectData.SetProjectError(ex257);
						Exception ex258 = ex257;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex258.Message), (MsgBoxStyle)16, (object)null);
						val143.Close();
						((Component)(object)val143).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				case "559":
				{
					string text122 = "SELECT * FROM CCN WHERE TELEFONO = '" + numero + "'";
					try
					{
						val143.Open();
						MySqlCommand val151 = new MySqlCommand(text122, val143);
						val151.CommandType = CommandType.Text;
						dr1 = val151.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val151).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val143.Close();
						((Component)(object)val143).Dispose();
						if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
						{
							RichTextBox1.Text = abonado;
						}
						break;
					}
					catch (Exception ex255)
					{
						ProjectData.SetProjectError(ex255);
						Exception ex256 = ex255;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex256.Message), (MsgBoxStyle)16, (object)null);
						val143.Close();
						((Component)(object)val143).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				}
				break;
			case "58":
			{
				string text121 = "SELECT * FROM CH WHERE TELEFONO = '" + numero + "'";
				try
				{
					val143.Open();
					MySqlCommand val150 = new MySqlCommand(text121, val143);
					val150.CommandType = CommandType.Text;
					dr1 = val150.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val150).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val143.Close();
					((Component)(object)val143).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex253)
				{
					ProjectData.SetProjectError(ex253);
					Exception ex254 = ex253;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex254.Message), (MsgBoxStyle)16, (object)null);
					val143.Close();
					((Component)(object)val143).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "59":
			{
				string text120 = "SELECT * FROM CN WHERE TELEFONO = '" + numero + "'";
				try
				{
					val143.Open();
					MySqlCommand val149 = new MySqlCommand(text120, val143);
					val149.CommandType = CommandType.Text;
					dr1 = val149.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val149).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val143.Close();
					((Component)(object)val143).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex251)
				{
					ProjectData.SetProjectError(ex251);
					Exception ex252 = ex251;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex252.Message), (MsgBoxStyle)16, (object)null);
					val143.Close();
					((Component)(object)val143).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "71":
			{
				string text119 = "SELECT * FROM SU WHERE TELEFONO = '" + numero + "'";
				try
				{
					val143.Open();
					MySqlCommand val148 = new MySqlCommand(text119, val143);
					val148.CommandType = CommandType.Text;
					dr1 = val148.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val148).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val143.Close();
					((Component)(object)val143).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex249)
				{
					ProjectData.SetProjectError(ex249);
					Exception ex250 = ex249;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex250.Message), (MsgBoxStyle)16, (object)null);
					val143.Close();
					((Component)(object)val143).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "72":
			{
				string text118 = "SELECT * FROM SD WHERE TELEFONO = '" + numero + "'";
				try
				{
					val143.Open();
					MySqlCommand val147 = new MySqlCommand(text118, val143);
					val147.CommandType = CommandType.Text;
					dr1 = val147.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val147).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val143.Close();
					((Component)(object)val143).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex247)
				{
					ProjectData.SetProjectError(ex247);
					Exception ex248 = ex247;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex248.Message), (MsgBoxStyle)16, (object)null);
					val143.Close();
					((Component)(object)val143).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "74":
			{
				string text117 = "SELECT * FROM SC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val143.Open();
					MySqlCommand val146 = new MySqlCommand(text117, val143);
					val146.CommandType = CommandType.Text;
					dr1 = val146.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val146).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val143.Close();
					((Component)(object)val143).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex245)
				{
					ProjectData.SetProjectError(ex245);
					Exception ex246 = ex245;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex246.Message), (MsgBoxStyle)16, (object)null);
					val143.Close();
					((Component)(object)val143).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "75":
			{
				string text116 = "SELECT * FROM SI WHERE TELEFONO = '" + numero + "'";
				try
				{
					val143.Open();
					MySqlCommand val145 = new MySqlCommand(text116, val143);
					val145.CommandType = CommandType.Text;
					dr1 = val145.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val145).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val143.Close();
					((Component)(object)val143).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex243)
				{
					ProjectData.SetProjectError(ex243);
					Exception ex244 = ex243;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex244.Message), (MsgBoxStyle)16, (object)null);
					val143.Close();
					((Component)(object)val143).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "76":
			{
				string text115 = "SELECT * FROM SS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val143.Open();
					MySqlCommand val144 = new MySqlCommand(text115, val143);
					val144.CommandType = CommandType.Text;
					dr1 = val144.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val144).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val143.Close();
					((Component)(object)val143).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex241)
				{
					ProjectData.SetProjectError(ex241);
					Exception ex242 = ex241;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex242.Message), (MsgBoxStyle)16, (object)null);
					val143.Close();
					((Component)(object)val143).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			}
			break;
		}
		case "DGO":
		{
			MySqlConnection val141 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=DGO;User Id=root;Password=anubis")));
			string text = "SELECT * FROM DGO WHERE TELEFONO = '" + numero + "'";
			try
			{
				val141.Open();
				MySqlCommand val142 = new MySqlCommand(text, val141);
				val142.CommandType = CommandType.Text;
				dr1 = val142.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val142).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val141.Close();
				((Component)(object)val141).Dispose();
				if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
				{
					RichTextBox1.Text = abonado;
				}
				break;
			}
			catch (Exception ex239)
			{
				ProjectData.SetProjectError(ex239);
				Exception ex240 = ex239;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex240.Message), (MsgBoxStyle)16, (object)null);
				val141.Close();
				((Component)(object)val141).Dispose();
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
			MySqlConnection val134 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=GRO;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "72":
			{
				string text113 = "SELECT * FROM SD WHERE TELEFONO = '" + numero + "'";
				try
				{
					val134.Open();
					MySqlCommand val140 = new MySqlCommand(text113, val134);
					val140.CommandType = CommandType.Text;
					dr1 = val140.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val140).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val134.Close();
					((Component)(object)val134).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex237)
				{
					ProjectData.SetProjectError(ex237);
					Exception ex238 = ex237;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex238.Message), (MsgBoxStyle)16, (object)null);
					val134.Close();
					((Component)(object)val134).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "73":
			{
				string text112 = "SELECT * FROM ST WHERE TELEFONO = '" + numero + "'";
				try
				{
					val134.Open();
					MySqlCommand val139 = new MySqlCommand(text112, val134);
					val139.CommandType = CommandType.Text;
					dr1 = val139.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val139).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val134.Close();
					((Component)(object)val134).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex235)
				{
					ProjectData.SetProjectError(ex235);
					Exception ex236 = ex235;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex236.Message), (MsgBoxStyle)16, (object)null);
					val134.Close();
					((Component)(object)val134).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "74":
			{
				string text111 = "SELECT * FROM SC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val134.Open();
					MySqlCommand val138 = new MySqlCommand(text111, val134);
					val138.CommandType = CommandType.Text;
					dr1 = val138.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val138).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val134.Close();
					((Component)(object)val134).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex233)
				{
					ProjectData.SetProjectError(ex233);
					Exception ex234 = ex233;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex234.Message), (MsgBoxStyle)16, (object)null);
					val134.Close();
					((Component)(object)val134).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "75":
			{
				string text110 = "SELECT * FROM SI WHERE TELEFONO = '" + numero + "'";
				try
				{
					val134.Open();
					MySqlCommand val137 = new MySqlCommand(text110, val134);
					val137.CommandType = CommandType.Text;
					dr1 = val137.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val137).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val134.Close();
					((Component)(object)val134).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex231)
				{
					ProjectData.SetProjectError(ex231);
					Exception ex232 = ex231;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex232.Message), (MsgBoxStyle)16, (object)null);
					val134.Close();
					((Component)(object)val134).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "76":
			{
				string text109 = "SELECT * FROM SS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val134.Open();
					MySqlCommand val136 = new MySqlCommand(text109, val134);
					val136.CommandType = CommandType.Text;
					dr1 = val136.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val136).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val134.Close();
					((Component)(object)val134).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex229)
				{
					ProjectData.SetProjectError(ex229);
					Exception ex230 = ex229;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex230.Message), (MsgBoxStyle)16, (object)null);
					val134.Close();
					((Component)(object)val134).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "78":
			{
				string text108 = "SELECT * FROM SO WHERE TELEFONO = '" + numero + "'";
				try
				{
					val134.Open();
					MySqlCommand val135 = new MySqlCommand(text108, val134);
					val135.CommandType = CommandType.Text;
					dr1 = val135.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val135).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val134.Close();
					((Component)(object)val134).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex227)
				{
					ProjectData.SetProjectError(ex227);
					Exception ex228 = ex227;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex228.Message), (MsgBoxStyle)16, (object)null);
					val134.Close();
					((Component)(object)val134).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			}
			break;
		}
		case "GTO":
		{
			MySqlConnection val125 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=GTO;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "35":
			{
				string text107 = "SELECT * FROM TC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val125.Open();
					MySqlCommand val133 = new MySqlCommand(text107, val125);
					val133.CommandType = CommandType.Text;
					dr1 = val133.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val133).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val125.Close();
					((Component)(object)val125).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex225)
				{
					ProjectData.SetProjectError(ex225);
					Exception ex226 = ex225;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex226.Message), (MsgBoxStyle)16, (object)null);
					val125.Close();
					((Component)(object)val125).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "41":
			{
				string text106 = "SELECT * FROM CU WHERE TELEFONO = '" + numero + "'";
				try
				{
					val125.Open();
					MySqlCommand val132 = new MySqlCommand(text106, val125);
					val132.CommandType = CommandType.Text;
					dr1 = val132.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val132).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val125.Close();
					((Component)(object)val125).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex223)
				{
					ProjectData.SetProjectError(ex223);
					Exception ex224 = ex223;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex224.Message), (MsgBoxStyle)16, (object)null);
					val125.Close();
					((Component)(object)val125).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "42":
			{
				string text105 = "SELECT * FROM CD WHERE TELEFONO = '" + numero + "'";
				try
				{
					val125.Open();
					MySqlCommand val131 = new MySqlCommand(text105, val125);
					val131.CommandType = CommandType.Text;
					dr1 = val131.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val131).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val125.Close();
					((Component)(object)val125).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex221)
				{
					ProjectData.SetProjectError(ex221);
					Exception ex222 = ex221;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex222.Message), (MsgBoxStyle)16, (object)null);
					val125.Close();
					((Component)(object)val125).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "43":
			{
				string text104 = "SELECT * FROM CT WHERE TELEFONO = '" + numero + "'";
				try
				{
					val125.Open();
					MySqlCommand val130 = new MySqlCommand(text104, val125);
					val130.CommandType = CommandType.Text;
					dr1 = val130.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val130).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val125.Close();
					((Component)(object)val125).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex219)
				{
					ProjectData.SetProjectError(ex219);
					Exception ex220 = ex219;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex220.Message), (MsgBoxStyle)16, (object)null);
					val125.Close();
					((Component)(object)val125).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "44":
			{
				string text103 = "SELECT * FROM CC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val125.Open();
					MySqlCommand val129 = new MySqlCommand(text103, val125);
					val129.CommandType = CommandType.Text;
					dr1 = val129.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val129).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val125.Close();
					((Component)(object)val125).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex217)
				{
					ProjectData.SetProjectError(ex217);
					Exception ex218 = ex217;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex218.Message), (MsgBoxStyle)16, (object)null);
					val125.Close();
					((Component)(object)val125).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "45":
			{
				string text102 = "SELECT * FROM CI WHERE TELEFONO = '" + numero + "'";
				try
				{
					val125.Open();
					MySqlCommand val128 = new MySqlCommand(text102, val125);
					val128.CommandType = CommandType.Text;
					dr1 = val128.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val128).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val125.Close();
					((Component)(object)val125).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex215)
				{
					ProjectData.SetProjectError(ex215);
					Exception ex216 = ex215;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex216.Message), (MsgBoxStyle)16, (object)null);
					val125.Close();
					((Component)(object)val125).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "46":
			{
				string text101 = "SELECT * FROM CS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val125.Open();
					MySqlCommand val127 = new MySqlCommand(text101, val125);
					val127.CommandType = CommandType.Text;
					dr1 = val127.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val127).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val125.Close();
					((Component)(object)val125).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex213)
				{
					ProjectData.SetProjectError(ex213);
					Exception ex214 = ex213;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex214.Message), (MsgBoxStyle)16, (object)null);
					val125.Close();
					((Component)(object)val125).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "47":
			{
				string text100 = "SELECT * FROM CE WHERE TELEFONO = '" + numero + "'";
				try
				{
					val125.Open();
					MySqlCommand val126 = new MySqlCommand(text100, val125);
					val126.CommandType = CommandType.Text;
					dr1 = val126.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val126).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val125.Close();
					((Component)(object)val125).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex211)
				{
					ProjectData.SetProjectError(ex211);
					Exception ex212 = ex211;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex212.Message), (MsgBoxStyle)16, (object)null);
					val125.Close();
					((Component)(object)val125).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			}
			break;
		}
		case "HGO":
		{
			MySqlConnection val123 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=HGO;User Id=root;Password=anubis")));
			string text = "SELECT * FROM HGO WHERE TELEFONO = '" + numero + "'";
			try
			{
				val123.Open();
				MySqlCommand val124 = new MySqlCommand(text, val123);
				val124.CommandType = CommandType.Text;
				dr1 = val124.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val124).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val123.Close();
				((Component)(object)val123).Dispose();
				if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
				{
					RichTextBox1.Text = abonado;
				}
				break;
			}
			catch (Exception ex209)
			{
				ProjectData.SetProjectError(ex209);
				Exception ex210 = ex209;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex210.Message), (MsgBoxStyle)16, (object)null);
				val123.Close();
				((Component)(object)val123).Dispose();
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
			MySqlConnection val100 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=JAL;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "31":
			{
				string text99 = "SELECT * FROM TU WHERE TELEFONO = '" + numero + "'";
				try
				{
					val100.Open();
					MySqlCommand val122 = new MySqlCommand(text99, val100);
					val122.CommandType = CommandType.Text;
					dr1 = val122.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val122).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val100.Close();
					((Component)(object)val100).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex207)
				{
					ProjectData.SetProjectError(ex207);
					Exception ex208 = ex207;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex208.Message), (MsgBoxStyle)16, (object)null);
					val100.Close();
					((Component)(object)val100).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "32":
			{
				string text98 = "SELECT * FROM TD WHERE TELEFONO = '" + numero + "'";
				try
				{
					val100.Open();
					MySqlCommand val121 = new MySqlCommand(text98, val100);
					val121.CommandType = CommandType.Text;
					dr1 = val121.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val121).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val100.Close();
					((Component)(object)val100).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex205)
				{
					ProjectData.SetProjectError(ex205);
					Exception ex206 = ex205;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex206.Message), (MsgBoxStyle)16, (object)null);
					val100.Close();
					((Component)(object)val100).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "33":
				switch (numero.Substring(0, 3))
				{
				case "331":
				{
					string text97 = "SELECT * FROM TTU WHERE TELEFONO = '" + numero + "'";
					try
					{
						val100.Open();
						MySqlCommand val120 = new MySqlCommand(text97, val100);
						val120.CommandType = CommandType.Text;
						dr1 = val120.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val120).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val100.Close();
						((Component)(object)val100).Dispose();
						if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
						{
							RichTextBox1.Text = abonado;
						}
						break;
					}
					catch (Exception ex203)
					{
						ProjectData.SetProjectError(ex203);
						Exception ex204 = ex203;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex204.Message), (MsgBoxStyle)16, (object)null);
						val100.Close();
						((Component)(object)val100).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				case "333":
					switch (numero.Substring(0, 4))
					{
					case "3331":
					{
						string text96 = "SELECT * FROM TTTU WHERE TELEFONO = '" + numero + "'";
						try
						{
							val100.Open();
							MySqlCommand val119 = new MySqlCommand(text96, val100);
							val119.CommandType = CommandType.Text;
							dr1 = val119.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val119).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val100.Close();
							((Component)(object)val100).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex201)
						{
							ProjectData.SetProjectError(ex201);
							Exception ex202 = ex201;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex202.Message), (MsgBoxStyle)16, (object)null);
							val100.Close();
							((Component)(object)val100).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "3332":
					{
						string text95 = "SELECT * FROM TTTD WHERE TELEFONO = '" + numero + "'";
						try
						{
							val100.Open();
							MySqlCommand val118 = new MySqlCommand(text95, val100);
							val118.CommandType = CommandType.Text;
							dr1 = val118.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val118).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val100.Close();
							((Component)(object)val100).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex199)
						{
							ProjectData.SetProjectError(ex199);
							Exception ex200 = ex199;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex200.Message), (MsgBoxStyle)16, (object)null);
							val100.Close();
							((Component)(object)val100).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "3333":
					{
						string text94 = "SELECT * FROM TTTT WHERE TELEFONO = '" + numero + "'";
						try
						{
							val100.Open();
							MySqlCommand val117 = new MySqlCommand(text94, val100);
							val117.CommandType = CommandType.Text;
							dr1 = val117.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val117).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val100.Close();
							((Component)(object)val100).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex197)
						{
							ProjectData.SetProjectError(ex197);
							Exception ex198 = ex197;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex198.Message), (MsgBoxStyle)16, (object)null);
							val100.Close();
							((Component)(object)val100).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "3334":
					{
						string text93 = "SELECT * FROM TTTC WHERE TELEFONO = '" + numero + "'";
						try
						{
							val100.Open();
							MySqlCommand val116 = new MySqlCommand(text93, val100);
							val116.CommandType = CommandType.Text;
							dr1 = val116.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val116).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val100.Close();
							((Component)(object)val100).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex195)
						{
							ProjectData.SetProjectError(ex195);
							Exception ex196 = ex195;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex196.Message), (MsgBoxStyle)16, (object)null);
							val100.Close();
							((Component)(object)val100).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "3336":
					{
						string text92 = "SELECT * FROM TTTS WHERE TELEFONO = '" + numero + "'";
						try
						{
							val100.Open();
							MySqlCommand val115 = new MySqlCommand(text92, val100);
							val115.CommandType = CommandType.Text;
							dr1 = val115.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val115).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val100.Close();
							((Component)(object)val100).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex193)
						{
							ProjectData.SetProjectError(ex193);
							Exception ex194 = ex193;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex194.Message), (MsgBoxStyle)16, (object)null);
							val100.Close();
							((Component)(object)val100).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "3337":
					{
						string text91 = "SELECT * FROM TTTI WHERE TELEFONO = '" + numero + "'";
						try
						{
							val100.Open();
							MySqlCommand val114 = new MySqlCommand(text91, val100);
							val114.CommandType = CommandType.Text;
							dr1 = val114.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val114).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val100.Close();
							((Component)(object)val100).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex191)
						{
							ProjectData.SetProjectError(ex191);
							Exception ex192 = ex191;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex192.Message), (MsgBoxStyle)16, (object)null);
							val100.Close();
							((Component)(object)val100).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "3338":
					{
						string text90 = "SELECT * FROM TTTO WHERE TELEFONO = '" + numero + "'";
						try
						{
							val100.Open();
							MySqlCommand val113 = new MySqlCommand(text90, val100);
							val113.CommandType = CommandType.Text;
							dr1 = val113.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val113).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val100.Close();
							((Component)(object)val100).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex189)
						{
							ProjectData.SetProjectError(ex189);
							Exception ex190 = ex189;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex190.Message), (MsgBoxStyle)16, (object)null);
							val100.Close();
							((Component)(object)val100).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					case "3339":
					{
						string text89 = "SELECT * FROM TTTN WHERE TELEFONO = '" + numero + "'";
						try
						{
							val100.Open();
							MySqlCommand val112 = new MySqlCommand(text89, val100);
							val112.CommandType = CommandType.Text;
							dr1 = val112.ExecuteReader();
							while (dr1.Read())
							{
								abonar();
							}
							((Component)(object)val112).Dispose();
							dr1.Close();
							((DbDataReader)(object)dr1).Dispose();
							val100.Close();
							((Component)(object)val100).Dispose();
							if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
							{
								RichTextBox1.Text = abonado;
							}
							break;
						}
						catch (Exception ex187)
						{
							ProjectData.SetProjectError(ex187);
							Exception ex188 = ex187;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex188.Message), (MsgBoxStyle)16, (object)null);
							val100.Close();
							((Component)(object)val100).Dispose();
							Close();
							ProjectData.ClearProjectError();
							break;
						}
						finally
						{
						}
					}
					}
					break;
				case "339":
				{
					string text88 = "SELECT * FROM TTN WHERE TELEFONO = '" + numero + "'";
					try
					{
						val100.Open();
						MySqlCommand val111 = new MySqlCommand(text88, val100);
						val111.CommandType = CommandType.Text;
						dr1 = val111.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val111).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val100.Close();
						((Component)(object)val100).Dispose();
						if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
						{
							RichTextBox1.Text = abonado;
						}
						break;
					}
					catch (Exception ex185)
					{
						ProjectData.SetProjectError(ex185);
						Exception ex186 = ex185;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex186.Message), (MsgBoxStyle)16, (object)null);
						val100.Close();
						((Component)(object)val100).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				}
				break;
			case "34":
			{
				string text87 = "SELECT * FROM TC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val100.Open();
					MySqlCommand val110 = new MySqlCommand(text87, val100);
					val110.CommandType = CommandType.Text;
					dr1 = val110.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val110).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val100.Close();
					((Component)(object)val100).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex183)
				{
					ProjectData.SetProjectError(ex183);
					Exception ex184 = ex183;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex184.Message), (MsgBoxStyle)16, (object)null);
					val100.Close();
					((Component)(object)val100).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "35":
			{
				string text86 = "SELECT * FROM TI WHERE TELEFONO = '" + numero + "'";
				try
				{
					val100.Open();
					MySqlCommand val109 = new MySqlCommand(text86, val100);
					val109.CommandType = CommandType.Text;
					dr1 = val109.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val109).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val100.Close();
					((Component)(object)val100).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex181)
				{
					ProjectData.SetProjectError(ex181);
					Exception ex182 = ex181;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex182.Message), (MsgBoxStyle)16, (object)null);
					val100.Close();
					((Component)(object)val100).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "37":
			{
				string text85 = "SELECT * FROM TS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val100.Open();
					MySqlCommand val108 = new MySqlCommand(text85, val100);
					val108.CommandType = CommandType.Text;
					dr1 = val108.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val108).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val100.Close();
					((Component)(object)val100).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex179)
				{
					ProjectData.SetProjectError(ex179);
					Exception ex180 = ex179;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex180.Message), (MsgBoxStyle)16, (object)null);
					val100.Close();
					((Component)(object)val100).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "38":
			{
				string text84 = "SELECT * FROM TH WHERE TELEFONO = '" + numero + "'";
				try
				{
					val100.Open();
					MySqlCommand val107 = new MySqlCommand(text84, val100);
					val107.CommandType = CommandType.Text;
					dr1 = val107.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val107).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val100.Close();
					((Component)(object)val100).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex177)
				{
					ProjectData.SetProjectError(ex177);
					Exception ex178 = ex177;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex178.Message), (MsgBoxStyle)16, (object)null);
					val100.Close();
					((Component)(object)val100).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "39":
			{
				string text83 = "SELECT * FROM TN WHERE TELEFONO = '" + numero + "'";
				try
				{
					val100.Open();
					MySqlCommand val106 = new MySqlCommand(text83, val100);
					val106.CommandType = CommandType.Text;
					dr1 = val106.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val106).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val100.Close();
					((Component)(object)val100).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex175)
				{
					ProjectData.SetProjectError(ex175);
					Exception ex176 = ex175;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex176.Message), (MsgBoxStyle)16, (object)null);
					val100.Close();
					((Component)(object)val100).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "42":
			{
				string text82 = "SELECT * FROM CD WHERE TELEFONO = '" + numero + "'";
				try
				{
					val100.Open();
					MySqlCommand val105 = new MySqlCommand(text82, val100);
					val105.CommandType = CommandType.Text;
					dr1 = val105.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val105).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val100.Close();
					((Component)(object)val100).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex173)
				{
					ProjectData.SetProjectError(ex173);
					Exception ex174 = ex173;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex174.Message), (MsgBoxStyle)16, (object)null);
					val100.Close();
					((Component)(object)val100).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "43":
			{
				string text81 = "SELECT * FROM CT WHERE TELEFONO = '" + numero + "'";
				try
				{
					val100.Open();
					MySqlCommand val104 = new MySqlCommand(text81, val100);
					val104.CommandType = CommandType.Text;
					dr1 = val104.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val104).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val100.Close();
					((Component)(object)val100).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex171)
				{
					ProjectData.SetProjectError(ex171);
					Exception ex172 = ex171;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex172.Message), (MsgBoxStyle)16, (object)null);
					val100.Close();
					((Component)(object)val100).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "45":
			{
				string text80 = "SELECT * FROM CI WHERE TELEFONO = '" + numero + "'";
				try
				{
					val100.Open();
					MySqlCommand val103 = new MySqlCommand(text80, val100);
					val103.CommandType = CommandType.Text;
					dr1 = val103.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val103).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val100.Close();
					((Component)(object)val100).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex169)
				{
					ProjectData.SetProjectError(ex169);
					Exception ex170 = ex169;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex170.Message), (MsgBoxStyle)16, (object)null);
					val100.Close();
					((Component)(object)val100).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "47":
			{
				string text79 = "SELECT * FROM CS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val100.Open();
					MySqlCommand val102 = new MySqlCommand(text79, val100);
					val102.CommandType = CommandType.Text;
					dr1 = val102.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val102).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val100.Close();
					((Component)(object)val100).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex167)
				{
					ProjectData.SetProjectError(ex167);
					Exception ex168 = ex167;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex168.Message), (MsgBoxStyle)16, (object)null);
					val100.Close();
					((Component)(object)val100).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "49":
			{
				string text78 = "SELECT * FROM CN WHERE TELEFONO = '" + numero + "'";
				try
				{
					val100.Open();
					MySqlCommand val101 = new MySqlCommand(text78, val100);
					val101.CommandType = CommandType.Text;
					dr1 = val101.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val101).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val100.Close();
					((Component)(object)val100).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex165)
				{
					ProjectData.SetProjectError(ex165);
					Exception ex166 = ex165;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex166.Message), (MsgBoxStyle)16, (object)null);
					val100.Close();
					((Component)(object)val100).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			}
			break;
		}
		case "MICH":
		{
			MySqlConnection val85 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=MICH;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "31":
			{
				string text77 = "SELECT * FROM TU WHERE TELEFONO = '" + numero + "'";
				try
				{
					val85.Open();
					MySqlCommand val99 = new MySqlCommand(text77, val85);
					val99.CommandType = CommandType.Text;
					dr1 = val99.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val99).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val85.Close();
					((Component)(object)val85).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex163)
				{
					ProjectData.SetProjectError(ex163);
					Exception ex164 = ex163;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex164.Message), (MsgBoxStyle)16, (object)null);
					val85.Close();
					((Component)(object)val85).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "32":
			{
				string text76 = "SELECT * FROM TD WHERE TELEFONO = '" + numero + "'";
				try
				{
					val85.Open();
					MySqlCommand val98 = new MySqlCommand(text76, val85);
					val98.CommandType = CommandType.Text;
					dr1 = val98.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val98).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val85.Close();
					((Component)(object)val85).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex161)
				{
					ProjectData.SetProjectError(ex161);
					Exception ex162 = ex161;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex162.Message), (MsgBoxStyle)16, (object)null);
					val85.Close();
					((Component)(object)val85).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "35":
			{
				string text75 = "SELECT * FROM TC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val85.Open();
					MySqlCommand val97 = new MySqlCommand(text75, val85);
					val97.CommandType = CommandType.Text;
					dr1 = val97.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val97).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val85.Close();
					((Component)(object)val85).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex159)
				{
					ProjectData.SetProjectError(ex159);
					Exception ex160 = ex159;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex160.Message), (MsgBoxStyle)16, (object)null);
					val85.Close();
					((Component)(object)val85).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "38":
			{
				string text74 = "SELECT * FROM TH WHERE TELEFONO = '" + numero + "'";
				try
				{
					val85.Open();
					MySqlCommand val96 = new MySqlCommand(text74, val85);
					val96.CommandType = CommandType.Text;
					dr1 = val96.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val96).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val85.Close();
					((Component)(object)val85).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex157)
				{
					ProjectData.SetProjectError(ex157);
					Exception ex158 = ex157;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex158.Message), (MsgBoxStyle)16, (object)null);
					val85.Close();
					((Component)(object)val85).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "39":
			{
				string text73 = "SELECT * FROM TN WHERE TELEFONO = '" + numero + "'";
				try
				{
					val85.Open();
					MySqlCommand val95 = new MySqlCommand(text73, val85);
					val95.CommandType = CommandType.Text;
					dr1 = val95.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val95).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val85.Close();
					((Component)(object)val85).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex155)
				{
					ProjectData.SetProjectError(ex155);
					Exception ex156 = ex155;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex156.Message), (MsgBoxStyle)16, (object)null);
					val85.Close();
					((Component)(object)val85).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "42":
			{
				string text72 = "SELECT * FROM CD WHERE TELEFONO = '" + numero + "'";
				try
				{
					val85.Open();
					MySqlCommand val94 = new MySqlCommand(text72, val85);
					val94.CommandType = CommandType.Text;
					dr1 = val94.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val94).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val85.Close();
					((Component)(object)val85).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex153)
				{
					ProjectData.SetProjectError(ex153);
					Exception ex154 = ex153;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex154.Message), (MsgBoxStyle)16, (object)null);
					val85.Close();
					((Component)(object)val85).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "43":
			{
				string text71 = "SELECT * FROM CT WHERE TELEFONO = '" + numero + "'";
				try
				{
					val85.Open();
					MySqlCommand val93 = new MySqlCommand(text71, val85);
					val93.CommandType = CommandType.Text;
					dr1 = val93.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val93).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val85.Close();
					((Component)(object)val85).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex151)
				{
					ProjectData.SetProjectError(ex151);
					Exception ex152 = ex151;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex152.Message), (MsgBoxStyle)16, (object)null);
					val85.Close();
					((Component)(object)val85).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "44":
			{
				string text70 = "SELECT * FROM CC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val85.Open();
					MySqlCommand val92 = new MySqlCommand(text70, val85);
					val92.CommandType = CommandType.Text;
					dr1 = val92.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val92).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val85.Close();
					((Component)(object)val85).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex149)
				{
					ProjectData.SetProjectError(ex149);
					Exception ex150 = ex149;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex150.Message), (MsgBoxStyle)16, (object)null);
					val85.Close();
					((Component)(object)val85).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "45":
			{
				string text69 = "SELECT * FROM CI WHERE TELEFONO = '" + numero + "'";
				try
				{
					val85.Open();
					MySqlCommand val91 = new MySqlCommand(text69, val85);
					val91.CommandType = CommandType.Text;
					dr1 = val91.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val91).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val85.Close();
					((Component)(object)val85).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex147)
				{
					ProjectData.SetProjectError(ex147);
					Exception ex148 = ex147;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex148.Message), (MsgBoxStyle)16, (object)null);
					val85.Close();
					((Component)(object)val85).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "47":
			{
				string text68 = "SELECT * FROM CS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val85.Open();
					MySqlCommand val90 = new MySqlCommand(text68, val85);
					val90.CommandType = CommandType.Text;
					dr1 = val90.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val90).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val85.Close();
					((Component)(object)val85).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex145)
				{
					ProjectData.SetProjectError(ex145);
					Exception ex146 = ex145;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex146.Message), (MsgBoxStyle)16, (object)null);
					val85.Close();
					((Component)(object)val85).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "71":
			{
				string text67 = "SELECT * FROM SU WHERE TELEFONO = '" + numero + "'";
				try
				{
					val85.Open();
					MySqlCommand val89 = new MySqlCommand(text67, val85);
					val89.CommandType = CommandType.Text;
					dr1 = val89.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val89).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val85.Close();
					((Component)(object)val85).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex143)
				{
					ProjectData.SetProjectError(ex143);
					Exception ex144 = ex143;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex144.Message), (MsgBoxStyle)16, (object)null);
					val85.Close();
					((Component)(object)val85).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "75":
			{
				string text66 = "SELECT * FROM SC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val85.Open();
					MySqlCommand val88 = new MySqlCommand(text66, val85);
					val88.CommandType = CommandType.Text;
					dr1 = val88.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val88).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val85.Close();
					((Component)(object)val85).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex141)
				{
					ProjectData.SetProjectError(ex141);
					Exception ex142 = ex141;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex142.Message), (MsgBoxStyle)16, (object)null);
					val85.Close();
					((Component)(object)val85).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "76":
			{
				string text65 = "SELECT * FROM SS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val85.Open();
					MySqlCommand val87 = new MySqlCommand(text65, val85);
					val87.CommandType = CommandType.Text;
					dr1 = val87.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val87).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val85.Close();
					((Component)(object)val85).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex139)
				{
					ProjectData.SetProjectError(ex139);
					Exception ex140 = ex139;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex140.Message), (MsgBoxStyle)16, (object)null);
					val85.Close();
					((Component)(object)val85).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "78":
			{
				string text64 = "SELECT * FROM SO WHERE TELEFONO = '" + numero + "'";
				try
				{
					val85.Open();
					MySqlCommand val86 = new MySqlCommand(text64, val85);
					val86.CommandType = CommandType.Text;
					dr1 = val86.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val86).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val85.Close();
					((Component)(object)val85).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex137)
				{
					ProjectData.SetProjectError(ex137);
					Exception ex138 = ex137;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex138.Message), (MsgBoxStyle)16, (object)null);
					val85.Close();
					((Component)(object)val85).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			}
			break;
		}
		case "MOR":
		{
			MySqlConnection val80 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=MOR;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "73":
			{
				string text63 = "SELECT * FROM ST WHERE TELEFONO = '" + numero + "'";
				try
				{
					val80.Open();
					MySqlCommand val84 = new MySqlCommand(text63, val80);
					val84.CommandType = CommandType.Text;
					dr1 = val84.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val84).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val80.Close();
					((Component)(object)val80).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex135)
				{
					ProjectData.SetProjectError(ex135);
					Exception ex136 = ex135;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex136.Message), (MsgBoxStyle)16, (object)null);
					val80.Close();
					((Component)(object)val80).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "75":
			{
				string text62 = "SELECT * FROM SC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val80.Open();
					MySqlCommand val83 = new MySqlCommand(text62, val80);
					val83.CommandType = CommandType.Text;
					dr1 = val83.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val83).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val80.Close();
					((Component)(object)val80).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex133)
				{
					ProjectData.SetProjectError(ex133);
					Exception ex134 = ex133;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex134.Message), (MsgBoxStyle)16, (object)null);
					val80.Close();
					((Component)(object)val80).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "76":
			{
				string text61 = "SELECT * FROM SS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val80.Open();
					MySqlCommand val82 = new MySqlCommand(text61, val80);
					val82.CommandType = CommandType.Text;
					dr1 = val82.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val82).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val80.Close();
					((Component)(object)val80).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex131)
				{
					ProjectData.SetProjectError(ex131);
					Exception ex132 = ex131;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex132.Message), (MsgBoxStyle)16, (object)null);
					val80.Close();
					((Component)(object)val80).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "77":
			{
				string text60 = "SELECT * FROM SI WHERE TELEFONO = '" + numero + "'";
				try
				{
					val80.Open();
					MySqlCommand val81 = new MySqlCommand(text60, val80);
					val81.CommandType = CommandType.Text;
					dr1 = val81.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val81).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val80.Close();
					((Component)(object)val80).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex129)
				{
					ProjectData.SetProjectError(ex129);
					Exception ex130 = ex129;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex130.Message), (MsgBoxStyle)16, (object)null);
					val80.Close();
					((Component)(object)val80).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			}
			break;
		}
		case "NAY":
		{
			MySqlConnection val78 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=NAY;User Id=root;Password=anubis")));
			string text = "SELECT * FROM NAY WHERE TELEFONO = '" + numero + "'";
			try
			{
				val78.Open();
				MySqlCommand val79 = new MySqlCommand(text, val78);
				val79.CommandType = CommandType.Text;
				dr1 = val79.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val79).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val78.Close();
				((Component)(object)val78).Dispose();
				if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
				{
					RichTextBox1.Text = abonado;
				}
				break;
			}
			catch (Exception ex127)
			{
				ProjectData.SetProjectError(ex127);
				Exception ex128 = ex127;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex128.Message), (MsgBoxStyle)16, (object)null);
				val78.Close();
				((Component)(object)val78).Dispose();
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
			MySqlConnection val67 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=NL;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "48":
			{
				string text59 = "SELECT * FROM CO WHERE TELEFONO = '" + numero + "'";
				try
				{
					val67.Open();
					MySqlCommand val77 = new MySqlCommand(text59, val67);
					val77.CommandType = CommandType.Text;
					dr1 = val77.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val77).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val67.Close();
					((Component)(object)val67).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex125)
				{
					ProjectData.SetProjectError(ex125);
					Exception ex126 = ex125;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex126.Message), (MsgBoxStyle)16, (object)null);
					val67.Close();
					((Component)(object)val67).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "81":
				switch (numero.Substring(0, 3))
				{
				case "811":
				{
					string text58 = "SELECT * FROM OUU WHERE TELEFONO = '" + numero + "'";
					try
					{
						val67.Open();
						MySqlCommand val76 = new MySqlCommand(text58, val67);
						val76.CommandType = CommandType.Text;
						dr1 = val76.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val76).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val67.Close();
						((Component)(object)val67).Dispose();
						if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
						{
							RichTextBox1.Text = abonado;
						}
						break;
					}
					catch (Exception ex123)
					{
						ProjectData.SetProjectError(ex123);
						Exception ex124 = ex123;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex124.Message), (MsgBoxStyle)16, (object)null);
						val67.Close();
						((Component)(object)val67).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				case "812":
				{
					string text57 = "SELECT * FROM OUD WHERE TELEFONO = '" + numero + "'";
					try
					{
						val67.Open();
						MySqlCommand val75 = new MySqlCommand(text57, val67);
						val75.CommandType = CommandType.Text;
						dr1 = val75.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val75).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val67.Close();
						((Component)(object)val67).Dispose();
						if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
						{
							RichTextBox1.Text = abonado;
						}
						break;
					}
					catch (Exception ex121)
					{
						ProjectData.SetProjectError(ex121);
						Exception ex122 = ex121;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex122.Message), (MsgBoxStyle)16, (object)null);
						val67.Close();
						((Component)(object)val67).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				case "813":
				{
					string text56 = "SELECT * FROM OUS WHERE TELEFONO = '" + numero + "'";
					try
					{
						val67.Open();
						MySqlCommand val74 = new MySqlCommand(text56, val67);
						val74.CommandType = CommandType.Text;
						dr1 = val74.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val74).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val67.Close();
						((Component)(object)val67).Dispose();
						if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
						{
							RichTextBox1.Text = abonado;
						}
						break;
					}
					catch (Exception ex119)
					{
						ProjectData.SetProjectError(ex119);
						Exception ex120 = ex119;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex120.Message), (MsgBoxStyle)16, (object)null);
						val67.Close();
						((Component)(object)val67).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				case "818":
				{
					string text55 = "SELECT * FROM OUO WHERE TELEFONO = '" + numero + "'";
					try
					{
						val67.Open();
						MySqlCommand val73 = new MySqlCommand(text55, val67);
						val73.CommandType = CommandType.Text;
						dr1 = val73.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val73).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val67.Close();
						((Component)(object)val67).Dispose();
						break;
					}
					catch (Exception ex117)
					{
						ProjectData.SetProjectError(ex117);
						Exception ex118 = ex117;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex118.Message), (MsgBoxStyle)16, (object)null);
						val67.Close();
						((Component)(object)val67).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				case "819":
				{
					string text54 = "SELECT * FROM OUN WHERE TELEFONO = '" + numero + "'";
					try
					{
						val67.Open();
						MySqlCommand val72 = new MySqlCommand(text54, val67);
						val72.CommandType = CommandType.Text;
						dr1 = val72.ExecuteReader();
						while (dr1.Read())
						{
							abonar();
						}
						((Component)(object)val72).Dispose();
						dr1.Close();
						((DbDataReader)(object)dr1).Dispose();
						val67.Close();
						((Component)(object)val67).Dispose();
						if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
						{
							RichTextBox1.Text = abonado;
						}
						break;
					}
					catch (Exception ex115)
					{
						ProjectData.SetProjectError(ex115);
						Exception ex116 = ex115;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex116.Message), (MsgBoxStyle)16, (object)null);
						val67.Close();
						((Component)(object)val67).Dispose();
						Close();
						ProjectData.ClearProjectError();
						break;
					}
					finally
					{
					}
				}
				}
				break;
			case "82":
			{
				string text53 = "SELECT * FROM OD WHERE TELEFONO = '" + numero + "'";
				try
				{
					val67.Open();
					MySqlCommand val71 = new MySqlCommand(text53, val67);
					val71.CommandType = CommandType.Text;
					dr1 = val71.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val71).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val67.Close();
					((Component)(object)val67).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex113)
				{
					ProjectData.SetProjectError(ex113);
					Exception ex114 = ex113;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex114.Message), (MsgBoxStyle)16, (object)null);
					val67.Close();
					((Component)(object)val67).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "86":
			{
				string text52 = "SELECT * FROM OS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val67.Open();
					MySqlCommand val70 = new MySqlCommand(text52, val67);
					val70.CommandType = CommandType.Text;
					dr1 = val70.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val70).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val67.Close();
					((Component)(object)val67).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex111)
				{
					ProjectData.SetProjectError(ex111);
					Exception ex112 = ex111;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex112.Message), (MsgBoxStyle)16, (object)null);
					val67.Close();
					((Component)(object)val67).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "87":
			{
				string text51 = "SELECT * FROM OI WHERE TELEFONO = '" + numero + "'";
				try
				{
					val67.Open();
					MySqlCommand val69 = new MySqlCommand(text51, val67);
					val69.CommandType = CommandType.Text;
					dr1 = val69.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val69).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val67.Close();
					((Component)(object)val67).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex109)
				{
					ProjectData.SetProjectError(ex109);
					Exception ex110 = ex109;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex110.Message), (MsgBoxStyle)16, (object)null);
					val67.Close();
					((Component)(object)val67).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "89":
			{
				string text50 = "SELECT * FROM OE WHERE TELEFONO = '" + numero + "'";
				try
				{
					val67.Open();
					MySqlCommand val68 = new MySqlCommand(text50, val67);
					val68.CommandType = CommandType.Text;
					dr1 = val68.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val68).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val67.Close();
					((Component)(object)val67).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex107)
				{
					ProjectData.SetProjectError(ex107);
					Exception ex108 = ex107;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex108.Message), (MsgBoxStyle)16, (object)null);
					val67.Close();
					((Component)(object)val67).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			}
			break;
		}
		case "OAX":
		{
			MySqlConnection val65 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=OAX;User Id=root;Password=anubis")));
			string text = "SELECT * FROM OAX WHERE TELEFONO = '" + numero + "'";
			try
			{
				val65.Open();
				MySqlCommand val66 = new MySqlCommand(text, val65);
				val66.CommandType = CommandType.Text;
				dr1 = val66.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val66).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val65.Close();
				((Component)(object)val65).Dispose();
				if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
				{
					RichTextBox1.Text = abonado;
				}
				break;
			}
			catch (Exception ex105)
			{
				ProjectData.SetProjectError(ex105);
				Exception ex106 = ex105;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex106.Message), (MsgBoxStyle)16, (object)null);
				val65.Close();
				((Component)(object)val65).Dispose();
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
			MySqlConnection val54 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=PUE;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "22":
			{
				string text49 = "SELECT * FROM DD WHERE TELEFONO = '" + numero + "'";
				try
				{
					val54.Open();
					MySqlCommand val64 = new MySqlCommand(text49, val54);
					val64.CommandType = CommandType.Text;
					dr1 = val64.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val64).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val54.Close();
					((Component)(object)val54).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex103)
				{
					ProjectData.SetProjectError(ex103);
					Exception ex104 = ex103;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex104.Message), (MsgBoxStyle)16, (object)null);
					val54.Close();
					((Component)(object)val54).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "23":
			{
				string text48 = "SELECT * FROM DT WHERE TELEFONO = '" + numero + "'";
				try
				{
					val54.Open();
					MySqlCommand val63 = new MySqlCommand(text48, val54);
					val63.CommandType = CommandType.Text;
					dr1 = val63.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val63).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val54.Close();
					((Component)(object)val54).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex101)
				{
					ProjectData.SetProjectError(ex101);
					Exception ex102 = ex101;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex102.Message), (MsgBoxStyle)16, (object)null);
					val54.Close();
					((Component)(object)val54).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "24":
			{
				string text47 = "SELECT * FROM DC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val54.Open();
					MySqlCommand val62 = new MySqlCommand(text47, val54);
					val62.CommandType = CommandType.Text;
					dr1 = val62.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val62).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val54.Close();
					((Component)(object)val54).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex99)
				{
					ProjectData.SetProjectError(ex99);
					Exception ex100 = ex99;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex100.Message), (MsgBoxStyle)16, (object)null);
					val54.Close();
					((Component)(object)val54).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "27":
			{
				string text46 = "SELECT * FROM DS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val54.Open();
					MySqlCommand val61 = new MySqlCommand(text46, val54);
					val61.CommandType = CommandType.Text;
					dr1 = val61.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val61).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val54.Close();
					((Component)(object)val54).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex97)
				{
					ProjectData.SetProjectError(ex97);
					Exception ex98 = ex97;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex98.Message), (MsgBoxStyle)16, (object)null);
					val54.Close();
					((Component)(object)val54).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "28":
			{
				string text45 = "SELECT * FROM DO WHERE TELEFONO = '" + numero + "'";
				try
				{
					val54.Open();
					MySqlCommand val60 = new MySqlCommand(text45, val54);
					val60.CommandType = CommandType.Text;
					dr1 = val60.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val60).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val54.Close();
					((Component)(object)val54).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex95)
				{
					ProjectData.SetProjectError(ex95);
					Exception ex96 = ex95;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex96.Message), (MsgBoxStyle)16, (object)null);
					val54.Close();
					((Component)(object)val54).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "74":
			{
				string text44 = "SELECT * FROM SC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val54.Open();
					MySqlCommand val59 = new MySqlCommand(text44, val54);
					val59.CommandType = CommandType.Text;
					dr1 = val59.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val59).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val54.Close();
					((Component)(object)val54).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex93)
				{
					ProjectData.SetProjectError(ex93);
					Exception ex94 = ex93;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex94.Message), (MsgBoxStyle)16, (object)null);
					val54.Close();
					((Component)(object)val54).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "76":
			{
				string text43 = "SELECT * FROM SS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val54.Open();
					MySqlCommand val58 = new MySqlCommand(text43, val54);
					val58.CommandType = CommandType.Text;
					dr1 = val58.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val58).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val54.Close();
					((Component)(object)val54).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex91)
				{
					ProjectData.SetProjectError(ex91);
					Exception ex92 = ex91;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex92.Message), (MsgBoxStyle)16, (object)null);
					val54.Close();
					((Component)(object)val54).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "77":
			{
				string text42 = "SELECT * FROM SI WHERE TELEFONO = '" + numero + "'";
				try
				{
					val54.Open();
					MySqlCommand val57 = new MySqlCommand(text42, val54);
					val57.CommandType = CommandType.Text;
					dr1 = val57.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val57).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val54.Close();
					((Component)(object)val54).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex89)
				{
					ProjectData.SetProjectError(ex89);
					Exception ex90 = ex89;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex90.Message), (MsgBoxStyle)16, (object)null);
					val54.Close();
					((Component)(object)val54).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "79":
			{
				string text41 = "SELECT * FROM SN WHERE TELEFONO = '" + numero + "'";
				try
				{
					val54.Open();
					MySqlCommand val56 = new MySqlCommand(text41, val54);
					val56.CommandType = CommandType.Text;
					dr1 = val56.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val56).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val54.Close();
					((Component)(object)val54).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex87)
				{
					ProjectData.SetProjectError(ex87);
					Exception ex88 = ex87;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex88.Message), (MsgBoxStyle)16, (object)null);
					val54.Close();
					((Component)(object)val54).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "95":
			{
				string text40 = "SELECT * FROM NC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val54.Open();
					MySqlCommand val55 = new MySqlCommand(text40, val54);
					val55.CommandType = CommandType.Text;
					dr1 = val55.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val55).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val54.Close();
					((Component)(object)val54).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex85)
				{
					ProjectData.SetProjectError(ex85);
					Exception ex86 = ex85;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex86.Message), (MsgBoxStyle)16, (object)null);
					val54.Close();
					((Component)(object)val54).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			}
			break;
		}
		case "QRO":
		{
			MySqlConnection val49 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=QRO;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "41":
			{
				string text39 = "SELECT * FROM CU WHERE TELEFONO = '" + numero + "'";
				try
				{
					val49.Open();
					MySqlCommand val53 = new MySqlCommand(text39, val49);
					val53.CommandType = CommandType.Text;
					dr1 = val53.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val53).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val49.Close();
					((Component)(object)val49).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex83)
				{
					ProjectData.SetProjectError(ex83);
					Exception ex84 = ex83;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex84.Message), (MsgBoxStyle)16, (object)null);
					val49.Close();
					((Component)(object)val49).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "42":
			{
				string text38 = "SELECT * FROM CD WHERE TELEFONO = '" + numero + "'";
				try
				{
					val49.Open();
					MySqlCommand val52 = new MySqlCommand(text38, val49);
					val52.CommandType = CommandType.Text;
					dr1 = val52.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val52).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val49.Close();
					((Component)(object)val49).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex81)
				{
					ProjectData.SetProjectError(ex81);
					Exception ex82 = ex81;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex82.Message), (MsgBoxStyle)16, (object)null);
					val49.Close();
					((Component)(object)val49).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "44":
			{
				string text37 = "SELECT * FROM CC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val49.Open();
					MySqlCommand val51 = new MySqlCommand(text37, val49);
					val51.CommandType = CommandType.Text;
					dr1 = val51.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val51).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val49.Close();
					((Component)(object)val49).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex79)
				{
					ProjectData.SetProjectError(ex79);
					Exception ex80 = ex79;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex80.Message), (MsgBoxStyle)16, (object)null);
					val49.Close();
					((Component)(object)val49).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "48":
			{
				string text36 = "SELECT * FROM CO WHERE TELEFONO = '" + numero + "'";
				try
				{
					val49.Open();
					MySqlCommand val50 = new MySqlCommand(text36, val49);
					val50.CommandType = CommandType.Text;
					dr1 = val50.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val50).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val49.Close();
					((Component)(object)val49).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex77)
				{
					ProjectData.SetProjectError(ex77);
					Exception ex78 = ex77;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex78.Message), (MsgBoxStyle)16, (object)null);
					val49.Close();
					((Component)(object)val49).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			}
			break;
		}
		case "QROO":
		{
			MySqlConnection val47 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=QROO;User Id=root;Password=anubis")));
			string text = "SELECT * FROM QROO WHERE TELEFONO = '" + numero + "'";
			try
			{
				val47.Open();
				MySqlCommand val48 = new MySqlCommand(text, val47);
				val48.CommandType = CommandType.Text;
				dr1 = val48.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val48).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val47.Close();
				((Component)(object)val47).Dispose();
				if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
				{
					RichTextBox1.Text = abonado;
				}
				break;
			}
			catch (Exception ex75)
			{
				ProjectData.SetProjectError(ex75);
				Exception ex76 = ex75;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex76.Message), (MsgBoxStyle)16, (object)null);
				val47.Close();
				((Component)(object)val47).Dispose();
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
			MySqlConnection val42 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=SIN;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "66":
			{
				string text35 = "SELECT * FROM SS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val42.Open();
					MySqlCommand val46 = new MySqlCommand(text35, val42);
					val46.CommandType = CommandType.Text;
					dr1 = val46.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val46).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val42.Close();
					((Component)(object)val42).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex73)
				{
					ProjectData.SetProjectError(ex73);
					Exception ex74 = ex73;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex74.Message), (MsgBoxStyle)16, (object)null);
					val42.Close();
					((Component)(object)val42).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "67":
			{
				string text34 = "SELECT * FROM SI WHERE TELEFONO = '" + numero + "'";
				try
				{
					val42.Open();
					MySqlCommand val45 = new MySqlCommand(text34, val42);
					val45.CommandType = CommandType.Text;
					dr1 = val45.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val45).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val42.Close();
					((Component)(object)val42).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex71)
				{
					ProjectData.SetProjectError(ex71);
					Exception ex72 = ex71;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex72.Message), (MsgBoxStyle)16, (object)null);
					val42.Close();
					((Component)(object)val42).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "68":
			{
				string text33 = "SELECT * FROM SO WHERE TELEFONO = '" + numero + "'";
				try
				{
					val42.Open();
					MySqlCommand val44 = new MySqlCommand(text33, val42);
					val44.CommandType = CommandType.Text;
					dr1 = val44.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val44).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val42.Close();
					((Component)(object)val42).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex69)
				{
					ProjectData.SetProjectError(ex69);
					Exception ex70 = ex69;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex70.Message), (MsgBoxStyle)16, (object)null);
					val42.Close();
					((Component)(object)val42).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "69":
			{
				string text32 = "SELECT * FROM SN WHERE TELEFONO = '" + numero + "'";
				try
				{
					val42.Open();
					MySqlCommand val43 = new MySqlCommand(text32, val42);
					val43.CommandType = CommandType.Text;
					dr1 = val43.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val43).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val42.Close();
					((Component)(object)val42).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex67)
				{
					ProjectData.SetProjectError(ex67);
					Exception ex68 = ex67;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex68.Message), (MsgBoxStyle)16, (object)null);
					val42.Close();
					((Component)(object)val42).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			}
			break;
		}
		case "SLP":
		{
			MySqlConnection val36 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=SLP;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "44":
			{
				string text31 = "SELECT * FROM CC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val36.Open();
					MySqlCommand val41 = new MySqlCommand(text31, val36);
					val41.CommandType = CommandType.Text;
					dr1 = val41.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val41).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val36.Close();
					((Component)(object)val36).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex65)
				{
					ProjectData.SetProjectError(ex65);
					Exception ex66 = ex65;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex66.Message), (MsgBoxStyle)16, (object)null);
					val36.Close();
					((Component)(object)val36).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "45":
			{
				string text30 = "SELECT * FROM CI WHERE TELEFONO = '" + numero + "'";
				try
				{
					val36.Open();
					MySqlCommand val40 = new MySqlCommand(text30, val36);
					val40.CommandType = CommandType.Text;
					dr1 = val40.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val40).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val36.Close();
					((Component)(object)val36).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex63)
				{
					ProjectData.SetProjectError(ex63);
					Exception ex64 = ex63;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex64.Message), (MsgBoxStyle)16, (object)null);
					val36.Close();
					((Component)(object)val36).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "48":
			{
				string text29 = "SELECT * FROM CO WHERE TELEFONO = '" + numero + "'";
				try
				{
					val36.Open();
					MySqlCommand val39 = new MySqlCommand(text29, val36);
					val39.CommandType = CommandType.Text;
					dr1 = val39.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val39).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val36.Close();
					((Component)(object)val36).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex61)
				{
					ProjectData.SetProjectError(ex61);
					Exception ex62 = ex61;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex62.Message), (MsgBoxStyle)16, (object)null);
					val36.Close();
					((Component)(object)val36).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "49":
			{
				string text28 = "SELECT * FROM CN WHERE TELEFONO = '" + numero + "'";
				try
				{
					val36.Open();
					MySqlCommand val38 = new MySqlCommand(text28, val36);
					val38.CommandType = CommandType.Text;
					dr1 = val38.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val38).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val36.Close();
					((Component)(object)val36).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex59)
				{
					ProjectData.SetProjectError(ex59);
					Exception ex60 = ex59;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex60.Message), (MsgBoxStyle)16, (object)null);
					val36.Close();
					((Component)(object)val36).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "84":
			{
				string text27 = "SELECT * FROM OC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val36.Open();
					MySqlCommand val37 = new MySqlCommand(text27, val36);
					val37.CommandType = CommandType.Text;
					dr1 = val37.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val37).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val36.Close();
					((Component)(object)val36).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex57)
				{
					ProjectData.SetProjectError(ex57);
					Exception ex58 = ex57;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex58.Message), (MsgBoxStyle)16, (object)null);
					val36.Close();
					((Component)(object)val36).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			}
			break;
		}
		case "SON":
		{
			MySqlConnection val31 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=SON;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "62":
			{
				string text26 = "SELECT * FROM SD WHERE TELEFONO = '" + numero + "'";
				try
				{
					val31.Open();
					MySqlCommand val35 = new MySqlCommand(text26, val31);
					val35.CommandType = CommandType.Text;
					dr1 = val35.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val35).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val31.Close();
					((Component)(object)val31).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex55)
				{
					ProjectData.SetProjectError(ex55);
					Exception ex56 = ex55;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex56.Message), (MsgBoxStyle)16, (object)null);
					val31.Close();
					((Component)(object)val31).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "63":
			{
				string text25 = "SELECT * FROM ST WHERE TELEFONO = '" + numero + "'";
				try
				{
					val31.Open();
					MySqlCommand val34 = new MySqlCommand(text25, val31);
					val34.CommandType = CommandType.Text;
					dr1 = val34.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val34).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val31.Close();
					((Component)(object)val31).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex53)
				{
					ProjectData.SetProjectError(ex53);
					Exception ex54 = ex53;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex54.Message), (MsgBoxStyle)16, (object)null);
					val31.Close();
					((Component)(object)val31).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "64":
			{
				string text24 = "SELECT * FROM SC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val31.Open();
					MySqlCommand val33 = new MySqlCommand(text24, val31);
					val33.CommandType = CommandType.Text;
					dr1 = val33.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val33).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val31.Close();
					((Component)(object)val31).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex51)
				{
					ProjectData.SetProjectError(ex51);
					Exception ex52 = ex51;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex52.Message), (MsgBoxStyle)16, (object)null);
					val31.Close();
					((Component)(object)val31).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "66":
			{
				string text23 = "SELECT * FROM SS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val31.Open();
					MySqlCommand val32 = new MySqlCommand(text23, val31);
					val32.CommandType = CommandType.Text;
					dr1 = val32.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val32).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val31.Close();
					((Component)(object)val31).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex49)
				{
					ProjectData.SetProjectError(ex49);
					Exception ex50 = ex49;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex50.Message), (MsgBoxStyle)16, (object)null);
					val31.Close();
					((Component)(object)val31).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			}
			break;
		}
		case "TAB":
		{
			MySqlConnection val29 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=TAB;User Id=root;Password=anubis")));
			string text = "SELECT * FROM TAB WHERE TELEFONO = '" + numero + "'";
			try
			{
				val29.Open();
				MySqlCommand val30 = new MySqlCommand(text, val29);
				val30.CommandType = CommandType.Text;
				dr1 = val30.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val30).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val29.Close();
				((Component)(object)val29).Dispose();
				if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
				{
					RichTextBox1.Text = abonado;
				}
				break;
			}
			catch (Exception ex47)
			{
				ProjectData.SetProjectError(ex47);
				Exception ex48 = ex47;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex48.Message), (MsgBoxStyle)16, (object)null);
				val29.Close();
				((Component)(object)val29).Dispose();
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
			MySqlConnection val23 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=TAMPS;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "48":
			{
				string text22 = "SELECT * FROM CO WHERE TELEFONO = '" + numero + "'";
				try
				{
					val23.Open();
					MySqlCommand val28 = new MySqlCommand(text22, val23);
					val28.CommandType = CommandType.Text;
					dr1 = val28.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val28).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val23.Close();
					((Component)(object)val23).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex45)
				{
					ProjectData.SetProjectError(ex45);
					Exception ex46 = ex45;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex46.Message), (MsgBoxStyle)16, (object)null);
					val23.Close();
					((Component)(object)val23).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "83":
			{
				string text21 = "SELECT * FROM OT WHERE TELEFONO = '" + numero + "'";
				try
				{
					val23.Open();
					MySqlCommand val27 = new MySqlCommand(text21, val23);
					val27.CommandType = CommandType.Text;
					dr1 = val27.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val27).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val23.Close();
					((Component)(object)val23).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex43)
				{
					ProjectData.SetProjectError(ex43);
					Exception ex44 = ex43;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex44.Message), (MsgBoxStyle)16, (object)null);
					val23.Close();
					((Component)(object)val23).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "84":
			{
				string text20 = "SELECT * FROM OC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val23.Open();
					MySqlCommand val26 = new MySqlCommand(text20, val23);
					val26.CommandType = CommandType.Text;
					dr1 = val26.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val26).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val23.Close();
					((Component)(object)val23).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex41)
				{
					ProjectData.SetProjectError(ex41);
					Exception ex42 = ex41;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex42.Message), (MsgBoxStyle)16, (object)null);
					val23.Close();
					((Component)(object)val23).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "86":
			{
				string text19 = "SELECT * FROM OS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val23.Open();
					MySqlCommand val25 = new MySqlCommand(text19, val23);
					val25.CommandType = CommandType.Text;
					dr1 = val25.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val25).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val23.Close();
					((Component)(object)val23).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex39)
				{
					ProjectData.SetProjectError(ex39);
					Exception ex40 = ex39;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex40.Message), (MsgBoxStyle)16, (object)null);
					val23.Close();
					((Component)(object)val23).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			case "89":
			{
				string text18 = "SELECT * FROM OE WHERE TELEFONO = '" + numero + "'";
				try
				{
					val23.Open();
					MySqlCommand val24 = new MySqlCommand(text18, val23);
					val24.CommandType = CommandType.Text;
					dr1 = val24.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val24).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val23.Close();
					((Component)(object)val23).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex37)
				{
					ProjectData.SetProjectError(ex37);
					Exception ex38 = ex37;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex38.Message), (MsgBoxStyle)16, (object)null);
					val23.Close();
					((Component)(object)val23).Dispose();
					Close();
					ProjectData.ClearProjectError();
					break;
				}
				finally
				{
				}
			}
			}
			break;
		}
		case "TLAX":
		{
			MySqlConnection val21 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=TLAX;User Id=root;Password=anubis")));
			string text = "SELECT * FROM TLAX WHERE TELEFONO = '" + numero + "'";
			try
			{
				val21.Open();
				MySqlCommand val22 = new MySqlCommand(text, val21);
				val22.CommandType = CommandType.Text;
				dr1 = val22.ExecuteReader();
				while (dr1.Read())
				{
					abonar();
				}
				((Component)(object)val22).Dispose();
				dr1.Close();
				((DbDataReader)(object)dr1).Dispose();
				val21.Close();
				((Component)(object)val21).Dispose();
				if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
				{
					RichTextBox1.Text = abonado;
				}
				break;
			}
			catch (Exception ex35)
			{
				ProjectData.SetProjectError(ex35);
				Exception ex36 = ex35;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex36.Message), (MsgBoxStyle)16, (object)null);
				val21.Close();
				((Component)(object)val21).Dispose();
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
			MySqlConnection val7 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=VER;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "22":
			{
				string text17 = "SELECT * FROM DD WHERE TELEFONO = '" + numero + "'";
				try
				{
					val7.Open();
					MySqlCommand val20 = new MySqlCommand(text17, val7);
					val20.CommandType = CommandType.Text;
					dr1 = val20.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val20).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val7.Close();
					((Component)(object)val7).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex33)
				{
					ProjectData.SetProjectError(ex33);
					Exception ex34 = ex33;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex34.Message), (MsgBoxStyle)16, (object)null);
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
			case "23":
			{
				string text16 = "SELECT * FROM DT WHERE TELEFONO = '" + numero + "'";
				try
				{
					val7.Open();
					MySqlCommand val19 = new MySqlCommand(text16, val7);
					val19.CommandType = CommandType.Text;
					dr1 = val19.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val19).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val7.Close();
					((Component)(object)val7).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex31)
				{
					ProjectData.SetProjectError(ex31);
					Exception ex32 = ex31;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex32.Message), (MsgBoxStyle)16, (object)null);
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
			case "27":
			{
				string text15 = "SELECT * FROM DS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val7.Open();
					MySqlCommand val18 = new MySqlCommand(text15, val7);
					val18.CommandType = CommandType.Text;
					dr1 = val18.ExecuteReader();
					while (dr1.Read())
					{
						abonar();
					}
					((Component)(object)val18).Dispose();
					dr1.Close();
					((DbDataReader)(object)dr1).Dispose();
					val7.Close();
					((Component)(object)val7).Dispose();
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
					}
					break;
				}
				catch (Exception ex29)
				{
					ProjectData.SetProjectError(ex29);
					Exception ex30 = ex29;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex30.Message), (MsgBoxStyle)16, (object)null);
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
			case "28":
			{
				string text14 = "SELECT * FROM DO WHERE TELEFONO = '" + numero + "'";
				try
				{
					val7.Open();
					MySqlCommand val17 = new MySqlCommand(text14, val7);
					val17.CommandType = CommandType.Text;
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
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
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
			case "29":
			{
				string text13 = "SELECT * FROM DN WHERE TELEFONO = '" + numero + "'";
				try
				{
					val7.Open();
					MySqlCommand val16 = new MySqlCommand(text13, val7);
					val16.CommandType = CommandType.Text;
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
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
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
			case "48":
			{
				string text12 = "SELECT * FROM CO WHERE TELEFONO = '" + numero + "'";
				try
				{
					val7.Open();
					MySqlCommand val15 = new MySqlCommand(text12, val7);
					val15.CommandType = CommandType.Text;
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
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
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
			case "74":
			{
				string text11 = "SELECT * FROM SC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val7.Open();
					MySqlCommand val14 = new MySqlCommand(text11, val7);
					val14.CommandType = CommandType.Text;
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
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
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
			case "76":
			{
				string text10 = "SELECT * FROM SI WHERE TELEFONO = '" + numero + "'";
				try
				{
					val7.Open();
					MySqlCommand val13 = new MySqlCommand(text10, val7);
					val13.CommandType = CommandType.Text;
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
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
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
			case "77":
			{
				string text9 = "SELECT * FROM SS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val7.Open();
					MySqlCommand val12 = new MySqlCommand(text9, val7);
					val12.CommandType = CommandType.Text;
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
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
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
			case "78":
			{
				string text8 = "SELECT * FROM SO WHERE TELEFONO = '" + numero + "'";
				try
				{
					val7.Open();
					MySqlCommand val11 = new MySqlCommand(text8, val7);
					val11.CommandType = CommandType.Text;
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
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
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
			case "83":
			{
				string text7 = "SELECT * FROM OT WHERE TELEFONO = '" + numero + "'";
				try
				{
					val7.Open();
					MySqlCommand val10 = new MySqlCommand(text7, val7);
					val10.CommandType = CommandType.Text;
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
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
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
			case "84":
			{
				string text6 = "SELECT * FROM OC WHERE TELEFONO = '" + numero + "'";
				try
				{
					val7.Open();
					MySqlCommand val9 = new MySqlCommand(text6, val7);
					val9.CommandType = CommandType.Text;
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
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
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
			case "92":
			{
				string text5 = "SELECT * FROM ND WHERE TELEFONO = '" + numero + "'";
				try
				{
					val7.Open();
					MySqlCommand val8 = new MySqlCommand(text5, val7);
					val8.CommandType = CommandType.Text;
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
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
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
			}
			break;
		}
		case "YUC":
		{
			MySqlConnection val3 = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=YUC;User Id=root;Password=anubis")));
			switch (numero.Substring(0, 2))
			{
			case "96":
			{
				string text4 = "SELECT * FROM NS WHERE TELEFONO = '" + numero + "'";
				try
				{
					val3.Open();
					MySqlCommand val6 = new MySqlCommand(text4, val3);
					val6.CommandType = CommandType.Text;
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
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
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
			case "98":
			{
				string text3 = "SELECT * FROM NO WHERE TELEFONO = '" + numero + "'";
				try
				{
					val3.Open();
					MySqlCommand val5 = new MySqlCommand(text3, val3);
					val5.CommandType = CommandType.Text;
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
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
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
			case "99":
			{
				string text2 = "SELECT * FROM NN WHERE TELEFONO = '" + numero + "'";
				try
				{
					val3.Open();
					MySqlCommand val4 = new MySqlCommand(text2, val3);
					val4.CommandType = CommandType.Text;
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
					if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
					{
						RichTextBox1.Text = abonado;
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
			}
			break;
		}
		case "ZAC":
		{
			MySqlConnection val = new MySqlConnection(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=ZAC;User Id=root;Password=anubis")));
			string text = "SELECT * FROM ZAC WHERE TELEFONO = '" + numero + "'";
			try
			{
				val.Open();
				MySqlCommand val2 = new MySqlCommand(text, val);
				val2.CommandType = CommandType.Text;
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
				if (Operators.CompareString(RichTextBox1.Text, "", false) == 0)
				{
					RichTextBox1.Text = abonado;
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

	private void abonar()
	{
		string text = default(string);
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[3])))
		{
			text = Strings.Trim(Conversions.ToString(dr1[3])) + " ";
		}
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[1])))
		{
			text = ((Operators.CompareString(text, "", false) == 0) ? (Strings.Trim(Conversions.ToString(dr1[1])) + " ") : (text + " " + Strings.Trim(Conversions.ToString(dr1[1])) + " "));
		}
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[2])))
		{
			text = ((Operators.CompareString(text, "", false) == 0) ? Strings.Trim(Conversions.ToString(dr1[2])) : (text + " " + Strings.Trim(Conversions.ToString(dr1[2]))));
		}
		RichTextBox1.Text = "NOMBRE: " + text + "\r";
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[4])))
		{
			RichTextBox1.Text = RichTextBox1.Text + "DOMICILIO: " + Strings.Trim(Conversions.ToString(dr1[4])) + "\r";
		}
		else
		{
			RichTextBox1.Text += "DOMICILIO: ";
		}
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[6])))
		{
			RichTextBox1.Text = RichTextBox1.Text + "COLONIA: " + Strings.Trim(Conversions.ToString(dr1[6])) + "\r";
		}
		else
		{
			RichTextBox1.Text += "COLONIA: ";
		}
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[7])))
		{
			RichTextBox1.Text = RichTextBox1.Text + "MUNICIPIO: " + Strings.Trim(Conversions.ToString(dr1[7])) + "\r";
		}
		else
		{
			RichTextBox1.Text += "MUNICIPIO: ";
		}
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[5])))
		{
			RichTextBox1.Text = RichTextBox1.Text + "C.P: " + Strings.Trim(Conversions.ToString(dr1[5])) + "\r";
		}
		else
		{
			RichTextBox1.Text += "C.P: ";
		}
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr1[8])))
		{
			RichTextBox1.Text = RichTextBox1.Text + "ENTIDAD: " + Strings.Trim(Conversions.ToString(dr1[8])) + "\r";
		}
		else
		{
			RichTextBox1.Text += "ENTIDAD: ";
		}
	}

	private void ButtonX1_Click(object sender, EventArgs e)
	{
		ElEntryBox1.Text = "";
		RichTextBox1.Text = "";
		ElEntryBox1.Select();
	}

	private void ButtonX2_Click(object sender, EventArgs e)
	{
		Close();
		decimal num = default(decimal);
		while (decimal.Compare(num, 1m) <= 0)
		{
			num = new decimal(Convert.ToDouble(num) + 0.05);
			MyProject.Forms.Form1.Opacity = Convert.ToDouble(num);
			MyProject.Forms.Form1.Refresh();
		}
	}

	private void Form11_Load(object sender, EventArgs e)
	{
		ElEntryBox1.Select();
	}
}
