using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("49EC1846-E827-11D2-9265-006094B9A462")]
	public interface HybridBody : AnyObject
	{
		void _VtblGap1_16();

		[DispId(1610940417)]
		HybridShapes HybridShapes
		{
			[DispId(1610940417)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap2_3();

		[DispId(1610940421)]
		void AppendHybridShape([In][MarshalAs(UnmanagedType.Interface)] HybridShape iHybridShape);
	}
}
