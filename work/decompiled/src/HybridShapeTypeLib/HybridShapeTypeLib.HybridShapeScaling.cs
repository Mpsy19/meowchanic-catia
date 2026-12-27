using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using KnowledgewareTypeLib;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("7BDD662E-48E7-11D3-A581-006094B9ADCE")]
	public interface HybridShapeScaling : HybridShape
	{
		void _VtblGap1_22();

		[DispId(1611005956)]
		RealParam Ratio
		{
			[DispId(1611005956)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap2_2();

		[DispId(1611005959)]
		bool VolumeResult
		{
			[DispId(1611005959)]
			get;
			[DispId(1611005959)]
			[param: In]
			set;
		}
	}
}
