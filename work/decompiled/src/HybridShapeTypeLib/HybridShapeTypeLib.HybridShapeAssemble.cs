using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[CompilerGenerated]
	[Guid("8CD8DBDC-65F4-0000-0280-020E60000000")]
	[TypeIdentifier]
	public interface HybridShapeAssemble : HybridShape
	{
		void _VtblGap1_11();

		[DispId(1610874881)]
		CATBaseDispatch Parent
		{
			[DispId(1610874881)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610874882)]
		new string Name
		{
			[DispId(1610874882)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
			[DispId(1610874882)]
			[param: In]
			[param: MarshalAs(UnmanagedType.BStr)]
			set;
		}

		void _VtblGap2_6();

		[DispId(1611005954)]
		void AddElement([In][MarshalAs(UnmanagedType.Interface)] Reference iElement);

		void _VtblGap3_5();

		[DispId(1611005960)]
		void SetDeviation([In] double ideviation);

		void _VtblGap4_1();

		[DispId(1611005962)]
		void SetAngularToleranceMode([In] bool iValue);

		void _VtblGap5_1();

		[DispId(1611005964)]
		void SetAngularTolerance([In] double iValue);

		void _VtblGap6_1();

		[DispId(1611005966)]
		void SetConnex([In] bool iConnex);

		void _VtblGap7_1();

		[DispId(1611005968)]
		void SetManifold([In] bool iManifold);

		void _VtblGap8_3();

		[DispId(1611005972)]
		void SetSimplify([In] bool iSimplify);

		void _VtblGap9_1();

		[DispId(1611005974)]
		void SetSuppressMode([In] bool iSuppressMode);

		void _VtblGap10_1();

		[DispId(1611005976)]
		void SetFederationPropagation([In] int iMode);
	}
}
