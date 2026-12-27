using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using KnowledgewareTypeLib;

namespace MECMOD
{
	[ComImport]
	[Guid("D402D912-39A4-11D1-A26C-0000F87546FD")]
	[CompilerGenerated]
	[TypeIdentifier]
	public interface Part : AnyObject
	{
		void _VtblGap1_15();

		[DispId(1610940416)]
		Body MainBody
		{
			[DispId(1610940416)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1610940416)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		[DispId(1610940418)]
		AnyObject InWorkObject
		{
			[DispId(1610940418)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1610940418)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		[DispId(1610940420)]
		Bodies Bodies
		{
			[DispId(1610940420)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610940421)]
		HybridBodies HybridBodies
		{
			[DispId(1610940421)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610940422)]
		Factory ShapeFactory
		{
			[DispId(1610940422)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610940423)]
		Factory HybridShapeFactory
		{
			[DispId(1610940423)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap2_3();

		[DispId(1610940427)]
		Constraints Constraints
		{
			[DispId(1610940427)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610940428)]
		Relations Relations
		{
			[DispId(1610940428)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610940429)]
		Parameters Parameters
		{
			[DispId(1610940429)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap3_3();

		[DispId(1610940433)]
		OriginElements OriginElements
		{
			[DispId(1610940433)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap4_1();

		[DispId(1610940435)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Reference CreateReferenceFromName([In][MarshalAs(UnmanagedType.BStr)] ref string iLabel);

		void _VtblGap5_1();

		[DispId(1610940437)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Reference CreateReferenceFromObject([In][MarshalAs(UnmanagedType.Interface)] AnyObject iObject);

		void _VtblGap6_1();

		[DispId(1610940439)]
		void Update();

		void _VtblGap7_5();

		[DispId(1610940445)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Reference CreateReferenceFromBRepName([In][MarshalAs(UnmanagedType.BStr)] ref string iLabel, [In][MarshalAs(UnmanagedType.Interface)] AnyObject iObjectContext);
	}
}
