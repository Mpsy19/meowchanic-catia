using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace HybridShapeTypeLib
{
	[ComImport]
	[Guid("8D01DE12-3DC5-0000-0280-020E60000000")]
	[CompilerGenerated]
	[TypeIdentifier]
	public interface HybridShapeSweepExplicit : HybridShapeSweep
	{
		void _VtblGap1_24();

		[DispId(1611005958)]
		double SetbackValue
		{
			[DispId(1611005958)]
			get;
			[DispId(1611005958)]
			[param: In]
			set;
		}

		[DispId(1611005960)]
		int FillTwistedAreas
		{
			[DispId(1611005960)]
			get;
			[DispId(1611005960)]
			[param: In]
			set;
		}

		[DispId(1611005962)]
		bool C0VerticesMode
		{
			[DispId(1611005962)]
			get;
			[DispId(1611005962)]
			[param: In]
			set;
		}

		void _VtblGap2_10();

		[DispId(1611071498)]
		Reference Reference
		{
			[DispId(1611071498)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611071498)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		void _VtblGap3_1();

		[DispId(1611071501)]
		void SetAngleRef([In] int ii, [In] double Elem);

		void _VtblGap4_18();

		[DispId(1611071520)]
		bool SmoothActivity
		{
			[DispId(1611071520)]
			get;
			[DispId(1611071520)]
			[param: In]
			set;
		}

		void _VtblGap5_1();

		[DispId(1611071523)]
		bool GuideDeviationActivity
		{
			[DispId(1611071523)]
			get;
			[DispId(1611071523)]
			[param: In]
			set;
		}

		void _VtblGap6_28();

		[DispId(1611071553)]
		int SolutionNo
		{
			[DispId(1611071553)]
			get;
			[DispId(1611071553)]
			[param: In]
			set;
		}

		[DispId(1611071555)]
		int SubType
		{
			[DispId(1611071555)]
			get;
			[DispId(1611071555)]
			[param: In]
			set;
		}
	}
}
