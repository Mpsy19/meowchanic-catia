using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using KnowledgewareTypeLib;

namespace HybridShapeTypeLib
{
	[ComImport]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("8D7E9C50-8271-0000-0280-020E60000000")]
	public interface HybridShapeCircleCtrPt : HybridShapeCircle
	{
		void _VtblGap1_21();

		[DispId(1611005955)]
		void SetLimitation([In] int iLimitation);

		[DispId(1611005956)]
		Angle StartAngle
		{
			[DispId(1611005956)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1611005957)]
		Angle EndAngle
		{
			[DispId(1611005957)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
