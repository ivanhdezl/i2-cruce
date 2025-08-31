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
public class DIEZ : Form
{
	private IContainer components;

	[AccessedThroughProperty("ButtonX1")]
	private ButtonX _ButtonX1;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("ButtonX2")]
	private ButtonX _ButtonX2;

	[AccessedThroughProperty("ButtonX3")]
	private ButtonX _ButtonX3;

	[AccessedThroughProperty("ButtonX4")]
	private ButtonX _ButtonX4;

	[AccessedThroughProperty("ButtonX5")]
	private ButtonX _ButtonX5;

	[AccessedThroughProperty("ElEntryBox1")]
	private ELEntryBox _ElEntryBox1;

	[AccessedThroughProperty("ElEntryBox2")]
	private ELEntryBox _ElEntryBox2;

	[AccessedThroughProperty("ElEntryBox3")]
	private ELEntryBox _ElEntryBox3;

	[AccessedThroughProperty("ElGroupBox1")]
	private ELGroupBox _ElGroupBox1;

	[AccessedThroughProperty("ElDataGridView1")]
	private ELDataGridView _ElDataGridView1;

	private string APA;

	private string AMA;

	private string NOM;

	public string conn_string;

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

	internal virtual ButtonX ButtonX5
	{
		get
		{
			return _ButtonX5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = ButtonX5_Click;
			if (_ButtonX5 != null)
			{
				((Control)(object)_ButtonX5).Click -= value2;
			}
			_ButtonX5 = value;
			if (_ButtonX5 != null)
			{
				((Control)(object)_ButtonX5).Click += value2;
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

	internal virtual ELDataGridView ElDataGridView1
	{
		get
		{
			return _ElDataGridView1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			DataGridViewCellMouseEventHandler value2 = ElDataGridView1_RowHeaderMouseClick;
			if (_ElDataGridView1 != null)
			{
				_ElDataGridView1.RowHeaderMouseClick -= value2;
			}
			_ElDataGridView1 = value;
			if (_ElDataGridView1 != null)
			{
				_ElDataGridView1.RowHeaderMouseClick += value2;
			}
		}
	}

	public DIEZ()
	{
		base.Load += Form13_Load;
		conn_string = new string(Conversions.ToCharArrayRankOne(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=regional;User Id=root;Password=anubis")));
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
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(i2.DIEZ));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		this.ButtonX1 = new ButtonX();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.ButtonX2 = new ButtonX();
		this.ButtonX3 = new ButtonX();
		this.ButtonX4 = new ButtonX();
		this.ButtonX5 = new ButtonX();
		this.ElEntryBox1 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox2 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElEntryBox3 = new Klik.Windows.Forms.v1.EntryLib.ELEntryBox();
		this.ElGroupBox1 = new Klik.Windows.Forms.v1.EntryLib.ELGroupBox();
		this.ElDataGridView1 = new Klik.Windows.Forms.v1.EntryLib.ELDataGridView();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ElGroupBox1).BeginInit();
		this.ElGroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.ElDataGridView1).BeginInit();
		this.SuspendLayout();
		((System.Windows.Forms.Control)(object)this.ButtonX1).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX1.ColorTable = (eButtonColor)3;
		this.ButtonX1.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX1.HoverImage");
		this.ButtonX1.Image = i2.My.Resources.Resources._1__106_;
		ButtonX buttonX = this.ButtonX1;
		System.Drawing.Size imageFixedSize = new System.Drawing.Size(45, 45);
		buttonX.ImageFixedSize = imageFixedSize;
		ButtonX buttonX2 = this.ButtonX1;
		System.Drawing.Point location = new System.Drawing.Point(24, 210);
		((System.Windows.Forms.Control)(object)buttonX2).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX1).Name = "ButtonX1";
		ButtonX buttonX3 = this.ButtonX1;
		imageFixedSize = new System.Drawing.Size(109, 53);
		((System.Windows.Forms.Control)(object)buttonX3).Size = imageFixedSize;
		((System.Windows.Forms.Control)(object)this.ButtonX1).TabIndex = 21;
		this.ButtonX1.Text = "BUSCAR";
		this.PictureBox1.Image = i2.My.Resources.Resources.fondo_mini;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(-2, -1);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		imageFixedSize = new System.Drawing.Size(639, 276);
		pictureBox2.Size = imageFixedSize;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.PictureBox1.TabIndex = 22;
		this.PictureBox1.TabStop = false;
		((System.Windows.Forms.Control)(object)this.ButtonX2).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX2.ColorTable = (eButtonColor)3;
		((System.Windows.Forms.Control)(object)this.ButtonX2).Enabled = false;
		this.ButtonX2.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX2.HoverImage");
		this.ButtonX2.Image = i2.My.Resources.Resources.Metapackage;
		ButtonX buttonX4 = this.ButtonX2;
		imageFixedSize = new System.Drawing.Size(45, 45);
		buttonX4.ImageFixedSize = imageFixedSize;
		ButtonX buttonX5 = this.ButtonX2;
		location = new System.Drawing.Point(139, 210);
		((System.Windows.Forms.Control)(object)buttonX5).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX2).Name = "ButtonX2";
		ButtonX buttonX6 = this.ButtonX2;
		imageFixedSize = new System.Drawing.Size(109, 53);
		((System.Windows.Forms.Control)(object)buttonX6).Size = imageFixedSize;
		((System.Windows.Forms.Control)(object)this.ButtonX2).TabIndex = 24;
		this.ButtonX2.Text = "GUARDAR";
		((System.Windows.Forms.Control)(object)this.ButtonX3).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX3.ColorTable = (eButtonColor)3;
		((System.Windows.Forms.Control)(object)this.ButtonX3).Enabled = false;
		this.ButtonX3.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX3.HoverImage");
		this.ButtonX3.Image = i2.My.Resources.Resources.Explosion;
		ButtonX buttonX7 = this.ButtonX3;
		imageFixedSize = new System.Drawing.Size(45, 45);
		buttonX7.ImageFixedSize = imageFixedSize;
		ButtonX buttonX8 = this.ButtonX3;
		location = new System.Drawing.Point(254, 210);
		((System.Windows.Forms.Control)(object)buttonX8).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX3).Name = "ButtonX3";
		ButtonX buttonX9 = this.ButtonX3;
		imageFixedSize = new System.Drawing.Size(113, 53);
		((System.Windows.Forms.Control)(object)buttonX9).Size = imageFixedSize;
		((System.Windows.Forms.Control)(object)this.ButtonX3).TabIndex = 25;
		this.ButtonX3.Text = "ELIMINAR";
		((System.Windows.Forms.Control)(object)this.ButtonX4).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX4.ColorTable = (eButtonColor)3;
		((System.Windows.Forms.Control)(object)this.ButtonX4).Enabled = false;
		this.ButtonX4.HoverImage = (System.Drawing.Image)resources.GetObject("ButtonX4.HoverImage");
		this.ButtonX4.Image = i2.My.Resources.Resources.goma;
		ButtonX buttonX10 = this.ButtonX4;
		imageFixedSize = new System.Drawing.Size(45, 40);
		buttonX10.ImageFixedSize = imageFixedSize;
		ButtonX buttonX11 = this.ButtonX4;
		location = new System.Drawing.Point(373, 210);
		((System.Windows.Forms.Control)(object)buttonX11).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX4).Name = "ButtonX4";
		ButtonX buttonX12 = this.ButtonX4;
		imageFixedSize = new System.Drawing.Size(116, 53);
		((System.Windows.Forms.Control)(object)buttonX12).Size = imageFixedSize;
		((System.Windows.Forms.Control)(object)this.ButtonX4).TabIndex = 26;
		this.ButtonX4.Text = "LIMPIAR";
		((System.Windows.Forms.Control)(object)this.ButtonX5).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX5.ColorTable = (eButtonColor)3;
		this.ButtonX5.HoverImage = i2.My.Resources.Resources.Image3;
		this.ButtonX5.Image = i2.My.Resources.Resources.Vista__148_;
		ButtonX buttonX13 = this.ButtonX5;
		imageFixedSize = new System.Drawing.Size(45, 45);
		buttonX13.ImageFixedSize = imageFixedSize;
		ButtonX buttonX14 = this.ButtonX5;
		location = new System.Drawing.Point(495, 210);
		((System.Windows.Forms.Control)(object)buttonX14).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX5).Name = "ButtonX5";
		ButtonX buttonX15 = this.ButtonX5;
		imageFixedSize = new System.Drawing.Size(103, 52);
		((System.Windows.Forms.Control)(object)buttonX15).Size = imageFixedSize;
		((System.Windows.Forms.Control)(object)this.ButtonX5).TabIndex = 27;
		this.ButtonX5.Text = "SALIR";
		this.ElEntryBox1.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox1.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox1.CaptionStyle.TextStyle.Text = "A PATERNO";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox = this.ElEntryBox1;
		location = new System.Drawing.Point(7, 36);
		elEntryBox.Location = location;
		this.ElEntryBox1.Name = "ElEntryBox1";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox2 = this.ElEntryBox1;
		imageFixedSize = new System.Drawing.Size(222, 25);
		elEntryBox2.Size = imageFixedSize;
		this.ElEntryBox1.TabIndex = 1;
		this.ElEntryBox1.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox1.Value = "";
		this.ElEntryBox2.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox2.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox2.CaptionStyle.TextStyle.Text = "A MATERNO";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox3 = this.ElEntryBox2;
		location = new System.Drawing.Point(7, 89);
		elEntryBox3.Location = location;
		this.ElEntryBox2.Name = "ElEntryBox2";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox4 = this.ElEntryBox2;
		imageFixedSize = new System.Drawing.Size(222, 25);
		elEntryBox4.Size = imageFixedSize;
		this.ElEntryBox2.TabIndex = 2;
		this.ElEntryBox2.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox2.Value = "";
		this.ElEntryBox3.CaptionStyle.FlashStyle.PaintType = Klik.Windows.Forms.v1.Common.PaintTypes.Solid;
		this.ElEntryBox3.CaptionStyle.FlashStyle.SolidColor = System.Drawing.Color.FromArgb(253, 240, 191);
		this.ElEntryBox3.CaptionStyle.TextStyle.Text = "NOMBRE(S)";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox5 = this.ElEntryBox3;
		location = new System.Drawing.Point(7, 141);
		elEntryBox5.Location = location;
		this.ElEntryBox3.Name = "ElEntryBox3";
		Klik.Windows.Forms.v1.EntryLib.ELEntryBox elEntryBox6 = this.ElEntryBox3;
		imageFixedSize = new System.Drawing.Size(222, 25);
		elEntryBox6.Size = imageFixedSize;
		this.ElEntryBox3.TabIndex = 3;
		this.ElEntryBox3.ValidationStyle.PasswordChar = '\0';
		this.ElEntryBox3.Value = "";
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
		imageFixedSize = new System.Drawing.Size(236, 181);
		elGroupBox3.Size = imageFixedSize;
		this.ElGroupBox1.TabIndex = 20;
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
		location = new System.Drawing.Point(254, 24);
		elDataGridView.Location = location;
		this.ElDataGridView1.Name = "ElDataGridView1";
		Klik.Windows.Forms.v1.EntryLib.ELDataGridView elDataGridView2 = this.ElDataGridView1;
		imageFixedSize = new System.Drawing.Size(344, 169);
		elDataGridView2.Size = imageFixedSize;
		this.ElDataGridView1.TabIndex = 23;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		this.BackgroundImage = i2.My.Resources.Resources.fondo_mini;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		imageFixedSize = new System.Drawing.Size(636, 275);
		this.ClientSize = imageFixedSize;
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX5);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX4);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX3);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX2);
		this.Controls.Add(this.ElDataGridView1);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX1);
		this.Controls.Add(this.ElGroupBox1);
		this.Controls.Add(this.PictureBox1);
		this.DoubleBuffered = true;
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "DIEZ";
		this.Opacity = 0.8;
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "DIEZ";
		this.TransparencyKey = System.Drawing.Color.Gray;
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElEntryBox3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ElGroupBox1).EndInit();
		this.ElGroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.ElDataGridView1).EndInit();
		this.ResumeLayout(false);
	}

	private void TABLA()
	{
		ElDataGridView1.Columns.Clear();
		ElDataGridView1.Columns.Add("APA", "A_PATERNO").ToString();
		ElDataGridView1.Columns.Add("AMA", "A_MATERNO").ToString();
		ElDataGridView1.Columns.Add("NOM", "NOMBRE (S)").ToString();
		ElDataGridView1.Columns[0].Width = 180;
		ElDataGridView1.Columns[1].Width = 180;
		ElDataGridView1.Columns[2].Width = 235;
	}

	private void ButtonX3_Click(object sender, EventArgs e)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		if (MessageBox.Show("¿DESEA ELIMINAR EL REGISTRO EN LA BASE DE DATOS?", "DESIGNACION DE CASOS", MessageBoxButtons.YesNo) != DialogResult.Yes)
		{
			return;
		}
		MySqlConnection val = new MySqlConnection(conn_string);
		string text = "DELETE FROM CAOFI WHERE APATERNO =  '" + ElEntryBox1.Text + "' AND AMATERNO = '" + ElEntryBox2.Text + "' AND NOMBRE = '" + ElEntryBox3.Text + "'";
		try
		{
			val.Open();
			MySqlCommand val2 = new MySqlCommand(text, val);
			val2.CommandType = CommandType.Text;
			MySqlDataReader val3 = val2.ExecuteReader();
			((Component)(object)val2).Dispose();
			val3.Close();
			((DbDataReader)(object)val3).Dispose();
			val.Close();
			((Component)(object)val).Dispose();
			ElEntryBox1.Text = "";
			ElEntryBox2.Text = "";
			ElEntryBox3.Text = "";
			((Control)(object)ButtonX1).Enabled = true;
			((Control)(object)ButtonX2).Enabled = false;
			((Control)(object)ButtonX3).Enabled = false;
			((Control)(object)ButtonX4).Enabled = false;
			TABLA();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
			val.Close();
			((Component)(object)val).Dispose();
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}

	private void ButtonX1_Click(object sender, EventArgs e)
	{
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected O, but got Unknown
		if ((Operators.CompareString(ElEntryBox1.Text, "", false) != 0) | (Operators.CompareString(ElEntryBox2.Text, "", false) != 0) | (Operators.CompareString(ElEntryBox3.Text, "", false) != 0))
		{
			TABLA();
			MySqlConnection val = new MySqlConnection(conn_string);
			string text = "";
			if (Operators.CompareString(ElEntryBox1.Text, "", false) != 0)
			{
				text = "APATERNO LIKE '" + ElEntryBox1.Text + "'";
			}
			if (Operators.CompareString(ElEntryBox2.Text, "", false) != 0)
			{
				text = ((Operators.CompareString(text, "", false) != 0) ? (text + " AND AMATERNO LIKE '" + ElEntryBox2.Text + "'") : ("AMATERNO LIKE '" + ElEntryBox2.Text + "'"));
			}
			if (Operators.CompareString(ElEntryBox3.Text, "", false) != 0)
			{
				text = ((Operators.CompareString(text, "", false) != 0) ? (text + " AND NOMBRE LIKE '" + ElEntryBox3.Text + "'") : ("NOMBRE LIKE '" + ElEntryBox3.Text + "'"));
			}
			string text2 = "SELECT * FROM CAOFI WHERE " + text;
			string text3 = Conversions.ToString(0);
			try
			{
				val.Open();
				MySqlCommand val2 = new MySqlCommand(text2, val);
				val2.CommandType = CommandType.Text;
				MySqlDataReader val3 = val2.ExecuteReader();
				while (val3.Read())
				{
					ElDataGridView1.Rows.Add(RuntimeHelpers.GetObjectValue(val3[0]), RuntimeHelpers.GetObjectValue(val3[1]), RuntimeHelpers.GetObjectValue(val3[2]));
					text3 = Conversions.ToString(Conversions.ToDouble(text3) + 1.0);
				}
				if (Conversions.ToDouble(text3) > 0.0)
				{
					ElEntryBox1.Text = "";
					ElEntryBox2.Text = "";
					ElEntryBox3.Text = "";
				}
				else
				{
					MessageBox.Show("NO SE ENCONTRO INFORMACION", "CONSULTA DE OFICIALES DE CASO", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
					ElEntryBox1.Text = "";
					ElEntryBox1.Select();
					ElEntryBox2.Text = "";
					ElEntryBox3.Text = "";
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
		MessageBox.Show("UNO O MAS CAMPOS DEBEN CONTENER INFORMACION", "CONSULTA DE OFICIALES DE CASO", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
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

	private void Form13_Load(object sender, EventArgs e)
	{
		TABLA();
	}

	private void ButtonX4_Click(object sender, EventArgs e)
	{
		ElEntryBox1.Text = "";
		ElEntryBox2.Text = "";
		ElEntryBox3.Text = "";
		((Control)(object)ButtonX1).Enabled = true;
		((Control)(object)ButtonX2).Enabled = false;
		((Control)(object)ButtonX3).Enabled = false;
		((Control)(object)ButtonX4).Enabled = false;
		TABLA();
	}

	private void ButtonX2_Click(object sender, EventArgs e)
	{
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Expected O, but got Unknown
		if (MessageBox.Show("¿DESEA REALIZAR LOS CAMBIOS A LA BASE DE DATOS?", "DESIGNACION DE CASOS", MessageBoxButtons.YesNo) != DialogResult.Yes)
		{
			return;
		}
		MySqlConnection val = new MySqlConnection(conn_string);
		string text = "UPDATE CAOFI SET APATERNO =  '" + ElEntryBox1.Text + "', AMATERNO =  '" + ElEntryBox2.Text + "', NOMBRE =  '" + ElEntryBox3.Text + "' WHERE APATERNO =  '" + APA + "' AND AMATERNO =  '" + AMA + "' AND NOMBRE =  '" + NOM + "'";
		try
		{
			val.Open();
			MySqlCommand val2 = new MySqlCommand(text, val);
			val2.ExecuteNonQuery();
			((Component)(object)val2).Dispose();
			val.Close();
			((Component)(object)val).Dispose();
			((Control)(object)ButtonX1).Enabled = true;
			((Control)(object)ButtonX2).Enabled = false;
			((Control)(object)ButtonX3).Enabled = false;
			((Control)(object)ButtonX4).Enabled = false;
			TABLA();
			string text2 = "";
			if (Operators.CompareString(ElEntryBox1.Text, "", false) != 0)
			{
				text2 = "APATERNO LIKE '" + ElEntryBox1.Text + "'";
			}
			if (Operators.CompareString(ElEntryBox2.Text, "", false) != 0)
			{
				text2 = ((Operators.CompareString(text2, "", false) != 0) ? (text2 + " AND AMATERNO LIKE '" + ElEntryBox2.Text + "'") : ("AMATERNO LIKE '" + ElEntryBox2.Text + "'"));
			}
			if (Operators.CompareString(ElEntryBox3.Text, "", false) != 0)
			{
				text2 = ((Operators.CompareString(text2, "", false) != 0) ? (text2 + " AND NOMBRE LIKE '" + ElEntryBox3.Text + "'") : ("NOMBRE LIKE '" + ElEntryBox3.Text + "'"));
			}
			string text3 = "SELECT * FROM CAOFI WHERE " + text2;
			val.Open();
			MySqlCommand val3 = new MySqlCommand(text3, val);
			val3.CommandType = CommandType.Text;
			MySqlDataReader val4 = val3.ExecuteReader();
			while (val4.Read())
			{
				ElDataGridView1.Rows.Add(RuntimeHelpers.GetObjectValue(val4[0]), RuntimeHelpers.GetObjectValue(val4[1]), RuntimeHelpers.GetObjectValue(val4[2]));
			}
			ElEntryBox1.Text = "";
			ElEntryBox2.Text = "";
			ElEntryBox3.Text = "";
			((Component)(object)val3).Dispose();
			val4.Close();
			((DbDataReader)(object)val4).Dispose();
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
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}

	private void ElDataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
	{
		ElEntryBox1.Text = ElDataGridView1.CurrentRow.Cells[0].EditedFormattedValue.ToString();
		ElEntryBox2.Text = ElDataGridView1.CurrentRow.Cells[1].EditedFormattedValue.ToString();
		ElEntryBox3.Text = ElDataGridView1.CurrentRow.Cells[2].EditedFormattedValue.ToString();
		((Control)(object)ButtonX1).Enabled = false;
		((Control)(object)ButtonX2).Enabled = true;
		((Control)(object)ButtonX3).Enabled = true;
		((Control)(object)ButtonX4).Enabled = true;
		APA = ElEntryBox1.Text;
		AMA = ElEntryBox2.Text;
		NOM = ElEntryBox3.Text;
	}

	private void ButtonX5_Click(object sender, EventArgs e)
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
