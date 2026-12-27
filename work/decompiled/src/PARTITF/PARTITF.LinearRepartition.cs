using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using KnowledgewareTypeLib;

namespace PARTITF
{
	[ComImport]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("CB9CE830-6744-11D1-A27F-0000F87546FD")]
	public interface LinearRepartition : Repartition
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
		Length Spacing
		{
			[DispId(1611005952)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
