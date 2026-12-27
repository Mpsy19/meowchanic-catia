using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace KnowledgewareTypeLib
{
	[ComImport]
	[Guid("5F4B2C9D-51CB-11D1-A271-0000F87546FD")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface IntParam : Parameter
	{
		void _VtblGap1_19();

		[DispId(1610940420)]
		void Rename([In][MarshalAs(UnmanagedType.BStr)] ref string iName);

		void _VtblGap2_8();

		[DispId(1611005952)]
		int Value
		{
			[DispId(1611005952)]
			get;
			[DispId(1611005952)]
			[param: In]
			set;
		}
	}
}
