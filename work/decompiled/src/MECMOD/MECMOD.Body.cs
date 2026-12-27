using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("F5303B8F-39AD-11D1-A26C-0000F87546FD")]
	public interface Body : AnyObject
	{
		void _VtblGap1_15();

		[DispId(1610940416)]
		Shapes Shapes
		{
			[DispId(1610940416)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610940417)]
		Sketches Sketches
		{
			[DispId(1610940417)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap2_2();

		[DispId(1610940420)]
		HybridShapes HybridShapes
		{
			[DispId(1610940420)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap3_1();

		[DispId(1610940422)]
		void InsertHybridShape([In][MarshalAs(UnmanagedType.Interface)] HybridShape iHybridShape);
	}
}
