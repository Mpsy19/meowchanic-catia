using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace KnowledgewareTypeLib
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("FF4A4B48-51CB-11D1-A271-0000F87546FD")]
	public interface RealParam : Parameter
	{
		void _VtblGap1_19();

		[DispId(1610940420)]
		void Rename([In][MarshalAs(UnmanagedType.BStr)] ref string iName);

		void _VtblGap2_8();

		[DispId(1611005952)]
		double Value
		{
			[DispId(1611005952)]
			get;
			[DispId(1611005952)]
			[param: In]
			set;
		}
	}
}
