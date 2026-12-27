using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using KnowledgewareTypeLib;

namespace ProductStructureTypeLib
{
	[ComImport]
	[Guid("180C7AA4-5B43-11D1-A124-080009DCA4AE")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface Product : AnyObject
	{
		void _VtblGap1_15();

		[DispId(1610940416)]
		Products Products
		{
			[DispId(1610940416)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610940417)]
		Publications Publications
		{
			[DispId(1610940417)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap2_9();

		[DispId(1610940427)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string get_PartNumber();

		[DispId(1610940427)]
		void set_PartNumber([In][MarshalAs(UnmanagedType.BStr)] ref string oPartNumber);

		void _VtblGap3_12();

		[DispId(1610940441)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Collection Connections([In][MarshalAs(UnmanagedType.BStr)] ref string iConnectionsType);

		[DispId(1610940442)]
		Move Move
		{
			[DispId(1610940442)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap4_3();

		[DispId(1610940446)]
		void Update();

		void _VtblGap5_1();

		[DispId(1610940448)]
		Parameters Parameters
		{
			[DispId(1610940448)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap6_1();

		[DispId(1610940450)]
		Relations Relations
		{
			[DispId(1610940450)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610940451)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Reference CreateReferenceFromName([In][MarshalAs(UnmanagedType.BStr)] ref string iLabel);

		[DispId(1610940452)]
		void ApplyWorkMode([In] CatWorkModeType newMode);

		void _VtblGap7_9();

		[DispId(1610940462)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CATBaseDispatch GetTechnologicalObject([In][MarshalAs(UnmanagedType.BStr)] ref string iApplicationType);
	}
}
