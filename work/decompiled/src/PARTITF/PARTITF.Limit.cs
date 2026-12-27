using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using KnowledgewareTypeLib;

namespace PARTITF
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("6F5BFC7C-55F7-11D1-A272-0000F87546FD")]
	public interface Limit : AnyObject
	{
		void _VtblGap1_15();

		[DispId(1610940416)]
		CatLimitMode LimitMode
		{
			[DispId(1610940416)]
			get;
			[DispId(1610940416)]
			[param: In]
			set;
		}

		[DispId(1610940418)]
		Length Dimension
		{
			[DispId(1610940418)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
