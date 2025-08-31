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
public class Form3 : Form
{
	private IContainer components;

	[AccessedThroughProperty("ElDataGridView1")]
	private ELDataGridView _ElDataGridView1;

	[AccessedThroughProperty("ElGroupBox1")]
	private ELGroupBox _ElGroupBox1;

	[AccessedThroughProperty("ElEntryBox3")]
	private ELEntryBox _ElEntryBox3;

	[AccessedThroughProperty("ElEntryBox2")]
	private ELEntryBox _ElEntryBox2;

	[AccessedThroughProperty("ElEntryBox1")]
	private ELEntryBox _ElEntryBox1;

	[AccessedThroughProperty("ButtonX1")]
	private ButtonX _ButtonX1;

	[AccessedThroughProperty("ButtonX2")]
	private ButtonX _ButtonX2;

	[AccessedThroughProperty("ButtonX3")]
	private ButtonX _ButtonX3;

	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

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

	internal virtual ELEntryBox ElEntryBox3
	{
		get
		{
			return _ElEntryBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ElEntryBox3 = value;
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

	internal virtual ButtonX ButtonX1
	{
		get
		{
			return _ButtonX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button1_Click_1;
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
			EventHandler value2 = Button2_Click_1;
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

	public Form3()
	{
		base.FormClosing += Form3_FormClosing;
		base.Load += Form3_Load;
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
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(i2.Form3));
		this.ElDataGridView1 = new Klik.Windows.Forms.v1.EntryLib.ELDataGridView();
		this.ElGroupBox1 = new Klik.Windows.Forms.v1.EntryLib.ELGroupBox();
		this.ElEntryBox3 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox2 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox1 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ButtonX1 = new ButtonX();
		this.ButtonX2 = new ButtonX();
		this.ButtonX3 = new ButtonX();
		this.PictureBox2 = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.ElDataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElGroupBox1).BeginInit();
		this.ElGroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
		this.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(243, 24);
		elDataGridView.Location = location;
		this.ElDataGridView1.Name = "ElDataGridView1";
		Klik.Windows.Forms.v1.EntryLib.ELDataGridView elDataGridView2 = this.ElDataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(351, 166);
		elDataGridView2.Size = size;
		this.ElDataGridView1.TabIndex = 25;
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
		this.ElGroupBox1.CaptionStyle.TextStyle.Text = "OFICIALES";
		this.ElGroupBox1.CaptionStyle.TextStyle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.ElGroupBox1.CaptionStyle.TextStyle.TextType = Klik.Windows.Forms.v1.Common.TextTypes.BlockShadow;
		this.ElGroupBox1.Controls.Add(this.ElEntryBox3);
		this.ElGroupBox1.Controls.Add(this.ElEntryBox2);
		this.ElGroupBox1.Controls.Add(this.ElEntryBox1);
		Klik.Windows.Forms.v1.EntryLib.ELGroupBox elGroupBox = this.ElGroupBox1;
		location = new System.Drawing.Point(12, 12);
		elGroupBox.Location = location;
		this.ElGroupBox1.Name = "ElGroupBox1";
		Klik.Windows.Forms.v1.EntryLib.ELGroupBox elGroupBox2 = this.ElGroupBox1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(4, 27, 4, 3);
		elGroupBox2.Padding = padding;
		Klik.Windows.Forms.v1.EntryLib.ELGroupBox elGroupBox3 = this.ElGroupBox1;
		size = new System.Drawing.Size(224, 178);
		elGroupBox3.Size = size;
		this.ElGroupBox1.TabIndex = 24;
		this.ElEntryBox3.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox3.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox3.CaptionStyle.TextStyle.Text = "NOMBRE(S)";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox = this.ElEntryBox3;
		location = new System.Drawing.Point(10, 131);
		elEntryBox.Location = location;
		this.ElEntryBox3.Name = "ElEntryBox3";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox2 = this.ElEntryBox3;
		size = new System.Drawing.Size(207, 25);
		elEntryBox2.Size = size;
		this.ElEntryBox3.TabIndex = 3;
		this.ElEntryBox3.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox3.Value = "";
		this.ElEntryBox2.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox2.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox2.CaptionStyle.TextStyle.Text = "A MATERNO";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox3 = this.ElEntryBox2;
		location = new System.Drawing.Point(7, 82);
		elEntryBox3.Location = location;
		this.ElEntryBox2.Name = "ElEntryBox2";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox4 = this.ElEntryBox2;
		size = new System.Drawing.Size(210, 25);
		elEntryBox4.Size = size;
		this.ElEntryBox2.TabIndex = 2;
		this.ElEntryBox2.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox2.Value = "";
		this.ElEntryBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox1.CaptionStyle.TextStyle.Text = "A PATERNO";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox5 = this.ElEntryBox1;
		location = new System.Drawing.Point(7, 36);
		elEntryBox5.Location = location;
		this.ElEntryBox1.Name = "ElEntryBox1";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox6 = this.ElEntryBox1;
		size = new System.Drawing.Size(210, 25);
		elEntryBox6.Size = size;
		this.ElEntryBox1.TabIndex = 1;
		this.ElEntryBox1.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox1.Value = "";
		((System.Windows.Forms.Control)(object)this.ButtonX1).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX1.ColorTable = (eButtonColor)3;
		this.ButtonX1.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX1.HoverImage");
		this.ButtonX1.Image = i2.My.Resources.Resources.Metapackage;
		ButtonX buttonX = this.ButtonX1;
		size = new System.Drawing.Size(45, 45);
		buttonX.ImageFixedSize = size;
		ButtonX buttonX2 = this.ButtonX1;
		location = new System.Drawing.Point(80, 196);
		((System.Windows.Forms.Control)(object)buttonX2).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX1).Name = "ButtonX1";
		ButtonX buttonX3 = this.ButtonX1;
		size = new System.Drawing.Size(138, 62);
		((System.Windows.Forms.Control)(object)buttonX3).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX1).TabIndex = 26;
		this.ButtonX1.Text = "GUARDAR";
		((System.Windows.Forms.Control)(object)this.ButtonX2).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX2.ColorTable = (eButtonColor)3;
		this.ButtonX2.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX2.HoverImage");
		this.ButtonX2.Image = i2.My.Resources.Resources.goma;
		ButtonX buttonX4 = this.ButtonX2;
		size = new System.Drawing.Size(45, 40);
		buttonX4.ImageFixedSize = size;
		ButtonX buttonX5 = this.ButtonX2;
		location = new System.Drawing.Point(275, 196);
		((System.Windows.Forms.Control)(object)buttonX5).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX2).Name = "ButtonX2";
		ButtonX buttonX6 = this.ButtonX2;
		size = new System.Drawing.Size(132, 62);
		((System.Windows.Forms.Control)(object)buttonX6).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX2).TabIndex = 27;
		this.ButtonX2.Text = "LIMPIAR";
		((System.Windows.Forms.Control)(object)this.ButtonX3).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX3.ColorTable = (eButtonColor)3;
		this.ButtonX3.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX3.HoverImage");
		this.ButtonX3.Image = i2.My.Resources.Resources.Vista__148_;
		ButtonX buttonX7 = this.ButtonX3;
		size = new System.Drawing.Size(45, 45);
		buttonX7.ImageFixedSize = size;
		ButtonX buttonX8 = this.ButtonX3;
		location = new System.Drawing.Point(467, 196);
		((System.Windows.Forms.Control)(object)buttonX8).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX3).Name = "ButtonX3";
		ButtonX buttonX9 = this.ButtonX3;
		size = new System.Drawing.Size(127, 62);
		((System.Windows.Forms.Control)(object)buttonX9).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX3).TabIndex = 28;
		this.ButtonX3.Text = "SALIR";
		this.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.PictureBox2.Image = i2.My.Resources.Resources.fondo_mini;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox2;
		location = new System.Drawing.Point(0, 1);
		pictureBox.Location = location;
		this.PictureBox2.Name = "PictureBox2";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox2;
		size = new System.Drawing.Size(635, 275);
		pictureBox2.Size = size;
		this.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox2.TabIndex = 84;
		this.PictureBox2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		this.BackgroundImage = i2.My.Resources.Resources.fondo_mini;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		size = new System.Drawing.Size(636, 275);
		this.ClientSize = size;
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX3);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX2);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX1);
		this.Controls.Add(this.ElDataGridView1);
		this.Controls.Add(this.ElGroupBox1);
		this.Controls.Add(this.PictureBox2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "Form3";
		this.Opacity = 0.8;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Form3";
		this.TransparencyKey = System.Drawing.Color.Gray;
		((System.ComponentModel.ISupportInitialize)this.ElDataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElGroupBox1).EndInit();
		this.ElGroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
		this.ResumeLayout(false);
	}

	private void Form3_FormClosing(object sender, FormClosingEventArgs e)
	{
		decimal num = default(decimal);
		while (decimal.Compare(num, 1m) <= 0)
		{
			num = new decimal(Convert.ToDouble(num) + 0.05);
			MyProject.Forms.Form1.Opacity = Convert.ToDouble(num);
			MyProject.Forms.Form1.Refresh();
		}
	}

	private void Form3_Load(object sender, EventArgs e)
	{
		TABLA();
	}

	private void TABLA()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		ElDataGridView1.Columns.Clear();
		ElDataGridView1.Columns.Add("NOM", "A_PATERNO").ToString();
		ElDataGridView1.Columns.Add("APA", "A_MATERNO").ToString();
		ElDataGridView1.Columns.Add("AMA", "NOMBRE (S)").ToString();
		ElDataGridView1.Columns[0].Width = 180;
		ElDataGridView1.Columns[1].Width = 180;
		ElDataGridView1.Columns[2].Width = 235;
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "SELECT APATERNO,AMATERNO,NOMBRE FROM CAOFI ORDER BY APATERNO,AMATERNO";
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
			ElEntryBox1.Select();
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

	private void TextBox1_LostFocus(object sender, EventArgs e)
	{
		ElEntryBox1.Text = Strings.UCase(ElEntryBox1.Text);
	}

	private void TextBox2_LostFocus(object sender, EventArgs e)
	{
		ElEntryBox2.Text = Strings.UCase(ElEntryBox2.Text);
	}

	private void TextBox3_LostFocus(object sender, EventArgs e)
	{
		ElEntryBox3.Text = Strings.UCase(ElEntryBox3.Text);
	}

	private void Button2_Click_1(object sender, EventArgs e)
	{
		ElEntryBox1.Text = "";
		ElEntryBox2.Text = "";
		ElEntryBox3.Text = "";
	}

	private void Button1_Click_1(object sender, EventArgs e)
	{
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Expected O, but got Unknown
		if ((Operators.CompareString(ElEntryBox1.Text, "", false) != 0) & (Operators.CompareString(ElEntryBox2.Text, "", false) != 0) & (Operators.CompareString(ElEntryBox3.Text, "", false) != 0))
		{
			MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
			string text = "SELECT COUNT(*) FROM CAOFI WHERE APATERNO =  '" + ElEntryBox1.Text + "' AND AMATERNO =  '" + ElEntryBox2.Text + "' AND NOMBRE =  '" + ElEntryBox3.Text + "'";
			string text2 = "INSERT INTO CAOFI (APATERNO,AMATERNO,NOMBRE) VALUES ('" + Strings.Trim(ElEntryBox1.Text) + "','" + Strings.Trim(ElEntryBox2.Text) + "','" + Strings.Trim(ElEntryBox3.Text) + "')";
			int num = 0;
			try
			{
				val.Open();
				MySqlCommand val2 = new MySqlCommand(text, val);
				val2.CommandType = CommandType.Text;
				MySqlDataReader val3 = val2.ExecuteReader();
				while (val3.Read())
				{
					num = Conversions.ToInteger(val3[0]);
				}
				((Component)(object)val2).Dispose();
				val3.Close();
				((DbDataReader)(object)val3).Dispose();
				if (num >= 1)
				{
					MessageBox.Show("EL REGISTRO YA EXISTE", "CAPTURA DE OFICIALES DE CASO", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
					ElEntryBox1.Text = "";
					ElEntryBox2.Text = "";
					ElEntryBox3.Text = "";
					return;
				}
				MySqlCommand val4 = new MySqlCommand(text2, val);
				val4.CommandType = CommandType.Text;
				val4.ExecuteNonQuery();
				((Component)(object)val4).Dispose();
				TABLA();
				ElEntryBox1.Text = "";
				ElEntryBox2.Text = "";
				ElEntryBox3.Text = "";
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
				Close();
				ProjectData.ClearProjectError();
				return;
			}
			finally
			{
			}
		}
		MessageBox.Show("UNO O VARIOS CAMPOS SE ENCUENTRAN VACIOS ", "CAPTURA DE OFICIALES DE CASO", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
	}

	private void ButtonX3_Click(object sender, EventArgs e)
	{
		Close();
	}
}
