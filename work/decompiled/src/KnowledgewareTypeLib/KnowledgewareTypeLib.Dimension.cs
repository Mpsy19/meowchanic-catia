using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace KnowledgewareTypeLib
{
	[ComImport]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("87A59B77-3A76-11D1-A26C-0000F87546FD")]
	public interface Dimension : RealParam
	{
		new void _VtblGap1_19();

		[DispId(1610940420)]
		new void Rename([In][MarshalAs(UnmanagedType.BStr)] ref string iName);

		new void _VtblGap2_8();

		[DispId(1611005952)]
		new double Value
		{
			[DispId(1611005952)]
			get;
			[DispId(1611005952)]
			[param: In]
			set;
		}
	}
}
