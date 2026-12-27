using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace INFITF
{
	[ComImport]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("7FAFF68C-2E6A-0000-0280-020AEF000000")]
	public interface AnyObject : CATBaseDispatch
	{
		void _VtblGap1_12();

		[DispId(1610874882)]
		string Name
		{
			[DispId(1610874882)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		[DispId(1610874882)]
		void set_Name([In][MarshalAs(UnmanagedType.BStr)] ref string oName);
	}
}
