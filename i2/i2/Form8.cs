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
public class Form8 : Form
{
	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

	[AccessedThroughProperty("ElEntryBox1")]
	private ELEntryBox _ElEntryBox1;

	[AccessedThroughProperty("ElEntryBox2")]
	private ELEntryBox _ElEntryBox2;

	[AccessedThroughProperty("ButtonX1")]
	private ButtonX _ButtonX1;

	private byte bndMov;

	private Point PuntoRef;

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

	internal virtual PictureBox PictureBox2
	{
		get
		{
			return _PictureBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			MouseEventHandler value2 = Form8_MouseUp;
			MouseEventHandler value3 = Form8_MouseMove;
			MouseEventHandler value4 = Form8_MouseDown;
			if (_PictureBox2 != null)
			{
				_PictureBox2.MouseUp -= value2;
				_PictureBox2.MouseMove -= value3;
				_PictureBox2.MouseDown -= value4;
			}
			_PictureBox2 = value;
			if (_PictureBox2 != null)
			{
				_PictureBox2.MouseUp += value2;
				_PictureBox2.MouseMove += value3;
				_PictureBox2.MouseDown += value4;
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
			KeyPressEventHandler value2 = ElEntryBox1_KeyPress1;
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
			_ElEntryBox2 = value;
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

	public Form8()
	{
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
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Expected O, but got Unknown
		this.Label1 = new System.Windows.Forms.Label();
		this.ElEntryBox1 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox2 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.PictureBox2 = new System.Windows.Forms.PictureBox();
		this.ButtonX1 = new ButtonX();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		this.Label1.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.Silver;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(154, 30);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(0, 18);
		label2.Size = size;
		this.Label1.TabIndex = 9;
		this.ElEntryBox1.CaptionStyle.CaptionSize = 65;
		this.ElEntryBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox1.CaptionStyle.TextStyle.ForeColor = System.Drawing.Color.FromArgb(21, 66, 139);
		this.ElEntryBox1.CaptionStyle.TextStyle.Text = "NUMERO";
		this.ElEntryBox1.EditBoxStyle.BorderStyle.BorderType = Klik.Windows.Forms.v1.Common.BorderTypes.None;
		this.ElEntryBox1.EditBoxStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox = this.ElEntryBox1;
		location = new System.Drawing.Point(22, 95);
		elEntryBox.Location = location;
		this.ElEntryBox1.Name = "ElEntryBox1";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox2 = this.ElEntryBox1;
		size = new System.Drawing.Size(238, 25);
		elEntryBox2.Size = size;
		this.ElEntryBox1.TabIndex = 13;
		this.ElEntryBox1.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox1.Value = "";
		this.ElEntryBox2.CaptionStyle.CaptionSize = 65;
		this.ElEntryBox2.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox2.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox2.CaptionStyle.TextStyle.ForeColor = System.Drawing.Color.FromArgb(21, 66, 139);
		this.ElEntryBox2.CaptionStyle.TextStyle.Text = "ABONADO";
		this.ElEntryBox2.EditBoxStyle.BorderStyle.BorderType = Klik.Windows.Forms.v1.Common.BorderTypes.None;
		this.ElEntryBox2.EditBoxStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox3 = this.ElEntryBox2;
		location = new System.Drawing.Point(22, 135);
		elEntryBox3.Location = location;
		this.ElEntryBox2.Name = "ElEntryBox2";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox4 = this.ElEntryBox2;
		size = new System.Drawing.Size(424, 25);
		elEntryBox4.Size = size;
		this.ElEntryBox2.TabIndex = 14;
		this.ElEntryBox2.TransparentStyle.BackColor = System.Drawing.Color.Transparent;
		this.ElEntryBox2.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox2.Value = "";
		this.PictureBox1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(266, 75);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(70, 54);
		pictureBox2.Size = size;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox1.TabIndex = 8;
		this.PictureBox1.TabStop = false;
		this.PictureBox1.Visible = false;
		this.PictureBox2.Image = i2.My.Resources.Resources.FONFO_COFETEL1;
		System.Windows.Forms.PictureBox pictureBox3 = this.PictureBox2;
		location = new System.Drawing.Point(0, 1);
		pictureBox3.Location = location;
		this.PictureBox2.Name = "PictureBox2";
		System.Windows.Forms.PictureBox pictureBox4 = this.PictureBox2;
		size = new System.Drawing.Size(476, 186);
		pictureBox4.Size = size;
		this.PictureBox2.TabIndex = 12;
		this.PictureBox2.TabStop = false;
		((System.Windows.Forms.Control)(object)this.ButtonX1).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX1.ColorTable = (eButtonColor)7;
		((System.Windows.Forms.Control)(object)this.ButtonX1).Font = new System.Drawing.Font("Mistral", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ButtonX buttonX = this.ButtonX1;
		location = new System.Drawing.Point(355, 75);
		((System.Windows.Forms.Control)(object)buttonX).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX1).Name = "ButtonX1";
		this.ButtonX1.Shape = (ShapeDescriptor)new RoundRectangleShapeDescriptor(2);
		ButtonX buttonX2 = this.ButtonX1;
		size = new System.Drawing.Size(91, 54);
		((System.Windows.Forms.Control)(object)buttonX2).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX1).TabIndex = 15;
		this.ButtonX1.Text = "SALIR";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		this.BackgroundImage = i2.My.Resources.Resources.FONFO_COFETEL;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		size = new System.Drawing.Size(482, 199);
		this.ClientSize = size;
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX1);
		this.Controls.Add(this.ElEntryBox1);
		this.Controls.Add(this.ElEntryBox2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.PictureBox1);
		this.Controls.Add(this.PictureBox2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "Form8";
		this.Opacity = 0.85;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "0";
		this.TopMost = true;
		this.TransparencyKey = System.Drawing.Color.Gray;
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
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

	private void Form8_MouseDown(object sender, MouseEventArgs e)
	{
		bndMov = 1;
		PuntoRef = e.Location;
	}

	private void Form8_MouseMove(object sender, MouseEventArgs e)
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

	private void Form8_MouseUp(object sender, MouseEventArgs e)
	{
		bndMov = 0;
	}

	private void ElEntryBox1_KeyPress1(object sender, KeyPressEventArgs e)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected O, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Expected O, but got Unknown
		if (e.KeyChar != '\r')
		{
			return;
		}
		e.Handled = true;
		if (Versioned.IsNumeric((object)ElEntryBox1.Text))
		{
			ElEntryBox2.Text = "";
			Label1.Text = "";
			PictureBox1.Image = null;
			if (Strings.Len(ElEntryBox1.Text) == 10)
			{
				MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
				string text = "SELECT COUNT(*) FROM COFETEL WHERE NUMERO =  '" + ElEntryBox1.Text.Substring(0, 6) + "' AND '" + ElEntryBox1.Text.Substring(6, 4) + "' >= NUM_INI AND '" + ElEntryBox1.Text.Substring(6, 4) + "' <= NUM_FIN";
				try
				{
					val.Open();
					if (val.State == ConnectionState.Open)
					{
						MySqlCommand val2 = new MySqlCommand(text, val);
						val2.CommandType = CommandType.Text;
						MySqlDataReader val3 = val2.ExecuteReader();
						int num = default(int);
						while (val3.Read())
						{
							num = Conversions.ToInteger(val3[0]);
						}
						((Component)(object)val2).Dispose();
						val3.Close();
						((DbDataReader)(object)val3).Dispose();
						val.Close();
						((Component)(object)val).Dispose();
						if (num > 0)
						{
							text = "SELECT * FROM COFETEL WHERE NUMERO =  '" + ElEntryBox1.Text.Substring(0, 6) + "' AND '" + ElEntryBox1.Text.Substring(6, 4) + "' >= NUM_INI AND '" + ElEntryBox1.Text.Substring(6, 4) + "' <= NUM_FIN";
							val.Open();
							MySqlCommand val4 = new MySqlCommand(text, val);
							val4.CommandType = CommandType.Text;
							MySqlDataReader val5 = val4.ExecuteReader();
							string text2 = default(string);
							while (val5.Read())
							{
								ElEntryBox2.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(val5[5], (object)" "), val5[4]), (object)" "), val5[3]));
								text2 = Conversions.ToString(val5[5]);
							}
							((Component)(object)val4).Dispose();
							val5.Close();
							val.Close();
							((Component)(object)val).Dispose();
							Label1.Text = ElEntryBox1.Text;
							ElEntryBox1.Text = "";
							text = "SELECT * FROM LOGOS WHERE EMPRESA= '" + text2 + "'";
							val.Open();
							MySqlCommand val6 = new MySqlCommand(text, val);
							val6.CommandType = CommandType.Text;
							MySqlDataReader val7 = val6.ExecuteReader();
							while (val7.Read())
							{
								byte[] imagen = (byte[])val7["imagen"];
								PictureBox1.Image = Bytes_Imagen(imagen);
								PictureBox1.Visible = true;
							}
							((Component)(object)val6).Dispose();
							val7.Close();
							((DbDataReader)(object)val7).Dispose();
							val.Close();
							((Component)(object)val).Dispose();
						}
						else
						{
							MessageBox.Show("NO EXISTE REGISTRO", "COFETEL", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
							ElEntryBox1.Text = "";
							ElEntryBox1.Select();
							ElEntryBox2.Text = "";
							Label1.Text = "";
							PictureBox1.Image = null;
							PictureBox1.Visible = false;
							val.Close();
							((Component)(object)val).Dispose();
						}
					}
					else
					{
						MessageBox.Show("NO HAY CONEXION CON LA BASE DE DATOS", "COFETEL", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
						ElEntryBox1.Text = "";
						ElEntryBox1.Select();
						ElEntryBox2.Text = "";
						Label1.Text = "";
						PictureBox1.Image = null;
						PictureBox1.Visible = false;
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
			MessageBox.Show("LA CAPTURA DEBE SER DE 10 DIGITOS", "COFETEL", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
			ElEntryBox1.Text = "";
			ElEntryBox1.Select();
			ElEntryBox2.Text = "";
			Label1.Text = "";
			PictureBox1.Image = null;
			PictureBox1.Visible = false;
		}
		else
		{
			MessageBox.Show("SOLO SE ACEPTAN NUMEROS", "COFETEL", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
			ElEntryBox1.Text = "";
			ElEntryBox1.Select();
			ElEntryBox2.Text = "";
			Label1.Text = "";
			PictureBox1.Image = null;
			PictureBox1.Visible = false;
		}
	}

	private void ButtonX1_Click(object sender, EventArgs e)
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
}
