using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using MECMOD;

namespace PARTITF
{
	[ComImport]
	[CompilerGenerated]
	[Guid("81463C0E-BBCA-0000-0280-030BA6000000")]
	[TypeIdentifier]
	public interface ShapeFactory : Factory
	{
		void _VtblGap1_17();

		[DispId(1611005954)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Pad AddNewPadFromRef([In][MarshalAs(UnmanagedType.Interface)] Reference iProfileElt, [In] double iHeight);

		[DispId(1611005955)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Pocket AddNewPocketFromRef([In][MarshalAs(UnmanagedType.Interface)] Reference iProfileElt, [In] double iHeight);

		void _VtblGap2_8();

		[DispId(1611005964)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shaft AddNewShaftFromRef([In][MarshalAs(UnmanagedType.Interface)] Reference iProfileElt);

		[DispId(1611005965)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Groove AddNewGrooveFromRef([In][MarshalAs(UnmanagedType.Interface)] Reference iProfileElt);

		void _VtblGap3_5();

		[DispId(1611005971)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Slot AddNewSlotFromRef([In][MarshalAs(UnmanagedType.Interface)] Reference iProfile, [In][MarshalAs(UnmanagedType.Interface)] Reference iCenterCurve);

		void _VtblGap4_12();

		[DispId(1611005984)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Mirror AddNewMirror([In][MarshalAs(UnmanagedType.Interface)] Reference iMirroringElement);

		[DispId(1611005985)]
		[return: MarshalAs(UnmanagedType.Interface)]
		RectPattern AddNewRectPattern([In][MarshalAs(UnmanagedType.Interface)] AnyObject iShapeToCopy, [In] int iNbOfCopiesInDir1, [In] int iNbOfCopiesInDir2, [In] double iStepInDir1, [In] double iStepInDir2, [In] int iShapeToCopyPositionAlongDir1, [In] int iShapeToCopyPositionAlongDir2, [In][MarshalAs(UnmanagedType.Interface)] Reference iDir1, [In][MarshalAs(UnmanagedType.Interface)] Reference iDir2, [In] bool iIsReversedDir1, [In] bool iIsReversedDir2, [In] double iRotationAngle);

		void _VtblGap5_2();

		[DispId(1611005988)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CircPattern AddNewCircPattern([In][MarshalAs(UnmanagedType.Interface)] AnyObject iShapeToCopy, [In] int iNbOfCopiesInRadialDir, [In] int iNbOfCopiesInAngularDir, [In] double iStepInRadialDir, [In] double iStepInAngularDir, [In] int iShapeToCopyPositionAlongRadialDir, [In] int iShapeToCopyPositionAlongAngularDir, [In][MarshalAs(UnmanagedType.Interface)] Reference iRotationCenter, [In][MarshalAs(UnmanagedType.Interface)] Reference iRotationAxis, [In] bool iIsReversedRotationAxis, [In] double iRotationAngle, [In] bool iIsRadiusAligned);

		void _VtblGap6_1();

		[DispId(1611005990)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CircPattern AddNewSurfacicCircPattern([In][MarshalAs(UnmanagedType.Interface)] AnyObject iShapeToCopy, [In] int iNbOfCopiesInRadialDir, [In] int iNbOfCopiesInAngularDir, [In] double iStepInRadialDir, [In] double iStepInAngularDir, [In] int iShapeToCopyPositionAlongRadialDir, [In] int iShapeToCopyPositionAlongAngularDir, [In][MarshalAs(UnmanagedType.Interface)] Reference iRotationCenter, [In][MarshalAs(UnmanagedType.Interface)] Reference iRotationAxis, [In] bool iIsReversedRotationAxis, [In] double iRotationAngle, [In] bool iIsRadiusAligned, [In] bool iCompleteCrown);

		void _VtblGap7_10();

		[DispId(1611006001)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Split AddNewSplit([In][MarshalAs(UnmanagedType.Interface)] Reference iSplittingElement, [In] CatSplitSide iSplitSide);

		void _VtblGap8_1();

		[DispId(1611006003)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CloseSurface AddNewCloseSurface([In][MarshalAs(UnmanagedType.Interface)] Reference iCloseElement);

		void _VtblGap9_8();

		[DispId(1611006012)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AnyObject AddNewRotate2([In][MarshalAs(UnmanagedType.Interface)] Reference iAxis, [In] double iAngle);

		void _VtblGap10_12();

		[DispId(1611006025)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ConstRadEdgeFillet AddNewSolidEdgeFilletWithConstantRadius([In][MarshalAs(UnmanagedType.Interface)] Reference iEdgeToFillet, [In] CatFilletEdgePropagation iPropagMode, [In] double iRadius);
	}
}
