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
	public class FormChainSelection : Form
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private IContainer components;

		[AccessedThroughProperty("TextBox1or2")]
		private TextBox _TextBox1or2;

		[AccessedThroughProperty("ButtonOk")]
		private Button _ButtonOk;

		[AccessedThroughProperty("DataGridViewSprocketTypeA")]
		private DataGridView _DataGridViewSprocketTypeA;

		[AccessedThroughProperty("NoTeeth")]
		private DataGridViewTextBoxColumn _NoTeeth;

		[AccessedThroughProperty("Pitch")]
		private DataGridViewTextBoxColumn _Pitch;

		[AccessedThroughProperty("RollerDiameter")]
		private DataGridViewTextBoxColumn _RollerDiameter;

		[AccessedThroughProperty("Thickness")]
		private DataGridViewTextBoxColumn _Thickness;

		[AccessedThroughProperty("PlainBore")]
		private DataGridViewTextBoxColumn _PlainBore;

		[AccessedThroughProperty("Insidewidth")]
		private DataGridViewTextBoxColumn _Insidewidth;

		internal virtual TextBox TextBox1or2
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBox1or2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBox1or2 = value;
			}
		}

		internal virtual Button ButtonOk
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonOk;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonOk_Click;
				if (_ButtonOk != null)
				{
					_ButtonOk.Click -= value2;
				}
				_ButtonOk = value;
				if (_ButtonOk != null)
				{
					_ButtonOk.Click += value2;
				}
			}
		}

		internal virtual DataGridView DataGridViewSprocketTypeA
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewSprocketTypeA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewSprocketTypeA = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn NoTeeth
		{
			[DebuggerNonUserCode]
			get
			{
				return _NoTeeth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_NoTeeth = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Pitch
		{
			[DebuggerNonUserCode]
			get
			{
				return _Pitch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Pitch = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn RollerDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _RollerDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_RollerDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Thickness
		{
			[DebuggerNonUserCode]
			get
			{
				return _Thickness;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Thickness = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn PlainBore
		{
			[DebuggerNonUserCode]
			get
			{
				return _PlainBore;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PlainBore = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Insidewidth
		{
			[DebuggerNonUserCode]
			get
			{
				return _Insidewidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Insidewidth = value;
			}
		}

		[DebuggerNonUserCode]
		public FormChainSelection()
		{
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SPCATIAV4.FormChainSelection));
			this.TextBox1or2 = new System.Windows.Forms.TextBox();
			this.ButtonOk = new System.Windows.Forms.Button();
			this.DataGridViewSprocketTypeA = new System.Windows.Forms.DataGridView();
			this.NoTeeth = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Pitch = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.RollerDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Thickness = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.PlainBore = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Insidewidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewSprocketTypeA).BeginInit();
			this.SuspendLayout();
			System.Windows.Forms.TextBox textBox1or = this.TextBox1or2;
			System.Drawing.Point location = new System.Drawing.Point(167, 223);
			textBox1or.Location = location;
			this.TextBox1or2.Name = "TextBox1or2";
			System.Windows.Forms.TextBox textBox1or2 = this.TextBox1or2;
			System.Drawing.Size size = new System.Drawing.Size(100, 20);
			textBox1or2.Size = size;
			this.TextBox1or2.TabIndex = 10;
			this.TextBox1or2.Visible = false;
			System.Windows.Forms.Button buttonOk = this.ButtonOk;
			location = new System.Drawing.Point(311, 220);
			buttonOk.Location = location;
			this.ButtonOk.Name = "ButtonOk";
			System.Windows.Forms.Button buttonOk2 = this.ButtonOk;
			size = new System.Drawing.Size(75, 23);
			buttonOk2.Size = size;
			this.ButtonOk.TabIndex = 9;
			this.ButtonOk.Text = "Ok";
			this.ButtonOk.UseVisualStyleBackColor = true;
			this.DataGridViewSprocketTypeA.AllowUserToDeleteRows = false;
			this.DataGridViewSprocketTypeA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewSprocketTypeA.Columns.AddRange(this.NoTeeth, this.Pitch, this.RollerDiameter, this.Thickness, this.PlainBore, this.Insidewidth);
			System.Windows.Forms.DataGridView dataGridViewSprocketTypeA = this.DataGridViewSprocketTypeA;
			location = new System.Drawing.Point(4, 14);
			dataGridViewSprocketTypeA.Location = location;
			this.DataGridViewSprocketTypeA.Name = "DataGridViewSprocketTypeA";
			this.DataGridViewSprocketTypeA.ReadOnly = true;
			System.Windows.Forms.DataGridView dataGridViewSprocketTypeA2 = this.DataGridViewSprocketTypeA;
			size = new System.Drawing.Size(659, 202);
			dataGridViewSprocketTypeA2.Size = size;
			this.DataGridViewSprocketTypeA.TabIndex = 8;
			this.NoTeeth.HeaderText = "NoTeeth";
			this.NoTeeth.Name = "NoTeeth";
			this.NoTeeth.ReadOnly = true;
			this.Pitch.HeaderText = "Pitch";
			this.Pitch.Name = "Pitch";
			this.Pitch.ReadOnly = true;
			this.RollerDiameter.HeaderText = "Roller Diameter";
			this.RollerDiameter.Name = "RollerDiameter";
			this.RollerDiameter.ReadOnly = true;
			this.Thickness.HeaderText = "Thickness";
			this.Thickness.Name = "Thickness";
			this.Thickness.ReadOnly = true;
			this.PlainBore.HeaderText = "Plain Bore";
			this.PlainBore.Name = "PlainBore";
			this.PlainBore.ReadOnly = true;
			this.Insidewidth.HeaderText = "Inside width";
			this.Insidewidth.Name = "Insidewidth";
			this.Insidewidth.ReadOnly = true;
			System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleDimensions = sizeF;
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			size = new System.Drawing.Size(666, 261);
			this.ClientSize = size;
			this.Controls.Add(this.TextBox1or2);
			this.Controls.Add(this.ButtonOk);
			this.Controls.Add(this.DataGridViewSprocketTypeA);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.Name = "FormChainSelection";
			this.Text = "Meowchanic — Chain & Sprocket Selection";
			((System.ComponentModel.ISupportInitialize)this.DataGridViewSprocketTypeA).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		private void ButtonOk_Click(object sender, EventArgs e)
		{
			int index = DataGridViewSprocketTypeA.CurrentRow.Index;
			string text = Conversions.ToString(DataGridViewSprocketTypeA[0, index].Value);
			string text2 = Conversions.ToString(Operators.MultiplyObject(DataGridViewSprocketTypeA[1, index].Value, 25.4));
			string text3 = Conversions.ToString(Operators.MultiplyObject(DataGridViewSprocketTypeA[2, index].Value, 25.4));
			string text4 = Conversions.ToString(Operators.MultiplyObject(DataGridViewSprocketTypeA[3, index].Value, 25.4));
			string left = Conversions.ToString(DataGridViewSprocketTypeA[4, index].Value);
			string text5 = "6.33";
			if (Operators.CompareString(left, "¹⁄₄       ", false) == 0)
			{
				text5 = Conversions.ToString(6.35);
			}
			if (Operators.CompareString(left, "³⁄₈       ", false) == 0)
			{
				text5 = Conversions.ToString(9.5249999999999986);
			}
			if (Operators.CompareString(left, "¹⁄₂       ", false) == 0)
			{
				text5 = Conversions.ToString(12.7);
			}
			if (Operators.CompareString(left, "⁵⁄₈       ", false) == 0)
			{
				text5 = Conversions.ToString(15.875);
			}
			if (Operators.CompareString(left, "³⁄₄       ", false) == 0)
			{
				text5 = Conversions.ToString(19.049999999999997);
			}
			if (Operators.CompareString(left, "1         ", false) == 0)
			{
				text5 = Conversions.ToString(25.4);
			}
			if (Operators.CompareString(left, "1³⁄₈      ", false) == 0)
			{
				text5 = Conversions.ToString(34.925);
			}
			if (Operators.CompareString(left, "1¹⁄₄      ", false) == 0)
			{
				text5 = Conversions.ToString(31.75);
			}
			MyProject.Forms.SPF1.TextBoxSprocketMechanismPitch.Text = text2;
			MyProject.Forms.SPF1.TextBoxRollDia.Text = text3;
			MyProject.Forms.SPF1.TextBoxThick.Text = text4;
			if (Conversions.ToDouble(TextBox1or2.Text) == 1.0)
			{
				MyProject.Forms.SPF1.TextBoxSprocket1teethNo.Text = text;
			}
			if (Conversions.ToDouble(TextBox1or2.Text) == 1.0)
			{
				MyProject.Forms.SPF1.TextBoxBoreDiaZ1.Text = text5;
			}
			if (Conversions.ToDouble(TextBox1or2.Text) == 2.0)
			{
				MyProject.Forms.SPF1.TextBoxSproket2teethNo.Text = text;
			}
			if (Conversions.ToDouble(TextBox1or2.Text) == 2.0)
			{
				MyProject.Forms.SPF1.TextBoxBoreDiaZ2.Text = text5;
			}
			Hide();
			ModuleSprocketMechanismCalculate.SprocketMechanismCalculate();
		}
	}
}
