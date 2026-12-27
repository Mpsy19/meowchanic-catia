using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("8C89B25C-2C3E-0000-0280-020E60000000")]
	public interface HybridShapeTrim : HybridShape
	{
		void _VtblGap1_46();

		[DispId(1611005980)]
		void SetElem([In] int iRank, [In][MarshalAs(UnmanagedType.Interface)] Reference iElem);

		void _VtblGap2_2();

		[DispId(1611005983)]
		void SetPreviousOrientation([In] int iRank, [In] int iOrientation);

		[DispId(1611005984)]
		void SetNextOrientation([In] int iRank, [In] int iOrientation);

		[DispId(1611005985)]
		int Mode
		{
			[DispId(1611005985)]
			get;
			[DispId(1611005985)]
			[param: In]
			set;
		}
	}
}
