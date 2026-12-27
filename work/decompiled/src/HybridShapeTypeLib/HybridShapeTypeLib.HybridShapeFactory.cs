using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("8964041B-BB8A-0000-0280-020E60000000")]
	public interface HybridShapeFactory : Factory
	{
		void _VtblGap1_18();

		[DispId(1611005955)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeBlend AddNewBlend();

		void _VtblGap2_1();

		[DispId(1611005957)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeHelix AddNewHelix([In][MarshalAs(UnmanagedType.Interface)] Reference iAxis, [In] bool iInvertAxis, [In][MarshalAs(UnmanagedType.Interface)] Reference iStartingPoint, [In] double iPitch, [In] double iHeight, [In] bool iClockwiseRevolution, [In] double iStartingAngle, [In] double iTaperAngle, [In] bool iTaperOutward);

		void _VtblGap3_1();

		[DispId(1611005959)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeExtremum AddNewExtremum([In][MarshalAs(UnmanagedType.Interface)] Reference iObjet, [In][MarshalAs(UnmanagedType.Interface)] HybridShapeDirection iDir, [In] int iMinMax);

		void _VtblGap4_1();

		[DispId(1611005961)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeCircle2PointsRad AddNewCircle2PointsRad([In][MarshalAs(UnmanagedType.Interface)] Reference iPoint1, [In][MarshalAs(UnmanagedType.Interface)] Reference iPoint2, [In][MarshalAs(UnmanagedType.Interface)] Reference iSupport, [In] bool iGeodesic, [In] double iRadius, [In] int iOri);

		void _VtblGap5_4();

		[DispId(1611005966)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeCircleBitangentRadius AddNewCircleBitangentRadius([In][MarshalAs(UnmanagedType.Interface)] Reference iCurve1, [In][MarshalAs(UnmanagedType.Interface)] Reference iCurve2, [In][MarshalAs(UnmanagedType.Interface)] Reference iSupport, [In] double iRadius, [In] int iOri1, [In] int iOri2);

		[DispId(1611005967)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeCircleCtrPt AddNewCircleCtrPtWithAngles([In][MarshalAs(UnmanagedType.Interface)] Reference iCenter, [In][MarshalAs(UnmanagedType.Interface)] Reference iCrossingPoint, [In][MarshalAs(UnmanagedType.Interface)] Reference iSupport, [In] bool iGeodesic, [In] double iStartAngle, [In] double iEndAngle);

		[DispId(1611005968)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeCircleCtrPt AddNewCircleCtrPt([In][MarshalAs(UnmanagedType.Interface)] Reference iCenter, [In][MarshalAs(UnmanagedType.Interface)] Reference iCrossingPoint, [In][MarshalAs(UnmanagedType.Interface)] Reference iSupport, [In] bool iGeodesic);

		[DispId(1611005969)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeCircleCtrRad AddNewCircleCtrRadWithAngles([In][MarshalAs(UnmanagedType.Interface)] Reference iCenter, [In][MarshalAs(UnmanagedType.Interface)] Reference iSupport, [In] bool iGeodesic, [In] double iRadius, [In] double iStartAngle, [In] double iEndAngle);

		[DispId(1611005970)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeCircleCtrRad AddNewCircleCtrRad([In][MarshalAs(UnmanagedType.Interface)] Reference iCenter, [In][MarshalAs(UnmanagedType.Interface)] Reference iSupport, [In] bool iGeodesic, [In] double iRadius);

		void _VtblGap6_4();

		[DispId(1611005975)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeSweepExplicit AddNewSweepExplicit([In][MarshalAs(UnmanagedType.Interface)] Reference iProfile, [In][MarshalAs(UnmanagedType.Interface)] Reference iGuide);

		void _VtblGap7_2();

		[DispId(1611005978)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeLoft AddNewLoft();

		[DispId(1611005979)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeAssemble AddNewJoin([In][MarshalAs(UnmanagedType.Interface)] Reference Element1, [In][MarshalAs(UnmanagedType.Interface)] Reference Element2);

		[DispId(1611005980)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeExtract AddNewExtract([In][MarshalAs(UnmanagedType.Interface)] Reference Element);

		void _VtblGap8_7();

		[DispId(1611005988)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeTranslate AddNewEmptyTranslate();

		void _VtblGap9_1();

		[DispId(1611005990)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeSplit AddNewHybridSplit([In][MarshalAs(UnmanagedType.Interface)] Reference iElement1, [In][MarshalAs(UnmanagedType.Interface)] Reference iElement2, [In] int iOrientation);

		[DispId(1611005991)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeTrim AddNewHybridTrim([In][MarshalAs(UnmanagedType.Interface)] Reference iElement1, [In] int iOrientation1, [In][MarshalAs(UnmanagedType.Interface)] Reference iElement2, [In] int iOrientation2);

		[DispId(1611005992)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeProject AddNewProject([In][MarshalAs(UnmanagedType.Interface)] Reference iElement, [In][MarshalAs(UnmanagedType.Interface)] Reference iSupport);

		[DispId(1611005993)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeCorner AddNewCorner([In][MarshalAs(UnmanagedType.Interface)] Reference iElement1, [In][MarshalAs(UnmanagedType.Interface)] Reference iElement2, [In][MarshalAs(UnmanagedType.Interface)] Reference iSupport, [In] double iRadius, [In] int iOrientation1, [In] int iOrientation2, [In] bool iTrim);

		[DispId(1611005994)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeCorner AddNew3DCorner([In][MarshalAs(UnmanagedType.Interface)] Reference iElement1, [In][MarshalAs(UnmanagedType.Interface)] Reference iElement2, [In][MarshalAs(UnmanagedType.Interface)] HybridShapeDirection iDirection, [In] double iRadius, [In] int iOrientation1, [In] int iOrientation2, [In] bool iTrim);

		[DispId(1611005995)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeExtrapol AddNewExtrapolUntil([In][MarshalAs(UnmanagedType.Interface)] Reference iBoundary, [In][MarshalAs(UnmanagedType.Interface)] Reference iToExtrapol, [In][MarshalAs(UnmanagedType.Interface)] Reference iUntil);

		[DispId(1611005996)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeExtrapol AddNewExtrapolLength([In][MarshalAs(UnmanagedType.Interface)] Reference iBoundary, [In][MarshalAs(UnmanagedType.Interface)] Reference iToExtrapol, [In] double iLength);

		void _VtblGap10_1();

		[DispId(1611005998)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeRotate AddNewEmptyRotate();

		[DispId(1611005999)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeIntersection AddNewIntersection([In][MarshalAs(UnmanagedType.Interface)] Reference iObject1, [In][MarshalAs(UnmanagedType.Interface)] Reference iObject2);

		[DispId(1611006000)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeSymmetry AddNewSymmetry([In][MarshalAs(UnmanagedType.Interface)] Reference iObject, [In][MarshalAs(UnmanagedType.Interface)] Reference iReference);

		void _VtblGap11_9();

		[DispId(1611006010)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeFill AddNewFill();

		[DispId(1611006011)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeSpline AddNewSpline();

		void _VtblGap12_2();

		[DispId(1611006014)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeBoundary AddNewBoundaryOfSurface([In][MarshalAs(UnmanagedType.Interface)] Reference Surface);

		[DispId(1611006015)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapePointCoord AddNewPointCoord([In] double iX, [In] double iY, [In] double iZ);

		void _VtblGap13_2();

		[DispId(1611006018)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapePointOnCurve AddNewPointOnCurveWithReferenceFromDistance([In][MarshalAs(UnmanagedType.Interface)] Reference iCrv, [In][MarshalAs(UnmanagedType.Interface)] Reference iPt, [In] double iLong, [In] bool iOrientation);

		[DispId(1611006019)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapePointOnCurve AddNewPointOnCurveFromDistance([In][MarshalAs(UnmanagedType.Interface)] Reference iCrv, [In] double iLong, [In] bool iOrientation);

		void _VtblGap14_1();

		[DispId(1611006021)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapePointOnCurve AddNewPointOnCurveFromPercent([In][MarshalAs(UnmanagedType.Interface)] Reference iCrv, [In] double iLong, [In] bool iOrientation);

		[DispId(1611006022)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapePointOnPlane AddNewPointOnPlaneWithReference([In][MarshalAs(UnmanagedType.Interface)] Reference iPlane, [In][MarshalAs(UnmanagedType.Interface)] Reference iPt, [In] double iX, [In] double iY);

		void _VtblGap15_3();

		[DispId(1611006026)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapePointCenter AddNewPointCenter([In][MarshalAs(UnmanagedType.Interface)] Reference iCurve);

		void _VtblGap16_1();

		[DispId(1611006028)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeLinePtPt AddNewLinePtPt([In][MarshalAs(UnmanagedType.Interface)] Reference iPtOrigine, [In][MarshalAs(UnmanagedType.Interface)] Reference iPtExtremite);

		void _VtblGap17_3();

		[DispId(1611006032)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeLinePtDir AddNewLinePtDir([In][MarshalAs(UnmanagedType.Interface)] Reference iPt, [In][MarshalAs(UnmanagedType.Interface)] HybridShapeDirection iDirection, [In] double iBeginOffset, [In] double iEndOffset, [In] bool iOrientation);

		[DispId(1611006033)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeLinePtDir AddNewLinePtDirOnSupport([In][MarshalAs(UnmanagedType.Interface)] Reference iPt, [In][MarshalAs(UnmanagedType.Interface)] HybridShapeDirection iDirection, [In][MarshalAs(UnmanagedType.Interface)] Reference iSupport, [In] double iBeginOffset, [In] double iEndOffset, [In] bool iOrientation);

		[DispId(1611006034)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeLineAngle AddNewLineAngle([In][MarshalAs(UnmanagedType.Interface)] Reference iCurve, [In][MarshalAs(UnmanagedType.Interface)] Reference iSurface, [In][MarshalAs(UnmanagedType.Interface)] Reference iPoint, [In] bool iGeodesic, [In] double iBeginOffset, [In] double iEndOffset, [In] double iAngle, [In] bool iOrientation);

		[DispId(1611006035)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeLineTangency AddNewLineTangency([In][MarshalAs(UnmanagedType.Interface)] Reference iCurve, [In][MarshalAs(UnmanagedType.Interface)] Reference iPoint, [In] double iBeginOffset, [In] double iEndOffset, [In] bool iOrientation);

		void _VtblGap18_9();

		[DispId(1611006045)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapePlane2Lines AddNewPlane2Lines([In][MarshalAs(UnmanagedType.Interface)] Reference iLn1, [In][MarshalAs(UnmanagedType.Interface)] Reference iLn2);

		[DispId(1611006046)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapePlane1Line1Pt AddNewPlane1Line1Pt([In][MarshalAs(UnmanagedType.Interface)] Reference iLn, [In][MarshalAs(UnmanagedType.Interface)] Reference iPt);

		[DispId(1611006047)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapePlane1Curve AddNewPlane1Curve([In][MarshalAs(UnmanagedType.Interface)] Reference iPlanarCurve);

		void _VtblGap19_1();

		[DispId(1611006049)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapePlaneNormal AddNewPlaneNormal([In][MarshalAs(UnmanagedType.Interface)] Reference iCurve, [In][MarshalAs(UnmanagedType.Interface)] Reference iPt);

		[DispId(1611006050)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapePlaneOffset AddNewPlaneOffset([In][MarshalAs(UnmanagedType.Interface)] Reference iPlane, [In] double iOffset, [In] bool iOrientation);

		[DispId(1611006051)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapePlaneOffsetPt AddNewPlaneOffsetPt([In][MarshalAs(UnmanagedType.Interface)] Reference iPlane, [In][MarshalAs(UnmanagedType.Interface)] Reference iPt);

		[DispId(1611006052)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapePlaneAngle AddNewPlaneAngle([In][MarshalAs(UnmanagedType.Interface)] Reference iPlane, [In][MarshalAs(UnmanagedType.Interface)] Reference iRevolAxis, [In] double iAngle, [In] bool iOrientation);

		void _VtblGap20_1();

		[DispId(1611006054)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeExtrude AddNewExtrude([In][MarshalAs(UnmanagedType.Interface)] Reference iObjectToExtrude, [In] double iOffsetDebut, [In] double iOffsetFin, [In][MarshalAs(UnmanagedType.Interface)] HybridShapeDirection iDirection);

		void _VtblGap21_1();

		[DispId(1611006056)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeRevol AddNewRevol([In][MarshalAs(UnmanagedType.Interface)] Reference iObjectToExtrude, [In] double iOffsetDebut, [In] double iOffsetFin, [In][MarshalAs(UnmanagedType.Interface)] Reference iAxis);

		[DispId(1611006057)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeDirection AddNewDirection([In][MarshalAs(UnmanagedType.Interface)] Reference iElement);

		[DispId(1611006058)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeDirection AddNewDirectionByCoord([In] double iX, [In] double iY, [In] double iZ);

		void _VtblGap22_1();

		[DispId(1611006060)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShapeScaling AddNewHybridScaling([In][MarshalAs(UnmanagedType.Interface)] Reference iElemToScale, [In][MarshalAs(UnmanagedType.Interface)] Reference iCenter, [In] double iRatio);

		void _VtblGap23_20();

		[DispId(1611006081)]
		void GSMVisibility([In][MarshalAs(UnmanagedType.Interface)] Reference iElem, [In] int Show);
	}
}
