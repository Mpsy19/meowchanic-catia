using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("8C89B257-28C2-0000-0280-020E60000000")]
	public interface HybridShapeProject : HybridShape
	{
		void _VtblGap1_20();

		[DispId(1611005954)]
		HybridShapeDirection Direction
		{
			[DispId(1611005954)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611005954)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		void _VtblGap2_2();

		[DispId(1611005958)]
		bool Normal
		{
			[DispId(1611005958)]
			get;
			[DispId(1611005958)]
			[param: In]
			set;
		}

		[DispId(1611005960)]
		int SolutionType
		{
			[DispId(1611005960)]
			get;
			[DispId(1611005960)]
			[param: In]
			set;
		}

		[DispId(1611005962)]
		int SmoothingType
		{
			[DispId(1611005962)]
			get;
			[DispId(1611005962)]
			[param: In]
			set;
		}
	}
}
