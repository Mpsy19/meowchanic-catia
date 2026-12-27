using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[Guid("336FCB1B-6A84-11D1-A280-0000F87546FD")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface OriginElements : AnyObject
	{
		void _VtblGap1_15();

		[DispId(1610940416)]
		AnyObject PlaneXY
		{
			[DispId(1610940416)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610940417)]
		AnyObject PlaneYZ
		{
			[DispId(1610940417)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610940418)]
		AnyObject PlaneZX
		{
			[DispId(1610940418)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
