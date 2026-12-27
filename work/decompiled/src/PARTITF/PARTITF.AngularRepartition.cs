using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using KnowledgewareTypeLib;

namespace PARTITF
{
	[ComImport]
	[Guid("629953B8-6745-11D1-A27F-0000F87546FD")]
	[CompilerGenerated]
	[TypeIdentifier]
	public interface AngularRepartition : Repartition
	{
		void _VtblGap1_15();

		[DispId(1610940416)]
		IntParam InstancesCount
		{
			[DispId(1610940416)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1611005952)]
		Angle AngularSpacing
		{
			[DispId(1611005952)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
