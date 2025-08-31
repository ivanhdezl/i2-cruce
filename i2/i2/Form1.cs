using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using i2.My;
using i2.My.Resources;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;

namespace i2;

[DesignerGenerated]
public class Form1 : Form
{
	private IContainer components;

	[AccessedThroughProperty("OpenFileDialog2")]
	private OpenFileDialog _OpenFileDialog2;

	[AccessedThroughProperty("ProgressBar1")]
	private ProgressBar _ProgressBar1;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("BubbleBar1")]
	private BubbleBar _BubbleBar1;

	[AccessedThroughProperty("BubbleBarTab1")]
	private BubbleBarTab _BubbleBarTab1;

	[AccessedThroughProperty("BubbleButton1")]
	private BubbleButton _BubbleButton1;

	[AccessedThroughProperty("BubbleBar2")]
	private BubbleBar _BubbleBar2;

	[AccessedThroughProperty("BubbleBarTab2")]
	private BubbleBarTab _BubbleBarTab2;

	[AccessedThroughProperty("BubbleButton2")]
	private BubbleButton _BubbleButton2;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[AccessedThroughProperty("Button6")]
	private Button _Button6;

	[AccessedThroughProperty("Button7")]
	private Button _Button7;

	[AccessedThroughProperty("Button8")]
	private Button _Button8;

	[AccessedThroughProperty("Button9")]
	private Button _Button9;

	[AccessedThroughProperty("Button10")]
	private Button _Button10;

	[AccessedThroughProperty("Button11")]
	private Button _Button11;

	[AccessedThroughProperty("Button12")]
	private Button _Button12;

	[AccessedThroughProperty("Button13")]
	private Button _Button13;

	[AccessedThroughProperty("Button14")]
	private Button _Button14;

	[AccessedThroughProperty("PictureBox3")]
	private PictureBox _PictureBox3;

	internal virtual OpenFileDialog OpenFileDialog2
	{
		get
		{
			return _OpenFileDialog2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_OpenFileDialog2 = value;
		}
	}

	internal virtual ProgressBar ProgressBar1
	{
		get
		{
			return _ProgressBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ProgressBar1 = value;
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

	internal virtual BubbleBar BubbleBar1
	{
		get
		{
			return _BubbleBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_BubbleBar1 = value;
		}
	}

	internal virtual BubbleBarTab BubbleBarTab1
	{
		get
		{
			return _BubbleBarTab1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_BubbleBarTab1 = value;
		}
	}

	internal virtual BubbleButton BubbleButton1
	{
		get
		{
			return _BubbleButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			ClickEventHandler val = new ClickEventHandler(BubbleButton1_Click);
			if (_BubbleButton1 != null)
			{
				_BubbleButton1.Click -= val;
			}
			_BubbleButton1 = value;
			if (_BubbleButton1 != null)
			{
				_BubbleButton1.Click += val;
			}
		}
	}

	internal virtual BubbleBar BubbleBar2
	{
		get
		{
			return _BubbleBar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_BubbleBar2 = value;
		}
	}

	internal virtual BubbleBarTab BubbleBarTab2
	{
		get
		{
			return _BubbleBarTab2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_BubbleBarTab2 = value;
		}
	}

	internal virtual BubbleButton BubbleButton2
	{
		get
		{
			return _BubbleButton2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_BubbleButton2 = value;
		}
	}

	internal virtual Button Button1
	{
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button1_MouseEnter;
			EventHandler value3 = Button1_MouseLeave;
			EventHandler value4 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.MouseEnter -= value2;
				_Button1.MouseLeave -= value3;
				_Button1.Click -= value4;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.MouseEnter += value2;
				_Button1.MouseLeave += value3;
				_Button1.Click += value4;
			}
		}
	}

	internal virtual Button Button2
	{
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button2_MouseEnter;
			EventHandler value3 = Button2_MouseLeave;
			EventHandler value4 = Button2_Click;
			if (_Button2 != null)
			{
				_Button2.MouseEnter -= value2;
				_Button2.MouseLeave -= value3;
				_Button2.Click -= value4;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.MouseEnter += value2;
				_Button2.MouseLeave += value3;
				_Button2.Click += value4;
			}
		}
	}

	internal virtual Button Button3
	{
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button3_MouseEnter;
			EventHandler value3 = Button3_MouseLeave;
			EventHandler value4 = Button3_Click;
			if (_Button3 != null)
			{
				_Button3.MouseEnter -= value2;
				_Button3.MouseLeave -= value3;
				_Button3.Click -= value4;
			}
			_Button3 = value;
			if (_Button3 != null)
			{
				_Button3.MouseEnter += value2;
				_Button3.MouseLeave += value3;
				_Button3.Click += value4;
			}
		}
	}

	internal virtual Button Button4
	{
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button4_MouseEnter;
			EventHandler value3 = Button4_MouseLeave;
			EventHandler value4 = Button4_Click;
			if (_Button4 != null)
			{
				_Button4.MouseEnter -= value2;
				_Button4.MouseLeave -= value3;
				_Button4.Click -= value4;
			}
			_Button4 = value;
			if (_Button4 != null)
			{
				_Button4.MouseEnter += value2;
				_Button4.MouseLeave += value3;
				_Button4.Click += value4;
			}
		}
	}

	internal virtual Button Button5
	{
		get
		{
			return _Button5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button5_Click;
			EventHandler value3 = Button5_MouseEnter;
			EventHandler value4 = Button5_MouseLeave;
			if (_Button5 != null)
			{
				_Button5.Click -= value2;
				_Button5.MouseEnter -= value3;
				_Button5.MouseLeave -= value4;
			}
			_Button5 = value;
			if (_Button5 != null)
			{
				_Button5.Click += value2;
				_Button5.MouseEnter += value3;
				_Button5.MouseLeave += value4;
			}
		}
	}

	internal virtual Button Button6
	{
		get
		{
			return _Button6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button6_Click;
			EventHandler value3 = Button6_MouseEnter;
			EventHandler value4 = Button6_MouseLeave;
			if (_Button6 != null)
			{
				_Button6.Click -= value2;
				_Button6.MouseEnter -= value3;
				_Button6.MouseLeave -= value4;
			}
			_Button6 = value;
			if (_Button6 != null)
			{
				_Button6.Click += value2;
				_Button6.MouseEnter += value3;
				_Button6.MouseLeave += value4;
			}
		}
	}

	internal virtual Button Button7
	{
		get
		{
			return _Button7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button7_Click;
			EventHandler value3 = Button7_MouseEnter;
			EventHandler value4 = Button7_MouseLeave;
			if (_Button7 != null)
			{
				_Button7.Click -= value2;
				_Button7.MouseEnter -= value3;
				_Button7.MouseLeave -= value4;
			}
			_Button7 = value;
			if (_Button7 != null)
			{
				_Button7.Click += value2;
				_Button7.MouseEnter += value3;
				_Button7.MouseLeave += value4;
			}
		}
	}

	internal virtual Button Button8
	{
		get
		{
			return _Button8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button8_Click;
			EventHandler value3 = Button8_MouseEnter;
			EventHandler value4 = Button8_MouseLeave;
			if (_Button8 != null)
			{
				_Button8.Click -= value2;
				_Button8.MouseEnter -= value3;
				_Button8.MouseLeave -= value4;
			}
			_Button8 = value;
			if (_Button8 != null)
			{
				_Button8.Click += value2;
				_Button8.MouseEnter += value3;
				_Button8.MouseLeave += value4;
			}
		}
	}

	internal virtual Button Button9
	{
		get
		{
			return _Button9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button9_Click;
			EventHandler value3 = Button9_MouseEnter;
			EventHandler value4 = Button9_MouseLeave;
			if (_Button9 != null)
			{
				_Button9.Click -= value2;
				_Button9.MouseEnter -= value3;
				_Button9.MouseLeave -= value4;
			}
			_Button9 = value;
			if (_Button9 != null)
			{
				_Button9.Click += value2;
				_Button9.MouseEnter += value3;
				_Button9.MouseLeave += value4;
			}
		}
	}

	internal virtual Button Button10
	{
		get
		{
			return _Button10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button10_Click;
			EventHandler value3 = Button10_MouseEnter;
			EventHandler value4 = Button10_MouseLeave;
			if (_Button10 != null)
			{
				_Button10.Click -= value2;
				_Button10.MouseEnter -= value3;
				_Button10.MouseLeave -= value4;
			}
			_Button10 = value;
			if (_Button10 != null)
			{
				_Button10.Click += value2;
				_Button10.MouseEnter += value3;
				_Button10.MouseLeave += value4;
			}
		}
	}

	internal virtual Button Button11
	{
		get
		{
			return _Button11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button11_Click;
			EventHandler value3 = Button11_MouseEnter;
			EventHandler value4 = Button11_MouseLeave;
			if (_Button11 != null)
			{
				_Button11.Click -= value2;
				_Button11.MouseEnter -= value3;
				_Button11.MouseLeave -= value4;
			}
			_Button11 = value;
			if (_Button11 != null)
			{
				_Button11.Click += value2;
				_Button11.MouseEnter += value3;
				_Button11.MouseLeave += value4;
			}
		}
	}

	internal virtual Button Button12
	{
		get
		{
			return _Button12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button12_MouseEnter;
			EventHandler value3 = Button12_MouseLeave;
			EventHandler value4 = Button12_Click;
			if (_Button12 != null)
			{
				_Button12.MouseEnter -= value2;
				_Button12.MouseLeave -= value3;
				_Button12.Click -= value4;
			}
			_Button12 = value;
			if (_Button12 != null)
			{
				_Button12.MouseEnter += value2;
				_Button12.MouseLeave += value3;
				_Button12.Click += value4;
			}
		}
	}

	internal virtual Button Button13
	{
		get
		{
			return _Button13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button13_MouseEnter;
			EventHandler value3 = Button13_MouseLeave;
			EventHandler value4 = Button13_Click;
			if (_Button13 != null)
			{
				_Button13.MouseEnter -= value2;
				_Button13.MouseLeave -= value3;
				_Button13.Click -= value4;
			}
			_Button13 = value;
			if (_Button13 != null)
			{
				_Button13.MouseEnter += value2;
				_Button13.MouseLeave += value3;
				_Button13.Click += value4;
			}
		}
	}

	internal virtual Button Button14
	{
		get
		{
			return _Button14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = Button14_MouseEnter;
			EventHandler value3 = Button14_MouseLeave;
			EventHandler value4 = Button14_Click;
			if (_Button14 != null)
			{
				_Button14.MouseEnter -= value2;
				_Button14.MouseLeave -= value3;
				_Button14.Click -= value4;
			}
			_Button14 = value;
			if (_Button14 != null)
			{
				_Button14.MouseEnter += value2;
				_Button14.MouseLeave += value3;
				_Button14.Click += value4;
			}
		}
	}

	internal virtual PictureBox PictureBox3
	{
		get
		{
			return _PictureBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = PictureBox3_Click;
			if (_PictureBox3 != null)
			{
				_PictureBox3.Click -= value2;
			}
			_PictureBox3 = value;
			if (_PictureBox3 != null)
			{
				_PictureBox3.Click += value2;
			}
		}
	}

	public Form1()
	{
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
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(i2.Form1));
		this.OpenFileDialog2 = new System.Windows.Forms.OpenFileDialog();
		this.ProgressBar1 = new System.Windows.Forms.ProgressBar();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.BubbleBar1 = new BubbleBar();
		this.BubbleBarTab1 = new BubbleBarTab(this.components);
		this.BubbleButton1 = new BubbleButton();
		this.BubbleBar2 = new BubbleBar();
		this.BubbleBarTab2 = new BubbleBarTab(this.components);
		this.BubbleButton2 = new BubbleButton();
		this.Button1 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.Button3 = new System.Windows.Forms.Button();
		this.Button4 = new System.Windows.Forms.Button();
		this.Button5 = new System.Windows.Forms.Button();
		this.Button6 = new System.Windows.Forms.Button();
		this.Button7 = new System.Windows.Forms.Button();
		this.Button8 = new System.Windows.Forms.Button();
		this.Button9 = new System.Windows.Forms.Button();
		this.Button10 = new System.Windows.Forms.Button();
		this.Button11 = new System.Windows.Forms.Button();
		this.Button12 = new System.Windows.Forms.Button();
		this.Button13 = new System.Windows.Forms.Button();
		this.Button14 = new System.Windows.Forms.Button();
		this.PictureBox3 = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.BubbleBar1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.BubbleBar2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox3).BeginInit();
		this.SuspendLayout();
		this.OpenFileDialog2.FileName = "OpenFileDialog2";
		this.OpenFileDialog2.Multiselect = true;
		System.Windows.Forms.ProgressBar progressBar = this.ProgressBar1;
		System.Drawing.Point location = new System.Drawing.Point(488, 58);
		progressBar.Location = location;
		this.ProgressBar1.Name = "ProgressBar1";
		System.Windows.Forms.ProgressBar progressBar2 = this.ProgressBar1;
		System.Drawing.Size size = new System.Drawing.Size(166, 20);
		progressBar2.Size = size;
		this.ProgressBar1.TabIndex = 3;
		this.ProgressBar1.Visible = false;
		this.PictureBox1.Image = i2.My.Resources.Resources.FONDOI2;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(-4, -6);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(857, 648);
		pictureBox2.Size = size;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.PictureBox1.TabIndex = 4;
		this.PictureBox1.TabStop = false;
		this.BubbleBar1.Alignment = (eBubbleButtonAlignment)1;
		this.BubbleBar1.AntiAlias = true;
		((System.Windows.Forms.Control)(object)this.BubbleBar1).BackColor = System.Drawing.Color.Transparent;
		this.BubbleBar1.ButtonBackAreaStyle.BackColor = System.Drawing.Color.Transparent;
		this.BubbleBar1.ButtonBackAreaStyle.BorderBottomWidth = 1;
		this.BubbleBar1.ButtonBackAreaStyle.BorderColor = System.Drawing.Color.FromArgb(180, 245, 245, 245);
		this.BubbleBar1.ButtonBackAreaStyle.BorderLeftWidth = 1;
		this.BubbleBar1.ButtonBackAreaStyle.BorderRightWidth = 1;
		this.BubbleBar1.ButtonBackAreaStyle.BorderTopWidth = 1;
		this.BubbleBar1.ButtonBackAreaStyle.PaddingBottom = 3;
		this.BubbleBar1.ButtonBackAreaStyle.PaddingLeft = 3;
		this.BubbleBar1.ButtonBackAreaStyle.PaddingRight = 3;
		this.BubbleBar1.ButtonBackAreaStyle.PaddingTop = 3;
		BubbleBar bubbleBar = this.BubbleBar1;
		size = new System.Drawing.Size(58, 58);
		bubbleBar.ImageSizeLarge = size;
		BubbleBar bubbleBar2 = this.BubbleBar1;
		size = new System.Drawing.Size(24, 24);
		bubbleBar2.ImageSizeNormal = size;
		BubbleBar bubbleBar3 = this.BubbleBar1;
		location = new System.Drawing.Point(778, 178);
		((System.Windows.Forms.Control)(object)bubbleBar3).Location = location;
		this.BubbleBar1.MouseOverTabColors.BorderColor = System.Drawing.SystemColors.Highlight;
		((System.Windows.Forms.Control)(object)this.BubbleBar1).Name = "BubbleBar1";
		this.BubbleBar1.SelectedTab = this.BubbleBarTab1;
		this.BubbleBar1.SelectedTabColors.BorderColor = System.Drawing.Color.Black;
		BubbleBar bubbleBar4 = this.BubbleBar1;
		size = new System.Drawing.Size(55, 32);
		((System.Windows.Forms.Control)(object)bubbleBar4).Size = size;
		((System.Windows.Forms.Control)(object)this.BubbleBar1).TabIndex = 5;
		this.BubbleBar1.Tabs.Add(this.BubbleBarTab1);
		((System.Windows.Forms.Control)(object)this.BubbleBar1).Text = "BubbleBar1";
		this.BubbleBarTab1.BackColor = System.Drawing.Color.FromArgb(221, 230, 247);
		this.BubbleBarTab1.BackColor2 = System.Drawing.Color.FromArgb(138, 168, 228);
		this.BubbleBarTab1.Buttons.AddRange((BubbleButton[])(object)new BubbleButton[1] { this.BubbleButton1 });
		this.BubbleBarTab1.DarkBorderColor = System.Drawing.Color.FromArgb(190, 105, 105, 105);
		this.BubbleBarTab1.LightBorderColor = System.Drawing.Color.FromArgb(128, 255, 255, 255);
		this.BubbleBarTab1.Name = "BubbleBarTab1";
		this.BubbleBarTab1.PredefinedColor = (eTabItemColor)1;
		this.BubbleBarTab1.Text = "BubbleBarTab1";
		this.BubbleBarTab1.TextColor = System.Drawing.Color.Black;
		this.BubbleButton1.Image = (System.Drawing.Image)resources.GetObject("BubbleButton1.Image");
		this.BubbleButton1.ImageLarge = (System.Drawing.Image)resources.GetObject("BubbleButton1.ImageLarge");
		this.BubbleButton1.Name = "BubbleButton1";
		this.BubbleButton1.TooltipText = "SALIR";
		this.BubbleBar2.Alignment = (eBubbleButtonAlignment)1;
		this.BubbleBar2.AntiAlias = true;
		((System.Windows.Forms.Control)(object)this.BubbleBar2).BackColor = System.Drawing.Color.Transparent;
		this.BubbleBar2.ButtonBackAreaStyle.BackColor = System.Drawing.Color.Transparent;
		this.BubbleBar2.ButtonBackAreaStyle.BorderBottomWidth = 1;
		this.BubbleBar2.ButtonBackAreaStyle.BorderColor = System.Drawing.Color.FromArgb(180, 245, 245, 245);
		this.BubbleBar2.ButtonBackAreaStyle.BorderLeftWidth = 1;
		this.BubbleBar2.ButtonBackAreaStyle.BorderRightWidth = 1;
		this.BubbleBar2.ButtonBackAreaStyle.BorderTopWidth = 1;
		this.BubbleBar2.ButtonBackAreaStyle.PaddingBottom = 3;
		this.BubbleBar2.ButtonBackAreaStyle.PaddingLeft = 3;
		this.BubbleBar2.ButtonBackAreaStyle.PaddingRight = 3;
		this.BubbleBar2.ButtonBackAreaStyle.PaddingTop = 3;
		BubbleBar bubbleBar5 = this.BubbleBar2;
		size = new System.Drawing.Size(58, 58);
		bubbleBar5.ImageSizeLarge = size;
		BubbleBar bubbleBar6 = this.BubbleBar2;
		size = new System.Drawing.Size(24, 24);
		bubbleBar6.ImageSizeNormal = size;
		BubbleBar bubbleBar7 = this.BubbleBar2;
		location = new System.Drawing.Point(778, 89);
		((System.Windows.Forms.Control)(object)bubbleBar7).Location = location;
		this.BubbleBar2.MouseOverTabColors.BorderColor = System.Drawing.SystemColors.Highlight;
		((System.Windows.Forms.Control)(object)this.BubbleBar2).Name = "BubbleBar2";
		this.BubbleBar2.SelectedTab = this.BubbleBarTab2;
		this.BubbleBar2.SelectedTabColors.BorderColor = System.Drawing.Color.Black;
		BubbleBar bubbleBar8 = this.BubbleBar2;
		size = new System.Drawing.Size(55, 32);
		((System.Windows.Forms.Control)(object)bubbleBar8).Size = size;
		((System.Windows.Forms.Control)(object)this.BubbleBar2).TabIndex = 6;
		this.BubbleBar2.Tabs.Add(this.BubbleBarTab2);
		((System.Windows.Forms.Control)(object)this.BubbleBar2).Text = "BubbleBar2";
		this.BubbleBarTab2.BackColor = System.Drawing.Color.FromArgb(221, 230, 247);
		this.BubbleBarTab2.BackColor2 = System.Drawing.Color.FromArgb(138, 168, 228);
		this.BubbleBarTab2.Buttons.AddRange((BubbleButton[])(object)new BubbleButton[1] { this.BubbleButton2 });
		this.BubbleBarTab2.DarkBorderColor = System.Drawing.Color.FromArgb(190, 105, 105, 105);
		this.BubbleBarTab2.LightBorderColor = System.Drawing.Color.FromArgb(128, 255, 255, 255);
		this.BubbleBarTab2.Name = "BubbleBarTab2";
		this.BubbleBarTab2.PredefinedColor = (eTabItemColor)1;
		this.BubbleBarTab2.Text = "BubbleBarTab1";
		this.BubbleBarTab2.TextColor = System.Drawing.Color.Black;
		this.BubbleButton2.Image = (System.Drawing.Image)resources.GetObject("BubbleButton2.Image");
		this.BubbleButton2.ImageLarge = (System.Drawing.Image)resources.GetObject("BubbleButton2.ImageLarge");
		this.BubbleButton2.Name = "BubbleButton2";
		this.BubbleButton2.TooltipText = "AYUDA";
		System.Windows.Forms.Button button = this.Button1;
		location = new System.Drawing.Point(85, 95);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		size = new System.Drawing.Size(164, 59);
		button2.Size = size;
		this.Button1.TabIndex = 7;
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(85, 175);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(164, 59);
		button4.Size = size;
		this.Button2.TabIndex = 8;
		this.Button2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.Button3;
		location = new System.Drawing.Point(85, 254);
		button5.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button6 = this.Button3;
		size = new System.Drawing.Size(164, 59);
		button6.Size = size;
		this.Button3.TabIndex = 9;
		this.Button3.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.Button4;
		location = new System.Drawing.Point(85, 331);
		button7.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button8 = this.Button4;
		size = new System.Drawing.Size(164, 59);
		button8.Size = size;
		this.Button4.TabIndex = 10;
		this.Button4.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.Button5;
		location = new System.Drawing.Point(85, 404);
		button9.Location = location;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button10 = this.Button5;
		size = new System.Drawing.Size(164, 59);
		button10.Size = size;
		this.Button5.TabIndex = 11;
		this.Button5.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.Button6;
		location = new System.Drawing.Point(85, 480);
		button11.Location = location;
		this.Button6.Name = "Button6";
		System.Windows.Forms.Button button12 = this.Button6;
		size = new System.Drawing.Size(164, 59);
		button12.Size = size;
		this.Button6.TabIndex = 12;
		this.Button6.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.Button7;
		location = new System.Drawing.Point(85, 555);
		button13.Location = location;
		this.Button7.Name = "Button7";
		System.Windows.Forms.Button button14 = this.Button7;
		size = new System.Drawing.Size(164, 59);
		button14.Size = size;
		this.Button7.TabIndex = 13;
		this.Button7.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.Button8;
		location = new System.Drawing.Point(490, 84);
		button15.Location = location;
		this.Button8.Name = "Button8";
		System.Windows.Forms.Button button16 = this.Button8;
		size = new System.Drawing.Size(164, 59);
		button16.Size = size;
		this.Button8.TabIndex = 14;
		this.Button8.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.Button9;
		location = new System.Drawing.Point(490, 149);
		button17.Location = location;
		this.Button9.Name = "Button9";
		System.Windows.Forms.Button button18 = this.Button9;
		size = new System.Drawing.Size(164, 59);
		button18.Size = size;
		this.Button9.TabIndex = 15;
		this.Button9.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.Button10;
		location = new System.Drawing.Point(490, 214);
		button19.Location = location;
		this.Button10.Name = "Button10";
		System.Windows.Forms.Button button20 = this.Button10;
		size = new System.Drawing.Size(164, 59);
		button20.Size = size;
		this.Button10.TabIndex = 16;
		this.Button10.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.Button11;
		location = new System.Drawing.Point(490, 279);
		button21.Location = location;
		this.Button11.Name = "Button11";
		System.Windows.Forms.Button button22 = this.Button11;
		size = new System.Drawing.Size(164, 59);
		button22.Size = size;
		this.Button11.TabIndex = 17;
		this.Button11.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.Button12;
		location = new System.Drawing.Point(488, 425);
		button23.Location = location;
		this.Button12.Name = "Button12";
		System.Windows.Forms.Button button24 = this.Button12;
		size = new System.Drawing.Size(164, 59);
		button24.Size = size;
		this.Button12.TabIndex = 18;
		this.Button12.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.Button13;
		location = new System.Drawing.Point(488, 490);
		button25.Location = location;
		this.Button13.Name = "Button13";
		System.Windows.Forms.Button button26 = this.Button13;
		size = new System.Drawing.Size(164, 59);
		button26.Size = size;
		this.Button13.TabIndex = 19;
		this.Button13.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.Button14;
		location = new System.Drawing.Point(488, 555);
		button27.Location = location;
		this.Button14.Name = "Button14";
		System.Windows.Forms.Button button28 = this.Button14;
		size = new System.Drawing.Size(164, 59);
		button28.Size = size;
		this.Button14.TabIndex = 20;
		this.Button14.UseVisualStyleBackColor = true;
		this.PictureBox3.BackColor = System.Drawing.Color.Gray;
		this.PictureBox3.Image = i2.My.Resources.Resources.pf360;
		System.Windows.Forms.PictureBox pictureBox3 = this.PictureBox3;
		location = new System.Drawing.Point(765, 225);
		pictureBox3.Location = location;
		this.PictureBox3.Name = "PictureBox3";
		System.Windows.Forms.PictureBox pictureBox4 = this.PictureBox3;
		size = new System.Drawing.Size(75, 74);
		pictureBox4.Size = size;
		this.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox3.TabIndex = 21;
		this.PictureBox3.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 14f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		this.BackgroundImage = i2.My.Resources.Resources.FONDOI2;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		size = new System.Drawing.Size(852, 635);
		this.ClientSize = size;
		this.Controls.Add(this.PictureBox3);
		this.Controls.Add(this.Button14);
		this.Controls.Add(this.Button13);
		this.Controls.Add(this.Button12);
		this.Controls.Add(this.Button11);
		this.Controls.Add(this.Button10);
		this.Controls.Add(this.Button9);
		this.Controls.Add(this.Button8);
		this.Controls.Add(this.Button7);
		this.Controls.Add(this.Button6);
		this.Controls.Add(this.Button5);
		this.Controls.Add(this.Button4);
		this.Controls.Add(this.Button3);
		this.Controls.Add(this.Button2);
		this.Controls.Add(this.Button1);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.BubbleBar2);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.BubbleBar1);
		this.Controls.Add(this.ProgressBar1);
		this.Controls.Add(this.PictureBox1);
		this.DoubleBuffered = true;
		this.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "Form1";
		this.Opacity = 0.9;
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "GRAFICAS i2";
		this.TransparencyKey = System.Drawing.Color.Gray;
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.BubbleBar1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.BubbleBar2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox3).EndInit();
		this.ResumeLayout(false);
	}

	public static void FadeForm(Form FadeForm, byte NumberOfSteps)
	{
		double num = Convert.ToDouble(100f / (float)(int)NumberOfSteps);
		double num2 = 100.0;
		byte b = 0;
		byte b2 = NumberOfSteps;
		b = 0;
		while ((uint)b <= (uint)b2)
		{
			FadeForm.Opacity = num2 / 100.0;
			FadeForm.Refresh();
			num2 -= num;
			checked
			{
				b = (byte)unchecked((uint)(b + 1));
			}
		}
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		if (Directory.Exists("c:\\IP"))
		{
			if (File.Exists("c:\\IP\\IP.txt"))
			{
				StreamReader streamReader = new StreamReader("C:\\IP\\IP.txt");
				while (streamReader.Peek() != -1)
				{
					VARIABLES.IPS = streamReader.ReadLine();
				}
			}
			else
			{
				object obj = File.CreateText("c:\\IP\\IP.txt");
				NewLateBinding.LateCall(obj, (Type)null, "WriteLine", new object[1] { "localhost" }, (string[])null, (Type[])null, (bool[])null, true);
				NewLateBinding.LateCall(obj, (Type)null, "close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
				VARIABLES.IPS = "localhost";
			}
		}
		else
		{
			object obj2 = Directory.CreateDirectory("c:\\IP");
			object obj = File.CreateText("c:\\IP\\IP.txt");
			NewLateBinding.LateCall(obj, (Type)null, "WriteLine", new object[1] { "localhost" }, (string[])null, (Type[])null, (bool[])null, true);
			NewLateBinding.LateCall(obj, (Type)null, "close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
			VARIABLES.IPS = "localhost";
		}
		VARIABLES.conn_string = new string(Conversions.ToCharArrayRankOne(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Data Source= '", VARIABLES.IPS), (object)"';Database=regional;User Id=root;Password=anubis")));
		Button1.BackgroundImage = Resources.OFICIALES1;
		Button1.BackgroundImageLayout = ImageLayout.Stretch;
		Button2.BackgroundImage = Resources.CASOS1;
		Button2.BackgroundImageLayout = ImageLayout.Stretch;
		Button3.BackgroundImage = Resources.AGENDAS1;
		Button3.BackgroundImageLayout = ImageLayout.Stretch;
		Button4.BackgroundImage = Resources.COFETEL1;
		Button4.BackgroundImageLayout = ImageLayout.Stretch;
		Button5.BackgroundImage = Resources.RDB1;
		Button5.BackgroundImageLayout = ImageLayout.Stretch;
		Button6.BackgroundImage = Resources.CRUCESGRAL1;
		Button6.BackgroundImageLayout = ImageLayout.Stretch;
		Button7.BackgroundImage = Resources.ABONADOS1;
		Button7.BackgroundImageLayout = ImageLayout.Stretch;
		Button8.BackgroundImage = Resources.UNNUMERO1;
		Button8.BackgroundImageLayout = ImageLayout.Stretch;
		Button9.BackgroundImage = Resources.CRUCENUM1;
		Button9.BackgroundImageLayout = ImageLayout.Stretch;
		Button10.BackgroundImage = Resources.UNRADIO1;
		Button10.BackgroundImageLayout = ImageLayout.Stretch;
		Button11.BackgroundImage = Resources.CRUCERADIO1;
		Button11.BackgroundImageLayout = ImageLayout.Stretch;
		Button12.BackgroundImage = Resources.OFICIALES1;
		Button12.BackgroundImageLayout = ImageLayout.Stretch;
		Button13.BackgroundImage = Resources.CASOS1;
		Button13.BackgroundImageLayout = ImageLayout.Stretch;
		Button14.BackgroundImage = Resources.AGENDAS1;
		Button14.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void CONSULTA()
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		if (Strings.Len(VARIABLES.conte) != 10)
		{
			return;
		}
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "SELECT * FROM NUMEROS WHERE NUMERO =  '" + Strings.Trim(VARIABLES.conte).Substring(0, 6) + "' AND '" + Strings.Trim(VARIABLES.conte).Substring(6, 4) + "' >= NUM_INI AND '" + Strings.Trim(VARIABLES.conte).Substring(6, 4) + "' <= NUM_FIN";
		string text2 = "";
		try
		{
			val.Open();
			MySqlCommand val2 = new MySqlCommand(text, val);
			val2.CommandType = CommandType.Text;
			MySqlDataReader val3 = val2.ExecuteReader();
			while (val3.Read())
			{
				text2 = Conversions.ToString(val3[4]);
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
		if (Operators.CompareString(text2, "", false) != 0)
		{
			VARIABLES.conte = text2;
			VARIABLES.ABONADO();
		}
		else
		{
			VARIABLES.dir = " \t \t \t \t \t ";
		}
	}

	private void Button1_Click_1(object sender, EventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		Interaction.MsgBox((object)Strings.Trim(text), (MsgBoxStyle)0, (object)null);
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void BubbleButton1_Click(object sender, ClickEventArgs e)
	{
		FadeForm(this, 15);
		ProjectData.EndApp();
	}

	private void Button1_MouseLeave(object sender, EventArgs e)
	{
		Button1.BackgroundImage = Resources.OFICIALES1;
		Button1.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button1_MouseEnter(object sender, EventArgs e)
	{
		Button1.BackgroundImage = Resources.OFICIALES2;
		Button1.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button2_MouseLeave(object sender, EventArgs e)
	{
		Button2.BackgroundImage = Resources.CASOS1;
		Button2.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button2_MouseEnter(object sender, EventArgs e)
	{
		Button2.BackgroundImage = Resources.CASOS2;
		Button2.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button3_MouseLeave(object sender, EventArgs e)
	{
		Button3.BackgroundImage = Resources.AGENDAS1;
		Button3.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button3_MouseEnter(object sender, EventArgs e)
	{
		Button3.BackgroundImage = Resources.AGENDAS2;
		Button3.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button4_MouseLeave(object sender, EventArgs e)
	{
		Button4.BackgroundImage = Resources.COFETEL1;
		Button4.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button4_MouseEnter(object sender, EventArgs e)
	{
		Button4.BackgroundImage = Resources.COFETEL2;
		Button4.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button5_MouseLeave(object sender, EventArgs e)
	{
		Button5.BackgroundImage = Resources.RDB1;
		Button5.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button5_MouseEnter(object sender, EventArgs e)
	{
		Button5.BackgroundImage = Resources.RDB2;
		Button5.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button6_MouseLeave(object sender, EventArgs e)
	{
		Button6.BackgroundImage = Resources.CRUCESGRAL1;
		Button6.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button6_MouseEnter(object sender, EventArgs e)
	{
		Button6.BackgroundImage = Resources.CRUCESGRAL2;
		Button6.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button7_MouseLeave(object sender, EventArgs e)
	{
		Button7.BackgroundImage = Resources.ABONADOS1;
		Button7.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button7_MouseEnter(object sender, EventArgs e)
	{
		Button7.BackgroundImage = Resources.ABONADOS2;
		Button7.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button8_MouseLeave(object sender, EventArgs e)
	{
		Button8.BackgroundImage = Resources.UNNUMERO1;
		Button8.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button8_MouseEnter(object sender, EventArgs e)
	{
		Button8.BackgroundImage = Resources.UNNUMERO2;
		Button8.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button9_MouseLeave(object sender, EventArgs e)
	{
		Button9.BackgroundImage = Resources.CRUCENUM1;
		Button9.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button9_MouseEnter(object sender, EventArgs e)
	{
		Button9.BackgroundImage = Resources.CRUCENUM2;
		Button9.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button10_MouseLeave(object sender, EventArgs e)
	{
		Button10.BackgroundImage = Resources.UNRADIO1;
		Button10.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button10_MouseEnter(object sender, EventArgs e)
	{
		Button10.BackgroundImage = Resources.UNRADIO2;
		Button10.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button11_MouseLeave(object sender, EventArgs e)
	{
		Button11.BackgroundImage = Resources.CRUCERADIO1;
		Button11.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button11_MouseEnter(object sender, EventArgs e)
	{
		Button11.BackgroundImage = Resources.CRUCERADIO2;
		Button11.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button12_MouseLeave(object sender, EventArgs e)
	{
		Button12.BackgroundImage = Resources.OFICIALES1;
		Button12.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button12_MouseEnter(object sender, EventArgs e)
	{
		Button12.BackgroundImage = Resources.OFICIALES2;
		Button12.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button13_MouseLeave(object sender, EventArgs e)
	{
		Button13.BackgroundImage = Resources.CASOS1;
		Button13.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button13_MouseEnter(object sender, EventArgs e)
	{
		Button13.BackgroundImage = Resources.CASOS2;
		Button13.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button14_MouseLeave(object sender, EventArgs e)
	{
		Button14.BackgroundImage = Resources.AGENDAS1;
		Button14.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button14_MouseEnter(object sender, EventArgs e)
	{
		Button14.BackgroundImage = Resources.AGENDAS2;
		Button14.BackgroundImageLayout = ImageLayout.Stretch;
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.DIEZ.Show();
		FadeForm(this, 15);
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Form10.Show();
		FadeForm(this, 15);
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Form7.Show();
		FadeForm(this, 15);
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Form8.Show();
		FadeForm(this, 15);
	}

	private void Button5_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Form4.Show();
		FadeForm(this, 15);
	}

	private void Button6_Click(object sender, EventArgs e)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_091d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0944: Unknown result type (might be due to invalid IL or missing references)
		//IL_094b: Expected O, but got Unknown
		//IL_0b4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b53: Expected O, but got Unknown
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Expected O, but got Unknown
		//IL_0976: Unknown result type (might be due to invalid IL or missing references)
		//IL_097d: Expected O, but got Unknown
		//IL_0b7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b85: Expected O, but got Unknown
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Expected O, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected O, but got Unknown
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		Refresh();
		try
		{
			if (!Directory.Exists("C:\\CRUCE GENERAL"))
			{
				Directory.CreateDirectory("C:\\CRUCE GENERAL");
			}
			if (File.Exists("c:\\CRUCE GENERAL\\NUMERO.txt"))
			{
				File.Delete("c:\\CRUCE GENERAL\\NUMERO.txt");
			}
			if (File.Exists("c:\\CRUCE GENERAL\\CRUCE.txt"))
			{
				File.Delete("c:\\CRUCE GENERAL\\CRUCE.txt");
			}
			if (File.Exists("c:\\CRUCE GENERAL\\CRUCE GENERAL.txt"))
			{
				File.Delete("c:\\CRUCE GENERAL\\CRUCE GENERAL.txt");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
			ProjectData.ClearProjectError();
			return;
		}
		finally
		{
		}
		decimal num = default(decimal);
		decimal num2 = default(decimal);
		MySqlConnection val = new MySqlConnection(VARIABLES.conn_string);
		string text = "SELECT TEL FROM AGENDA UNION SELECT ID_1 FROM FACTURAS UNION SELECT NI FROM SABANAS UNION SELECT ID_2 FROM FACTURAS";
		checked
		{
			try
			{
				val.Open();
				MySqlCommand val2 = new MySqlCommand(text, val);
				val2.CommandType = CommandType.Text;
				MySqlDataReader val3 = val2.ExecuteReader();
				while (val3.Read())
				{
					object obj;
					if (!File.Exists("c:\\CRUCE GENERAL\\NUMERO.txt"))
					{
						obj = File.CreateText("c:\\CRUCE GENERAL\\NUMERO.txt");
						if (Operators.ConditionalCompareObjectNotEqual(val3[0], (object)"", false))
						{
							NewLateBinding.LateCall(obj, (Type)null, "WriteLine", new object[1] { RuntimeHelpers.GetObjectValue(val3[0]) }, (string[])null, (Type[])null, (bool[])null, true);
						}
					}
					else
					{
						obj = File.AppendText("c:\\CRUCE GENERAL\\NUMERO.txt");
						if (Operators.ConditionalCompareObjectNotEqual(val3[0], (object)"", false))
						{
							NewLateBinding.LateCall(obj, (Type)null, "WriteLine", new object[1] { RuntimeHelpers.GetObjectValue(val3[0]) }, (string[])null, (Type[])null, (bool[])null, true);
						}
					}
					NewLateBinding.LateCall(obj, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
					num = decimal.Add(num, 1m);
				}
				if (decimal.Compare(num, 0m) > 0)
				{
					num = decimal.Divide(100m, num);
					((Component)(object)val2).Dispose();
					val3.Close();
					((DbDataReader)(object)val3).Dispose();
					val.Close();
					((Component)(object)val).Dispose();
					if (!File.Exists("c:\\CRUCE GENERAL\\NUMERO.txt"))
					{
						return;
					}
					StreamReader streamReader = new StreamReader("C:\\CRUCE GENERAL\\NUMERO.txt");
					ProgressBar1.Visible = true;
					while (streamReader.Peek() != -1)
					{
						VARIABLES.IP = streamReader.ReadLine();
						num2 = decimal.Add(num2, num);
						ProgressBar1.Value = Convert.ToInt32(num2);
						int num3 = 0;
						MySqlConnection val4 = new MySqlConnection(VARIABLES.conn_string);
						string text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT COUNT(TEL) FROM AGENDA WHERE  TEL LIKE '", VARIABLES.IP), (object)"' UNION ALL SELECT COUNT(ID_1) FROM FACTURAS WHERE ID_1 LIKE '"), VARIABLES.IP), (object)"' UNION ALL SELECT COUNT(NI) FROM SABANAS WHERE NI LIKE '"), VARIABLES.IP), (object)"' UNION ALL SELECT COUNT(ID_2) FROM FACTURAS WHERE  ID_2 LIKE '"), VARIABLES.IP), (object)"' "));
						try
						{
							val4.Open();
							MySqlCommand val5 = new MySqlCommand(text2, val4);
							val5.CommandType = CommandType.Text;
							MySqlDataReader val6 = val5.ExecuteReader();
							while (val6.Read())
							{
								num3 = (int)Math.Round((double)num3 + Conversion.Val(RuntimeHelpers.GetObjectValue(val6[0])));
							}
							((Component)(object)val5).Dispose();
							val6.Close();
							((DbDataReader)(object)val6).Dispose();
							val4.Close();
							((Component)(object)val4).Dispose();
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex4.Message), (MsgBoxStyle)16, (object)null);
							val4.Close();
							((Component)(object)val4).Dispose();
							Close();
							ProjectData.ClearProjectError();
						}
						finally
						{
						}
						if (num3 <= 1 || !Operators.ConditionalCompareObjectNotEqual(VARIABLES.IP, (object)"", false))
						{
							continue;
						}
						string text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT TEL,CONTACTO,NC,NOC,FECHA,MT,MODE,ORIGEN FROM AGENDA WHERE TEL LIKE '", VARIABLES.IP), (object)"'"));
						try
						{
							val4.Open();
							MySqlCommand val7 = new MySqlCommand(text3, val4);
							val7.CommandType = CommandType.Text;
							MySqlDataReader val8 = val7.ExecuteReader();
							while (val8.Read())
							{
								object obj2;
								if (!File.Exists("c:\\CRUCE GENERAL\\CRUCE GENERAL.txt"))
								{
									obj2 = File.CreateText("c:\\CRUCE GENERAL\\CRUCE GENERAL.txt");
									NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(val8[0], (object)'\t'), (object)""), (object)'\t'), val8[1]), (object)'\t'), (object)Strings.Format(RuntimeHelpers.GetObjectValue(val8[4]), "dd/MM/yyyy")), (object)'\t'), (object)""), (object)'\t'), val8[2]), (object)'\t'), val8[3]), (object)'\t'), val8[5]), (object)'\t'), val8[6]), (object)'\t'), val8[7]) }, (string[])null, (Type[])null, (bool[])null, true);
								}
								else
								{
									obj2 = File.AppendText("c:\\CRUCE GENERAL\\CRUCE GENERAL.txt");
									NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(val8[0], (object)'\t'), (object)""), (object)'\t'), val8[1]), (object)'\t'), (object)Strings.Format(RuntimeHelpers.GetObjectValue(val8[4]), "dd/MM/yyyy")), (object)'\t'), (object)""), (object)'\t'), val8[2]), (object)'\t'), val8[3]), (object)'\t'), val8[5]), (object)'\t'), val8[6]), (object)'\t'), val8[7]) }, (string[])null, (Type[])null, (bool[])null, true);
								}
								NewLateBinding.LateCall(obj2, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							}
							((Component)(object)val7).Dispose();
							val8.Close();
							((DbDataReader)(object)val8).Dispose();
							val4.Close();
							((Component)(object)val4).Dispose();
						}
						catch (Exception ex5)
						{
							ProjectData.SetProjectError(ex5);
							Exception ex6 = ex5;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex6.Message), (MsgBoxStyle)16, (object)null);
							val4.Close();
							((Component)(object)val4).Dispose();
							Close();
							ProjectData.ClearProjectError();
						}
						finally
						{
						}
						string text4 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT NI,NO,NC,OF FROM SABANAS WHERE  NI LIKE  '", VARIABLES.IP), (object)"'"));
						try
						{
							val4.Open();
							MySqlCommand val9 = new MySqlCommand(text4, val4);
							val9.CommandType = CommandType.Text;
							MySqlDataReader val10 = val9.ExecuteReader();
							while (val10.Read())
							{
								object obj3;
								if (!File.Exists("c:\\CRUCE GENERAL\\CRUCE GENERAL.txt"))
								{
									obj3 = File.CreateText("c:\\CRUCE GENERAL\\CRUCE GENERAL.txt");
									NewLateBinding.LateCall(obj3, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(val10[0], (object)'\t'), val10[1]), (object)'\t'), (object)""), (object)'\t'), (object)""), (object)'\t'), (object)""), (object)'\t'), val10[2]), (object)'\t'), val10[3]), (object)'\t'), (object)"SABANAS") }, (string[])null, (Type[])null, (bool[])null, true);
								}
								else
								{
									obj3 = File.AppendText("c:\\CRUCE GENERAL\\CRUCE GENERAL.txt");
									NewLateBinding.LateCall(obj3, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(val10[0], (object)'\t'), val10[1]), (object)'\t'), (object)""), (object)'\t'), (object)""), (object)'\t'), (object)""), (object)'\t'), val10[2]), (object)'\t'), val10[3]), (object)'\t'), (object)"SABANAS") }, (string[])null, (Type[])null, (bool[])null, true);
								}
								NewLateBinding.LateCall(obj3, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							}
							((Component)(object)val9).Dispose();
							val10.Close();
							((DbDataReader)(object)val10).Dispose();
							val4.Close();
							((Component)(object)val4).Dispose();
						}
						catch (Exception ex7)
						{
							ProjectData.SetProjectError(ex7);
							Exception ex8 = ex7;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex8.Message), (MsgBoxStyle)16, (object)null);
							val4.Close();
							((Component)(object)val4).Dispose();
							Close();
							ProjectData.ClearProjectError();
						}
						finally
						{
						}
						MySqlConnection val11 = new MySqlConnection(VARIABLES.conn_string);
						string text5 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT ID_1,ID_2,ALIAS,FECHA,HORA,RESUMEN FROM FACTURAS WHERE ID_1 LIKE '", VARIABLES.IP), (object)"'"));
						try
						{
							val11.Open();
							MySqlCommand val12 = new MySqlCommand(text5, val11);
							val12.CommandType = CommandType.Text;
							MySqlDataReader val13 = val12.ExecuteReader();
							while (val13.Read())
							{
								int i = 0;
								string text6 = "";
								for (; i <= 5; i++)
								{
									text6 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(val13[i])) ? (text6 + "\t") : (i switch
									{
										3 => text6 + Strings.Format(RuntimeHelpers.GetObjectValue(val13[i]), "dd/MM/yyyy") + "\t", 
										4 => text6 + val13[i].ToString() + "\t", 
										_ => Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)text6, val13[i]), (object)'\t')), 
									}));
								}
								object obj4;
								if (!File.Exists("c:\\CRUCE GENERAL\\CRUCE GENERAL.txt"))
								{
									obj4 = File.CreateText("c:\\CRUCE GENERAL\\CRUCE GENERAL.txt");
									NewLateBinding.LateCall(obj4, (Type)null, "WriteLine", new object[1] { text6 + "FACTURAS IND_1" }, (string[])null, (Type[])null, (bool[])null, true);
								}
								else
								{
									obj4 = File.AppendText("c:\\CRUCE GENERAL\\CRUCE GENERAL.txt");
									NewLateBinding.LateCall(obj4, (Type)null, "WriteLine", new object[1] { text6 + "FACTURAS IND_1" }, (string[])null, (Type[])null, (bool[])null, true);
								}
								NewLateBinding.LateCall(obj4, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							}
							((Component)(object)val12).Dispose();
							val13.Close();
							((DbDataReader)(object)val13).Dispose();
							val11.Close();
							((Component)(object)val11).Dispose();
						}
						catch (Exception ex9)
						{
							ProjectData.SetProjectError(ex9);
							Exception ex10 = ex9;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex10.Message), (MsgBoxStyle)16, (object)null);
							val11.Close();
							((Component)(object)val11).Dispose();
							ProjectData.ClearProjectError();
						}
						finally
						{
						}
						MySqlConnection val14 = new MySqlConnection(VARIABLES.conn_string);
						string text7 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT ID_2,ID_1,ALIAS,FECHA,HORA,RESUMEN FROM FACTURAS WHERE ID_2 LIKE '", VARIABLES.IP), (object)"'"));
						try
						{
							val14.Open();
							MySqlCommand val15 = new MySqlCommand(text7, val14);
							val15.CommandType = CommandType.Text;
							MySqlDataReader val16 = val15.ExecuteReader();
							while (val16.Read())
							{
								int j = 0;
								string text8 = "";
								for (; j <= 5; j++)
								{
									text8 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(val16[j])) ? (text8 + "\t") : (j switch
									{
										3 => text8 + Strings.Format(RuntimeHelpers.GetObjectValue(val16[j]), "dd/MM/yyyy") + "\t", 
										4 => text8 + val16[j].ToString() + "\t", 
										_ => Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)text8, val16[j]), (object)'\t')), 
									}));
								}
								object obj5;
								if (!File.Exists("c:\\CRUCE GENERAL\\CRUCE GENERAL.txt"))
								{
									obj5 = File.CreateText("c:\\CRUCE GENERAL\\CRUCE GENERAL.txt");
									NewLateBinding.LateCall(obj5, (Type)null, "WriteLine", new object[1] { text8 + "FACTURAS IND_2" }, (string[])null, (Type[])null, (bool[])null, true);
								}
								else
								{
									obj5 = File.AppendText("c:\\CRUCE GENERAL\\CRUCE GENERAL.txt");
									NewLateBinding.LateCall(obj5, (Type)null, "WriteLine", new object[1] { text8 + "FACTURAS IND_2" }, (string[])null, (Type[])null, (bool[])null, true);
								}
								NewLateBinding.LateCall(obj5, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							}
							((Component)(object)val15).Dispose();
							val16.Close();
							((DbDataReader)(object)val16).Dispose();
							val14.Close();
							((Component)(object)val14).Dispose();
						}
						catch (Exception ex11)
						{
							ProjectData.SetProjectError(ex11);
							Exception ex12 = ex11;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex12.Message), (MsgBoxStyle)16, (object)null);
							val14.Close();
							((Component)(object)val14).Dispose();
							ProjectData.ClearProjectError();
						}
						finally
						{
						}
					}
					streamReader.Close();
					ProgressBar1.Value = 0;
					ProgressBar1.Visible = false;
				}
				else
				{
					MessageBox.Show("NO EXISTE REGISTROS EN LA BASE DE DATOS", "CRUCE GENERAL", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
				}
			}
			catch (Exception ex13)
			{
				ProjectData.SetProjectError(ex13);
				Exception ex14 = ex13;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex14.Message), (MsgBoxStyle)16, (object)null);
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

	private void Button7_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Form11.Show();
		FadeForm(this, 15);
	}

	private void Button8_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Form2.Show();
		FadeForm(this, 15);
	}

	private void Button9_Click(object sender, EventArgs e)
	{
		//IL_1afd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Expected O, but got Unknown
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Expected O, but got Unknown
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Expected O, but got Unknown
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Expected O, but got Unknown
		//IL_0882: Unknown result type (might be due to invalid IL or missing references)
		//IL_0889: Expected O, but got Unknown
		//IL_0a38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Expected O, but got Unknown
		//IL_0aee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af5: Expected O, but got Unknown
		OpenFileDialog2.InitialDirectory = "C:\\";
		OpenFileDialog2.Filter = "Archivos Excel 2003|*.xls| Archivos Excel 2007|*.xlsx";
		OpenFileDialog2.Title = "ABRIR ARCHIVO DE EXCEL";
		OpenFileDialog2.FileName = "";
		OpenFileDialog2.ShowDialog();
		checked
		{
			if (OpenFileDialog2.FileNames.Count() > 1)
			{
				Application val = (Application)new ApplicationClass();
				Workbook val2 = ((_Application)val).Workbooks.Add((object)Missing.Value);
				int num = 1;
				((_Application)val).Visible = true;
				try
				{
					int num2 = ((_Application)val).Worksheets.Count - 1;
					for (int i = 1; i <= num2; i++)
					{
						Worksheet val3 = (Worksheet)((_Workbook)val2).Sheets[(object)("Hoja" + Conversions.ToString(i) + "")];
						((_Worksheet)val3).Select((object)Missing.Value);
						((_Worksheet)val3).Delete();
					}
					Worksheet val4 = (Worksheet)((_Workbook)val2).Sheets[(object)"Hoja3"];
					((_Worksheet)val4).Name = "CRUCE";
					VARIABLES.Path = Path.GetDirectoryName(OpenFileDialog2.FileName) + "\\NUMEROS TELEFONOS.txt";
					VARIABLES.Pat = Path.GetDirectoryName(OpenFileDialog2.FileName) + "\\RED CRUCES TELEFONIA.txt";
					if (File.Exists(VARIABLES.Path))
					{
						File.Delete(VARIABLES.Path);
					}
					if (File.Exists(VARIABLES.Pat))
					{
						File.Delete(VARIABLES.Pat);
					}
					if (File.Exists(Path.GetDirectoryName(OpenFileDialog2.FileName) + "\\CRUCE TELEFONIA.xlsx"))
					{
						File.Delete(Path.GetDirectoryName(OpenFileDialog2.FileName) + "\\CRUCE TELEFONIA.xlsx");
					}
					string[] fileNames = OpenFileDialog2.FileNames;
					object obj;
					foreach (string text in fileNames)
					{
						((WindowsFormsApplicationBase)MyProject.Application).DoEvents();
						Application val5 = (Application)new ApplicationClass();
						Workbook val6 = ((_Application)val5).Workbooks.Open(text, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value);
						((_Application)val5).Visible = true;
						Worksheet val7 = (Worksheet)((_Application)val5).Worksheets[(object)"GENERAL"];
						((_Worksheet)val7).Select((object)Missing.Value);
						Range usedRange = ((_Worksheet)val7).UsedRange;
						((_Worksheet)val7)[(object)"A1", (object)Missing.Value].Select();
						usedRange = (Range)((_Application)val5).Selection;
						obj = Conversion.Val((object)usedRange[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row);
						if (Operators.ConditionalCompareObjectEqual(obj, (object)1048576, false))
						{
							obj = 1;
						}
						((_Worksheet)val7)[Operators.ConcatenateObject((object)"A1:I", obj), (object)Missing.Value].Select();
						((_Worksheet)val7)[Operators.ConcatenateObject((object)"A1:I", obj), (object)Missing.Value].Copy((object)Missing.Value);
						((_Application)val).Visible = true;
						((_Application)val)[(object)"A1", (object)Missing.Value].Select();
						((_Worksheet)val4)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value].Select();
						((_Worksheet)val4)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value].PasteSpecial((XlPasteType)(-4163), (XlPasteSpecialOperation)(-4142), (object)Missing.Value, (object)Missing.Value);
						num = Conversions.ToInteger(Operators.AddObject((object)num, obj));
						((_Application)val5).Visible = true;
						Clipboard.Clear();
						((_Workbook)val6).Close((object)false, (object)Missing.Value, (object)Missing.Value);
						val6 = null;
						((_Application)val5).Quit();
						val5 = null;
						object obj2;
						if (!File.Exists(VARIABLES.Path))
						{
							obj2 = File.CreateText(VARIABLES.Path);
							NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Path.GetFileNameWithoutExtension(text) }, (string[])null, (Type[])null, (bool[])null, true);
						}
						else
						{
							obj2 = File.AppendText(VARIABLES.Path);
							NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Path.GetFileNameWithoutExtension(text) }, (string[])null, (Type[])null, (bool[])null, true);
						}
						NewLateBinding.LateCall(obj2, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
					}
					Worksheet val8 = (Worksheet)((_Application)val).Worksheets[(object)"CRUCE"];
					((_Worksheet)val8).Select((object)Missing.Value);
					Range usedRange2 = ((_Worksheet)val8).UsedRange;
					usedRange2[(object)"A:K", (object)Missing.Value].Select();
					usedRange2 = (Range)((_Application)val).Selection;
					usedRange2.Sort((object)usedRange2[(object)"E1", (object)Missing.Value], (XlSortOrder)2, (object)Missing.Value, (object)Missing.Value, (XlSortOrder)1, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)2, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
					NewLateBinding.LateCall(((_Worksheet)val8).Rows[(object)"1", (object)Missing.Value], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
					NewLateBinding.LateCall(((_Worksheet)val8).Rows[(object)"1", (object)Missing.Value], (Type)null, "Insert", new object[0], (string[])null, (Type[])null, (bool[])null, true);
					((_Worksheet)val8)[(object)"A1", (object)Missing.Value][(object)Missing.Value] = "NUM_OBJ";
					((_Worksheet)val8)[(object)"B1", (object)Missing.Value][(object)Missing.Value] = "NUM_REL";
					((_Worksheet)val8)[(object)"C1", (object)Missing.Value][(object)Missing.Value] = "FECHA";
					((_Worksheet)val8)[(object)"D1", (object)Missing.Value][(object)Missing.Value] = "HORA";
					((_Worksheet)val8)[(object)"E1", (object)Missing.Value][(object)Missing.Value] = "DURACION";
					((_Worksheet)val8)[(object)"F1", (object)Missing.Value][(object)Missing.Value] = "TIPO";
					((_Worksheet)val8)[(object)"G1", (object)Missing.Value][(object)Missing.Value] = "ABONADO";
					((_Worksheet)val8)[(object)"H1", (object)Missing.Value][(object)Missing.Value] = "ICONO";
					((_Worksheet)val8)[(object)"I1", (object)Missing.Value][(object)Missing.Value] = "TIPIT";
					((_Worksheet)val8)[(object)"J1", (object)Missing.Value][(object)Missing.Value] = "CON";
					((_Worksheet)val8)[(object)"K1", (object)Missing.Value][(object)Missing.Value] = "ABONA";
					obj = Conversion.Val((object)usedRange2[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row);
					((_Application)val)[Operators.ConcatenateObject((object)"J2:J", obj), (object)Missing.Value].FormulaR1C1 = "=TEXTO(FC[-4],\"#\")& \" \" & TEXTO(FC[-7],\"dd/mm/aaaa\")& \" \" & TEXTO(FC[-6],\"hh:mm:ss\") & \" dur \" & TEXTO(FC[-5],\"mm:ss\")";
					usedRange2.AutoFilter((object)5, (object)"*", (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					obj = Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0));
					if (Operators.ConditionalCompareObjectGreater(obj, (object)1, false))
					{
						obj = Conversion.Val((object)usedRange2[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row);
						((_Application)val)[Operators.ConcatenateObject((object)"J2:J", obj), (object)Missing.Value].FormulaR1C1 = "=TEXTO(FC[-4],\"#\")& \" \" & TEXTO(FC[-7],\"dd/mm/aaaa\")& \" \" & TEXTO(FC[-6],\"hh:mm:ss\") & TEXTO(FC[-5],\"mm:ss\")";
					}
					usedRange2.AutoFilter((object)5, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					obj = Conversion.Val((object)usedRange2[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row);
					((_Worksheet)val8)[Operators.ConcatenateObject((object)"J2:J", obj), (object)Missing.Value].Copy((object)Missing.Value);
					((_Application)val)[Operators.ConcatenateObject((object)"J2:J", obj), (object)Missing.Value].PasteSpecial((XlPasteType)(-4163), (XlPasteSpecialOperation)(-4142), (object)false, (object)false);
					((_Application)((_Application)val).Application).CutCopyMode = (XlCutCopyMode)0;
					usedRange2[(object)"A:K", (object)Missing.Value].Select();
					usedRange2 = (Range)((_Application)val).Selection;
					usedRange2.Sort((object)usedRange2[(object)"A1", (object)Missing.Value], (XlSortOrder)1, (object)Missing.Value, (object)Missing.Value, (XlSortOrder)1, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
					int num3 = 2;
					while (Operators.CompareString(Conversions.ToString(((_Worksheet)val8)[(object)("A" + Conversions.ToString(num3)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
					{
						usedRange2.AutoFilter((object)1, RuntimeHelpers.GetObjectValue(usedRange2[(object)("A" + Conversions.ToString(num3)), (object)Missing.Value][(object)Missing.Value]), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						VARIABLES.conte = Conversions.ToString(usedRange2[(object)("A" + Conversions.ToString(num3)), (object)Missing.Value][(object)Missing.Value]);
						CONSULTA();
						int num4 = num3;
						num3 = Conversions.ToInteger(Conversions.ToString(((_Worksheet)val8)[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
						((_Worksheet)val8)[(object)("K" + Conversions.ToString(num4) + ":K" + Conversions.ToString(num3 - 1)), (object)Missing.Value][(object)Missing.Value] = VARIABLES.dir;
						VARIABLES.dir = "";
					}
					usedRange2.AutoFilter((object)1, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					usedRange2[(object)"A:K", (object)Missing.Value].Select();
					usedRange2 = (Range)((_Application)val).Selection;
					usedRange2.Sort((object)usedRange2[(object)"D1", (object)Missing.Value], (XlSortOrder)2, (object)Missing.Value, (object)Missing.Value, (XlSortOrder)1, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
					usedRange2.Sort((object)usedRange2[(object)"B1", (object)Missing.Value], (XlSortOrder)1, (object)usedRange2[(object)"A1", (object)Missing.Value], (object)Missing.Value, (XlSortOrder)1, (object)usedRange2[(object)"C1", (object)Missing.Value], (XlSortOrder)2, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
					usedRange2[(object)"A1", (object)Missing.Value].Select();
					usedRange2 = (Range)((_Application)val).Selection;
					num3 = 2;
					bool flag = default(bool);
					while (Operators.CompareString(Conversions.ToString(((_Worksheet)val8)[(object)("B" + Conversions.ToString(num3)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
					{
						usedRange2.AutoFilter((object)2, RuntimeHelpers.GetObjectValue(usedRange2[(object)("B" + Conversions.ToString(num3)), (object)Missing.Value][(object)Missing.Value]), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						int num5 = (int)Math.Round(Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
						StreamReader streamReader = new StreamReader(VARIABLES.Path);
						while (streamReader.Peek() != -1)
						{
							if (Operators.ConditionalCompareObjectEqual((object)streamReader.ReadLine(), usedRange2[(object)("B" + Conversions.ToString(num3)), (object)Missing.Value][(object)Missing.Value], false))
							{
								flag = true;
							}
						}
						usedRange2.AutoFilter((object)1, RuntimeHelpers.GetObjectValue(usedRange2[(object)("A" + Conversions.ToString(num3)), (object)Missing.Value][(object)Missing.Value]), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						int num6 = (int)Math.Round(Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
						usedRange2.AutoFilter((object)1, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						int num7 = num3;
						num3 = Conversions.ToInteger(Conversions.ToString(((_Worksheet)val8)[(object)"B1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
						if (flag)
						{
							NewLateBinding.LateCall(((_Worksheet)val8).Rows[(object)(Conversions.ToString(num7) + ":" + Conversions.ToString(num3)), (object)Missing.Value], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							((_Worksheet)val8)[(object)(Conversions.ToString(num7) + ":" + Conversions.ToString(num3)), (object)Missing.Value].Cells.Font.Color = Information.RGB(255, 0, 0);
							int num8 = num7;
							num6 = 0;
							while (num6 < num5)
							{
								usedRange2.AutoFilter((object)1, RuntimeHelpers.GetObjectValue(usedRange2[(object)("A" + Conversions.ToString(num8)), (object)Missing.Value][(object)Missing.Value]), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
								int num9 = (int)Math.Round(Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
								num6 = (int)Math.Round((double)num6 + Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
								int k = num8;
								num8 = Conversions.ToInteger(Conversions.ToString(((_Worksheet)val8)[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
								usedRange2.AutoFilter((object)6, (object)"S", (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
								string text2 = Conversions.ToString(Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
								usedRange2.AutoFilter((object)6, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
								int num10 = 0;
								num10 = ((Conversions.ToDouble(text2) == (double)num9) ? 2 : ((Conversions.ToDouble(text2) == 0.0) ? 1 : 3));
								object obj3 = usedRange2[(object)("I" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value];
								string text3;
								if (Operators.ConditionalCompareObjectEqual(obj3, (object)"MOVIL", false))
								{
									text3 = "Celular";
								}
								else if (Operators.ConditionalCompareObjectEqual(obj3, (object)"FIJO", false))
								{
									text3 = "Suscriptor";
								}
								else
								{
									text3 = "Entidad";
								}
								VARIABLES.contenido = Conversions.ToString(usedRange2[(object)("H" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]);
								if (Operators.CompareString(VARIABLES.contenido, "", false) != 0)
								{
									VARIABLES.ABONADOS();
								}
								else
								{
									VARIABLES.direccion = " \t \t \t \t \t ";
								}
								for (; k <= num8 - 1; k++)
								{
									object obj2;
									if (!File.Exists(VARIABLES.Pat))
									{
										obj2 = File.CreateText(VARIABLES.Pat);
										NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("Rombo lima\t" + Conversions.ToString(num10), "\t"), usedRange2[(object)("J" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("B" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), (object)VARIABLES.direccion), (object)'\t'), usedRange2[(object)("A" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("K" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]) }, (string[])null, (Type[])null, (bool[])null, true);
									}
									else
									{
										obj2 = File.AppendText(VARIABLES.Pat);
										NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("Rombo lima\t" + Conversions.ToString(num10), "\t"), usedRange2[(object)("J" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("B" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), (object)VARIABLES.direccion), (object)'\t'), usedRange2[(object)("A" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("K" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]) }, (string[])null, (Type[])null, (bool[])null, true);
									}
									NewLateBinding.LateCall(obj2, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
								}
								VARIABLES.direccion = "";
								VARIABLES.dir = "";
								text3 = "";
							}
							usedRange2.AutoFilter((object)1, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						}
						else if (num5 != num6)
						{
							NewLateBinding.LateCall(((_Worksheet)val8).Rows[(object)(Conversions.ToString(num7) + ":" + Conversions.ToString(num3)), (object)Missing.Value], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							((_Worksheet)val8)[(object)(Conversions.ToString(num7) + ":" + Conversions.ToString(num3)), (object)Missing.Value].Cells.Font.Color = Information.RGB(255, 0, 0);
							int num11 = num7;
							num6 = 0;
							while (num6 < num5)
							{
								usedRange2.AutoFilter((object)1, RuntimeHelpers.GetObjectValue(usedRange2[(object)("A" + Conversions.ToString(num11)), (object)Missing.Value][(object)Missing.Value]), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
								int num12 = (int)Math.Round(Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
								num6 = (int)Math.Round((double)num6 + Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
								int l = num11;
								num11 = Conversions.ToInteger(Conversions.ToString(((_Worksheet)val8)[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
								usedRange2.AutoFilter((object)6, (object)"S", (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
								string text2 = Conversions.ToString(Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
								usedRange2.AutoFilter((object)6, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
								int num10 = 0;
								num10 = ((Conversions.ToDouble(text2) == (double)num12) ? 2 : ((Conversions.ToDouble(text2) == 0.0) ? 1 : 3));
								object obj4 = usedRange2[(object)("I" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value];
								string text3 = (Operators.ConditionalCompareObjectEqual(obj4, (object)"MOVIL", false) ? "Celular" : ((!Operators.ConditionalCompareObjectEqual(obj4, (object)"FIJO", false)) ? "Entidad" : "Suscriptor"));
								VARIABLES.contenido = Conversions.ToString(usedRange2[(object)("H" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]);
								if (Operators.CompareString(VARIABLES.contenido, "", false) != 0)
								{
									VARIABLES.ABONADOS();
								}
								else
								{
									VARIABLES.direccion = " \t \t \t \t \t ";
								}
								for (; l <= num11 - 1; l++)
								{
									object obj2;
									if (!File.Exists(VARIABLES.Pat))
									{
										obj2 = File.CreateText(VARIABLES.Pat);
										NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(text3 + "\t", Conversions.ToString(num10)), "\t"), usedRange2[(object)("J" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("B" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), (object)VARIABLES.direccion), (object)'\t'), usedRange2[(object)("A" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("K" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]) }, (string[])null, (Type[])null, (bool[])null, true);
									}
									else
									{
										obj2 = File.AppendText(VARIABLES.Pat);
										NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(text3 + "\t", Conversions.ToString(num10)), "\t"), usedRange2[(object)("J" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("B" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), (object)VARIABLES.direccion), (object)'\t'), usedRange2[(object)("A" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("K" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]) }, (string[])null, (Type[])null, (bool[])null, true);
									}
									NewLateBinding.LateCall(obj2, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
								}
								VARIABLES.direccion = "";
								VARIABLES.dir = "";
								text3 = "";
							}
							usedRange2.AutoFilter((object)1, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						}
						flag = false;
						usedRange2[(object)("B" + Conversions.ToString(num3)), (object)Missing.Value].Select();
					}
					usedRange2.AutoFilter((object)2, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					usedRange2[(object)"B1", (object)Missing.Value].Select();
					num3 = Conversions.ToInteger(Conversions.ToString(usedRange2[(object)"B1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
					usedRange2[(object)("J1:K" + Conversions.ToString(num3)), (object)Missing.Value][(object)Missing.Value] = "";
					((_Application)val)[(object)"A1", (object)Missing.Value].Select();
					NewLateBinding.LateCall(((_Application)val).Rows[(object)"1", (object)Missing.Value], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
					NewLateBinding.LateCall(((_Application)val).Rows[(object)"1", (object)Missing.Value], (Type)null, "Delete", new object[0], (string[])null, (Type[])null, (bool[])null, true);
					((_Application)val)[(object)"A:J", (object)Missing.Value].Select();
					((_Application)val).Columns.AutoFit();
					((_Application)val)[(object)"A1", (object)Missing.Value].Select();
					((_Workbook)val2).SaveAs((object)(Path.GetDirectoryName(OpenFileDialog2.FileName) + "\\CRUCE TELEFONIA.xlsx"), (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (XlSaveAsAccessMode)1, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value);
					((_Workbook)val2).Close((object)false, (object)Missing.Value, (object)Missing.Value);
					val2 = null;
					((_Application)val).Quit();
					val = null;
					return;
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
					ProjectData.ClearProjectError();
					return;
				}
				finally
				{
				}
			}
			MessageBox.Show("DEBE SELECCIONAR DOS ARCHIVOS O MAS", "CAPTURA DE INTEGRADAS", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
		}
	}

	private void Button10_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Form5.Show();
		FadeForm(this, 15);
	}

	private void Button11_Click(object sender, EventArgs e)
	{
		//IL_177e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Expected O, but got Unknown
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Expected O, but got Unknown
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Expected O, but got Unknown
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Expected O, but got Unknown
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_090b: Expected O, but got Unknown
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c1: Expected O, but got Unknown
		OpenFileDialog2.InitialDirectory = "C:\\";
		OpenFileDialog2.Filter = "Archivos Excel 2003|*.xls| Archivos Excel 2007|*.xlsx";
		OpenFileDialog2.Title = "ABRIR ARCHIVO DE EXCEL";
		OpenFileDialog2.FileName = "";
		OpenFileDialog2.ShowDialog();
		checked
		{
			if (OpenFileDialog2.FileNames.Count() > 1)
			{
				Application val = (Application)new ApplicationClass();
				Workbook val2 = ((_Application)val).Workbooks.Add((object)Missing.Value);
				int num = 1;
				((_Application)val).Visible = true;
				try
				{
					int num2 = ((_Application)val).Worksheets.Count - 1;
					for (int i = 1; i <= num2; i++)
					{
						Worksheet val3 = (Worksheet)((_Workbook)val2).Sheets[(object)("Hoja" + Conversions.ToString(i) + "")];
						((_Worksheet)val3).Select((object)Missing.Value);
						((_Worksheet)val3).Delete();
					}
					Worksheet val4 = (Worksheet)((_Workbook)val2).Sheets[(object)"Hoja3"];
					((_Worksheet)val4).Name = "CRUCE";
					VARIABLES.Pat = Path.GetDirectoryName(OpenFileDialog2.FileName) + "\\RED CRUCES NEXTEL.txt";
					VARIABLES.Path = Path.GetDirectoryName(OpenFileDialog2.FileName) + "\\NUMEROS NEXTEL.txt";
					if (File.Exists(VARIABLES.Path))
					{
						File.Delete(VARIABLES.Path);
					}
					if (File.Exists(VARIABLES.Pat))
					{
						File.Delete(VARIABLES.Pat);
					}
					if (File.Exists(Path.GetDirectoryName(OpenFileDialog2.FileName) + "\\CRUCE NEXTEL.xlsx"))
					{
						File.Delete(Path.GetDirectoryName(OpenFileDialog2.FileName) + "\\CRUCE NEXTEL.xlsx");
					}
					string[] fileNames = OpenFileDialog2.FileNames;
					object obj;
					foreach (string text in fileNames)
					{
						((WindowsFormsApplicationBase)MyProject.Application).DoEvents();
						Application val5 = (Application)new ApplicationClass();
						Workbook val6 = ((_Application)val5).Workbooks.Open(text, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value);
						((_Application)val5).Visible = true;
						Worksheet val7 = (Worksheet)((_Application)val5).Worksheets[(object)"GENERAL"];
						((_Worksheet)val7).Select((object)Missing.Value);
						Range usedRange = ((_Worksheet)val7).UsedRange;
						((_Worksheet)val7)[(object)"A1", (object)Missing.Value].Select();
						usedRange = (Range)((_Application)val5).Selection;
						obj = Conversion.Val((object)usedRange[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row);
						if (Operators.ConditionalCompareObjectEqual(obj, (object)1048576, false))
						{
							obj = 1;
						}
						((_Worksheet)val7)[Operators.ConcatenateObject((object)"A1:J", obj), (object)Missing.Value].Select();
						((_Worksheet)val7)[Operators.ConcatenateObject((object)"A1:J", obj), (object)Missing.Value].Copy((object)Missing.Value);
						((_Application)val).Visible = true;
						((_Application)val)[(object)"A1", (object)Missing.Value].Select();
						((_Worksheet)val4)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value].Select();
						((_Worksheet)val4)[(object)("A" + Conversions.ToString(num)), (object)Missing.Value].PasteSpecial((XlPasteType)(-4163), (XlPasteSpecialOperation)(-4142), (object)Missing.Value, (object)Missing.Value);
						num = Conversions.ToInteger(Operators.AddObject((object)num, obj));
						((_Application)val5).Visible = true;
						Clipboard.Clear();
						((_Workbook)val6).Close((object)false, (object)Missing.Value, (object)Missing.Value);
						val6 = null;
						((_Application)val5).Quit();
						val5 = null;
						string text2 = Strings.Replace(Path.GetFileNameWithoutExtension(text), "_", "*", 1, -1, (CompareMethod)0);
						object obj2;
						if (!File.Exists(VARIABLES.Path))
						{
							obj2 = File.CreateText(VARIABLES.Path);
							object obj3 = obj2;
							object[] array = new object[1] { text2 };
							object[] array2 = array;
							bool[] array3 = new bool[1] { true };
							NewLateBinding.LateCall(obj3, (Type)null, "WriteLine", array2, (string[])null, (Type[])null, array3, true);
							if (array3[0])
							{
								text2 = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
							}
						}
						else
						{
							obj2 = File.AppendText(VARIABLES.Path);
							object obj4 = obj2;
							object[] array4 = new object[1] { text2 };
							object[] array5 = array4;
							bool[] array3 = new bool[1] { true };
							NewLateBinding.LateCall(obj4, (Type)null, "WriteLine", array5, (string[])null, (Type[])null, array3, true);
							if (array3[0])
							{
								text2 = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[0]), typeof(string));
							}
						}
						NewLateBinding.LateCall(obj2, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
					}
					Worksheet val8 = (Worksheet)((_Application)val).Worksheets[(object)"CRUCE"];
					((_Worksheet)val8).Select((object)Missing.Value);
					Range usedRange2 = ((_Worksheet)val8).UsedRange;
					usedRange2[(object)"A:K", (object)Missing.Value].Select();
					usedRange2 = (Range)((_Application)val).Selection;
					usedRange2.Sort((object)usedRange2[(object)"E1", (object)Missing.Value], (XlSortOrder)2, (object)Missing.Value, (object)Missing.Value, (XlSortOrder)1, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)2, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
					NewLateBinding.LateCall(((_Worksheet)val8).Rows[(object)"1", (object)Missing.Value], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
					NewLateBinding.LateCall(((_Worksheet)val8).Rows[(object)"1", (object)Missing.Value], (Type)null, "Insert", new object[0], (string[])null, (Type[])null, (bool[])null, true);
					((_Worksheet)val8)[(object)"A1", (object)Missing.Value][(object)Missing.Value] = "NUM_OBJ";
					((_Worksheet)val8)[(object)"B1", (object)Missing.Value][(object)Missing.Value] = "NUM_REL";
					((_Worksheet)val8)[(object)"C1", (object)Missing.Value][(object)Missing.Value] = "FECHA";
					((_Worksheet)val8)[(object)"D1", (object)Missing.Value][(object)Missing.Value] = "HORA";
					((_Worksheet)val8)[(object)"E1", (object)Missing.Value][(object)Missing.Value] = "DURACION";
					((_Worksheet)val8)[(object)"F1", (object)Missing.Value][(object)Missing.Value] = "TIPO";
					((_Worksheet)val8)[(object)"G1", (object)Missing.Value][(object)Missing.Value] = "RDB";
					((_Worksheet)val8)[(object)"H1", (object)Missing.Value][(object)Missing.Value] = "RDB";
					((_Worksheet)val8)[(object)"I1", (object)Missing.Value][(object)Missing.Value] = "RDB";
					((_Worksheet)val8)[(object)"J1", (object)Missing.Value][(object)Missing.Value] = "DRDB";
					((_Worksheet)val8)[(object)"K1", (object)Missing.Value][(object)Missing.Value] = "CON";
					obj = Conversion.Val((object)usedRange2[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row);
					((_Application)val)[Operators.ConcatenateObject((object)"K2:K", obj), (object)Missing.Value].FormulaR1C1 = "=TEXTO(FC[-5],\"#\")& \" \" & TEXTO(FC[-8],\"dd/mm/aaaa\")& \" \" & TEXTO(FC[-7],\"hh:mm:ss\") & \" dur \" & TEXTO(FC[-6],\"mm:ss\")";
					usedRange2.AutoFilter((object)5, (object)"*", (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					obj = Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0));
					if (Operators.ConditionalCompareObjectGreater(obj, (object)1, false))
					{
						obj = Conversion.Val((object)usedRange2[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row);
						((_Application)val)[Operators.ConcatenateObject((object)"K2:K", obj), (object)Missing.Value].FormulaR1C1 = "=TEXTO(FC[-5],\"#\")& \" \" & TEXTO(FC[-8],\"dd/mm/aaaa\")& \" \" & TEXTO(FC[-7],\"hh:mm:ss\") & TEXTO(FC[-6],\"mm:ss\")";
					}
					usedRange2.AutoFilter((object)5, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					obj = Conversion.Val((object)usedRange2[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row);
					((_Worksheet)val8)[Operators.ConcatenateObject((object)"K2:K", obj), (object)Missing.Value].Copy((object)Missing.Value);
					((_Application)val)[Operators.ConcatenateObject((object)"K2:K", obj), (object)Missing.Value].PasteSpecial((XlPasteType)(-4163), (XlPasteSpecialOperation)(-4142), (object)false, (object)false);
					((_Application)((_Application)val).Application).CutCopyMode = (XlCutCopyMode)0;
					usedRange2[(object)"A:K", (object)Missing.Value].Select();
					usedRange2 = (Range)((_Application)val).Selection;
					usedRange2.Sort((object)usedRange2[(object)"D1", (object)Missing.Value], (XlSortOrder)2, (object)Missing.Value, (object)Missing.Value, (XlSortOrder)1, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
					usedRange2.Sort((object)usedRange2[(object)"B1", (object)Missing.Value], (XlSortOrder)1, (object)usedRange2[(object)"A1", (object)Missing.Value], (object)Missing.Value, (XlSortOrder)1, (object)usedRange2[(object)"C1", (object)Missing.Value], (XlSortOrder)2, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
					usedRange2[(object)"A1", (object)Missing.Value].Select();
					usedRange2 = (Range)((_Application)val).Selection;
					int num3 = 2;
					bool flag = default(bool);
					while (Operators.CompareString(Conversions.ToString(((_Worksheet)val8)[(object)("B" + Conversions.ToString(num3)), (object)Missing.Value][(object)Missing.Value]), "", false) != 0)
					{
						usedRange2.AutoFilter((object)2, (object)Strings.Replace(Conversions.ToString(usedRange2[(object)("B" + Conversions.ToString(num3)), (object)Missing.Value][(object)Missing.Value]), "*", "~*", 1, -1, (CompareMethod)0), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						int num4 = (int)Math.Round(Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
						StreamReader streamReader = new StreamReader(VARIABLES.Path);
						while (streamReader.Peek() != -1)
						{
							if (Operators.ConditionalCompareObjectEqual((object)streamReader.ReadLine(), usedRange2[(object)("B" + Conversions.ToString(num3)), (object)Missing.Value][(object)Missing.Value], false))
							{
								flag = true;
							}
						}
						streamReader.Close();
						usedRange2.AutoFilter((object)1, (object)Strings.Replace(Conversions.ToString(usedRange2[(object)("A" + Conversions.ToString(num3)), (object)Missing.Value][(object)Missing.Value]), "*", "~*", 1, -1, (CompareMethod)0), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						int num5 = (int)Math.Round(Conversion.Val((object)((double)usedRange2[(object)"A1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
						usedRange2.AutoFilter((object)1, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						int num6 = num3;
						num3 = Conversions.ToInteger(Conversions.ToString(((_Worksheet)val8)[(object)"B1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
						if (flag)
						{
							NewLateBinding.LateCall(((_Worksheet)val8).Rows[(object)(Conversions.ToString(num6) + ":" + Conversions.ToString(num3)), (object)Missing.Value], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							((_Worksheet)val8)[(object)(Conversions.ToString(num6) + ":" + Conversions.ToString(num3)), (object)Missing.Value].Cells.Font.Color = Information.RGB(255, 0, 0);
							int num7 = num6;
							num5 = 0;
							while (num5 < num4)
							{
								usedRange2.AutoFilter((object)1, (object)Strings.Replace(Conversions.ToString(usedRange2[(object)("A" + Conversions.ToString(num7)), (object)Missing.Value][(object)Missing.Value]), "*", "~*", 1, -1, (CompareMethod)0), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
								int num8 = (int)Math.Round(Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
								num5 = (int)Math.Round((double)num5 + Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
								int k = num7;
								num7 = Conversions.ToInteger(Conversions.ToString(((_Worksheet)val8)[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
								usedRange2.AutoFilter((object)6, (object)"S", (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
								string text3 = Conversions.ToString(Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
								usedRange2.AutoFilter((object)6, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
								int num9 = 0;
								num9 = ((Conversions.ToDouble(text3) == (double)num8) ? 2 : ((Conversions.ToDouble(text3) == 0.0) ? 1 : 3));
								for (; k <= num7 - 1; k++)
								{
									object obj2;
									if (!File.Exists(VARIABLES.Pat))
									{
										obj2 = File.CreateText(VARIABLES.Pat);
										NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("Rombo lima\t" + Conversions.ToString(num9), "\t"), usedRange2[(object)("K" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("B" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("A" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]) }, (string[])null, (Type[])null, (bool[])null, true);
									}
									else
									{
										obj2 = File.AppendText(VARIABLES.Pat);
										NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("Rombo lima\t" + Conversions.ToString(num9), "\t"), usedRange2[(object)("K" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("B" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("A" + Conversions.ToString(k)), (object)Missing.Value][(object)Missing.Value]) }, (string[])null, (Type[])null, (bool[])null, true);
									}
									NewLateBinding.LateCall(obj2, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
								}
								VARIABLES.direccion = "";
								VARIABLES.dir = "";
							}
							usedRange2.AutoFilter((object)1, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						}
						else
						{
							if (num4 != num5)
							{
								NewLateBinding.LateCall(((_Worksheet)val8).Rows[(object)(Conversions.ToString(num6) + ":" + Conversions.ToString(num3)), (object)Missing.Value], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
								((_Worksheet)val8)[(object)(Conversions.ToString(num6) + ":" + Conversions.ToString(num3)), (object)Missing.Value].Cells.Font.Color = Information.RGB(255, 0, 0);
								int num10 = num6;
								num5 = 0;
								while (num5 < num4)
								{
									usedRange2.AutoFilter((object)1, (object)Strings.Replace(Conversions.ToString(usedRange2[(object)("A" + Conversions.ToString(num10)), (object)Missing.Value][(object)Missing.Value]), "*", "~*", 1, -1, (CompareMethod)0), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
									int num11 = (int)Math.Round(Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
									num5 = (int)Math.Round((double)num5 + Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
									int l = num10;
									num10 = Conversions.ToInteger(Conversions.ToString(((_Worksheet)val8)[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
									usedRange2.AutoFilter((object)6, (object)"S", (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
									string text3 = Conversions.ToString(Conversion.Val((object)((double)usedRange2[(object)"B1", (object)Missing.Value].CurrentRegion.SpecialCells((XlCellType)12, (object)Missing.Value).Count / 11.0 - 1.0)));
									usedRange2.AutoFilter((object)6, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
									int num9 = 0;
									num9 = ((Conversions.ToDouble(text3) == (double)num11) ? 2 : ((Conversions.ToDouble(text3) == 0.0) ? 1 : 3));
									for (; l <= num10 - 1; l++)
									{
										object obj2;
										if (!File.Exists(VARIABLES.Pat))
										{
											obj2 = File.CreateText(VARIABLES.Pat);
											NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("Celular\t" + Conversions.ToString(num9), "\t"), usedRange2[(object)("K" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("B" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("A" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]) }, (string[])null, (Type[])null, (bool[])null, true);
										}
										else
										{
											obj2 = File.AppendText(VARIABLES.Pat);
											NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("Celular\t" + Conversions.ToString(num9), "\t"), usedRange2[(object)("K" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("B" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]), (object)'\t'), usedRange2[(object)("A" + Conversions.ToString(l)), (object)Missing.Value][(object)Missing.Value]) }, (string[])null, (Type[])null, (bool[])null, true);
										}
										NewLateBinding.LateCall(obj2, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
									}
									VARIABLES.direccion = "";
									VARIABLES.dir = "";
								}
							}
							usedRange2.AutoFilter((object)1, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						}
						usedRange2.AutoFilter((object)2, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
						flag = false;
						usedRange2[(object)("B" + Conversions.ToString(num3)), (object)Missing.Value].Select();
					}
					usedRange2.AutoFilter((object)2, (object)Missing.Value, (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					usedRange2[(object)"B2", (object)Missing.Value].Select();
					num3 = Conversions.ToInteger(Conversions.ToString(usedRange2[(object)"B1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
					usedRange2[(object)("K1:K" + Conversions.ToString(num3)), (object)Missing.Value][(object)Missing.Value] = "";
					((_Application)val)[(object)"A1", (object)Missing.Value].Select();
					NewLateBinding.LateCall(((_Application)val).Rows[(object)"1", (object)Missing.Value], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
					NewLateBinding.LateCall(((_Application)val).Rows[(object)"1", (object)Missing.Value], (Type)null, "Delete", new object[0], (string[])null, (Type[])null, (bool[])null, true);
					((_Application)val)[(object)"A:J", (object)Missing.Value].Select();
					((_Application)val).Columns.AutoFit();
					((_Application)val)[(object)"A1", (object)Missing.Value].Select();
					((_Workbook)val2).SaveAs((object)(Path.GetDirectoryName(OpenFileDialog2.FileName) + "\\CRUCE NEXTEL.xlsx"), (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (XlSaveAsAccessMode)1, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value);
					((_Workbook)val2).Close((object)false, (object)Missing.Value, (object)Missing.Value);
					val2 = null;
					((_Application)val).Quit();
					val = null;
					return;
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
					ProjectData.ClearProjectError();
					return;
				}
				finally
				{
				}
			}
			MessageBox.Show("DEBE SELECCIONAR DOS ARCHIVOS O MAS", "CAPTURA DE INTEGRADAS", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
		}
	}

	private void Button12_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Form3.Show();
		FadeForm(this, 15);
	}

	private void Button13_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Form9.Show();
		FadeForm(this, 15);
	}

	private void Button14_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Form6.Show();
		FadeForm(this, 15);
	}

	private void PictureBox3_Click(object sender, EventArgs e)
	{
		MyProject.Forms.WELCOME.Show();
		FadeForm(this, 15);
	}
}
