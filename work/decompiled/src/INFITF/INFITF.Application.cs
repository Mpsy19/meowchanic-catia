using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace INFITF
{
	[ComImport]
	[CompilerGenerated]
	[Guid("7D2C8116-DC44-0000-0280-030BA6000000")]
	[TypeIdentifier]
	public interface Application : AnyObject
	{
		void _VtblGap1_15();

		[DispId(1610940416)]
		Documents Documents
		{
			[DispId(1610940416)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610940417)]
		Document ActiveDocument
		{
			[DispId(1610940417)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap2_1();

		[DispId(1610940419)]
		Window ActiveWindow
		{
			[DispId(1610940419)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap3_17();

		[DispId(1610940437)]
		bool DisplayFileAlerts
		{
			[DispId(1610940437)]
			get;
			[DispId(1610940437)]
			[param: In]
			set;
		}

		void _VtblGap4_26();

		[DispId(1610940465)]
		SystemConfiguration SystemConfiguration
		{
			[DispId(1610940465)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610940466)]
		bool RefreshDisplay
		{
			[DispId(1610940466)]
			get;
			[DispId(1610940466)]
			[param: In]
			set;
		}

		[DispId(1610940468)]
		bool HSOSynchronized
		{
			[DispId(1610940468)]
			get;
			[DispId(1610940468)]
			[param: In]
			set;
		}
	}
}
