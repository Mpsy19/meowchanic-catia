using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace ProductStructureTypeLib
{
	[ComImport]
	[CompilerGenerated]
	[Guid("C9090BFC-5B42-11D1-A124-080009DCA4AE")]
	[TypeIdentifier]
	public interface ProductDocument : Document
	{
		void _VtblGap1_22();

		[DispId(1610940423)]
		new Selection Selection
		{
			[DispId(1610940423)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap2_16();

		[DispId(1611005952)]
		Product Product
		{
			[DispId(1611005952)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
