using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[CompilerGenerated]
	[Guid("8B6F88C6-A14C-0000-0280-020E60000000")]
	[TypeIdentifier]
	public interface HybridShapeFill : HybridShape
	{
		void _VtblGap1_18();

		[DispId(1611005952)]
		int Continuity
		{
			[DispId(1611005952)]
			get;
			[DispId(1611005952)]
			[param: In]
			set;
		}

		void _VtblGap2_8();

		[DispId(1611005962)]
		void AddBound([In][MarshalAs(UnmanagedType.Interface)] Reference iBoundary);
	}
}
