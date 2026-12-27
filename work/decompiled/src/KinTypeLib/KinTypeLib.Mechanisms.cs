using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace KinTypeLib
{
	[ComImport]
	[Guid("D090E650-475C-11D4-8539-00008634168F")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface Mechanisms : Collection
	{
		void _VtblGap1_14();

		[DispId(1610874884)]
		int Count
		{
			[DispId(1610874884)]
			get;
		}

		void _VtblGap2_1();

		[DispId(1610940416)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Mechanism Add();
	}
}
