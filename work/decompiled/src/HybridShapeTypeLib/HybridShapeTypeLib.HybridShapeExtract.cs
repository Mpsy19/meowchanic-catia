using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[TypeIdentifier]
	[Guid("8CCF2FDC-E8CC-0000-0280-020E60000000")]
	[CompilerGenerated]
	public interface HybridShapeExtract : HybridShape
	{
		void _VtblGap1_20();

		[DispId(1611005954)]
		int PropagationType
		{
			[DispId(1611005954)]
			get;
			[DispId(1611005954)]
			[param: In]
			set;
		}

		void _VtblGap2_2();

		[DispId(1611005958)]
		bool ComplementaryExtract
		{
			[DispId(1611005958)]
			get;
			[DispId(1611005958)]
			[param: In]
			set;
		}

		[DispId(1611005960)]
		bool IsFederated
		{
			[DispId(1611005960)]
			get;
			[DispId(1611005960)]
			[param: In]
			set;
		}
	}
}
