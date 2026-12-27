using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[DesignerGenerated]
	public class SPF2 : Form
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private IContainer components;

		[AccessedThroughProperty("Button1")]
		private Button _Button1;

		[AccessedThroughProperty("Button2")]
		private Button _Button2;

		[AccessedThroughProperty("Button3")]
		private Button _Button3;

		[AccessedThroughProperty("Button5")]
		private Button _Button5;

		[AccessedThroughProperty("Button6")]
		private Button _Button6;

		[AccessedThroughProperty("Button7")]
		private Button _Button7;

		internal virtual Button Button1
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button1_Click;
				if (_Button1 != null)
				{
					_Button1.Click -= value2;
				}
				_Button1 = value;
				if (_Button1 != null)
				{
					_Button1.Click += value2;
				}
			}
		}

		internal virtual Button Button2
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button2_Click;
				if (_Button2 != null)
				{
					_Button2.Click -= value2;
				}
				_Button2 = value;
				if (_Button2 != null)
				{
					_Button2.Click += value2;
				}
			}
		}

		internal virtual Button Button3
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button3_Click;
				if (_Button3 != null)
				{
					_Button3.Click -= value2;
				}
				_Button3 = value;
				if (_Button3 != null)
				{
					_Button3.Click += value2;
				}
			}
		}

		internal virtual Button Button5
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button5_Click;
				if (_Button5 != null)
				{
					_Button5.Click -= value2;
				}
				_Button5 = value;
				if (_Button5 != null)
				{
					_Button5.Click += value2;
				}
			}
		}

		internal virtual Button Button6
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button6_Click;
				if (_Button6 != null)
				{
					_Button6.Click -= value2;
				}
				_Button6 = value;
				if (_Button6 != null)
				{
					_Button6.Click += value2;
				}
			}
		}

		internal virtual Button Button7
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button7;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button7_Click;
				if (_Button7 != null)
				{
					_Button7.Click -= value2;
				}
				_Button7 = value;
				if (_Button7 != null)
				{
					_Button7.Click += value2;
				}
			}
		}

		[DebuggerNonUserCode]
		public SPF2()
		{
			base.Load += Meowchanic_ToolBar_Load;
			__ENCAddToList(this);
			InitializeComponent();
			MeowTheme.Apply(this);
		}

		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			checked
			{
				lock (__ENCList)
				{
					if (__ENCList.Count == __ENCList.Capacity)
					{
						int num = 0;
						int num2 = __ENCList.Count - 1;
						int num3 = 0;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							WeakReference weakReference = __ENCList[num3];
							if (weakReference.IsAlive)
							{
								if (num3 != num)
								{
									__ENCList[num] = __ENCList[num3];
								}
								num++;
							}
							num3++;
						}
						__ENCList.RemoveRange(num, __ENCList.Count - num);
						__ENCList.Capacity = __ENCList.Count;
					}
					__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
				}
			}
		}

		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if ((disposing && components != null) ? true : false)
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SPCATIAV4.SPF2));
			this.Button1 = new System.Windows.Forms.Button();
			this.Button2 = new System.Windows.Forms.Button();
			this.Button3 = new System.Windows.Forms.Button();
			this.Button5 = new System.Windows.Forms.Button();
			this.Button6 = new System.Windows.Forms.Button();
			this.Button7 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			this.Button1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			System.Windows.Forms.Button button = this.Button1;
			System.Drawing.Point location = new System.Drawing.Point(12, 12);
			button.Location = location;
			this.Button1.Name = "Button1";
			System.Windows.Forms.Button button2 = this.Button1;
			System.Drawing.Size size = new System.Drawing.Size(66, 36);
			button2.Size = size;
			this.Button1.TabIndex = 0;
			this.Button1.Text = "Gear";
			this.Button1.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button button3 = this.Button2;
			location = new System.Drawing.Point(84, 12);
			button3.Location = location;
			this.Button2.Name = "Button2";
			System.Windows.Forms.Button button4 = this.Button2;
			size = new System.Drawing.Size(74, 36);
			button4.Size = size;
			this.Button2.TabIndex = 1;
			this.Button2.Text = "Sprocket";
			this.Button2.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button button5 = this.Button3;
			location = new System.Drawing.Point(164, 12);
			button5.Location = location;
			this.Button3.Name = "Button3";
			System.Windows.Forms.Button button6 = this.Button3;
			size = new System.Drawing.Size(68, 36);
			button6.Size = size;
			this.Button3.TabIndex = 2;
			this.Button3.Text = "Bearing";
			this.Button3.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button button9 = this.Button5;
			location = new System.Drawing.Point(238, 12);
			button9.Location = location;
			this.Button5.Name = "Button5";
			System.Windows.Forms.Button button10 = this.Button5;
			size = new System.Drawing.Size(88, 36);
			button10.Size = size;
			this.Button5.TabIndex = 4;
			this.Button5.Text = "Thread/Tap";
			this.Button5.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button button11 = this.Button6;
			location = new System.Drawing.Point(332, 12);
			button11.Location = location;
			this.Button6.Name = "Button6";
			System.Windows.Forms.Button button12 = this.Button6;
			size = new System.Drawing.Size(66, 36);
			button12.Size = size;
			this.Button6.TabIndex = 5;
			this.Button6.Text = "Spring";
			this.Button6.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button button13 = this.Button7;
			location = new System.Drawing.Point(404, 12);
			button13.Location = location;
			this.Button7.Name = "Button7";
			System.Windows.Forms.Button button14 = this.Button7;
			size = new System.Drawing.Size(102, 36);
			button14.Size = size;
			this.Button7.TabIndex = 6;
			this.Button7.Text = "Text to Sketch";
			this.Button7.UseVisualStyleBackColor = true;
			System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleDimensions = sizeF;
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			size = new System.Drawing.Size(518, 60);
			this.ClientSize = size;
			this.Controls.Add(this.Button7);
			this.Controls.Add(this.Button6);
			this.Controls.Add(this.Button5);
			this.Controls.Add(this.Button3);
			this.Controls.Add(this.Button2);
			this.Controls.Add(this.Button1);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.Name = "SPF2";
			this.Text = "Meowchanic Toolbar v1.0.0";
			this.ResumeLayout(false);
		}

		private void Button1_Click(object sender, EventArgs e)
		{
			Hide();
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageGear);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageBearing);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageChain);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageThreadTap);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageSpring);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageTexttoSketch);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Add(MyProject.Forms.SPF1.TabPageGear);
			MyProject.Forms.SPF1.Show();
		}

		private void Meowchanic_ToolBar_Load(object sender, EventArgs e)
		{
			checkcatiarunning.checkcatia();
		}

		private void Button2_Click(object sender, EventArgs e)
		{
			Hide();
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageGear);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageBearing);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageChain);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageThreadTap);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageSpring);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageTexttoSketch);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Add(MyProject.Forms.SPF1.TabPageChain);
			MyProject.Forms.SPF1.Show();
		}

		private void Button3_Click(object sender, EventArgs e)
		{
			Hide();
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageGear);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageBearing);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageChain);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageThreadTap);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageSpring);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageTexttoSketch);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Add(MyProject.Forms.SPF1.TabPageBearing);
			MyProject.Forms.SPF1.Show();
		}

		private void Button5_Click(object sender, EventArgs e)
		{
			Hide();
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageGear);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageBearing);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageChain);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageThreadTap);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageSpring);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageTexttoSketch);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Add(MyProject.Forms.SPF1.TabPageThreadTap);
			MyProject.Forms.SPF1.Show();
		}

		private void Button6_Click(object sender, EventArgs e)
		{
			Hide();
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageGear);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageBearing);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageChain);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageThreadTap);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageSpring);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageTexttoSketch);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Add(MyProject.Forms.SPF1.TabPageSpring);
			MyProject.Forms.SPF1.Show();
		}

		private void Button7_Click(object sender, EventArgs e)
		{
			Hide();
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageGear);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageBearing);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageChain);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageThreadTap);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageSpring);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Remove(MyProject.Forms.SPF1.TabPageTexttoSketch);
			MyProject.Forms.SPF1.TabControlSPV2.TabPages.Add(MyProject.Forms.SPF1.TabPageTexttoSketch);
			MyProject.Forms.SPF1.Show();
		}
	}
}
