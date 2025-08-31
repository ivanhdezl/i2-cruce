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
public class Form7 : Form
{
	private IContainer components;

	[AccessedThroughProperty("ButtonX1")]
	private ButtonX _ButtonX1;

	[AccessedThroughProperty("ButtonX2")]
	private ButtonX _ButtonX2;

	[AccessedThroughProperty("ElGroupBox1")]
	private ELGroupBox _ElGroupBox1;

	[AccessedThroughProperty("ElEntryBox2")]
	private ELEntryBox _ElEntryBox2;

	[AccessedThroughProperty("ElEntryBox1")]
	private ELEntryBox _ElEntryBox1;

	[AccessedThroughProperty("ElDataGridView1")]
	private ELDataGridView _ElDataGridView1;

	[AccessedThroughProperty("ButtonX3")]
	private ButtonX _ButtonX3;

	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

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

	internal virtual ELGroupBox ElGroupBox1
	{
		get
		{
			return _ElGroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ElGroupBox1 = value;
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

	public Form7()
	{
		base.Load += Form8_Load;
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
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(i2.Form7));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		this.ButtonX1 = new ButtonX();
		this.ButtonX2 = new ButtonX();
		this.ElGroupBox1 = new Klik.Windows.Forms.v1.EntryLib.ELGroupBox();
		this.ElEntryBox2 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox1 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElDataGridView1 = new Klik.Windows.Forms.v1.EntryLib.ELDataGridView();
		this.ButtonX3 = new ButtonX();
		this.PictureBox2 = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.ElGroupBox1).BeginInit();
		this.ElGroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElDataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
		this.SuspendLayout();
		((System.Windows.Forms.Control)(object)this.ButtonX1).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX1.ColorTable = (eButtonColor)3;
		this.ButtonX1.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX1.HoverImage");
		this.ButtonX1.Image = i2.My.Resources.Resources._1__106_;
		ButtonX buttonX = this.ButtonX1;
		System.Drawing.Size imageFixedSize = new System.Drawing.Size(45, 45);
		buttonX.ImageFixedSize = imageFixedSize;
		ButtonX buttonX2 = this.ButtonX1;
		System.Drawing.Point location = new System.Drawing.Point(271, 340);
		((System.Windows.Forms.Control)(object)buttonX2).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX1).Name = "ButtonX1";
		ButtonX buttonX3 = this.ButtonX1;
		imageFixedSize = new System.Drawing.Size(120, 55);
		((System.Windows.Forms.Control)(object)buttonX3).Size = imageFixedSize;
		((System.Windows.Forms.Control)(object)this.ButtonX1).TabIndex = 38;
		this.ButtonX1.Text = "BUSCAR";
		((System.Windows.Forms.Control)(object)this.ButtonX2).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX2.ColorTable = (eButtonColor)3;
		this.ButtonX2.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX2.HoverImage");
		this.ButtonX2.Image = i2.My.Resources.Resources.goma;
		ButtonX buttonX4 = this.ButtonX2;
		imageFixedSize = new System.Drawing.Size(45, 40);
		buttonX4.ImageFixedSize = imageFixedSize;
		ButtonX buttonX5 = this.ButtonX2;
		location = new System.Drawing.Point(424, 340);
		((System.Windows.Forms.Control)(object)buttonX5).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX2).Name = "ButtonX2";
		ButtonX buttonX6 = this.ButtonX2;
		imageFixedSize = new System.Drawing.Size(120, 55);
		((System.Windows.Forms.Control)(object)buttonX6).Size = imageFixedSize;
		((System.Windows.Forms.Control)(object)this.ButtonX2).TabIndex = 39;
		this.ButtonX2.Text = "LIMPIAR";
		this.ElGroupBox1.BackgroundStyle.GradientAngle = 45f;
		this.ElGroupBox1.CaptionStyle.BackgroundStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElGroupBox1.CaptionStyle.BackgroundStyle.SolidColor = System.Drawing.SystemColors.ActiveCaption;
		this.ElGroupBox1.CaptionStyle.BorderStyle.BorderShape.BottomLeft = Klik.Windows.Forms.v1.Common.BorderShapes.Circle;
		this.ElGroupBox1.CaptionStyle.BorderStyle.BorderShape.BottomRight = Klik.Windows.Forms.v1.Common.BorderShapes.Circle;
		this.ElGroupBox1.CaptionStyle.BorderStyle.BorderShape.TopLeft = Klik.Windows.Forms.v1.Common.BorderShapes.Circle;
		this.ElGroupBox1.CaptionStyle.BorderStyle.BorderShape.TopRight = Klik.Windows.Forms.v1.Common.BorderShapes.Circle;
		this.ElGroupBox1.CaptionStyle.BorderStyle.BorderType = Klik.Windows.Forms.v1.Common.BorderTypes.None;
		this.ElGroupBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElGroupBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElGroupBox1.CaptionStyle.TextStyle.BackColor = System.Drawing.SystemColors.ControlText;
		this.ElGroupBox1.CaptionStyle.TextStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold);
		this.ElGroupBox1.CaptionStyle.TextStyle.ForeColor = System.Drawing.SystemColors.Window;
		this.ElGroupBox1.CaptionStyle.TextStyle.Text = "AGENDAS";
		this.ElGroupBox1.CaptionStyle.TextStyle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.ElGroupBox1.CaptionStyle.TextStyle.TextType = Klik.Windows.Forms.v1.Common.TextTypes.BlockShadow;
		this.ElGroupBox1.Controls.Add(this.ElEntryBox2);
		this.ElGroupBox1.Controls.Add(this.ElEntryBox1);
		Klik.Windows.Forms.v1.EntryLib.ELGroupBox elGroupBox = this.ElGroupBox1;
		location = new System.Drawing.Point(18, 12);
		elGroupBox.Location = location;
		this.ElGroupBox1.Name = "ElGroupBox1";
		Klik.Windows.Forms.v1.EntryLib.ELGroupBox elGroupBox2 = this.ElGroupBox1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(4, 27, 4, 3);
		elGroupBox2.Padding = padding;
		Klik.Windows.Forms.v1.EntryLib.ELGroupBox elGroupBox3 = this.ElGroupBox1;
		imageFixedSize = new System.Drawing.Size(852, 61);
		elGroupBox3.Size = imageFixedSize;
		this.ElGroupBox1.TabIndex = 40;
		this.ElEntryBox2.CaptionStyle.CaptionSize = 70;
		this.ElEntryBox2.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox2.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox2.CaptionStyle.TextStyle.Text = "TELEFONO";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox = this.ElEntryBox2;
		location = new System.Drawing.Point(12, 30);
		elEntryBox.Location = location;
		this.ElEntryBox2.Name = "ElEntryBox2";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox2 = this.ElEntryBox2;
		imageFixedSize = new System.Drawing.Size(261, 25);
		elEntryBox2.Size = imageFixedSize;
		this.ElEntryBox2.TabIndex = 2;
		this.ElEntryBox2.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox2.Value = "";
		this.ElEntryBox1.CaptionStyle.CaptionSize = 75;
		this.ElEntryBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox1.CaptionStyle.TextStyle.Text = "CONTACTO";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox3 = this.ElEntryBox1;
		location = new System.Drawing.Point(560, 30);
		elEntryBox3.Location = location;
		this.ElEntryBox1.Name = "ElEntryBox1";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox4 = this.ElEntryBox1;
		imageFixedSize = new System.Drawing.Size(285, 25);
		elEntryBox4.Size = imageFixedSize;
		this.ElEntryBox1.TabIndex = 1;
		this.ElEntryBox1.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox1.Value = "";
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
		location = new System.Drawing.Point(18, 79);
		elDataGridView.Location = location;
		this.ElDataGridView1.Name = "ElDataGridView1";
		Klik.Windows.Forms.v1.EntryLib.ELDataGridView elDataGridView2 = this.ElDataGridView1;
		imageFixedSize = new System.Drawing.Size(852, 248);
		elDataGridView2.Size = imageFixedSize;
		this.ElDataGridView1.TabIndex = 41;
		((System.Windows.Forms.Control)(object)this.ButtonX3).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX3.ColorTable = (eButtonColor)3;
		this.ButtonX3.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX3.HoverImage");
		this.ButtonX3.Image = i2.My.Resources.Resources.Vista__148_;
		ButtonX buttonX7 = this.ButtonX3;
		imageFixedSize = new System.Drawing.Size(45, 45);
		buttonX7.ImageFixedSize = imageFixedSize;
		ButtonX buttonX8 = this.ButtonX3;
		location = new System.Drawing.Point(581, 340);
		((System.Windows.Forms.Control)(object)buttonX8).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX3).Name = "ButtonX3";
		ButtonX buttonX9 = this.ButtonX3;
		imageFixedSize = new System.Drawing.Size(120, 55);
		((System.Windows.Forms.Control)(object)buttonX9).Size = imageFixedSize;
		((System.Windows.Forms.Control)(object)this.ButtonX3).TabIndex = 42;
		this.ButtonX3.Text = "SALIR";
		this.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.PictureBox2.Image = i2.My.Resources.Resources.fondo_mini;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox2;
		location = new System.Drawing.Point(-1, 0);
		pictureBox.Location = location;
		this.PictureBox2.Name = "PictureBox2";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox2;
		imageFixedSize = new System.Drawing.Size(912, 418);
		pictureBox2.Size = imageFixedSize;
		this.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox2.TabIndex = 85;
		this.PictureBox2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		this.BackgroundImage = i2.My.Resources.Resources.fondo_mini;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		imageFixedSize = new System.Drawing.Size(914, 430);
		this.ClientSize = imageFixedSize;
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX3);
		this.Controls.Add(this.ElDataGridView1);
		this.Controls.Add(this.ElGroupBox1);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX2);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX1);
		this.Controls.Add(this.PictureBox2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "Form7";
		this.Opacity = 0.8;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Form7";
		this.TransparencyKey = System.Drawing.Color.Gray;
		((System.ComponentModel.ISupportInitialize)this.ElGroupBox1).EndInit();
		this.ElGroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElDataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
		this.ResumeLayout(false);
	}

	private void Form8_Load(object sender, EventArgs e)
	{
		ElDataGridView1.Columns.Clear();
		ElDataGridView1.Columns.Add("CONTACTO", "CONTACTO").ToString();
		ElDataGridView1.Columns.Add("TEL", "TELEFONO").ToString();
		ElDataGridView1.Columns.Add("FECHA", "FECHA").ToString();
		ElDataGridView1.Columns.Add("HORA", "HORA").ToString();
		ElDataGridView1.Columns.Add("NC", "NOMBRE DE CASO").ToString();
		ElDataGridView1.Columns.Add("NOC", "OFICIAL DE CASO").ToString();
		ElDataGridView1.Columns.Add("DESCRIPCION", "DESCRIPCION").ToString();
		ElDataGridView1.Columns[0].Width = 100;
		ElDataGridView1.Columns[1].Width = 100;
		ElDataGridView1.Columns[2].Width = 75;
		ElDataGridView1.Columns[3].Width = 75;
		ElDataGridView1.Columns[4].Width = 150;
		ElDataGridView1.Columns[5].Width = 199;
		ElDataGridView1.Columns[6].Width = 300;
	}

	private void ButtonX1_Click(object sender, EventArgs e)
	{
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected O, but got Unknown
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Expected O, but got Unknown
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Expected O, but got Unknown
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Expected O, but got Unknown
		if ((Operators.CompareString(ElEntryBox1.Text, "", false) == 0) & (Operators.CompareString(ElEntryBox2.Text, "", false) == 0))
		{
			MessageBox.Show("ALGUNO DE LOS CAMPOS DEBE CONTENER INFORMACION", "CONSULTA DE CONTACTOS", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
			return;
		}
		checked
		{
			if ((Operators.CompareString(ElEntryBox1.Text, "", false) != 0) & (Operators.CompareString(ElEntryBox2.Text, "", false) == 0))
			{
				MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
				string text = "SELECT * FROM AGENDA WHERE CONTACTO LIKE  '" + ElEntryBox1.Text + "'ORDER BY CONTACTO";
				int num = 0;
				try
				{
					val.Open();
					MySqlCommand val2 = new MySqlCommand(text, val);
					val2.CommandType = CommandType.Text;
					MySqlDataReader val3 = val2.ExecuteReader();
					while (val3.Read())
					{
						ElDataGridView1.Rows.Add(RuntimeHelpers.GetObjectValue(val3[1]), RuntimeHelpers.GetObjectValue(val3[0]), "", "", RuntimeHelpers.GetObjectValue(val3[8]), RuntimeHelpers.GetObjectValue(val3[7]));
						num++;
					}
					if (num == 0)
					{
						MessageBox.Show("NO EXISTE NINGUN REGISTRO CON ESOS DATOS", "CONSULTA DE CONTACTOS", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
						ElEntryBox1.Text = "";
						ElEntryBox2.Text = "";
					}
					((Component)(object)val2).Dispose();
					val3.Close();
					((DbDataReader)(object)val3).Dispose();
					val.Close();
					((Component)(object)val).Dispose();
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
					val.Close();
					((Component)(object)val).Dispose();
					ProjectData.ClearProjectError();
					return;
				}
				finally
				{
				}
			}
			if ((Operators.CompareString(ElEntryBox2.Text, "", false) != 0) & (Operators.CompareString(ElEntryBox1.Text, "", false) == 0))
			{
				MySqlConnection val4 = new MySqlConnection(VARIABLES.conn_string);
				string text2 = "SELECT * FROM AGENDA WHERE TEL LIKE  '" + ElEntryBox2.Text + "'ORDER BY CONTACTO";
				int num2 = 0;
				try
				{
					val4.Open();
					MySqlCommand val5 = new MySqlCommand(text2, val4);
					val5.CommandType = CommandType.Text;
					MySqlDataReader val6 = val5.ExecuteReader();
					while (val6.Read())
					{
						ElDataGridView1.Rows.Add(RuntimeHelpers.GetObjectValue(val6[1]), RuntimeHelpers.GetObjectValue(val6[0]), Strings.Format(RuntimeHelpers.GetObjectValue(val6[9]), "dd-MM-yyyy"), "", RuntimeHelpers.GetObjectValue(val6[8]), RuntimeHelpers.GetObjectValue(val6[7]), Operators.ConcatenateObject(Operators.ConcatenateObject(val6[2], (object)" "), val6[3]));
						num2++;
					}
					((Component)(object)val5).Dispose();
					val6.Close();
					((DbDataReader)(object)val6).Dispose();
					val4.Close();
					text2 = "SELECT * FROM SABANAS WHERE NI LIKE  '" + ElEntryBox2.Text + "'ORDER BY NI";
					val4.Open();
					MySqlCommand val7 = new MySqlCommand(text2, val4);
					val7.CommandType = CommandType.Text;
					MySqlDataReader val8 = val7.ExecuteReader();
					while (val8.Read())
					{
						ElDataGridView1.Rows.Add(RuntimeHelpers.GetObjectValue(val8[0]), RuntimeHelpers.GetObjectValue(val8[3]), "", "", RuntimeHelpers.GetObjectValue(val8[1]), RuntimeHelpers.GetObjectValue(val8[2]));
						num2++;
					}
					((Component)(object)val7).Dispose();
					val8.Close();
					((DbDataReader)(object)val8).Dispose();
					val4.Close();
					text2 = "SELECT * FROM FACTURAS WHERE ID_1 LIKE  '" + ElEntryBox2.Text + "'ORDER BY ID_1";
					val4.Open();
					MySqlCommand val9 = new MySqlCommand(text2, val4);
					val9.CommandType = CommandType.Text;
					MySqlDataReader val10 = val9.ExecuteReader();
					while (val10.Read())
					{
						ElDataGridView1.Rows.Add(RuntimeHelpers.GetObjectValue(val10[1]), RuntimeHelpers.GetObjectValue(val10[1]), Strings.Format(RuntimeHelpers.GetObjectValue(val10[4]), "dd/MM/yyyy"), RuntimeHelpers.GetObjectValue(val10[5]), "", "", RuntimeHelpers.GetObjectValue(val10[6]));
						num2++;
					}
					ElDataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
					ElDataGridView1.AutoResizeRows(DataGridViewAutoSizeRowsMode.DisplayedCells);
					((Component)(object)val9).Dispose();
					val10.Close();
					((DbDataReader)(object)val10).Dispose();
					val4.Close();
					text2 = "SELECT * FROM FACTURAS WHERE ID_2 LIKE  '" + ElEntryBox2.Text + "'ORDER BY ID_2";
					val4.Open();
					MySqlCommand val11 = new MySqlCommand(text2, val4);
					val9.CommandType = CommandType.Text;
					MySqlDataReader val12 = val11.ExecuteReader();
					while (val12.Read())
					{
						ElDataGridView1.Rows.Add(RuntimeHelpers.GetObjectValue(val12[1]), RuntimeHelpers.GetObjectValue(val12[2]), Strings.Format(RuntimeHelpers.GetObjectValue(val12[4]), "dd/MM/yyyy"), RuntimeHelpers.GetObjectValue(val12[5]), "", "", RuntimeHelpers.GetObjectValue(val12[6]));
						num2++;
					}
					ElDataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
					ElDataGridView1.AutoResizeRows(DataGridViewAutoSizeRowsMode.DisplayedCells);
					((Component)(object)val9).Dispose();
					val10.Close();
					((DbDataReader)(object)val10).Dispose();
					val4.Close();
					((Component)(object)val4).Dispose();
					if (num2 == 0)
					{
						MessageBox.Show("NO EXISTE NINGUN REGISTRO CON ESOS DATOS", "CONSULTA DE CONTACTOS", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
						ElEntryBox1.Text = "";
						ElEntryBox2.Text = "";
					}
					return;
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex4.Message), (MsgBoxStyle)16, (object)null);
					val4.Close();
					((Component)(object)val4).Dispose();
					ProjectData.ClearProjectError();
					return;
				}
				finally
				{
				}
			}
			MessageBox.Show("SOLO UNO DE LOS CAMPOS DEBE CONTENER INFORMACION", "CONSULTA DE CONTACTOS", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
			ElEntryBox1.Text = "";
			ElEntryBox2.Text = "";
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

	private void ButtonX2_Click(object sender, EventArgs e)
	{
		ElEntryBox1.Text = "";
		ElEntryBox2.Text = "";
		ElEntryBox2.Select();
		ElDataGridView1.Rows.Clear();
	}

	private void ButtonX3_Click(object sender, EventArgs e)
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
