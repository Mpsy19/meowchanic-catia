using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace PARTITF
{
	[ComImport]
	[CompilerGenerated]
	[Guid("F05E0A17-610B-11D1-A27D-0000F87546FD")]
	[TypeIdentifier]
	public interface ConstRadEdgeFillet : EdgeFillet
	{
		void _VtblGap1_19();

		[DispId(1611137024)]
		CatFilletEdgePropagation EdgePropagation
		{
			[DispId(1611137024)]
			get;
			[DispId(1611137024)]
			[param: In]
			set;
		}

		void _VtblGap2_5();

		[DispId(1611202562)]
		void AddObjectToFillet([In][MarshalAs(UnmanagedType.Interface)] Reference iObjectToFillet);
	}
}
