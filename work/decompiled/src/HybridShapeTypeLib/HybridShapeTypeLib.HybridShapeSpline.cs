using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("8AB043B9-60EE-0000-0280-020E60000000")]
	public interface HybridShapeSpline : HybridShape
	{
		void _VtblGap1_21();

		[DispId(1611005955)]
		void AddPointWithConstraintExplicit([In][MarshalAs(UnmanagedType.Interface)] Reference ipIAPoint, [In][MarshalAs(UnmanagedType.Interface)] HybridShapeDirection ipIADirTangency, [In] double iTangencyNorm, [In] int iInverseTangency, [In][MarshalAs(UnmanagedType.Interface)] HybridShapeDirection ipIADirCurvature, [In] double iCurvatureRadius);

		void _VtblGap2_10();

		[DispId(1611005966)]
		void SetSplineType([In] int iSplineType);

		[DispId(1611005967)]
		void SetClosing([In] int iClosingType);
	}
}
