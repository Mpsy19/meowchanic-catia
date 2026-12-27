using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[CompilerGenerated]
	[Guid("8B5A2C2B-BA5C-0000-0280-020E60000000")]
	[TypeIdentifier]
	public interface HybridShapeRevol : HybridShape
	{
		void _VtblGap1_11();

		[DispId(1610874881)]
		CATBaseDispatch Parent
		{
			[DispId(1610874881)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610874882)]
		new string Name
		{
			[DispId(1610874882)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
			[DispId(1610874882)]
			[param: In]
			[param: MarshalAs(UnmanagedType.BStr)]
			set;
		}
	}
}
