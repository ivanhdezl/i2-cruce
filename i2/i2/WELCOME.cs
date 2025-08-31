using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using i2.My;
using i2.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace i2;

[DesignerGenerated]
public class WELCOME : Form
{
	private IContainer components;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("ButtonX1")]
	private ButtonX _ButtonX1;

	[AccessedThroughProperty("BubbleBar1")]
	private BubbleBar _BubbleBar1;

	[AccessedThroughProperty("BubbleBarTab1")]
	private BubbleBarTab _BubbleBarTab1;

	[AccessedThroughProperty("BubbleButton1")]
	private BubbleButton _BubbleButton1;

	[AccessedThroughProperty("BubbleButton2")]
	private BubbleButton _BubbleButton2;

	[AccessedThroughProperty("BubbleButton3")]
	private BubbleButton _BubbleButton3;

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
			_BubbleButton1 = value;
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

	internal virtual BubbleButton BubbleButton3
	{
		get
		{
			return _BubbleButton3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_BubbleButton3 = value;
		}
	}

	public WELCOME()
	{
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
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(i2.WELCOME));
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.ButtonX1 = new ButtonX();
		this.BubbleBar1 = new BubbleBar();
		this.BubbleBarTab1 = new BubbleBarTab(this.components);
		this.BubbleButton1 = new BubbleButton();
		this.BubbleButton2 = new BubbleButton();
		this.BubbleButton3 = new BubbleButton();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.BubbleBar1).BeginInit();
		this.SuspendLayout();
		this.PictureBox1.Image = i2.My.Resources.Resources.estrella_png;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		System.Drawing.Point location = new System.Drawing.Point(-7, -1);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		System.Drawing.Size size = new System.Drawing.Size(718, 621);
		pictureBox2.Size = size;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox1.TabIndex = 0;
		this.PictureBox1.TabStop = false;
		((System.Windows.Forms.Control)(object)this.ButtonX1).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.ButtonX1.ColorTable = (eButtonColor)7;
		ButtonX buttonX = this.ButtonX1;
		location = new System.Drawing.Point(586, 543);
		((System.Windows.Forms.Control)(object)buttonX).Location = location;
		((System.Windows.Forms.Control)(object)this.ButtonX1).Name = "ButtonX1";
		ButtonX buttonX2 = this.ButtonX1;
		size = new System.Drawing.Size(104, 40);
		((System.Windows.Forms.Control)(object)buttonX2).Size = size;
		((System.Windows.Forms.Control)(object)this.ButtonX1).TabIndex = 1;
		this.ButtonX1.Text = "SALIR";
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
		size = new System.Drawing.Size(64, 64);
		bubbleBar.ImageSizeLarge = size;
		BubbleBar bubbleBar2 = this.BubbleBar1;
		size = new System.Drawing.Size(24, 24);
		bubbleBar2.ImageSizeNormal = size;
		BubbleBar bubbleBar3 = this.BubbleBar1;
		location = new System.Drawing.Point(263, 240);
		((System.Windows.Forms.Control)(object)bubbleBar3).Location = location;
		this.BubbleBar1.MouseOverTabColors.BorderColor = System.Drawing.SystemColors.Highlight;
		((System.Windows.Forms.Control)(object)this.BubbleBar1).Name = "BubbleBar1";
		this.BubbleBar1.SelectedTab = this.BubbleBarTab1;
		this.BubbleBar1.SelectedTabColors.BorderColor = System.Drawing.Color.Black;
		BubbleBar bubbleBar4 = this.BubbleBar1;
		size = new System.Drawing.Size(183, 30);
		((System.Windows.Forms.Control)(object)bubbleBar4).Size = size;
		((System.Windows.Forms.Control)(object)this.BubbleBar1).TabIndex = 2;
		this.BubbleBar1.Tabs.Add(this.BubbleBarTab1);
		((System.Windows.Forms.Control)(object)this.BubbleBar1).Text = "BubbleBar1";
		this.BubbleBarTab1.BackColor = System.Drawing.Color.FromArgb(221, 230, 247);
		this.BubbleBarTab1.BackColor2 = System.Drawing.Color.FromArgb(138, 168, 228);
		this.BubbleBarTab1.Buttons.AddRange((BubbleButton[])(object)new BubbleButton[3] { this.BubbleButton1, this.BubbleButton2, this.BubbleButton3 });
		this.BubbleBarTab1.DarkBorderColor = System.Drawing.Color.FromArgb(190, 105, 105, 105);
		this.BubbleBarTab1.LightBorderColor = System.Drawing.Color.FromArgb(128, 255, 255, 255);
		this.BubbleBarTab1.Name = "BubbleBarTab1";
		this.BubbleBarTab1.PredefinedColor = (eTabItemColor)1;
		this.BubbleBarTab1.Text = "BubbleBarTab1";
		this.BubbleBarTab1.TextColor = System.Drawing.Color.Black;
		this.BubbleButton1.Image = (System.Drawing.Image)resources.GetObject("BubbleButton1.Image");
		this.BubbleButton1.ImageLarge = (System.Drawing.Image)resources.GetObject("BubbleButton1.ImageLarge");
		this.BubbleButton1.Name = "BubbleButton1";
		this.BubbleButton1.TooltipText = "MIGUEL";
		this.BubbleButton2.Image = (System.Drawing.Image)resources.GetObject("BubbleButton2.Image");
		this.BubbleButton2.ImageLarge = (System.Drawing.Image)resources.GetObject("BubbleButton2.ImageLarge");
		this.BubbleButton2.Name = "BubbleButton2";
		this.BubbleButton2.TooltipText = "OMAR";
		this.BubbleButton3.Image = (System.Drawing.Image)resources.GetObject("BubbleButton3.Image");
		this.BubbleButton3.ImageLarge = (System.Drawing.Image)resources.GetObject("BubbleButton3.ImageLarge");
		this.BubbleButton3.Name = "BubbleButton3";
		this.BubbleButton3.TooltipText = "ARMANDO";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		this.BackgroundImage = i2.My.Resources.Resources.estrella_png;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		size = new System.Drawing.Size(710, 619);
		this.ClientSize = size;
		this.Controls.Add((System.Windows.Forms.Control)(object)this.BubbleBar1);
		this.Controls.Add((System.Windows.Forms.Control)(object)this.ButtonX1);
		this.Controls.Add(this.PictureBox1);
		this.DoubleBuffered = true;
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "WELCOME";
		this.Opacity = 0.5;
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Form12";
		this.TransparencyKey = System.Drawing.Color.Gray;
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.BubbleBar1).EndInit();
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
