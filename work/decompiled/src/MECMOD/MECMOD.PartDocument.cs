using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[Guid("818C8B33-806B-0000-0280-030D3B000000")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface PartDocument : Document
	{
		new void _VtblGap1_14();

		[DispId(1610874884)]
		[return: MarshalAs(UnmanagedType.Interface)]
		new CATBaseDispatch GetItem([In][MarshalAs(UnmanagedType.BStr)] ref string IDName);

		new void _VtblGap2_7();

		[DispId(1610940423)]
		new Selection Selection
		{
			[DispId(1610940423)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap3_10();

		[DispId(1610940434)]
		void Activate();

		void _VtblGap4_5();

		[DispId(1611005952)]
		Part Part
		{
			[DispId(1611005952)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
