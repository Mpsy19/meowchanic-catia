using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DRAFTINGITF;
using INFITF;
using MECMOD;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;
using SPCATIAV4.My.Resources;

namespace SPCATIAV4
{
	[DesignerGenerated]
	public class SPF1 : Form
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private IContainer components;

		[AccessedThroughProperty("TabControlSPV2")]
		private TabControl _TabControlSPV2;

		[AccessedThroughProperty("TabPageGear")]
		private TabPage _TabPageGear;

		[AccessedThroughProperty("TabPageChain")]
		private TabPage _TabPageChain;

		[AccessedThroughProperty("TabPageTexttoSketch")]
		private TabPage _TabPageTexttoSketch;

		[AccessedThroughProperty("CreateSketch")]
		private Button _CreateSketch;

		[AccessedThroughProperty("TextSketch")]
		private TextBox _TextSketch;

		[AccessedThroughProperty("textLabel")]
		private Label _textLabel;

		[AccessedThroughProperty("TabControlGear")]
		private TabControl _TabControlGear;

		[AccessedThroughProperty("TabSpureGear")]
		private TabPage _TabSpureGear;

		[AccessedThroughProperty("TabPageHelicalGear")]
		private TabPage _TabPageHelicalGear;

		[AccessedThroughProperty("TabPageBevelGear")]
		private TabPage _TabPageBevelGear;

		[AccessedThroughProperty("TabPageSpiralBevelGear")]
		private TabPage _TabPageSpiralBevelGear;

		[AccessedThroughProperty("TabPageInternalGear")]
		private TabPage _TabPageInternalGear;

		[AccessedThroughProperty("TabPageRack")]
		private TabPage _TabPageRack;

		[AccessedThroughProperty("TabPageWormGear")]
		private TabPage _TabPageWormGear;

		[AccessedThroughProperty("borediaSpure")]
		private Label _borediaSpure;

		[AccessedThroughProperty("borediameterSpureTextBox")]
		private TextBox _borediameterSpureTextBox;

		[AccessedThroughProperty("ThickSpure")]
		private Label _ThickSpure;

		[AccessedThroughProperty("thickSpureTextBox")]
		private TextBox _thickSpureTextBox;

		[AccessedThroughProperty("aSpure")]
		private Label _aSpure;

		[AccessedThroughProperty("aSpureTextBox")]
		private TextBox _aSpureTextBox;

		[AccessedThroughProperty("ZSpure")]
		private Label _ZSpure;

		[AccessedThroughProperty("ZSpureTextBox")]
		private TextBox _ZSpureTextBox;

		[AccessedThroughProperty("LabelmSpure")]
		private Label _LabelmSpure;

		[AccessedThroughProperty("moduleSpureTextBox")]
		private TextBox _moduleSpureTextBox;

		[AccessedThroughProperty("PictureBox2")]
		private PictureBox _PictureBox2;

		[AccessedThroughProperty("LabelHelicalBoreDia")]
		private Label _LabelHelicalBoreDia;

		[AccessedThroughProperty("TextBoxHelicalBoreDia")]
		private TextBox _TextBoxHelicalBoreDia;

		[AccessedThroughProperty("LabelHelicalTick")]
		private Label _LabelHelicalTick;

		[AccessedThroughProperty("TextBoxHelicalTick")]
		private TextBox _TextBoxHelicalTick;

		[AccessedThroughProperty("psiHelical")]
		private Label _psiHelical;

		[AccessedThroughProperty("psiHelicalTextBox")]
		private TextBox _psiHelicalTextBox;

		[AccessedThroughProperty("LabelHelicalZ")]
		private Label _LabelHelicalZ;

		[AccessedThroughProperty("TextBoxHelicalZ")]
		private TextBox _TextBoxHelicalZ;

		[AccessedThroughProperty("LabelHelicalModule")]
		private Label _LabelHelicalModule;

		[AccessedThroughProperty("TextBoxHelicalModule")]
		private TextBox _TextBoxHelicalModule;

		[AccessedThroughProperty("ButtonSpure")]
		private Button _ButtonSpure;

		[AccessedThroughProperty("ButtonHelical")]
		private Button _ButtonHelical;

		[AccessedThroughProperty("LabelBevelBoreDia")]
		private Label _LabelBevelBoreDia;

		[AccessedThroughProperty("TextBoxBevelBoreDia")]
		private TextBox _TextBoxBevelBoreDia;

		[AccessedThroughProperty("Label9")]
		private Label _Label9;

		[AccessedThroughProperty("dzTextBox")]
		private TextBox _dzTextBox;

		[AccessedThroughProperty("id")]
		private Label _id;

		[AccessedThroughProperty("idTextBox")]
		private TextBox _idTextBox;

		[AccessedThroughProperty("Z2")]
		private Label _Z2;

		[AccessedThroughProperty("Z2BevelTextBox")]
		private TextBox _Z2BevelTextBox;

		[AccessedThroughProperty("Z1Bevel")]
		private Label _Z1Bevel;

		[AccessedThroughProperty("Z1BevelTextBox")]
		private TextBox _Z1BevelTextBox;

		[AccessedThroughProperty("PictureBox3")]
		private PictureBox _PictureBox3;

		[AccessedThroughProperty("LabelBevelm")]
		private Label _LabelBevelm;

		[AccessedThroughProperty("TextBoxBevelm")]
		private TextBox _TextBoxBevelm;

		[AccessedThroughProperty("ButtonBevel")]
		private Button _ButtonBevel;

		[AccessedThroughProperty("outerInternal")]
		private Label _outerInternal;

		[AccessedThroughProperty("outerInternalTextBox")]
		private TextBox _outerInternalTextBox;

		[AccessedThroughProperty("LabelInternalThick")]
		private Label _LabelInternalThick;

		[AccessedThroughProperty("TextBoxInternalThick")]
		private TextBox _TextBoxInternalThick;

		[AccessedThroughProperty("LabelInternalz")]
		private Label _LabelInternalz;

		[AccessedThroughProperty("TextBoxInternalZ")]
		private TextBox _TextBoxInternalZ;

		[AccessedThroughProperty("PictureBox4")]
		private PictureBox _PictureBox4;

		[AccessedThroughProperty("Labelinternalm")]
		private Label _Labelinternalm;

		[AccessedThroughProperty("TextBoxInternalm")]
		private TextBox _TextBoxInternalm;

		[AccessedThroughProperty("ButtonInternal")]
		private Button _ButtonInternal;

		[AccessedThroughProperty("LabelRackThick")]
		private Label _LabelRackThick;

		[AccessedThroughProperty("TextBoxRackThick")]
		private TextBox _TextBoxRackThick;

		[AccessedThroughProperty("LabelRackN")]
		private Label _LabelRackN;

		[AccessedThroughProperty("TextBoxRackN")]
		private TextBox _TextBoxRackN;

		[AccessedThroughProperty("PictureBox5")]
		private PictureBox _PictureBox5;

		[AccessedThroughProperty("LabelRackm")]
		private Label _LabelRackm;

		[AccessedThroughProperty("TextBoxRackm")]
		private TextBox _TextBoxRackm;

		[AccessedThroughProperty("ButtonRack")]
		private Button _ButtonRack;

		[AccessedThroughProperty("LabelWormD")]
		private Label _LabelWormD;

		[AccessedThroughProperty("TextBoxWormD")]
		private TextBox _TextBoxWormD;

		[AccessedThroughProperty("LabelWormN")]
		private Label _LabelWormN;

		[AccessedThroughProperty("TextBoxWormN")]
		private TextBox _TextBoxWormN;

		[AccessedThroughProperty("PictureBox6")]
		private PictureBox _PictureBox6;

		[AccessedThroughProperty("LabelWormm")]
		private Label _LabelWormm;

		[AccessedThroughProperty("TextBoxWormm")]
		private TextBox _TextBoxWormm;

		[AccessedThroughProperty("ButtonWorm")]
		private Button _ButtonWorm;

		[AccessedThroughProperty("LabelBoxSpiralBevelZ2")]
		private Label _LabelBoxSpiralBevelZ2;

		[AccessedThroughProperty("TextBoxBoxSpiralBevelZ2")]
		private TextBox _TextBoxBoxSpiralBevelZ2;

		[AccessedThroughProperty("LabelBoxSpiralBevelZ1")]
		private Label _LabelBoxSpiralBevelZ1;

		[AccessedThroughProperty("TextBoxBoxSpiralBevelZ1")]
		private TextBox _TextBoxBoxSpiralBevelZ1;

		[AccessedThroughProperty("LabelSpiralBevelm")]
		private Label _LabelSpiralBevelm;

		[AccessedThroughProperty("TextBoxSpiralBevelm")]
		private TextBox _TextBoxSpiralBevelm;

		[AccessedThroughProperty("TabPageAirFoil")]
		private TabPage _TabPageAirFoil;

		[AccessedThroughProperty("DataGridViewAirfoil")]
		private DataGridView _DataGridViewAirfoil;

		[AccessedThroughProperty("ButtonAirfoil")]
		private Button _ButtonAirfoil;

		[AccessedThroughProperty("TextBox1")]
		private TextBox _TextBox1;

		[AccessedThroughProperty("CBindingSource")]
		private BindingSource _CBindingSource;

		[AccessedThroughProperty("TabPageBearing")]
		private TabPage _TabPageBearing;

		[AccessedThroughProperty("DGBBDin625BindingSource")]
		private BindingSource _DGBBDin625BindingSource;

		[AccessedThroughProperty("TabControlBearing")]
		private TabControl _TabControlBearing;

		[AccessedThroughProperty("TabPageBallBearing")]
		private TabPage _TabPageBallBearing;

		[AccessedThroughProperty("TabControlBallBearing")]
		private TabControl _TabControlBallBearing;

		[AccessedThroughProperty("TabPageDGBB")]
		private TabPage _TabPageDGBB;

		[AccessedThroughProperty("DataGridViewDeepGrooveBallBearing")]
		private DataGridView _DataGridViewDeepGrooveBallBearing;

		[AccessedThroughProperty("TabPageACBB")]
		private TabPage _TabPageACBB;

		[AccessedThroughProperty("TabPageRollerBearing")]
		private TabPage _TabPageRollerBearing;

		[AccessedThroughProperty("DGBBDin625BindingSource1")]
		private BindingSource _DGBBDin625BindingSource1;

		[AccessedThroughProperty("ButtonDGBB")]
		private Button _ButtonDGBB;

		[AccessedThroughProperty("DataGridViewACBB")]
		private DataGridView _DataGridViewACBB;

		[AccessedThroughProperty("ACBBBindingSource")]
		private BindingSource _ACBBBindingSource;

		[AccessedThroughProperty("DGBBDin625BindingSource2")]
		private BindingSource _DGBBDin625BindingSource2;

		[AccessedThroughProperty("ButtonACBB")]
		private Button _ButtonACBB;

		[AccessedThroughProperty("TabPageThBB")]
		private TabPage _TabPageThBB;

		[AccessedThroughProperty("DataGridViewThBB")]
		private DataGridView _DataGridViewThBB;

		[AccessedThroughProperty("ThBBBindingSource")]
		private BindingSource _ThBBBindingSource;

		[AccessedThroughProperty("ButtonThBB")]
		private Button _ButtonThBB;

		[AccessedThroughProperty("TabPageDDTBB")]
		private TabPage _TabPageDDTBB;

		[AccessedThroughProperty("DataGridViewDDTBB")]
		private DataGridView _DataGridViewDDTBB;

		[AccessedThroughProperty("ButtonDDTBB")]
		private Button _ButtonDDTBB;

		[AccessedThroughProperty("DDTBBBindingSource")]
		private BindingSource _DDTBBBindingSource;

		[AccessedThroughProperty("TabPageDRACBB")]
		private TabPage _TabPageDRACBB;

		[AccessedThroughProperty("DataGridViewDRACBB")]
		private DataGridView _DataGridViewDRACBB;

		[AccessedThroughProperty("ButtonDRACBB")]
		private Button _ButtonDRACBB;

		[AccessedThroughProperty("DRACBBBindingSource")]
		private BindingSource _DRACBBBindingSource;

		[AccessedThroughProperty("TabPageSABB")]
		private TabPage _TabPageSABB;

		[AccessedThroughProperty("ButtonSABB")]
		private Button _ButtonSABB;

		[AccessedThroughProperty("DataGridViewSABB")]
		private DataGridView _DataGridViewSABB;

		[AccessedThroughProperty("SABBBindingSource")]
		private BindingSource _SABBBindingSource;

		[AccessedThroughProperty("SprocketTypeABindingSource")]
		private BindingSource _SprocketTypeABindingSource;

		[AccessedThroughProperty("TabPageCRB")]
		private TabPage _TabPageCRB;

		[AccessedThroughProperty("ButtonCRB")]
		private Button _ButtonCRB;

		[AccessedThroughProperty("DataGridViewCRB")]
		private DataGridView _DataGridViewCRB;

		[AccessedThroughProperty("TabPageCRTB")]
		private TabPage _TabPageCRTB;

		[AccessedThroughProperty("CylindricalRollerBearingBindingSource")]
		private BindingSource _CylindricalRollerBearingBindingSource;

		[AccessedThroughProperty("ButtonCRTB")]
		private Button _ButtonCRTB;

		[AccessedThroughProperty("TabPageTRB")]
		private TabPage _TabPageTRB;

		[AccessedThroughProperty("DataGridViewCRTB")]
		private DataGridView _DataGridViewCRTB;

		[AccessedThroughProperty("CylindricalRollerThrustBearingBindingSource")]
		private BindingSource _CylindricalRollerThrustBearingBindingSource;

		[AccessedThroughProperty("ButtonTRB")]
		private Button _ButtonTRB;

		[AccessedThroughProperty("DataGridViewTRB")]
		private DataGridView _DataGridViewTRB;

		[AccessedThroughProperty("TaperedRollerBearingBindingSource")]
		private BindingSource _TaperedRollerBearingBindingSource;

		[AccessedThroughProperty("TabPageSTRB")]
		private TabPage _TabPageSTRB;

		[AccessedThroughProperty("ButtonSTRB")]
		private Button _ButtonSTRB;

		[AccessedThroughProperty("DataGridViewSTRB")]
		private DataGridView _DataGridViewSTRB;

		[AccessedThroughProperty("SphericalRollerThrustBearingBindingSource")]
		private BindingSource _SphericalRollerThrustBearingBindingSource;

		[AccessedThroughProperty("ButtonSpiralBevel")]
		private Button _ButtonSpiralBevel;

		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		[AccessedThroughProperty("LabelFont")]
		private Label _LabelFont;

		[AccessedThroughProperty("ComboBoxFontSize")]
		private ComboBox _ComboBoxFontSize;

		[AccessedThroughProperty("ComboBoxFont")]
		private ComboBox _ComboBoxFont;

		[AccessedThroughProperty("DataGridViewAirFoilData")]
		private DataGridView _DataGridViewAirFoilData;

		[AccessedThroughProperty("ButtonDeleteSection")]
		private Button _ButtonDeleteSection;

		[AccessedThroughProperty("ButtonAddSection")]
		private Button _ButtonAddSection;

		[AccessedThroughProperty("ButtonInsertAirfoil")]
		private Button _ButtonInsertAirfoil;

		[AccessedThroughProperty("TextBoxCreateCircularFoil")]
		private TextBox _TextBoxCreateCircularFoil;

		[AccessedThroughProperty("TextBoxCreateSections")]
		private TextBox _TextBoxCreateSections;

		[AccessedThroughProperty("TextBoxCreateSectionInitial")]
		private TextBox _TextBoxCreateSectionInitial;

		[AccessedThroughProperty("Column1")]
		private DataGridViewTextBoxColumn _Column1;

		[AccessedThroughProperty("Column2")]
		private DataGridViewTextBoxColumn _Column2;

		[AccessedThroughProperty("Column3")]
		private DataGridViewTextBoxColumn _Column3;

		[AccessedThroughProperty("Column4")]
		private DataGridViewTextBoxColumn _Column4;

		[AccessedThroughProperty("TextBoxTranslateAirfoil")]
		private TextBox _TextBoxTranslateAirfoil;

		[AccessedThroughProperty("ColumnAirfoilSectionNo")]
		private DataGridViewTextBoxColumn _ColumnAirfoilSectionNo;

		[AccessedThroughProperty("Columndistance")]
		private DataGridViewTextBoxColumn _Columndistance;

		[AccessedThroughProperty("ColumnChord")]
		private DataGridViewTextBoxColumn _ColumnChord;

		[AccessedThroughProperty("ColumnAirfoilAngle")]
		private DataGridViewTextBoxColumn _ColumnAirfoilAngle;

		[AccessedThroughProperty("ColumnsectionType")]
		private DataGridViewComboBoxColumn _ColumnsectionType;

		[AccessedThroughProperty("ColumnAirFoilType")]
		private DataGridViewComboBoxColumn _ColumnAirFoilType;

		[AccessedThroughProperty("TextBoxAirfoilLoft")]
		private TextBox _TextBoxAirfoilLoft;

		[AccessedThroughProperty("LabelLengthOfTteeth")]
		private Label _LabelLengthOfTteeth;

		[AccessedThroughProperty("TextBoxSpiralBevelLT")]
		private TextBox _TextBoxSpiralBevelLT;

		[AccessedThroughProperty("LabelPressureAngle")]
		private Label _LabelPressureAngle;

		[AccessedThroughProperty("TextBoxSpiralBevelPA")]
		private TextBox _TextBoxSpiralBevelPA;

		[AccessedThroughProperty("TabControlRollerBearing")]
		private TabControl _TabControlRollerBearing;

		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		[AccessedThroughProperty("PictureBox8")]
		private PictureBox _PictureBox8;

		[AccessedThroughProperty("PictureBox9")]
		private PictureBox _PictureBox9;

		[AccessedThroughProperty("PictureBox10")]
		private PictureBox _PictureBox10;

		[AccessedThroughProperty("PictureBox11")]
		private PictureBox _PictureBox11;

		[AccessedThroughProperty("PictureBox12")]
		private PictureBox _PictureBox12;

		[AccessedThroughProperty("PictureBox13")]
		private PictureBox _PictureBox13;

		[AccessedThroughProperty("PictureBox14")]
		private PictureBox _PictureBox14;

		[AccessedThroughProperty("PictureBox15")]
		private PictureBox _PictureBox15;

		[AccessedThroughProperty("PictureBox16")]
		private PictureBox _PictureBox16;

		[AccessedThroughProperty("PictureBox17")]
		private PictureBox _PictureBox17;

		[AccessedThroughProperty("PictureBox18")]
		private PictureBox _PictureBox18;

		[AccessedThroughProperty("LinkLabel1")]
		private LinkLabel _LinkLabel1;

		[AccessedThroughProperty("LabelMadeby")]
		private Label _LabelMadeby;

		[AccessedThroughProperty("DGBBDin625BindingSource3")]
		private BindingSource _DGBBDin625BindingSource3;

		[AccessedThroughProperty("ACBBBindingSource1")]
		private BindingSource _ACBBBindingSource1;

		[AccessedThroughProperty("ThBBBindingSource1")]
		private BindingSource _ThBBBindingSource1;

		[AccessedThroughProperty("DDTBBBindingSource1")]
		private BindingSource _DDTBBBindingSource1;

		[AccessedThroughProperty("DRACBBBindingSource1")]
		private BindingSource _DRACBBBindingSource1;

		[AccessedThroughProperty("SABBBindingSource1")]
		private BindingSource _SABBBindingSource1;

		[AccessedThroughProperty("CRBType")]
		private DataGridViewTextBoxColumn _CRBType;

		[AccessedThroughProperty("CRBInsideDiameter")]
		private DataGridViewTextBoxColumn _CRBInsideDiameter;

		[AccessedThroughProperty("CRBOutsideDiameter")]
		private DataGridViewTextBoxColumn _CRBOutsideDiameter;

		[AccessedThroughProperty("CRBBearingWidth")]
		private DataGridViewTextBoxColumn _CRBBearingWidth;

		[AccessedThroughProperty("CRBFilletRadius")]
		private DataGridViewTextBoxColumn _CRBFilletRadius;

		[AccessedThroughProperty("CRBDiameterInscribedintocylinader")]
		private DataGridViewTextBoxColumn _CRBDiameterInscribedintocylinader;

		[AccessedThroughProperty("CRBInsideDiameterOfRing")]
		private DataGridViewTextBoxColumn _CRBInsideDiameterOfRing;

		[AccessedThroughProperty("CRBDiameterCircumscribedtoCylinders")]
		private DataGridViewTextBoxColumn _CRBDiameterCircumscribedtoCylinders;

		[AccessedThroughProperty("CRTBType")]
		private DataGridViewTextBoxColumn _CRTBType;

		[AccessedThroughProperty("CRTBShaftDiameter")]
		private DataGridViewTextBoxColumn _CRTBShaftDiameter;

		[AccessedThroughProperty("CRTBInnerdiameter")]
		private DataGridViewTextBoxColumn _CRTBInnerdiameter;

		[AccessedThroughProperty("CRTBOuterDiameterOne")]
		private DataGridViewTextBoxColumn _CRTBOuterDiameterOne;

		[AccessedThroughProperty("CRTBOuterDiameterTow")]
		private DataGridViewTextBoxColumn _CRTBOuterDiameterTow;

		[AccessedThroughProperty("CRTBWidth")]
		private DataGridViewTextBoxColumn _CRTBWidth;

		[AccessedThroughProperty("CRTBFillet")]
		private DataGridViewTextBoxColumn _CRTBFillet;

		[AccessedThroughProperty("TRBType")]
		private DataGridViewTextBoxColumn _TRBType;

		[AccessedThroughProperty("TRBShaftDiameter")]
		private DataGridViewTextBoxColumn _TRBShaftDiameter;

		[AccessedThroughProperty("TRBOuterDiameter")]
		private DataGridViewTextBoxColumn _TRBOuterDiameter;

		[AccessedThroughProperty("TRBTotalWidth")]
		private DataGridViewTextBoxColumn _TRBTotalWidth;

		[AccessedThroughProperty("TRBBearingWidth")]
		private DataGridViewTextBoxColumn _TRBBearingWidth;

		[AccessedThroughProperty("TRBOuterBearingWidth")]
		private DataGridViewTextBoxColumn _TRBOuterBearingWidth;

		[AccessedThroughProperty("TRBEdgeDistancea")]
		private DataGridViewTextBoxColumn _TRBEdgeDistancea;

		[AccessedThroughProperty("TRBEdgeDistanceb")]
		private DataGridViewTextBoxColumn _TRBEdgeDistanceb;

		[AccessedThroughProperty("TRBTouchAngle")]
		private DataGridViewTextBoxColumn _TRBTouchAngle;

		[AccessedThroughProperty("TRBInnerdiameterOuterRing")]
		private DataGridViewTextBoxColumn _TRBInnerdiameterOuterRing;

		[AccessedThroughProperty("TRBOuterRingBoreDiamter")]
		private DataGridViewTextBoxColumn _TRBOuterRingBoreDiamter;

		[AccessedThroughProperty("TRBShoulderdiameterInnerRing")]
		private DataGridViewTextBoxColumn _TRBShoulderdiameterInnerRing;

		[AccessedThroughProperty("TRBMeanRollerDiameter")]
		private DataGridViewTextBoxColumn _TRBMeanRollerDiameter;

		[AccessedThroughProperty("TRBMeanRollerLength")]
		private DataGridViewTextBoxColumn _TRBMeanRollerLength;

		[AccessedThroughProperty("TRBRollerDistancFromOuterEdge")]
		private DataGridViewTextBoxColumn _TRBRollerDistancFromOuterEdge;

		[AccessedThroughProperty("TRBAngle")]
		private DataGridViewTextBoxColumn _TRBAngle;

		[AccessedThroughProperty("STRBType")]
		private DataGridViewTextBoxColumn _STRBType;

		[AccessedThroughProperty("STRBShaftDiameter")]
		private DataGridViewTextBoxColumn _STRBShaftDiameter;

		[AccessedThroughProperty("STRBOuterDiameter")]
		private DataGridViewTextBoxColumn _STRBOuterDiameter;

		[AccessedThroughProperty("STRBBearingWidth")]
		private DataGridViewTextBoxColumn _STRBBearingWidth;

		[AccessedThroughProperty("STRBEdgeDiastancea")]
		private DataGridViewTextBoxColumn _STRBEdgeDiastancea;

		[AccessedThroughProperty("STRBRollerTypeDegree")]
		private DataGridViewTextBoxColumn _STRBRollerTypeDegree;

		[AccessedThroughProperty("Type")]
		private DataGridViewTextBoxColumn _Type;

		[AccessedThroughProperty("DGBBInsideDiameter")]
		private DataGridViewTextBoxColumn _DGBBInsideDiameter;

		[AccessedThroughProperty("DGBBOutsideDiameter")]
		private DataGridViewTextBoxColumn _DGBBOutsideDiameter;

		[AccessedThroughProperty("Width")]
		private DataGridViewTextBoxColumn _Width;

		[AccessedThroughProperty("Fillet")]
		private DataGridViewTextBoxColumn _Fillet;

		[AccessedThroughProperty("ACBBType")]
		private DataGridViewTextBoxColumn _ACBBType;

		[AccessedThroughProperty("ACBBInsideDiameter")]
		private DataGridViewTextBoxColumn _ACBBInsideDiameter;

		[AccessedThroughProperty("ACBBOutsideDiameter")]
		private DataGridViewTextBoxColumn _ACBBOutsideDiameter;

		[AccessedThroughProperty("ACBBWidth")]
		private DataGridViewTextBoxColumn _ACBBWidth;

		[AccessedThroughProperty("ACBBFillet1")]
		private DataGridViewTextBoxColumn _ACBBFillet1;

		[AccessedThroughProperty("ACBBfillet2")]
		private DataGridViewTextBoxColumn _ACBBfillet2;

		[AccessedThroughProperty("DDTBBType")]
		private DataGridViewTextBoxColumn _DDTBBType;

		[AccessedThroughProperty("DDTBBShaftRingInsideDiameter")]
		private DataGridViewTextBoxColumn _DDTBBShaftRingInsideDiameter;

		[AccessedThroughProperty("DDTBBRingOutsideDiameter")]
		private DataGridViewTextBoxColumn _DDTBBRingOutsideDiameter;

		[AccessedThroughProperty("DDTBBBearingHeight")]
		private DataGridViewTextBoxColumn _DDTBBBearingHeight;

		[AccessedThroughProperty("DDTBBShaftRingHeight")]
		private DataGridViewTextBoxColumn _DDTBBShaftRingHeight;

		[AccessedThroughProperty("DDTBBThroughRingNominal")]
		private DataGridViewTextBoxColumn _DDTBBThroughRingNominal;

		[AccessedThroughProperty("DDTBBFillet1")]
		private DataGridViewTextBoxColumn _DDTBBFillet1;

		[AccessedThroughProperty("DDTBBFillet2")]
		private DataGridViewTextBoxColumn _DDTBBFillet2;

		[AccessedThroughProperty("DRACBBType")]
		private DataGridViewTextBoxColumn _DRACBBType;

		[AccessedThroughProperty("DRACBBInsideDiameter")]
		private DataGridViewTextBoxColumn _DRACBBInsideDiameter;

		[AccessedThroughProperty("DRACBBOutsideDiameter")]
		private DataGridViewTextBoxColumn _DRACBBOutsideDiameter;

		[AccessedThroughProperty("DRACBBWidth")]
		private DataGridViewTextBoxColumn _DRACBBWidth;

		[AccessedThroughProperty("DRACBBFillet")]
		private DataGridViewTextBoxColumn _DRACBBFillet;

		[AccessedThroughProperty("SABBType")]
		private DataGridViewTextBoxColumn _SABBType;

		[AccessedThroughProperty("SABBInsideDiameter")]
		private DataGridViewTextBoxColumn _SABBInsideDiameter;

		[AccessedThroughProperty("SABBOutsideDiameter")]
		private DataGridViewTextBoxColumn _SABBOutsideDiameter;

		[AccessedThroughProperty("SABBWidth")]
		private DataGridViewTextBoxColumn _SABBWidth;

		[AccessedThroughProperty("SABBFillet")]
		private DataGridViewTextBoxColumn _SABBFillet;

		[AccessedThroughProperty("ThBBType")]
		private DataGridViewTextBoxColumn _ThBBType;

		[AccessedThroughProperty("ThBBInsidediameter")]
		private DataGridViewTextBoxColumn _ThBBInsidediameter;

		[AccessedThroughProperty("ThBBOutsideDiameter")]
		private DataGridViewTextBoxColumn _ThBBOutsideDiameter;

		[AccessedThroughProperty("ThBBWidth")]
		private DataGridViewTextBoxColumn _ThBBWidth;

		[AccessedThroughProperty("ThBBFilletRadius")]
		private DataGridViewTextBoxColumn _ThBBFilletRadius;

		[AccessedThroughProperty("ThBBShaftRingInsideDiameter")]
		private DataGridViewTextBoxColumn _ThBBShaftRingInsideDiameter;

		[AccessedThroughProperty("ThBBShaftRingNominal")]
		private DataGridViewTextBoxColumn _ThBBShaftRingNominal;

		[AccessedThroughProperty("TextBoxBevelGearScript")]
		private TextBox _TextBoxBevelGearScript;

		[AccessedThroughProperty("ComboBoxSpiralBevelDirection")]
		private ComboBox _ComboBoxSpiralBevelDirection;

		[AccessedThroughProperty("LabelDirection")]
		private Label _LabelDirection;

		[AccessedThroughProperty("TextBoxHelixAngle")]
		private TextBox _TextBoxHelixAngle;

		[AccessedThroughProperty("LabelHelixAngle")]
		private Label _LabelHelixAngle;

		[AccessedThroughProperty("ComboBoxHelicalDirection")]
		private ComboBox _ComboBoxHelicalDirection;

		[AccessedThroughProperty("LabelHelicalDirection")]
		private Label _LabelHelicalDirection;

		[AccessedThroughProperty("LabelHelicalPressureAngle")]
		private Label _LabelHelicalPressureAngle;

		[AccessedThroughProperty("TextBoxHelicalPressureAngle")]
		private TextBox _TextBoxHelicalPressureAngle;

		[AccessedThroughProperty("LabelBevelPressureAngle")]
		private Label _LabelBevelPressureAngle;

		[AccessedThroughProperty("TextBoxBevelPressureAngle")]
		private TextBox _TextBoxBevelPressureAngle;

		[AccessedThroughProperty("LableCenterDistanceSpureGear")]
		private Label _LableCenterDistanceSpureGear;

		[AccessedThroughProperty("TextBoxCenterDistanceSpureGear")]
		private TextBox _TextBoxCenterDistanceSpureGear;

		[AccessedThroughProperty("LableRatioSpureGear")]
		private Label _LableRatioSpureGear;

		[AccessedThroughProperty("TextBoxRatioSpureGear")]
		private TextBox _TextBoxRatioSpureGear;

		[AccessedThroughProperty("Z2SpureGear")]
		private Label _Z2SpureGear;

		[AccessedThroughProperty("TextBoxZ2SpureGear")]
		private TextBox _TextBoxZ2SpureGear;

		[AccessedThroughProperty("RadioButtonPairSpureGear")]
		private RadioButton _RadioButtonPairSpureGear;

		[AccessedThroughProperty("RadioButtonSingleSpureGear")]
		private RadioButton _RadioButtonSingleSpureGear;

		[AccessedThroughProperty("PictureBoxSpureGearPair")]
		private PictureBox _PictureBoxSpureGearPair;

		[AccessedThroughProperty("ButtonHelicalRefresh")]
		private Button _ButtonHelicalRefresh;

		[AccessedThroughProperty("LabelHelicalCenterDistance")]
		private Label _LabelHelicalCenterDistance;

		[AccessedThroughProperty("TextBoxHelicalCenterDistance")]
		private TextBox _TextBoxHelicalCenterDistance;

		[AccessedThroughProperty("LabelHelicalGearRatio")]
		private Label _LabelHelicalGearRatio;

		[AccessedThroughProperty("TextBoxHelicalGearRatio")]
		private TextBox _TextBoxHelicalGearRatio;

		[AccessedThroughProperty("LabelHelicalGearZ2")]
		private Label _LabelHelicalGearZ2;

		[AccessedThroughProperty("TextBoxHelicalGearZ2")]
		private TextBox _TextBoxHelicalGearZ2;

		[AccessedThroughProperty("ButtonHelicalPairCreation")]
		private Button _ButtonHelicalPairCreation;

		[AccessedThroughProperty("RadioButtonHelicalGearPair")]
		private RadioButton _RadioButtonHelicalGearPair;

		[AccessedThroughProperty("RadioButtonHelicalGearSingle")]
		private RadioButton _RadioButtonHelicalGearSingle;

		[AccessedThroughProperty("PictureBoxHelicalPair")]
		private PictureBox _PictureBoxHelicalPair;

		[AccessedThroughProperty("ButtonInternalGearPairRefresh")]
		private Button _ButtonInternalGearPairRefresh;

		[AccessedThroughProperty("LabelInternalGearPairCD")]
		private Label _LabelInternalGearPairCD;

		[AccessedThroughProperty("TextBoxInternalGearPairCD")]
		private TextBox _TextBoxInternalGearPairCD;

		[AccessedThroughProperty("LabelInternalGearPairRatio")]
		private Label _LabelInternalGearPairRatio;

		[AccessedThroughProperty("TextBoxInternalGearPairRatio")]
		private TextBox _TextBoxInternalGearPairRatio;

		[AccessedThroughProperty("LabelInternalGearPairZ2")]
		private Label _LabelInternalGearPairZ2;

		[AccessedThroughProperty("TextBoxInternalGearPairZ2")]
		private TextBox _TextBoxInternalGearPairZ2;

		[AccessedThroughProperty("RadioButtonInternalPair")]
		private RadioButton _RadioButtonInternalPair;

		[AccessedThroughProperty("RadioButtonInternalSingle")]
		private RadioButton _RadioButtonInternalSingle;

		[AccessedThroughProperty("ButtonInternalGearPair")]
		private Button _ButtonInternalGearPair;

		[AccessedThroughProperty("PictureBoxInternalGearPair")]
		private PictureBox _PictureBoxInternalGearPair;

		[AccessedThroughProperty("TextBoxBevelGearPairScript")]
		private TextBox _TextBoxBevelGearPairScript;

		[AccessedThroughProperty("ButtonBevelGearPair")]
		private Button _ButtonBevelGearPair;

		[AccessedThroughProperty("RadioButtonBevelGearPair")]
		private RadioButton _RadioButtonBevelGearPair;

		[AccessedThroughProperty("RadioButtonBevelGearSingle")]
		private RadioButton _RadioButtonBevelGearSingle;

		[AccessedThroughProperty("PictureBoxBevelGearPair")]
		private PictureBox _PictureBoxBevelGearPair;

		[AccessedThroughProperty("ButtonSpiralBevelGearPair")]
		private Button _ButtonSpiralBevelGearPair;

		[AccessedThroughProperty("RadioButton1")]
		private RadioButton _RadioButton1;

		[AccessedThroughProperty("RadioButton2")]
		private RadioButton _RadioButton2;

		[AccessedThroughProperty("PictureBoxSpiralBevelGearPair")]
		private PictureBox _PictureBoxSpiralBevelGearPair;

		[AccessedThroughProperty("LabelRackZ1")]
		private Label _LabelRackZ1;

		[AccessedThroughProperty("TextBoxRackZ1")]
		private TextBox _TextBoxRackZ1;

		[AccessedThroughProperty("ButtonRackAndPinion")]
		private Button _ButtonRackAndPinion;

		[AccessedThroughProperty("RadioButtonRackAndPinion")]
		private RadioButton _RadioButtonRackAndPinion;

		[AccessedThroughProperty("RadioButtonRack")]
		private RadioButton _RadioButtonRack;

		[AccessedThroughProperty("PictureBoxRackAndPinion")]
		private PictureBox _PictureBoxRackAndPinion;

		[AccessedThroughProperty("LabelSpureGearZ")]
		private Label _LabelSpureGearZ;

		[AccessedThroughProperty("TextBoxSpureGearZ")]
		private TextBox _TextBoxSpureGearZ;

		[AccessedThroughProperty("LabelSpureGearThick")]
		private Label _LabelSpureGearThick;

		[AccessedThroughProperty("TextBoxWheelThick")]
		private TextBox _TextBoxWheelThick;

		[AccessedThroughProperty("lableWormNW")]
		private Label _lableWormNW;

		[AccessedThroughProperty("TextBoxWormNW")]
		private TextBox _TextBoxWormNW;

		[AccessedThroughProperty("TabPageSaveAsAssistant")]
		private TabPage _TabPageSaveAsAssistant;

		[AccessedThroughProperty("GroupBoxExoprtFiles")]
		private GroupBox _GroupBoxExoprtFiles;

		[AccessedThroughProperty("CheckBoxDWG")]
		private CheckBox _CheckBoxDWG;

		[AccessedThroughProperty("CheckBoxDXF")]
		private CheckBox _CheckBoxDXF;

		[AccessedThroughProperty("CheckBoxStp")]
		private CheckBox _CheckBoxStp;

		[AccessedThroughProperty("CheckBoxPdf")]
		private CheckBox _CheckBoxPdf;

		[AccessedThroughProperty("Button3")]
		private Button _Button3;

		[AccessedThroughProperty("TextBoxSvaeAsType")]
		private TextBox _TextBoxSvaeAsType;

		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		[AccessedThroughProperty("Button2")]
		private Button _Button2;

		[AccessedThroughProperty("TextBoxOpenFolder")]
		private TextBox _TextBoxOpenFolder;

		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		[AccessedThroughProperty("Button1")]
		private Button _Button1;

		[AccessedThroughProperty("FolderBrowserDialog1")]
		private FolderBrowserDialog _FolderBrowserDialog1;

		[AccessedThroughProperty("FolderBrowserDialog2")]
		private FolderBrowserDialog _FolderBrowserDialog2;

		[AccessedThroughProperty("OpenFileDialog1")]
		private OpenFileDialog _OpenFileDialog1;

		[AccessedThroughProperty("TabPageThreadTap")]
		private TabPage _TabPageThreadTap;

		[AccessedThroughProperty("TabControl1")]
		private TabControl _TabControl1;

		[AccessedThroughProperty("TabPage1")]
		private TabPage _TabPage1;

		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;

		[AccessedThroughProperty("TextBoxAngle")]
		private TextBox _TextBoxAngle;

		[AccessedThroughProperty("LabelAngle")]
		private Label _LabelAngle;

		[AccessedThroughProperty("TextBoxNutDiameter")]
		private TextBox _TextBoxNutDiameter;

		[AccessedThroughProperty("LabelNutDiameter")]
		private Label _LabelNutDiameter;

		[AccessedThroughProperty("TextBoxBoltDiameter")]
		private TextBox _TextBoxBoltDiameter;

		[AccessedThroughProperty("Label8")]
		private Label _Label8;

		[AccessedThroughProperty("TextBoxBoltHeight")]
		private TextBox _TextBoxBoltHeight;

		[AccessedThroughProperty("LabelBoltHeight")]
		private Label _LabelBoltHeight;

		[AccessedThroughProperty("ComboBoxBultNutNoStandard")]
		private ComboBox _ComboBoxBultNutNoStandard;

		[AccessedThroughProperty("ComboBoxBultNutThin")]
		private ComboBox _ComboBoxBultNutThin;

		[AccessedThroughProperty("Label10")]
		private Label _Label10;

		[AccessedThroughProperty("TextBoxBoltPitch")]
		private TextBox _TextBoxBoltPitch;

		[AccessedThroughProperty("RadioButton3")]
		private RadioButton _RadioButton3;

		[AccessedThroughProperty("LabelBoltPitch")]
		private Label _LabelBoltPitch;

		[AccessedThroughProperty("RadioButton4")]
		private RadioButton _RadioButton4;

		[AccessedThroughProperty("TextBoxNutHeight")]
		private TextBox _TextBoxNutHeight;

		[AccessedThroughProperty("ComboBoxBultNutThick")]
		private ComboBox _ComboBoxBultNutThick;

		[AccessedThroughProperty("LabelNutHeight")]
		private Label _LabelNutHeight;

		[AccessedThroughProperty("ComboBoxBultNutType")]
		private ComboBox _ComboBoxBultNutType;

		[AccessedThroughProperty("Label11")]
		private Label _Label11;

		[AccessedThroughProperty("ButtonBoltNut")]
		private Button _ButtonBoltNut;

		[AccessedThroughProperty("TabPage2")]
		private TabPage _TabPage2;

		[AccessedThroughProperty("ButtonOk")]
		private Button _ButtonOk;

		[AccessedThroughProperty("ButtonPreveiw")]
		private Button _ButtonPreveiw;

		[AccessedThroughProperty("GroupBoxGeometricalDefinition")]
		private GroupBox _GroupBoxGeometricalDefinition;

		[AccessedThroughProperty("RadioButtonTap")]
		private RadioButton _RadioButtonTap;

		[AccessedThroughProperty("RadioButtonThread")]
		private RadioButton _RadioButtonThread;

		[AccessedThroughProperty("GroupBoxNumericalDefinition")]
		private GroupBox _GroupBoxNumericalDefinition;

		[AccessedThroughProperty("ComboBoxThreadDescriptionThin")]
		private ComboBox _ComboBoxThreadDescriptionThin;

		[AccessedThroughProperty("LabelType")]
		private Label _LabelType;

		[AccessedThroughProperty("ComboBoxNoStandard")]
		private ComboBox _ComboBoxNoStandard;

		[AccessedThroughProperty("TextBoxPitch")]
		private TextBox _TextBoxPitch;

		[AccessedThroughProperty("RadioButtonLeftThreaded")]
		private RadioButton _RadioButtonLeftThreaded;

		[AccessedThroughProperty("LabelPitch")]
		private Label _LabelPitch;

		[AccessedThroughProperty("RadioButtonRightThreaded")]
		private RadioButton _RadioButtonRightThreaded;

		[AccessedThroughProperty("TextBoxThreadDepth")]
		private TextBox _TextBoxThreadDepth;

		[AccessedThroughProperty("ComboBoxThreadDescriptionThick")]
		private ComboBox _ComboBoxThreadDescriptionThick;

		[AccessedThroughProperty("LabelthreadDepth")]
		private Label _LabelthreadDepth;

		[AccessedThroughProperty("ComboBoxType")]
		private ComboBox _ComboBoxType;

		[AccessedThroughProperty("LabelThreadDescription")]
		private Label _LabelThreadDescription;

		[AccessedThroughProperty("PictureBoxTap")]
		private PictureBox _PictureBoxTap;

		[AccessedThroughProperty("PictureBoxThread")]
		private PictureBox _PictureBoxThread;

		[AccessedThroughProperty("ButtonReverse")]
		private Button _ButtonReverse;

		[AccessedThroughProperty("TextBoxRo1")]
		private TextBox _TextBoxRo1;

		[AccessedThroughProperty("TabControlChainAndSprocket")]
		private TabControl _TabControlChainAndSprocket;

		[AccessedThroughProperty("TabPageSprocket")]
		private TabPage _TabPageSprocket;

		[AccessedThroughProperty("PictureBox19")]
		private PictureBox _PictureBox19;

		[AccessedThroughProperty("DataGridViewSprocketTypeA")]
		private DataGridView _DataGridViewSprocketTypeA;

		[AccessedThroughProperty("NoTeeth")]
		private DataGridViewTextBoxColumn _NoTeeth;

		[AccessedThroughProperty("Pitch")]
		private DataGridViewTextBoxColumn _Pitch;

		[AccessedThroughProperty("RollerDiameter")]
		private DataGridViewTextBoxColumn _RollerDiameter;

		[AccessedThroughProperty("Thickness")]
		private DataGridViewTextBoxColumn _Thickness;

		[AccessedThroughProperty("PlainBore")]
		private DataGridViewTextBoxColumn _PlainBore;

		[AccessedThroughProperty("Insidewidth")]
		private DataGridViewTextBoxColumn _Insidewidth;

		[AccessedThroughProperty("ButtonSprocketTypeA")]
		private Button _ButtonSprocketTypeA;

		[AccessedThroughProperty("TabPageChainMechanism")]
		private TabPage _TabPageChainMechanism;

		[AccessedThroughProperty("GroupBox3")]
		private GroupBox _GroupBox3;

		[AccessedThroughProperty("Label12")]
		private Label _Label12;

		[AccessedThroughProperty("TextBoxSproket2PitchDia")]
		private TextBox _TextBoxSproket2PitchDia;

		[AccessedThroughProperty("LabelSproket2teethNo")]
		private Label _LabelSproket2teethNo;

		[AccessedThroughProperty("TextBoxSproket2teethNo")]
		private TextBox _TextBoxSproket2teethNo;

		[AccessedThroughProperty("ButtonZ2Selection")]
		private Button _ButtonZ2Selection;

		[AccessedThroughProperty("GroupBox4")]
		private GroupBox _GroupBox4;

		[AccessedThroughProperty("LabelSproket1teethNo")]
		private Label _LabelSproket1teethNo;

		[AccessedThroughProperty("Label13")]
		private Label _Label13;

		[AccessedThroughProperty("TextBoxSprocket1teethNo")]
		private TextBox _TextBoxSprocket1teethNo;

		[AccessedThroughProperty("TextBoxSproket1PitchDia")]
		private TextBox _TextBoxSproket1PitchDia;

		[AccessedThroughProperty("ButtonZ1Selection")]
		private Button _ButtonZ1Selection;

		[AccessedThroughProperty("LabelCenterDistance")]
		private Label _LabelCenterDistance;

		[AccessedThroughProperty("TextBoxCenterDistance")]
		private TextBox _TextBoxCenterDistance;

		[AccessedThroughProperty("PictureBox7")]
		private PictureBox _PictureBox7;

		[AccessedThroughProperty("Label14")]
		private Label _Label14;

		[AccessedThroughProperty("TextBoxThick")]
		private TextBox _TextBoxThick;

		[AccessedThroughProperty("Label15")]
		private Label _Label15;

		[AccessedThroughProperty("TextBoxBoreDiaZ2")]
		private TextBox _TextBoxBoreDiaZ2;

		[AccessedThroughProperty("Label16")]
		private Label _Label16;

		[AccessedThroughProperty("TextBoxBoreDiaZ1")]
		private TextBox _TextBoxBoreDiaZ1;

		[AccessedThroughProperty("Label17")]
		private Label _Label17;

		[AccessedThroughProperty("TextBoxRollDia")]
		private TextBox _TextBoxRollDia;

		[AccessedThroughProperty("Label18")]
		private Label _Label18;

		[AccessedThroughProperty("Label19")]
		private Label _Label19;

		[AccessedThroughProperty("TextBoxSprocketMechanismPitch")]
		private TextBox _TextBoxSprocketMechanismPitch;

		[AccessedThroughProperty("TextBoxCLN")]
		private TextBox _TextBoxCLN;

		[AccessedThroughProperty("ButtonCreateChain")]
		private Button _ButtonCreateChain;

		[AccessedThroughProperty("TabPageFarsiTools")]
		private TabPage _TabPageFarsiTools;

		[AccessedThroughProperty("TextBoxFarsiInDrafting")]
		private TextBox _TextBoxFarsiInDrafting;

		[AccessedThroughProperty("Buttoncreate")]
		private Button _Buttoncreate;

		[AccessedThroughProperty("TextBoxFarsiTextConvertedtoChar")]
		private TextBox _TextBoxFarsiTextConvertedtoChar;

		[AccessedThroughProperty("TextBoxconvertpersiancomment")]
		private TextBox _TextBoxconvertpersiancomment;

		[AccessedThroughProperty("LabelFarsiNevisi")]
		private Label _LabelFarsiNevisi;

		[AccessedThroughProperty("TextBoxFarsi")]
		private TextBox _TextBoxFarsi;

		[AccessedThroughProperty("ComboBoxFontFarsi")]
		private ComboBox _ComboBoxFontFarsi;

		[AccessedThroughProperty("ComboBoxSizeFarsi")]
		private ComboBox _ComboBoxSizeFarsi;

		[AccessedThroughProperty("Label20")]
		private Label _Label20;

		[AccessedThroughProperty("Label21")]
		private Label _Label21;

		[AccessedThroughProperty("TabPageSpring")]
		private TabPage _TabPageSpring;

		[AccessedThroughProperty("TabControl3")]
		private TabControl _TabControl3;

		[AccessedThroughProperty("CompressionSpring")]
		private TabPage _CompressionSpring;

		[AccessedThroughProperty("PictureBox20")]
		private PictureBox _PictureBox20;

		[AccessedThroughProperty("DataGridViewcompressionspring")]
		private DataGridView _DataGridViewcompressionspring;

		[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

		[AccessedThroughProperty("DataGridViewTextBoxColumn8")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn8;

		[AccessedThroughProperty("DataGridViewTextBoxColumn9")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn9;

		[AccessedThroughProperty("DataGridViewTextBoxColumn10")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn10;

		[AccessedThroughProperty("Label22")]
		private Label _Label22;

		[AccessedThroughProperty("TextBoxCompspringd")]
		private TextBox _TextBoxCompspringd;

		[AccessedThroughProperty("Label23")]
		private Label _Label23;

		[AccessedThroughProperty("TextBoxCompspringL0")]
		private TextBox _TextBoxCompspringL0;

		[AccessedThroughProperty("Label24")]
		private Label _Label24;

		[AccessedThroughProperty("TextBoxCompspringDd")]
		private TextBox _TextBoxCompspringDd;

		[AccessedThroughProperty("Label25")]
		private Label _Label25;

		[AccessedThroughProperty("TextBoxCompspringDh")]
		private TextBox _TextBoxCompspringDh;

		[AccessedThroughProperty("Button4")]
		private Button _Button4;

		[AccessedThroughProperty("MoldSpring")]
		private TabPage _MoldSpring;

		[AccessedThroughProperty("Label26")]
		private Label _Label26;

		[AccessedThroughProperty("DataGridViewMoldSpring")]
		private DataGridView _DataGridViewMoldSpring;

		[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

		[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

		[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

		[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

		[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

		[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

		[AccessedThroughProperty("Column5")]
		private DataGridViewTextBoxColumn _Column5;

		[AccessedThroughProperty("TextBoxPartNumber")]
		private TextBox _TextBoxPartNumber;

		[AccessedThroughProperty("Label27")]
		private Label _Label27;

		[AccessedThroughProperty("TextBoxh")]
		private TextBox _TextBoxh;

		[AccessedThroughProperty("Label28")]
		private Label _Label28;

		[AccessedThroughProperty("TextBoxb")]
		private TextBox _TextBoxb;

		[AccessedThroughProperty("Label29")]
		private Label _Label29;

		[AccessedThroughProperty("TextBoxL0")]
		private TextBox _TextBoxL0;

		[AccessedThroughProperty("Label30")]
		private Label _Label30;

		[AccessedThroughProperty("TextBoxDd")]
		private TextBox _TextBoxDd;

		[AccessedThroughProperty("Label31")]
		private Label _Label31;

		[AccessedThroughProperty("TextBoxDh")]
		private TextBox _TextBoxDh;

		[AccessedThroughProperty("PictureBox21")]
		private PictureBox _PictureBox21;

		[AccessedThroughProperty("ButtonRS")]
		private Button _ButtonRS;

		[AccessedThroughProperty("ButtoncompressionSpring")]
		private Button _ButtoncompressionSpring;

		[AccessedThroughProperty("Buttonmoldspring")]
		private Button _Buttonmoldspring;

		[AccessedThroughProperty("TabPage3DSplinebyEquation")]
		private TabPage _TabPage3DSplinebyEquation;

		[AccessedThroughProperty("Button5")]
		private Button _Button5;

		[AccessedThroughProperty("LabeltMax")]
		private Label _LabeltMax;

		[AccessedThroughProperty("TextBoxtMax")]
		private TextBox _TextBoxtMax;

		[AccessedThroughProperty("LabeltMin")]
		private Label _LabeltMin;

		[AccessedThroughProperty("TextBoxtMin")]
		private TextBox _TextBoxtMin;

		[AccessedThroughProperty("Label32")]
		private Label _Label32;

		[AccessedThroughProperty("TextBoxPNu")]
		private TextBox _TextBoxPNu;

		[AccessedThroughProperty("LabelZ")]
		private Label _LabelZ;

		[AccessedThroughProperty("TextBoxZ")]
		private TextBox _TextBoxZ;

		[AccessedThroughProperty("LabelY")]
		private Label _LabelY;

		[AccessedThroughProperty("TextBoxY")]
		private TextBox _TextBoxY;

		[AccessedThroughProperty("LabelX")]
		private Label _LabelX;

		[AccessedThroughProperty("TextBoxX")]
		private TextBox _TextBoxX;

		[AccessedThroughProperty("TextBoxInitial")]
		private TextBox _TextBoxInitial;

		[AccessedThroughProperty("TextBoxAddPoint")]
		private TextBox _TextBoxAddPoint;

		[AccessedThroughProperty("TextBoxVB")]
		private TextBox _TextBoxVB;

		[AccessedThroughProperty("CheckBoxSTL")]
		private CheckBox _CheckBoxSTL;

		[AccessedThroughProperty("OpenFileDialog2")]
		private OpenFileDialog _OpenFileDialog2;

		[AccessedThroughProperty("Label34")]
		private Label _Label34;

		[AccessedThroughProperty("TextBoxWheelZ")]
		private TextBox _TextBoxWheelZ;

		[AccessedThroughProperty("ButtonFarsiNevis")]
		private Button _ButtonFarsiNevis;

		[AccessedThroughProperty("Button8")]
		private Button _Button8;

		[AccessedThroughProperty("TextBoxSvaeAsPathDrafting")]
		private TextBox _TextBoxSvaeAsPathDrafting;

		[AccessedThroughProperty("Label36")]
		private Label _Label36;

		[AccessedThroughProperty("TextBoxOpenFolderDrafting")]
		private TextBox _TextBoxOpenFolderDrafting;

		[AccessedThroughProperty("Label37")]
		private Label _Label37;

		[AccessedThroughProperty("Button6")]
		private Button _Button6;

		[AccessedThroughProperty("Button7")]
		private Button _Button7;

		[AccessedThroughProperty("Label33")]
		private Label _Label33;

		[AccessedThroughProperty("ComboBoxDraftingPaperOrientation")]
		private ComboBox _ComboBoxDraftingPaperOrientation;

		[AccessedThroughProperty("ComboBoxPaperSize")]
		private ComboBox _ComboBoxPaperSize;

		[AccessedThroughProperty("Label35")]
		private Label _Label35;

		[AccessedThroughProperty("ButtonSpureGearPairCreation")]
		private Button _ButtonSpureGearPairCreation;

		[AccessedThroughProperty("TextBoxFrameandtitleBlockPatch")]
		private TextBox _TextBoxFrameandtitleBlockPatch;

		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		[AccessedThroughProperty("Button9")]
		private Button _Button9;

		internal virtual TabControl TabControlSPV2
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabControlSPV2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabControlSPV2 = value;
			}
		}

		internal virtual TabPage TabPageGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageGear = value;
			}
		}

		internal virtual TabPage TabPageChain
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageChain;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageChain = value;
			}
		}

		internal virtual TabPage TabPageTexttoSketch
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageTexttoSketch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageTexttoSketch = value;
			}
		}

		internal virtual Button CreateSketch
		{
			[DebuggerNonUserCode]
			get
			{
				return _CreateSketch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = CreateSketch_Click;
				if (_CreateSketch != null)
				{
					_CreateSketch.Click -= value2;
				}
				_CreateSketch = value;
				if (_CreateSketch != null)
				{
					_CreateSketch.Click += value2;
				}
			}
		}

		internal virtual TextBox TextSketch
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextSketch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextSketch = value;
			}
		}

		internal virtual Label textLabel
		{
			[DebuggerNonUserCode]
			get
			{
				return _textLabel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_textLabel = value;
			}
		}

		internal virtual TabControl TabControlGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabControlGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				DrawItemEventHandler value2 = TabControl2_DrawItem;
				if (_TabControlGear != null)
				{
					_TabControlGear.DrawItem -= value2;
				}
				_TabControlGear = value;
				if (_TabControlGear != null)
				{
					_TabControlGear.DrawItem += value2;
				}
			}
		}

		internal virtual TabPage TabSpureGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabSpureGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabSpureGear = value;
			}
		}

		internal virtual TabPage TabPageHelicalGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageHelicalGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageHelicalGear = value;
			}
		}

		internal virtual TabPage TabPageBevelGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageBevelGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageBevelGear = value;
			}
		}

		internal virtual TabPage TabPageSpiralBevelGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageSpiralBevelGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageSpiralBevelGear = value;
			}
		}

		internal virtual TabPage TabPageInternalGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageInternalGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageInternalGear = value;
			}
		}

		internal virtual TabPage TabPageRack
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageRack;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageRack = value;
			}
		}

		internal virtual TabPage TabPageWormGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageWormGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageWormGear = value;
			}
		}

		internal virtual Label borediaSpure
		{
			[DebuggerNonUserCode]
			get
			{
				return _borediaSpure;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_borediaSpure = value;
			}
		}

		internal virtual TextBox borediameterSpureTextBox
		{
			[DebuggerNonUserCode]
			get
			{
				return _borediameterSpureTextBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_borediameterSpureTextBox = value;
			}
		}

		internal virtual Label ThickSpure
		{
			[DebuggerNonUserCode]
			get
			{
				return _ThickSpure;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ThickSpure = value;
			}
		}

		internal virtual TextBox thickSpureTextBox
		{
			[DebuggerNonUserCode]
			get
			{
				return _thickSpureTextBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_thickSpureTextBox = value;
			}
		}

		internal virtual Label aSpure
		{
			[DebuggerNonUserCode]
			get
			{
				return _aSpure;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_aSpure = value;
			}
		}

		internal virtual TextBox aSpureTextBox
		{
			[DebuggerNonUserCode]
			get
			{
				return _aSpureTextBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_aSpureTextBox = value;
			}
		}

		internal virtual Label ZSpure
		{
			[DebuggerNonUserCode]
			get
			{
				return _ZSpure;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ZSpure = value;
			}
		}

		internal virtual TextBox ZSpureTextBox
		{
			[DebuggerNonUserCode]
			get
			{
				return _ZSpureTextBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ZSpureTextBox_TextChanged;
				if (_ZSpureTextBox != null)
				{
					_ZSpureTextBox.TextChanged -= value2;
				}
				_ZSpureTextBox = value;
				if (_ZSpureTextBox != null)
				{
					_ZSpureTextBox.TextChanged += value2;
				}
			}
		}

		internal virtual Label LabelmSpure
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelmSpure;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelmSpure = value;
			}
		}

		internal virtual TextBox moduleSpureTextBox
		{
			[DebuggerNonUserCode]
			get
			{
				return _moduleSpureTextBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_moduleSpureTextBox = value;
			}
		}

		internal virtual PictureBox PictureBox2
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox2 = value;
			}
		}

		internal virtual Label LabelHelicalBoreDia
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelHelicalBoreDia;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelHelicalBoreDia = value;
			}
		}

		internal virtual TextBox TextBoxHelicalBoreDia
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxHelicalBoreDia;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxHelicalBoreDia = value;
			}
		}

		internal virtual Label LabelHelicalTick
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelHelicalTick;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelHelicalTick = value;
			}
		}

		internal virtual TextBox TextBoxHelicalTick
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxHelicalTick;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxHelicalTick = value;
			}
		}

		internal virtual Label psiHelical
		{
			[DebuggerNonUserCode]
			get
			{
				return _psiHelical;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_psiHelical = value;
			}
		}

		internal virtual TextBox psiHelicalTextBox
		{
			[DebuggerNonUserCode]
			get
			{
				return _psiHelicalTextBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_psiHelicalTextBox = value;
			}
		}

		internal virtual Label LabelHelicalZ
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelHelicalZ;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelHelicalZ = value;
			}
		}

		internal virtual TextBox TextBoxHelicalZ
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxHelicalZ;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxHelicalZ = value;
			}
		}

		internal virtual Label LabelHelicalModule
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelHelicalModule;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelHelicalModule = value;
			}
		}

		internal virtual TextBox TextBoxHelicalModule
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxHelicalModule;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxHelicalModule = value;
			}
		}

		internal virtual Button ButtonSpure
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonSpure;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button1_Click;
				if (_ButtonSpure != null)
				{
					_ButtonSpure.Click -= value2;
				}
				_ButtonSpure = value;
				if (_ButtonSpure != null)
				{
					_ButtonSpure.Click += value2;
				}
			}
		}

		internal virtual Button ButtonHelical
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonHelical;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonHelical_Click;
				if (_ButtonHelical != null)
				{
					_ButtonHelical.Click -= value2;
				}
				_ButtonHelical = value;
				if (_ButtonHelical != null)
				{
					_ButtonHelical.Click += value2;
				}
			}
		}

		internal virtual Label LabelBevelBoreDia
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelBevelBoreDia;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelBevelBoreDia = value;
			}
		}

		internal virtual TextBox TextBoxBevelBoreDia
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxBevelBoreDia;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxBevelBoreDia = value;
			}
		}

		internal virtual Label Label9
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label9;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label9 = value;
			}
		}

		internal virtual TextBox dzTextBox
		{
			[DebuggerNonUserCode]
			get
			{
				return _dzTextBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_dzTextBox = value;
			}
		}

		internal virtual Label id
		{
			[DebuggerNonUserCode]
			get
			{
				return _id;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_id = value;
			}
		}

		internal virtual TextBox idTextBox
		{
			[DebuggerNonUserCode]
			get
			{
				return _idTextBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_idTextBox = value;
			}
		}

		internal virtual Label Z2
		{
			[DebuggerNonUserCode]
			get
			{
				return _Z2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Z2 = value;
			}
		}

		internal virtual TextBox Z2BevelTextBox
		{
			[DebuggerNonUserCode]
			get
			{
				return _Z2BevelTextBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Z2BevelTextBox = value;
			}
		}

		internal virtual Label Z1Bevel
		{
			[DebuggerNonUserCode]
			get
			{
				return _Z1Bevel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Z1Bevel = value;
			}
		}

		internal virtual TextBox Z1BevelTextBox
		{
			[DebuggerNonUserCode]
			get
			{
				return _Z1BevelTextBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Z1BevelTextBox = value;
			}
		}

		internal virtual PictureBox PictureBox3
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox3 = value;
			}
		}

		internal virtual Label LabelBevelm
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelBevelm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelBevelm = value;
			}
		}

		internal virtual TextBox TextBoxBevelm
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxBevelm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxBevelm = value;
			}
		}

		internal virtual Button ButtonBevel
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonBevel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonBevel_Click;
				if (_ButtonBevel != null)
				{
					_ButtonBevel.Click -= value2;
				}
				_ButtonBevel = value;
				if (_ButtonBevel != null)
				{
					_ButtonBevel.Click += value2;
				}
			}
		}

		internal virtual Label outerInternal
		{
			[DebuggerNonUserCode]
			get
			{
				return _outerInternal;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_outerInternal = value;
			}
		}

		internal virtual TextBox outerInternalTextBox
		{
			[DebuggerNonUserCode]
			get
			{
				return _outerInternalTextBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_outerInternalTextBox = value;
			}
		}

		internal virtual Label LabelInternalThick
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelInternalThick;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelInternalThick = value;
			}
		}

		internal virtual TextBox TextBoxInternalThick
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxInternalThick;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxInternalThick = value;
			}
		}

		internal virtual Label LabelInternalz
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelInternalz;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelInternalz = value;
			}
		}

		internal virtual TextBox TextBoxInternalZ
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxInternalZ;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxInternalZ = value;
			}
		}

		internal virtual PictureBox PictureBox4
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox4 = value;
			}
		}

		internal virtual Label Labelinternalm
		{
			[DebuggerNonUserCode]
			get
			{
				return _Labelinternalm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Labelinternalm = value;
			}
		}

		internal virtual TextBox TextBoxInternalm
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxInternalm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxInternalm = value;
			}
		}

		internal virtual Button ButtonInternal
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonInternal;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonInternal_Click;
				if (_ButtonInternal != null)
				{
					_ButtonInternal.Click -= value2;
				}
				_ButtonInternal = value;
				if (_ButtonInternal != null)
				{
					_ButtonInternal.Click += value2;
				}
			}
		}

		internal virtual Label LabelRackThick
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelRackThick;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelRackThick = value;
			}
		}

		internal virtual TextBox TextBoxRackThick
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxRackThick;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxRackThick = value;
			}
		}

		internal virtual Label LabelRackN
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelRackN;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelRackN = value;
			}
		}

		internal virtual TextBox TextBoxRackN
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxRackN;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxRackN = value;
			}
		}

		internal virtual PictureBox PictureBox5
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox5 = value;
			}
		}

		internal virtual Label LabelRackm
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelRackm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelRackm = value;
			}
		}

		internal virtual TextBox TextBoxRackm
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxRackm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxRackm = value;
			}
		}

		internal virtual Button ButtonRack
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonRack;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonRack_Click;
				if (_ButtonRack != null)
				{
					_ButtonRack.Click -= value2;
				}
				_ButtonRack = value;
				if (_ButtonRack != null)
				{
					_ButtonRack.Click += value2;
				}
			}
		}

		internal virtual Label LabelWormD
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelWormD;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelWormD = value;
			}
		}

		internal virtual TextBox TextBoxWormD
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxWormD;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxWormD = value;
			}
		}

		internal virtual Label LabelWormN
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelWormN;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelWormN = value;
			}
		}

		internal virtual TextBox TextBoxWormN
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxWormN;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxWormN = value;
			}
		}

		internal virtual PictureBox PictureBox6
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox6 = value;
			}
		}

		internal virtual Label LabelWormm
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelWormm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelWormm = value;
			}
		}

		internal virtual TextBox TextBoxWormm
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxWormm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxWormm = value;
			}
		}

		internal virtual Button ButtonWorm
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonWorm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonWorm_Click;
				if (_ButtonWorm != null)
				{
					_ButtonWorm.Click -= value2;
				}
				_ButtonWorm = value;
				if (_ButtonWorm != null)
				{
					_ButtonWorm.Click += value2;
				}
			}
		}

		internal virtual Label LabelBoxSpiralBevelZ2
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelBoxSpiralBevelZ2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelBoxSpiralBevelZ2 = value;
			}
		}

		internal virtual TextBox TextBoxBoxSpiralBevelZ2
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxBoxSpiralBevelZ2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxBoxSpiralBevelZ2 = value;
			}
		}

		internal virtual Label LabelBoxSpiralBevelZ1
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelBoxSpiralBevelZ1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelBoxSpiralBevelZ1 = value;
			}
		}

		internal virtual TextBox TextBoxBoxSpiralBevelZ1
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxBoxSpiralBevelZ1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxBoxSpiralBevelZ1 = value;
			}
		}

		internal virtual Label LabelSpiralBevelm
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelSpiralBevelm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelSpiralBevelm = value;
			}
		}

		internal virtual TextBox TextBoxSpiralBevelm
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxSpiralBevelm;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxSpiralBevelm = value;
			}
		}

		internal virtual TabPage TabPageAirFoil
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageAirFoil;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageAirFoil = value;
			}
		}

		internal virtual DataGridView DataGridViewAirfoil
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewAirfoil;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewAirfoil = value;
			}
		}

		internal virtual Button ButtonAirfoil
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonAirfoil;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button1_Click_1;
				if (_ButtonAirfoil != null)
				{
					_ButtonAirfoil.Click -= value2;
				}
				_ButtonAirfoil = value;
				if (_ButtonAirfoil != null)
				{
					_ButtonAirfoil.Click += value2;
				}
			}
		}

		internal virtual TextBox TextBox1
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBox1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBox1 = value;
			}
		}

		internal virtual BindingSource CBindingSource
		{
			[DebuggerNonUserCode]
			get
			{
				return _CBindingSource;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CBindingSource = value;
			}
		}

		internal virtual TabPage TabPageBearing
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageBearing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageBearing = value;
			}
		}

		internal virtual BindingSource DGBBDin625BindingSource
		{
			[DebuggerNonUserCode]
			get
			{
				return _DGBBDin625BindingSource;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DGBBDin625BindingSource = value;
			}
		}

		internal virtual TabControl TabControlBearing
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabControlBearing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabControlBearing = value;
			}
		}

		internal virtual TabPage TabPageBallBearing
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageBallBearing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageBallBearing = value;
			}
		}

		internal virtual TabControl TabControlBallBearing
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabControlBallBearing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				DrawItemEventHandler value2 = TabControl3_DrawItem;
				if (_TabControlBallBearing != null)
				{
					_TabControlBallBearing.DrawItem -= value2;
				}
				_TabControlBallBearing = value;
				if (_TabControlBallBearing != null)
				{
					_TabControlBallBearing.DrawItem += value2;
				}
			}
		}

		internal virtual TabPage TabPageDGBB
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageDGBB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageDGBB = value;
			}
		}

		internal virtual DataGridView DataGridViewDeepGrooveBallBearing
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewDeepGrooveBallBearing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewDeepGrooveBallBearing = value;
			}
		}

		internal virtual TabPage TabPageACBB
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageACBB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageACBB = value;
			}
		}

		internal virtual TabPage TabPageRollerBearing
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageRollerBearing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageRollerBearing = value;
			}
		}

		internal virtual BindingSource DGBBDin625BindingSource1
		{
			[DebuggerNonUserCode]
			get
			{
				return _DGBBDin625BindingSource1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DGBBDin625BindingSource1 = value;
			}
		}

		internal virtual Button ButtonDGBB
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonDGBB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonDGBB_Click;
				if (_ButtonDGBB != null)
				{
					_ButtonDGBB.Click -= value2;
				}
				_ButtonDGBB = value;
				if (_ButtonDGBB != null)
				{
					_ButtonDGBB.Click += value2;
				}
			}
		}

		internal virtual DataGridView DataGridViewACBB
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewACBB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewACBB = value;
			}
		}

		internal virtual BindingSource ACBBBindingSource
		{
			[DebuggerNonUserCode]
			get
			{
				return _ACBBBindingSource;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ACBBBindingSource = value;
			}
		}

		internal virtual BindingSource DGBBDin625BindingSource2
		{
			[DebuggerNonUserCode]
			get
			{
				return _DGBBDin625BindingSource2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DGBBDin625BindingSource2 = value;
			}
		}

		internal virtual Button ButtonACBB
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonACBB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonACBB_Click;
				if (_ButtonACBB != null)
				{
					_ButtonACBB.Click -= value2;
				}
				_ButtonACBB = value;
				if (_ButtonACBB != null)
				{
					_ButtonACBB.Click += value2;
				}
			}
		}

		internal virtual TabPage TabPageThBB
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageThBB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageThBB = value;
			}
		}

		internal virtual DataGridView DataGridViewThBB
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewThBB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewThBB = value;
			}
		}

		internal virtual BindingSource ThBBBindingSource
		{
			[DebuggerNonUserCode]
			get
			{
				return _ThBBBindingSource;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ThBBBindingSource = value;
			}
		}

		internal virtual Button ButtonThBB
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonThBB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonThBB_Click;
				if (_ButtonThBB != null)
				{
					_ButtonThBB.Click -= value2;
				}
				_ButtonThBB = value;
				if (_ButtonThBB != null)
				{
					_ButtonThBB.Click += value2;
				}
			}
		}

		internal virtual TabPage TabPageDDTBB
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageDDTBB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageDDTBB = value;
			}
		}

		internal virtual DataGridView DataGridViewDDTBB
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewDDTBB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewDDTBB = value;
			}
		}

		internal virtual Button ButtonDDTBB
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonDDTBB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonDDTBB_Click;
				if (_ButtonDDTBB != null)
				{
					_ButtonDDTBB.Click -= value2;
				}
				_ButtonDDTBB = value;
				if (_ButtonDDTBB != null)
				{
					_ButtonDDTBB.Click += value2;
				}
			}
		}

		internal virtual BindingSource DDTBBBindingSource
		{
			[DebuggerNonUserCode]
			get
			{
				return _DDTBBBindingSource;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DDTBBBindingSource = value;
			}
		}

		internal virtual TabPage TabPageDRACBB
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageDRACBB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageDRACBB = value;
			}
		}

		internal virtual DataGridView DataGridViewDRACBB
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewDRACBB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewDRACBB = value;
			}
		}

		internal virtual Button ButtonDRACBB
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonDRACBB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonDRACBB_Click;
				if (_ButtonDRACBB != null)
				{
					_ButtonDRACBB.Click -= value2;
				}
				_ButtonDRACBB = value;
				if (_ButtonDRACBB != null)
				{
					_ButtonDRACBB.Click += value2;
				}
			}
		}

		internal virtual BindingSource DRACBBBindingSource
		{
			[DebuggerNonUserCode]
			get
			{
				return _DRACBBBindingSource;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DRACBBBindingSource = value;
			}
		}

		internal virtual TabPage TabPageSABB
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageSABB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageSABB = value;
			}
		}

		internal virtual Button ButtonSABB
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonSABB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonSABB_Click;
				if (_ButtonSABB != null)
				{
					_ButtonSABB.Click -= value2;
				}
				_ButtonSABB = value;
				if (_ButtonSABB != null)
				{
					_ButtonSABB.Click += value2;
				}
			}
		}

		internal virtual DataGridView DataGridViewSABB
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewSABB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewSABB = value;
			}
		}

		internal virtual BindingSource SABBBindingSource
		{
			[DebuggerNonUserCode]
			get
			{
				return _SABBBindingSource;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_SABBBindingSource = value;
			}
		}

		internal virtual BindingSource SprocketTypeABindingSource
		{
			[DebuggerNonUserCode]
			get
			{
				return _SprocketTypeABindingSource;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_SprocketTypeABindingSource = value;
			}
		}

		internal virtual TabPage TabPageCRB
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageCRB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageCRB = value;
			}
		}

		internal virtual Button ButtonCRB
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonCRB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonCRB_Click;
				if (_ButtonCRB != null)
				{
					_ButtonCRB.Click -= value2;
				}
				_ButtonCRB = value;
				if (_ButtonCRB != null)
				{
					_ButtonCRB.Click += value2;
				}
			}
		}

		internal virtual DataGridView DataGridViewCRB
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewCRB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewCRB = value;
			}
		}

		internal virtual TabPage TabPageCRTB
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageCRTB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageCRTB = value;
			}
		}

		internal virtual BindingSource CylindricalRollerBearingBindingSource
		{
			[DebuggerNonUserCode]
			get
			{
				return _CylindricalRollerBearingBindingSource;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CylindricalRollerBearingBindingSource = value;
			}
		}

		internal virtual Button ButtonCRTB
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonCRTB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonCRTB_Click;
				if (_ButtonCRTB != null)
				{
					_ButtonCRTB.Click -= value2;
				}
				_ButtonCRTB = value;
				if (_ButtonCRTB != null)
				{
					_ButtonCRTB.Click += value2;
				}
			}
		}

		internal virtual TabPage TabPageTRB
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageTRB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageTRB = value;
			}
		}

		internal virtual DataGridView DataGridViewCRTB
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewCRTB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewCRTB = value;
			}
		}

		internal virtual BindingSource CylindricalRollerThrustBearingBindingSource
		{
			[DebuggerNonUserCode]
			get
			{
				return _CylindricalRollerThrustBearingBindingSource;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CylindricalRollerThrustBearingBindingSource = value;
			}
		}

		internal virtual Button ButtonTRB
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonTRB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonTRB_Click;
				if (_ButtonTRB != null)
				{
					_ButtonTRB.Click -= value2;
				}
				_ButtonTRB = value;
				if (_ButtonTRB != null)
				{
					_ButtonTRB.Click += value2;
				}
			}
		}

		internal virtual DataGridView DataGridViewTRB
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewTRB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewTRB = value;
			}
		}

		internal virtual BindingSource TaperedRollerBearingBindingSource
		{
			[DebuggerNonUserCode]
			get
			{
				return _TaperedRollerBearingBindingSource;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TaperedRollerBearingBindingSource = value;
			}
		}

		internal virtual TabPage TabPageSTRB
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageSTRB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageSTRB = value;
			}
		}

		internal virtual Button ButtonSTRB
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonSTRB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonSTRB_Click;
				if (_ButtonSTRB != null)
				{
					_ButtonSTRB.Click -= value2;
				}
				_ButtonSTRB = value;
				if (_ButtonSTRB != null)
				{
					_ButtonSTRB.Click += value2;
				}
			}
		}

		internal virtual DataGridView DataGridViewSTRB
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewSTRB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewSTRB = value;
			}
		}

		internal virtual BindingSource SphericalRollerThrustBearingBindingSource
		{
			[DebuggerNonUserCode]
			get
			{
				return _SphericalRollerThrustBearingBindingSource;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_SphericalRollerThrustBearingBindingSource = value;
			}
		}

		internal virtual Button ButtonSpiralBevel
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonSpiralBevel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonSpiralBevel_Click;
				if (_ButtonSpiralBevel != null)
				{
					_ButtonSpiralBevel.Click -= value2;
				}
				_ButtonSpiralBevel = value;
				if (_ButtonSpiralBevel != null)
				{
					_ButtonSpiralBevel.Click += value2;
				}
			}
		}

		internal virtual Label Label3
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label3 = value;
			}
		}

		internal virtual Label LabelFont
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelFont;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelFont = value;
			}
		}

		internal virtual ComboBox ComboBoxFontSize
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxFontSize;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ComboBoxFontSize = value;
			}
		}

		internal virtual ComboBox ComboBoxFont
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxFont;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				MouseEventHandler value2 = ComboBoxFont_SelectedIndexChanged;
				if (_ComboBoxFont != null)
				{
					_ComboBoxFont.MouseClick -= value2;
				}
				_ComboBoxFont = value;
				if (_ComboBoxFont != null)
				{
					_ComboBoxFont.MouseClick += value2;
				}
			}
		}

		internal virtual DataGridView DataGridViewAirFoilData
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewAirFoilData;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				DataGridViewCellEventHandler value2 = DataGridViewAirFoilData_CellContentClick;
				if (_DataGridViewAirFoilData != null)
				{
					_DataGridViewAirFoilData.CellMouseEnter -= value2;
				}
				_DataGridViewAirFoilData = value;
				if (_DataGridViewAirFoilData != null)
				{
					_DataGridViewAirFoilData.CellMouseEnter += value2;
				}
			}
		}

		internal virtual Button ButtonDeleteSection
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonDeleteSection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonDeleteSection_Click;
				if (_ButtonDeleteSection != null)
				{
					_ButtonDeleteSection.Click -= value2;
				}
				_ButtonDeleteSection = value;
				if (_ButtonDeleteSection != null)
				{
					_ButtonDeleteSection.Click += value2;
				}
			}
		}

		internal virtual Button ButtonAddSection
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonAddSection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonInsertSectionAfter_Click;
				if (_ButtonAddSection != null)
				{
					_ButtonAddSection.Click -= value2;
				}
				_ButtonAddSection = value;
				if (_ButtonAddSection != null)
				{
					_ButtonAddSection.Click += value2;
				}
			}
		}

		internal virtual Button ButtonInsertAirfoil
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonInsertAirfoil;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonInsertAirfoil_Click;
				if (_ButtonInsertAirfoil != null)
				{
					_ButtonInsertAirfoil.Click -= value2;
				}
				_ButtonInsertAirfoil = value;
				if (_ButtonInsertAirfoil != null)
				{
					_ButtonInsertAirfoil.Click += value2;
				}
			}
		}

		internal virtual TextBox TextBoxCreateCircularFoil
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxCreateCircularFoil;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxCreateCircularFoil = value;
			}
		}

		internal virtual TextBox TextBoxCreateSections
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxCreateSections;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxCreateSections = value;
			}
		}

		internal virtual TextBox TextBoxCreateSectionInitial
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxCreateSectionInitial;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxCreateSectionInitial = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Column1
		{
			[DebuggerNonUserCode]
			get
			{
				return _Column1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Column1 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Column2
		{
			[DebuggerNonUserCode]
			get
			{
				return _Column2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Column2 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Column3
		{
			[DebuggerNonUserCode]
			get
			{
				return _Column3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Column3 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Column4
		{
			[DebuggerNonUserCode]
			get
			{
				return _Column4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Column4 = value;
			}
		}

		internal virtual TextBox TextBoxTranslateAirfoil
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxTranslateAirfoil;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxTranslateAirfoil = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ColumnAirfoilSectionNo
		{
			[DebuggerNonUserCode]
			get
			{
				return _ColumnAirfoilSectionNo;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ColumnAirfoilSectionNo = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Columndistance
		{
			[DebuggerNonUserCode]
			get
			{
				return _Columndistance;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Columndistance = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ColumnChord
		{
			[DebuggerNonUserCode]
			get
			{
				return _ColumnChord;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ColumnChord = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ColumnAirfoilAngle
		{
			[DebuggerNonUserCode]
			get
			{
				return _ColumnAirfoilAngle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ColumnAirfoilAngle = value;
			}
		}

		internal virtual DataGridViewComboBoxColumn ColumnsectionType
		{
			[DebuggerNonUserCode]
			get
			{
				return _ColumnsectionType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ColumnsectionType = value;
			}
		}

		internal virtual DataGridViewComboBoxColumn ColumnAirFoilType
		{
			[DebuggerNonUserCode]
			get
			{
				return _ColumnAirFoilType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ColumnAirFoilType = value;
			}
		}

		internal virtual TextBox TextBoxAirfoilLoft
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxAirfoilLoft;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxAirfoilLoft = value;
			}
		}

		internal virtual Label LabelLengthOfTteeth
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelLengthOfTteeth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelLengthOfTteeth = value;
			}
		}

		internal virtual TextBox TextBoxSpiralBevelLT
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxSpiralBevelLT;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxSpiralBevelLT = value;
			}
		}

		internal virtual Label LabelPressureAngle
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelPressureAngle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelPressureAngle = value;
			}
		}

		internal virtual TextBox TextBoxSpiralBevelPA
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxSpiralBevelPA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxSpiralBevelPA = value;
			}
		}

		internal virtual TabControl TabControlRollerBearing
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabControlRollerBearing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				DrawItemEventHandler value2 = TabControl4_DrawItem;
				if (_TabControlRollerBearing != null)
				{
					_TabControlRollerBearing.DrawItem -= value2;
				}
				_TabControlRollerBearing = value;
				if (_TabControlRollerBearing != null)
				{
					_TabControlRollerBearing.DrawItem += value2;
				}
			}
		}

		internal virtual PictureBox PictureBox1
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox1 = value;
			}
		}

		internal virtual PictureBox PictureBox8
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox8;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox8 = value;
			}
		}

		internal virtual PictureBox PictureBox9
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox9;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox9 = value;
			}
		}

		internal virtual PictureBox PictureBox10
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox10;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox10 = value;
			}
		}

		internal virtual PictureBox PictureBox11
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox11;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox11 = value;
			}
		}

		internal virtual PictureBox PictureBox12
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox12;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox12 = value;
			}
		}

		internal virtual PictureBox PictureBox13
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox13;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox13 = value;
			}
		}

		internal virtual PictureBox PictureBox14
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox14;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox14 = value;
			}
		}

		internal virtual PictureBox PictureBox15
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox15;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox15 = value;
			}
		}

		internal virtual PictureBox PictureBox16
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox16;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox16 = value;
			}
		}

		internal virtual PictureBox PictureBox17
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox17;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox17 = value;
			}
		}

		internal virtual PictureBox PictureBox18
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox18;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox18 = value;
			}
		}

		internal virtual LinkLabel LinkLabel1
		{
			[DebuggerNonUserCode]
			get
			{
				return _LinkLabel1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				LinkLabelLinkClickedEventHandler value2 = LinkLabel1_LinkClicked;
				if (_LinkLabel1 != null)
				{
					_LinkLabel1.LinkClicked -= value2;
				}
				_LinkLabel1 = value;
				if (_LinkLabel1 != null)
				{
					_LinkLabel1.LinkClicked += value2;
				}
			}
		}

		internal virtual Label LabelMadeby
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelMadeby;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelMadeby = value;
			}
		}

		internal virtual BindingSource DGBBDin625BindingSource3
		{
			[DebuggerNonUserCode]
			get
			{
				return _DGBBDin625BindingSource3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DGBBDin625BindingSource3 = value;
			}
		}

		internal virtual BindingSource ACBBBindingSource1
		{
			[DebuggerNonUserCode]
			get
			{
				return _ACBBBindingSource1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ACBBBindingSource1 = value;
			}
		}

		internal virtual BindingSource ThBBBindingSource1
		{
			[DebuggerNonUserCode]
			get
			{
				return _ThBBBindingSource1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ThBBBindingSource1 = value;
			}
		}

		internal virtual BindingSource DDTBBBindingSource1
		{
			[DebuggerNonUserCode]
			get
			{
				return _DDTBBBindingSource1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DDTBBBindingSource1 = value;
			}
		}

		internal virtual BindingSource DRACBBBindingSource1
		{
			[DebuggerNonUserCode]
			get
			{
				return _DRACBBBindingSource1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DRACBBBindingSource1 = value;
			}
		}

		internal virtual BindingSource SABBBindingSource1
		{
			[DebuggerNonUserCode]
			get
			{
				return _SABBBindingSource1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_SABBBindingSource1 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRBType
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRBType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRBType = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRBInsideDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRBInsideDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRBInsideDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRBOutsideDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRBOutsideDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRBOutsideDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRBBearingWidth
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRBBearingWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRBBearingWidth = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRBFilletRadius
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRBFilletRadius;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRBFilletRadius = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRBDiameterInscribedintocylinader
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRBDiameterInscribedintocylinader;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRBDiameterInscribedintocylinader = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRBInsideDiameterOfRing
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRBInsideDiameterOfRing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRBInsideDiameterOfRing = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRBDiameterCircumscribedtoCylinders
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRBDiameterCircumscribedtoCylinders;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRBDiameterCircumscribedtoCylinders = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRTBType
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRTBType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRTBType = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRTBShaftDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRTBShaftDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRTBShaftDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRTBInnerdiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRTBInnerdiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRTBInnerdiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRTBOuterDiameterOne
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRTBOuterDiameterOne;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRTBOuterDiameterOne = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRTBOuterDiameterTow
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRTBOuterDiameterTow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRTBOuterDiameterTow = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRTBWidth
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRTBWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRTBWidth = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn CRTBFillet
		{
			[DebuggerNonUserCode]
			get
			{
				return _CRTBFillet;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CRTBFillet = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBType
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBType = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBShaftDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBShaftDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBShaftDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBOuterDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBOuterDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBOuterDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBTotalWidth
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBTotalWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBTotalWidth = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBBearingWidth
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBBearingWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBBearingWidth = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBOuterBearingWidth
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBOuterBearingWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBOuterBearingWidth = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBEdgeDistancea
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBEdgeDistancea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBEdgeDistancea = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBEdgeDistanceb
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBEdgeDistanceb;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBEdgeDistanceb = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBTouchAngle
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBTouchAngle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBTouchAngle = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBInnerdiameterOuterRing
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBInnerdiameterOuterRing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBInnerdiameterOuterRing = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBOuterRingBoreDiamter
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBOuterRingBoreDiamter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBOuterRingBoreDiamter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBShoulderdiameterInnerRing
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBShoulderdiameterInnerRing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBShoulderdiameterInnerRing = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBMeanRollerDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBMeanRollerDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBMeanRollerDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBMeanRollerLength
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBMeanRollerLength;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBMeanRollerLength = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBRollerDistancFromOuterEdge
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBRollerDistancFromOuterEdge;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBRollerDistancFromOuterEdge = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn TRBAngle
		{
			[DebuggerNonUserCode]
			get
			{
				return _TRBAngle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TRBAngle = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn STRBType
		{
			[DebuggerNonUserCode]
			get
			{
				return _STRBType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_STRBType = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn STRBShaftDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _STRBShaftDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_STRBShaftDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn STRBOuterDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _STRBOuterDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_STRBOuterDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn STRBBearingWidth
		{
			[DebuggerNonUserCode]
			get
			{
				return _STRBBearingWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_STRBBearingWidth = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn STRBEdgeDiastancea
		{
			[DebuggerNonUserCode]
			get
			{
				return _STRBEdgeDiastancea;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_STRBEdgeDiastancea = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn STRBRollerTypeDegree
		{
			[DebuggerNonUserCode]
			get
			{
				return _STRBRollerTypeDegree;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_STRBRollerTypeDegree = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Type
		{
			[DebuggerNonUserCode]
			get
			{
				return _Type;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Type = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DGBBInsideDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _DGBBInsideDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DGBBInsideDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DGBBOutsideDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _DGBBOutsideDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DGBBOutsideDiameter = value;
			}
		}

		internal new virtual DataGridViewTextBoxColumn Width
		{
			[DebuggerNonUserCode]
			get
			{
				return _Width;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Width = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Fillet
		{
			[DebuggerNonUserCode]
			get
			{
				return _Fillet;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Fillet = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ACBBType
		{
			[DebuggerNonUserCode]
			get
			{
				return _ACBBType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ACBBType = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ACBBInsideDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _ACBBInsideDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ACBBInsideDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ACBBOutsideDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _ACBBOutsideDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ACBBOutsideDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ACBBWidth
		{
			[DebuggerNonUserCode]
			get
			{
				return _ACBBWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ACBBWidth = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ACBBFillet1
		{
			[DebuggerNonUserCode]
			get
			{
				return _ACBBFillet1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ACBBFillet1 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ACBBfillet2
		{
			[DebuggerNonUserCode]
			get
			{
				return _ACBBfillet2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ACBBfillet2 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DDTBBType
		{
			[DebuggerNonUserCode]
			get
			{
				return _DDTBBType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DDTBBType = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DDTBBShaftRingInsideDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _DDTBBShaftRingInsideDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DDTBBShaftRingInsideDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DDTBBRingOutsideDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _DDTBBRingOutsideDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DDTBBRingOutsideDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DDTBBBearingHeight
		{
			[DebuggerNonUserCode]
			get
			{
				return _DDTBBBearingHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DDTBBBearingHeight = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DDTBBShaftRingHeight
		{
			[DebuggerNonUserCode]
			get
			{
				return _DDTBBShaftRingHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DDTBBShaftRingHeight = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DDTBBThroughRingNominal
		{
			[DebuggerNonUserCode]
			get
			{
				return _DDTBBThroughRingNominal;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DDTBBThroughRingNominal = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DDTBBFillet1
		{
			[DebuggerNonUserCode]
			get
			{
				return _DDTBBFillet1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DDTBBFillet1 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DDTBBFillet2
		{
			[DebuggerNonUserCode]
			get
			{
				return _DDTBBFillet2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DDTBBFillet2 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DRACBBType
		{
			[DebuggerNonUserCode]
			get
			{
				return _DRACBBType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DRACBBType = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DRACBBInsideDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _DRACBBInsideDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DRACBBInsideDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DRACBBOutsideDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _DRACBBOutsideDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DRACBBOutsideDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DRACBBWidth
		{
			[DebuggerNonUserCode]
			get
			{
				return _DRACBBWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DRACBBWidth = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DRACBBFillet
		{
			[DebuggerNonUserCode]
			get
			{
				return _DRACBBFillet;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DRACBBFillet = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn SABBType
		{
			[DebuggerNonUserCode]
			get
			{
				return _SABBType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_SABBType = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn SABBInsideDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _SABBInsideDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_SABBInsideDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn SABBOutsideDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _SABBOutsideDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_SABBOutsideDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn SABBWidth
		{
			[DebuggerNonUserCode]
			get
			{
				return _SABBWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_SABBWidth = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn SABBFillet
		{
			[DebuggerNonUserCode]
			get
			{
				return _SABBFillet;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_SABBFillet = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ThBBType
		{
			[DebuggerNonUserCode]
			get
			{
				return _ThBBType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ThBBType = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ThBBInsidediameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _ThBBInsidediameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ThBBInsidediameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ThBBOutsideDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _ThBBOutsideDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ThBBOutsideDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ThBBWidth
		{
			[DebuggerNonUserCode]
			get
			{
				return _ThBBWidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ThBBWidth = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ThBBFilletRadius
		{
			[DebuggerNonUserCode]
			get
			{
				return _ThBBFilletRadius;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ThBBFilletRadius = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ThBBShaftRingInsideDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _ThBBShaftRingInsideDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ThBBShaftRingInsideDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn ThBBShaftRingNominal
		{
			[DebuggerNonUserCode]
			get
			{
				return _ThBBShaftRingNominal;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ThBBShaftRingNominal = value;
			}
		}

		internal virtual TextBox TextBoxBevelGearScript
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxBevelGearScript;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxBevelGearScript = value;
			}
		}

		internal virtual ComboBox ComboBoxSpiralBevelDirection
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxSpiralBevelDirection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ComboBoxSpiralBevelDirection = value;
			}
		}

		internal virtual Label LabelDirection
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelDirection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelDirection = value;
			}
		}

		internal virtual TextBox TextBoxHelixAngle
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxHelixAngle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxHelixAngle = value;
			}
		}

		internal virtual Label LabelHelixAngle
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelHelixAngle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelHelixAngle = value;
			}
		}

		internal virtual ComboBox ComboBoxHelicalDirection
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxHelicalDirection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ComboBoxHelicalDirection = value;
			}
		}

		internal virtual Label LabelHelicalDirection
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelHelicalDirection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelHelicalDirection = value;
			}
		}

		internal virtual Label LabelHelicalPressureAngle
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelHelicalPressureAngle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelHelicalPressureAngle = value;
			}
		}

		internal virtual TextBox TextBoxHelicalPressureAngle
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxHelicalPressureAngle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxHelicalPressureAngle = value;
			}
		}

		internal virtual Label LabelBevelPressureAngle
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelBevelPressureAngle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelBevelPressureAngle = value;
			}
		}

		internal virtual TextBox TextBoxBevelPressureAngle
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxBevelPressureAngle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxBevelPressureAngle = value;
			}
		}

		internal virtual Label LableCenterDistanceSpureGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _LableCenterDistanceSpureGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LableCenterDistanceSpureGear = value;
			}
		}

		internal virtual TextBox TextBoxCenterDistanceSpureGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxCenterDistanceSpureGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxCenterDistanceSpureGear = value;
			}
		}

		internal virtual Label LableRatioSpureGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _LableRatioSpureGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LableRatioSpureGear = value;
			}
		}

		internal virtual TextBox TextBoxRatioSpureGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxRatioSpureGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxRatioSpureGear = value;
			}
		}

		internal virtual Label Z2SpureGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _Z2SpureGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Z2SpureGear = value;
			}
		}

		internal virtual TextBox TextBoxZ2SpureGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxZ2SpureGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = TextBoxZ2SpureGear_TextChanged;
				if (_TextBoxZ2SpureGear != null)
				{
					_TextBoxZ2SpureGear.TextChanged -= value2;
				}
				_TextBoxZ2SpureGear = value;
				if (_TextBoxZ2SpureGear != null)
				{
					_TextBoxZ2SpureGear.TextChanged += value2;
				}
			}
		}

		internal virtual RadioButton RadioButtonPairSpureGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButtonPairSpureGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = RadioButtonPairSpureGear_CheckedChanged;
				if (_RadioButtonPairSpureGear != null)
				{
					_RadioButtonPairSpureGear.CheckedChanged -= value2;
				}
				_RadioButtonPairSpureGear = value;
				if (_RadioButtonPairSpureGear != null)
				{
					_RadioButtonPairSpureGear.CheckedChanged += value2;
				}
			}
		}

		internal virtual RadioButton RadioButtonSingleSpureGear
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButtonSingleSpureGear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = RadioButtonSingleSpureGear_CheckedChanged;
				if (_RadioButtonSingleSpureGear != null)
				{
					_RadioButtonSingleSpureGear.CheckedChanged -= value2;
				}
				_RadioButtonSingleSpureGear = value;
				if (_RadioButtonSingleSpureGear != null)
				{
					_RadioButtonSingleSpureGear.CheckedChanged += value2;
				}
			}
		}

		internal virtual PictureBox PictureBoxSpureGearPair
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBoxSpureGearPair;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBoxSpureGearPair = value;
			}
		}

		internal virtual Button ButtonHelicalRefresh
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonHelicalRefresh;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonHelicalRefresh_Click;
				if (_ButtonHelicalRefresh != null)
				{
					_ButtonHelicalRefresh.Click -= value2;
				}
				_ButtonHelicalRefresh = value;
				if (_ButtonHelicalRefresh != null)
				{
					_ButtonHelicalRefresh.Click += value2;
				}
			}
		}

		internal virtual Label LabelHelicalCenterDistance
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelHelicalCenterDistance;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelHelicalCenterDistance = value;
			}
		}

		internal virtual TextBox TextBoxHelicalCenterDistance
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxHelicalCenterDistance;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxHelicalCenterDistance = value;
			}
		}

		internal virtual Label LabelHelicalGearRatio
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelHelicalGearRatio;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelHelicalGearRatio = value;
			}
		}

		internal virtual TextBox TextBoxHelicalGearRatio
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxHelicalGearRatio;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxHelicalGearRatio = value;
			}
		}

		internal virtual Label LabelHelicalGearZ2
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelHelicalGearZ2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelHelicalGearZ2 = value;
			}
		}

		internal virtual TextBox TextBoxHelicalGearZ2
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxHelicalGearZ2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxHelicalGearZ2 = value;
			}
		}

		internal virtual Button ButtonHelicalPairCreation
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonHelicalPairCreation;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonHelicalPairCreation_Click;
				if (_ButtonHelicalPairCreation != null)
				{
					_ButtonHelicalPairCreation.Click -= value2;
				}
				_ButtonHelicalPairCreation = value;
				if (_ButtonHelicalPairCreation != null)
				{
					_ButtonHelicalPairCreation.Click += value2;
				}
			}
		}

		internal virtual RadioButton RadioButtonHelicalGearPair
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButtonHelicalGearPair;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = RadioButtonHelicalGearPair_CheckedChanged;
				if (_RadioButtonHelicalGearPair != null)
				{
					_RadioButtonHelicalGearPair.CheckedChanged -= value2;
				}
				_RadioButtonHelicalGearPair = value;
				if (_RadioButtonHelicalGearPair != null)
				{
					_RadioButtonHelicalGearPair.CheckedChanged += value2;
				}
			}
		}

		internal virtual RadioButton RadioButtonHelicalGearSingle
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButtonHelicalGearSingle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = RadioButtonHelicalGearSingle_CheckedChanged;
				if (_RadioButtonHelicalGearSingle != null)
				{
					_RadioButtonHelicalGearSingle.CheckedChanged -= value2;
				}
				_RadioButtonHelicalGearSingle = value;
				if (_RadioButtonHelicalGearSingle != null)
				{
					_RadioButtonHelicalGearSingle.CheckedChanged += value2;
				}
			}
		}

		internal virtual PictureBox PictureBoxHelicalPair
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBoxHelicalPair;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBoxHelicalPair = value;
			}
		}

		internal virtual Button ButtonInternalGearPairRefresh
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonInternalGearPairRefresh;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonInternalGearPairRefresh_Click;
				if (_ButtonInternalGearPairRefresh != null)
				{
					_ButtonInternalGearPairRefresh.Click -= value2;
				}
				_ButtonInternalGearPairRefresh = value;
				if (_ButtonInternalGearPairRefresh != null)
				{
					_ButtonInternalGearPairRefresh.Click += value2;
				}
			}
		}

		internal virtual Label LabelInternalGearPairCD
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelInternalGearPairCD;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelInternalGearPairCD = value;
			}
		}

		internal virtual TextBox TextBoxInternalGearPairCD
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxInternalGearPairCD;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxInternalGearPairCD = value;
			}
		}

		internal virtual Label LabelInternalGearPairRatio
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelInternalGearPairRatio;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelInternalGearPairRatio = value;
			}
		}

		internal virtual TextBox TextBoxInternalGearPairRatio
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxInternalGearPairRatio;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxInternalGearPairRatio = value;
			}
		}

		internal virtual Label LabelInternalGearPairZ2
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelInternalGearPairZ2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelInternalGearPairZ2 = value;
			}
		}

		internal virtual TextBox TextBoxInternalGearPairZ2
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxInternalGearPairZ2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxInternalGearPairZ2 = value;
			}
		}

		internal virtual RadioButton RadioButtonInternalPair
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButtonInternalPair;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = RadioButton1_CheckedChanged;
				if (_RadioButtonInternalPair != null)
				{
					_RadioButtonInternalPair.CheckedChanged -= value2;
				}
				_RadioButtonInternalPair = value;
				if (_RadioButtonInternalPair != null)
				{
					_RadioButtonInternalPair.CheckedChanged += value2;
				}
			}
		}

		internal virtual RadioButton RadioButtonInternalSingle
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButtonInternalSingle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = RadioButton2_CheckedChanged;
				if (_RadioButtonInternalSingle != null)
				{
					_RadioButtonInternalSingle.CheckedChanged -= value2;
				}
				_RadioButtonInternalSingle = value;
				if (_RadioButtonInternalSingle != null)
				{
					_RadioButtonInternalSingle.CheckedChanged += value2;
				}
			}
		}

		internal virtual Button ButtonInternalGearPair
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonInternalGearPair;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonInternalGearPair_Click;
				if (_ButtonInternalGearPair != null)
				{
					_ButtonInternalGearPair.Click -= value2;
				}
				_ButtonInternalGearPair = value;
				if (_ButtonInternalGearPair != null)
				{
					_ButtonInternalGearPair.Click += value2;
				}
			}
		}

		internal virtual PictureBox PictureBoxInternalGearPair
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBoxInternalGearPair;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBoxInternalGearPair = value;
			}
		}

		internal virtual TextBox TextBoxBevelGearPairScript
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxBevelGearPairScript;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxBevelGearPairScript = value;
			}
		}

		internal virtual Button ButtonBevelGearPair
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonBevelGearPair;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonBevelGearPair_Click;
				if (_ButtonBevelGearPair != null)
				{
					_ButtonBevelGearPair.Click -= value2;
				}
				_ButtonBevelGearPair = value;
				if (_ButtonBevelGearPair != null)
				{
					_ButtonBevelGearPair.Click += value2;
				}
			}
		}

		internal virtual RadioButton RadioButtonBevelGearPair
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButtonBevelGearPair;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = RadioButtonBevelGearPair_CheckedChanged;
				if (_RadioButtonBevelGearPair != null)
				{
					_RadioButtonBevelGearPair.CheckedChanged -= value2;
				}
				_RadioButtonBevelGearPair = value;
				if (_RadioButtonBevelGearPair != null)
				{
					_RadioButtonBevelGearPair.CheckedChanged += value2;
				}
			}
		}

		internal virtual RadioButton RadioButtonBevelGearSingle
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButtonBevelGearSingle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = RadioButtonBevelGearSingle_CheckedChanged;
				if (_RadioButtonBevelGearSingle != null)
				{
					_RadioButtonBevelGearSingle.CheckedChanged -= value2;
				}
				_RadioButtonBevelGearSingle = value;
				if (_RadioButtonBevelGearSingle != null)
				{
					_RadioButtonBevelGearSingle.CheckedChanged += value2;
				}
			}
		}

		internal virtual PictureBox PictureBoxBevelGearPair
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBoxBevelGearPair;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBoxBevelGearPair = value;
			}
		}

		internal virtual Button ButtonSpiralBevelGearPair
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonSpiralBevelGearPair;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonSpiralBevelGearPair_Click;
				if (_ButtonSpiralBevelGearPair != null)
				{
					_ButtonSpiralBevelGearPair.Click -= value2;
				}
				_ButtonSpiralBevelGearPair = value;
				if (_ButtonSpiralBevelGearPair != null)
				{
					_ButtonSpiralBevelGearPair.Click += value2;
				}
			}
		}

		internal virtual RadioButton RadioButton1
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButton1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = RadioButton1_CheckedChanged_1;
				if (_RadioButton1 != null)
				{
					_RadioButton1.CheckedChanged -= value2;
				}
				_RadioButton1 = value;
				if (_RadioButton1 != null)
				{
					_RadioButton1.CheckedChanged += value2;
				}
			}
		}

		internal virtual RadioButton RadioButton2
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButton2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = RadioButton2_CheckedChanged_1;
				if (_RadioButton2 != null)
				{
					_RadioButton2.CheckedChanged -= value2;
				}
				_RadioButton2 = value;
				if (_RadioButton2 != null)
				{
					_RadioButton2.CheckedChanged += value2;
				}
			}
		}

		internal virtual PictureBox PictureBoxSpiralBevelGearPair
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBoxSpiralBevelGearPair;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBoxSpiralBevelGearPair = value;
			}
		}

		internal virtual Label LabelRackZ1
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelRackZ1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelRackZ1 = value;
			}
		}

		internal virtual TextBox TextBoxRackZ1
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxRackZ1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxRackZ1 = value;
			}
		}

		internal virtual Button ButtonRackAndPinion
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonRackAndPinion;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonRackAndPinion_Click;
				if (_ButtonRackAndPinion != null)
				{
					_ButtonRackAndPinion.Click -= value2;
				}
				_ButtonRackAndPinion = value;
				if (_ButtonRackAndPinion != null)
				{
					_ButtonRackAndPinion.Click += value2;
				}
			}
		}

		internal virtual RadioButton RadioButtonRackAndPinion
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButtonRackAndPinion;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = RadioButtonRackAndPinion_CheckedChanged;
				if (_RadioButtonRackAndPinion != null)
				{
					_RadioButtonRackAndPinion.CheckedChanged -= value2;
				}
				_RadioButtonRackAndPinion = value;
				if (_RadioButtonRackAndPinion != null)
				{
					_RadioButtonRackAndPinion.CheckedChanged += value2;
				}
			}
		}

		internal virtual RadioButton RadioButtonRack
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButtonRack;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = RadioButtonRack_CheckedChanged;
				if (_RadioButtonRack != null)
				{
					_RadioButtonRack.CheckedChanged -= value2;
				}
				_RadioButtonRack = value;
				if (_RadioButtonRack != null)
				{
					_RadioButtonRack.CheckedChanged += value2;
				}
			}
		}

		internal virtual PictureBox PictureBoxRackAndPinion
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBoxRackAndPinion;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBoxRackAndPinion = value;
			}
		}

		internal virtual Label LabelSpureGearZ
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelSpureGearZ;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelSpureGearZ = value;
			}
		}

		internal virtual TextBox TextBoxSpureGearZ
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxSpureGearZ;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxSpureGearZ = value;
			}
		}

		internal virtual Label LabelSpureGearThick
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelSpureGearThick;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelSpureGearThick = value;
			}
		}

		internal virtual TextBox TextBoxWheelThick
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxWheelThick;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxWheelThick = value;
			}
		}

		internal virtual Label lableWormNW
		{
			[DebuggerNonUserCode]
			get
			{
				return _lableWormNW;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_lableWormNW = value;
			}
		}

		internal virtual TextBox TextBoxWormNW
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxWormNW;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxWormNW = value;
			}
		}

		internal virtual TabPage TabPageSaveAsAssistant
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageSaveAsAssistant;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageSaveAsAssistant = value;
			}
		}

		internal virtual GroupBox GroupBoxExoprtFiles
		{
			[DebuggerNonUserCode]
			get
			{
				return _GroupBoxExoprtFiles;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_GroupBoxExoprtFiles = value;
			}
		}

		internal virtual CheckBox CheckBoxDWG
		{
			[DebuggerNonUserCode]
			get
			{
				return _CheckBoxDWG;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CheckBoxDWG = value;
			}
		}

		internal virtual CheckBox CheckBoxDXF
		{
			[DebuggerNonUserCode]
			get
			{
				return _CheckBoxDXF;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CheckBoxDXF = value;
			}
		}

		internal virtual CheckBox CheckBoxStp
		{
			[DebuggerNonUserCode]
			get
			{
				return _CheckBoxStp;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CheckBoxStp = value;
			}
		}

		internal virtual CheckBox CheckBoxPdf
		{
			[DebuggerNonUserCode]
			get
			{
				return _CheckBoxPdf;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CheckBoxPdf = value;
			}
		}

		internal virtual Button Button3
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button3_Click;
				if (_Button3 != null)
				{
					_Button3.Click -= value2;
				}
				_Button3 = value;
				if (_Button3 != null)
				{
					_Button3.Click += value2;
				}
			}
		}

		internal virtual TextBox TextBoxSvaeAsType
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxSvaeAsType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxSvaeAsType = value;
			}
		}

		internal virtual Label Label4
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label4 = value;
			}
		}

		internal virtual Button Button2
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button2_Click;
				if (_Button2 != null)
				{
					_Button2.Click -= value2;
				}
				_Button2 = value;
				if (_Button2 != null)
				{
					_Button2.Click += value2;
				}
			}
		}

		internal virtual TextBox TextBoxOpenFolder
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxOpenFolder;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxOpenFolder = value;
			}
		}

		internal virtual Label Label5
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label5 = value;
			}
		}

		internal virtual Button Button1
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button1_Click_3;
				if (_Button1 != null)
				{
					_Button1.Click -= value2;
				}
				_Button1 = value;
				if (_Button1 != null)
				{
					_Button1.Click += value2;
				}
			}
		}

		internal virtual FolderBrowserDialog FolderBrowserDialog1
		{
			[DebuggerNonUserCode]
			get
			{
				return _FolderBrowserDialog1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_FolderBrowserDialog1 = value;
			}
		}

		internal virtual FolderBrowserDialog FolderBrowserDialog2
		{
			[DebuggerNonUserCode]
			get
			{
				return _FolderBrowserDialog2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_FolderBrowserDialog2 = value;
			}
		}

		internal virtual OpenFileDialog OpenFileDialog1
		{
			[DebuggerNonUserCode]
			get
			{
				return _OpenFileDialog1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_OpenFileDialog1 = value;
			}
		}

		internal virtual TabPage TabPageThreadTap
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageThreadTap;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageThreadTap = value;
			}
		}

		internal virtual TabControl TabControl1
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabControl1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabControl1 = value;
			}
		}

		internal virtual TabPage TabPage1
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPage1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPage1 = value;
			}
		}

		internal virtual GroupBox GroupBox2
		{
			[DebuggerNonUserCode]
			get
			{
				return _GroupBox2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_GroupBox2 = value;
			}
		}

		internal virtual TextBox TextBoxAngle
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxAngle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxAngle = value;
			}
		}

		internal virtual Label LabelAngle
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelAngle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelAngle = value;
			}
		}

		internal virtual TextBox TextBoxNutDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxNutDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxNutDiameter = value;
			}
		}

		internal virtual Label LabelNutDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelNutDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelNutDiameter = value;
			}
		}

		internal virtual TextBox TextBoxBoltDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxBoltDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxBoltDiameter = value;
			}
		}

		internal virtual Label Label8
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label8;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label8 = value;
			}
		}

		internal virtual TextBox TextBoxBoltHeight
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxBoltHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxBoltHeight = value;
			}
		}

		internal virtual Label LabelBoltHeight
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelBoltHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelBoltHeight = value;
			}
		}

		internal virtual ComboBox ComboBoxBultNutNoStandard
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxBultNutNoStandard;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ComboBoxBultNutNoStandard = value;
			}
		}

		internal virtual ComboBox ComboBoxBultNutThin
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxBultNutThin;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ComboBoxBultNutThin_SelectedIndexChanged;
				if (_ComboBoxBultNutThin != null)
				{
					_ComboBoxBultNutThin.SelectedIndexChanged -= value2;
				}
				_ComboBoxBultNutThin = value;
				if (_ComboBoxBultNutThin != null)
				{
					_ComboBoxBultNutThin.SelectedIndexChanged += value2;
				}
			}
		}

		internal virtual Label Label10
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label10;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label10 = value;
			}
		}

		internal virtual TextBox TextBoxBoltPitch
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxBoltPitch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxBoltPitch = value;
			}
		}

		internal virtual RadioButton RadioButton3
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButton3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_RadioButton3 = value;
			}
		}

		internal virtual Label LabelBoltPitch
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelBoltPitch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelBoltPitch = value;
			}
		}

		internal virtual RadioButton RadioButton4
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButton4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_RadioButton4 = value;
			}
		}

		internal virtual TextBox TextBoxNutHeight
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxNutHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxNutHeight = value;
			}
		}

		internal virtual ComboBox ComboBoxBultNutThick
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxBultNutThick;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ComboBoxBultNutThick_SelectedIndexChanged;
				if (_ComboBoxBultNutThick != null)
				{
					_ComboBoxBultNutThick.SelectedIndexChanged -= value2;
				}
				_ComboBoxBultNutThick = value;
				if (_ComboBoxBultNutThick != null)
				{
					_ComboBoxBultNutThick.SelectedIndexChanged += value2;
				}
			}
		}

		internal virtual Label LabelNutHeight
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelNutHeight;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelNutHeight = value;
			}
		}

		internal virtual ComboBox ComboBoxBultNutType
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxBultNutType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ComboBox4_SelectedIndexChanged;
				if (_ComboBoxBultNutType != null)
				{
					_ComboBoxBultNutType.SelectedIndexChanged -= value2;
				}
				_ComboBoxBultNutType = value;
				if (_ComboBoxBultNutType != null)
				{
					_ComboBoxBultNutType.SelectedIndexChanged += value2;
				}
			}
		}

		internal virtual Label Label11
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label11;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label11 = value;
			}
		}

		internal virtual Button ButtonBoltNut
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonBoltNut;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonBoltNut_Click;
				if (_ButtonBoltNut != null)
				{
					_ButtonBoltNut.Click -= value2;
				}
				_ButtonBoltNut = value;
				if (_ButtonBoltNut != null)
				{
					_ButtonBoltNut.Click += value2;
				}
			}
		}

		internal virtual TabPage TabPage2
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPage2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPage2 = value;
			}
		}

		internal virtual Button ButtonOk
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonOk;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonOk_Click;
				if (_ButtonOk != null)
				{
					_ButtonOk.Click -= value2;
				}
				_ButtonOk = value;
				if (_ButtonOk != null)
				{
					_ButtonOk.Click += value2;
				}
			}
		}

		internal virtual Button ButtonPreveiw
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonPreveiw;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonPreveiw_Click;
				if (_ButtonPreveiw != null)
				{
					_ButtonPreveiw.Click -= value2;
				}
				_ButtonPreveiw = value;
				if (_ButtonPreveiw != null)
				{
					_ButtonPreveiw.Click += value2;
				}
			}
		}

		internal virtual GroupBox GroupBoxGeometricalDefinition
		{
			[DebuggerNonUserCode]
			get
			{
				return _GroupBoxGeometricalDefinition;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_GroupBoxGeometricalDefinition = value;
			}
		}

		internal virtual RadioButton RadioButtonTap
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButtonTap;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = RadioButtonTap_CheckedChanged;
				if (_RadioButtonTap != null)
				{
					_RadioButtonTap.CheckedChanged -= value2;
				}
				_RadioButtonTap = value;
				if (_RadioButtonTap != null)
				{
					_RadioButtonTap.CheckedChanged += value2;
				}
			}
		}

		internal virtual RadioButton RadioButtonThread
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButtonThread;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = RadioButtonThread_CheckedChanged;
				if (_RadioButtonThread != null)
				{
					_RadioButtonThread.CheckedChanged -= value2;
				}
				_RadioButtonThread = value;
				if (_RadioButtonThread != null)
				{
					_RadioButtonThread.CheckedChanged += value2;
				}
			}
		}

		internal virtual GroupBox GroupBoxNumericalDefinition
		{
			[DebuggerNonUserCode]
			get
			{
				return _GroupBoxNumericalDefinition;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_GroupBoxNumericalDefinition = value;
			}
		}

		internal virtual ComboBox ComboBoxThreadDescriptionThin
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxThreadDescriptionThin;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ComboBoxThreadDescriptionThin_SelectedIndexChanged;
				if (_ComboBoxThreadDescriptionThin != null)
				{
					_ComboBoxThreadDescriptionThin.SelectedIndexChanged -= value2;
				}
				_ComboBoxThreadDescriptionThin = value;
				if (_ComboBoxThreadDescriptionThin != null)
				{
					_ComboBoxThreadDescriptionThin.SelectedIndexChanged += value2;
				}
			}
		}

		internal virtual Label LabelType
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelType = value;
			}
		}

		internal virtual ComboBox ComboBoxNoStandard
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxNoStandard;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ComboBoxNoStandard = value;
			}
		}

		internal virtual TextBox TextBoxPitch
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxPitch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxPitch = value;
			}
		}

		internal virtual RadioButton RadioButtonLeftThreaded
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButtonLeftThreaded;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_RadioButtonLeftThreaded = value;
			}
		}

		internal virtual Label LabelPitch
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelPitch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelPitch = value;
			}
		}

		internal virtual RadioButton RadioButtonRightThreaded
		{
			[DebuggerNonUserCode]
			get
			{
				return _RadioButtonRightThreaded;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_RadioButtonRightThreaded = value;
			}
		}

		internal virtual TextBox TextBoxThreadDepth
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxThreadDepth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxThreadDepth = value;
			}
		}

		internal virtual ComboBox ComboBoxThreadDescriptionThick
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxThreadDescriptionThick;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ComboBoxThreadDescription_SelectedIndexChanged;
				if (_ComboBoxThreadDescriptionThick != null)
				{
					_ComboBoxThreadDescriptionThick.SelectedIndexChanged -= value2;
				}
				_ComboBoxThreadDescriptionThick = value;
				if (_ComboBoxThreadDescriptionThick != null)
				{
					_ComboBoxThreadDescriptionThick.SelectedIndexChanged += value2;
				}
			}
		}

		internal virtual Label LabelthreadDepth
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelthreadDepth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelthreadDepth = value;
			}
		}

		internal virtual ComboBox ComboBoxType
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ComboBoxType_SelectedIndexChanged;
				if (_ComboBoxType != null)
				{
					_ComboBoxType.SelectedIndexChanged -= value2;
				}
				_ComboBoxType = value;
				if (_ComboBoxType != null)
				{
					_ComboBoxType.SelectedIndexChanged += value2;
				}
			}
		}

		internal virtual Label LabelThreadDescription
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelThreadDescription;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelThreadDescription = value;
			}
		}

		internal virtual PictureBox PictureBoxTap
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBoxTap;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBoxTap = value;
			}
		}

		internal virtual PictureBox PictureBoxThread
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBoxThread;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBoxThread = value;
			}
		}

		internal virtual Button ButtonReverse
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonReverse;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonReverse_Click;
				if (_ButtonReverse != null)
				{
					_ButtonReverse.Click -= value2;
				}
				_ButtonReverse = value;
				if (_ButtonReverse != null)
				{
					_ButtonReverse.Click += value2;
				}
			}
		}

		internal virtual TextBox TextBoxRo1
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxRo1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxRo1 = value;
			}
		}

		internal virtual TabControl TabControlChainAndSprocket
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabControlChainAndSprocket;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabControlChainAndSprocket = value;
			}
		}

		internal virtual TabPage TabPageSprocket
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageSprocket;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageSprocket = value;
			}
		}

		internal virtual PictureBox PictureBox19
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox19;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox19 = value;
			}
		}

		internal virtual DataGridView DataGridViewSprocketTypeA
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewSprocketTypeA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewSprocketTypeA = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn NoTeeth
		{
			[DebuggerNonUserCode]
			get
			{
				return _NoTeeth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_NoTeeth = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Pitch
		{
			[DebuggerNonUserCode]
			get
			{
				return _Pitch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Pitch = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn RollerDiameter
		{
			[DebuggerNonUserCode]
			get
			{
				return _RollerDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_RollerDiameter = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Thickness
		{
			[DebuggerNonUserCode]
			get
			{
				return _Thickness;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Thickness = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn PlainBore
		{
			[DebuggerNonUserCode]
			get
			{
				return _PlainBore;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PlainBore = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Insidewidth
		{
			[DebuggerNonUserCode]
			get
			{
				return _Insidewidth;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Insidewidth = value;
			}
		}

		internal virtual Button ButtonSprocketTypeA
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonSprocketTypeA;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonSprocketTypeA_Click;
				if (_ButtonSprocketTypeA != null)
				{
					_ButtonSprocketTypeA.Click -= value2;
				}
				_ButtonSprocketTypeA = value;
				if (_ButtonSprocketTypeA != null)
				{
					_ButtonSprocketTypeA.Click += value2;
				}
			}
		}

		internal virtual TabPage TabPageChainMechanism
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageChainMechanism;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = TabPageChainMechanism_Enter;
				if (_TabPageChainMechanism != null)
				{
					_TabPageChainMechanism.Enter -= value2;
				}
				_TabPageChainMechanism = value;
				if (_TabPageChainMechanism != null)
				{
					_TabPageChainMechanism.Enter += value2;
				}
			}
		}

		internal virtual GroupBox GroupBox3
		{
			[DebuggerNonUserCode]
			get
			{
				return _GroupBox3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_GroupBox3 = value;
			}
		}

		internal virtual Label Label12
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label12;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label12 = value;
			}
		}

		internal virtual TextBox TextBoxSproket2PitchDia
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxSproket2PitchDia;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxSproket2PitchDia = value;
			}
		}

		internal virtual Label LabelSproket2teethNo
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelSproket2teethNo;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelSproket2teethNo = value;
			}
		}

		internal virtual TextBox TextBoxSproket2teethNo
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxSproket2teethNo;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxSproket2teethNo = value;
			}
		}

		internal virtual Button ButtonZ2Selection
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonZ2Selection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonZ2Selection_Click;
				if (_ButtonZ2Selection != null)
				{
					_ButtonZ2Selection.Click -= value2;
				}
				_ButtonZ2Selection = value;
				if (_ButtonZ2Selection != null)
				{
					_ButtonZ2Selection.Click += value2;
				}
			}
		}

		internal virtual GroupBox GroupBox4
		{
			[DebuggerNonUserCode]
			get
			{
				return _GroupBox4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_GroupBox4 = value;
			}
		}

		internal virtual Label LabelSproket1teethNo
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelSproket1teethNo;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelSproket1teethNo = value;
			}
		}

		internal virtual Label Label13
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label13;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label13 = value;
			}
		}

		internal virtual TextBox TextBoxSprocket1teethNo
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxSprocket1teethNo;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxSprocket1teethNo = value;
			}
		}

		internal virtual TextBox TextBoxSproket1PitchDia
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxSproket1PitchDia;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxSproket1PitchDia = value;
			}
		}

		internal virtual Button ButtonZ1Selection
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonZ1Selection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonZ1Selection_Click;
				if (_ButtonZ1Selection != null)
				{
					_ButtonZ1Selection.Click -= value2;
				}
				_ButtonZ1Selection = value;
				if (_ButtonZ1Selection != null)
				{
					_ButtonZ1Selection.Click += value2;
				}
			}
		}

		internal virtual Label LabelCenterDistance
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelCenterDistance;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelCenterDistance = value;
			}
		}

		internal virtual TextBox TextBoxCenterDistance
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxCenterDistance;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxCenterDistance = value;
			}
		}

		internal virtual PictureBox PictureBox7
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox7;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox7 = value;
			}
		}

		internal virtual Label Label14
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label14;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label14 = value;
			}
		}

		internal virtual TextBox TextBoxThick
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxThick;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxThick = value;
			}
		}

		internal virtual Label Label15
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label15;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label15 = value;
			}
		}

		internal virtual TextBox TextBoxBoreDiaZ2
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxBoreDiaZ2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxBoreDiaZ2 = value;
			}
		}

		internal virtual Label Label16
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label16;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label16 = value;
			}
		}

		internal virtual TextBox TextBoxBoreDiaZ1
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxBoreDiaZ1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxBoreDiaZ1 = value;
			}
		}

		internal virtual Label Label17
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label17;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label17 = value;
			}
		}

		internal virtual TextBox TextBoxRollDia
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxRollDia;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxRollDia = value;
			}
		}

		internal virtual Label Label18
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label18;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label18 = value;
			}
		}

		internal virtual Label Label19
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label19;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label19 = value;
			}
		}

		internal virtual TextBox TextBoxSprocketMechanismPitch
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxSprocketMechanismPitch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxSprocketMechanismPitch = value;
			}
		}

		internal virtual TextBox TextBoxCLN
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxCLN;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxCLN = value;
			}
		}

		internal virtual Button ButtonCreateChain
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonCreateChain;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonCreateChain_Click;
				if (_ButtonCreateChain != null)
				{
					_ButtonCreateChain.Click -= value2;
				}
				_ButtonCreateChain = value;
				if (_ButtonCreateChain != null)
				{
					_ButtonCreateChain.Click += value2;
				}
			}
		}

		internal virtual TabPage TabPageFarsiTools
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageFarsiTools;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageFarsiTools = value;
			}
		}

		internal virtual TextBox TextBoxFarsiInDrafting
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxFarsiInDrafting;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxFarsiInDrafting = value;
			}
		}

		internal virtual Button Buttoncreate
		{
			[DebuggerNonUserCode]
			get
			{
				return _Buttoncreate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Buttoncreate_Click;
				if (_Buttoncreate != null)
				{
					_Buttoncreate.Click -= value2;
				}
				_Buttoncreate = value;
				if (_Buttoncreate != null)
				{
					_Buttoncreate.Click += value2;
				}
			}
		}

		internal virtual TextBox TextBoxFarsiTextConvertedtoChar
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxFarsiTextConvertedtoChar;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxFarsiTextConvertedtoChar = value;
			}
		}

		internal virtual TextBox TextBoxconvertpersiancomment
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxconvertpersiancomment;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxconvertpersiancomment = value;
			}
		}

		internal virtual Label LabelFarsiNevisi
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelFarsiNevisi;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelFarsiNevisi = value;
			}
		}

		internal virtual TextBox TextBoxFarsi
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxFarsi;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxFarsi = value;
			}
		}

		internal virtual ComboBox ComboBoxFontFarsi
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxFontFarsi;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ComboBoxFontFarsi_SelectedIndexChanged;
				if (_ComboBoxFontFarsi != null)
				{
					_ComboBoxFontFarsi.Click -= value2;
				}
				_ComboBoxFontFarsi = value;
				if (_ComboBoxFontFarsi != null)
				{
					_ComboBoxFontFarsi.Click += value2;
				}
			}
		}

		internal virtual ComboBox ComboBoxSizeFarsi
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxSizeFarsi;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ComboBoxSizeFarsi = value;
			}
		}

		internal virtual Label Label20
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label20;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label20 = value;
			}
		}

		internal virtual Label Label21
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label21;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label21 = value;
			}
		}

		internal virtual TabPage TabPageSpring
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPageSpring;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPageSpring = value;
			}
		}

		internal virtual TabControl TabControl3
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabControl3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabControl3 = value;
			}
		}

		internal virtual TabPage CompressionSpring
		{
			[DebuggerNonUserCode]
			get
			{
				return _CompressionSpring;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CompressionSpring = value;
			}
		}

		internal virtual PictureBox PictureBox20
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox20;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox20 = value;
			}
		}

		internal virtual DataGridView DataGridViewcompressionspring
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewcompressionspring;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = DataGridViewcompressionspring_CurrentCellChanged;
				if (_DataGridViewcompressionspring != null)
				{
					_DataGridViewcompressionspring.CurrentCellChanged -= value2;
				}
				_DataGridViewcompressionspring = value;
				if (_DataGridViewcompressionspring != null)
				{
					_DataGridViewcompressionspring.CurrentCellChanged += value2;
				}
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn7
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewTextBoxColumn7;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewTextBoxColumn7 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn8
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewTextBoxColumn8;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewTextBoxColumn8 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn9
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewTextBoxColumn9;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewTextBoxColumn9 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn10
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewTextBoxColumn10;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewTextBoxColumn10 = value;
			}
		}

		internal virtual Label Label22
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label22;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label22 = value;
			}
		}

		internal virtual TextBox TextBoxCompspringd
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxCompspringd;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxCompspringd = value;
			}
		}

		internal virtual Label Label23
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label23;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label23 = value;
			}
		}

		internal virtual TextBox TextBoxCompspringL0
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxCompspringL0;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxCompspringL0 = value;
			}
		}

		internal virtual Label Label24
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label24;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label24 = value;
			}
		}

		internal virtual TextBox TextBoxCompspringDd
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxCompspringDd;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxCompspringDd = value;
			}
		}

		internal virtual Label Label25
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label25;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label25 = value;
			}
		}

		internal virtual TextBox TextBoxCompspringDh
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxCompspringDh;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxCompspringDh = value;
			}
		}

		internal virtual Button Button4
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Button4 = value;
			}
		}

		internal virtual TabPage MoldSpring
		{
			[DebuggerNonUserCode]
			get
			{
				return _MoldSpring;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_MoldSpring = value;
			}
		}

		internal virtual Label Label26
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label26;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label26 = value;
			}
		}

		internal virtual DataGridView DataGridViewMoldSpring
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewMoldSpring;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = DataGridViewMoldSpring_CurrentCellChanged;
				if (_DataGridViewMoldSpring != null)
				{
					_DataGridViewMoldSpring.CurrentCellChanged -= value2;
				}
				_DataGridViewMoldSpring = value;
				if (_DataGridViewMoldSpring != null)
				{
					_DataGridViewMoldSpring.CurrentCellChanged += value2;
				}
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn1
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewTextBoxColumn1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewTextBoxColumn1 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn2
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewTextBoxColumn2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewTextBoxColumn2 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn3
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewTextBoxColumn3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewTextBoxColumn3 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn4
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewTextBoxColumn4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewTextBoxColumn4 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn5
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewTextBoxColumn5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewTextBoxColumn5 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn6
		{
			[DebuggerNonUserCode]
			get
			{
				return _DataGridViewTextBoxColumn6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_DataGridViewTextBoxColumn6 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Column5
		{
			[DebuggerNonUserCode]
			get
			{
				return _Column5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Column5 = value;
			}
		}

		internal virtual TextBox TextBoxPartNumber
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxPartNumber;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxPartNumber = value;
			}
		}

		internal virtual Label Label27
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label27;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label27 = value;
			}
		}

		internal virtual TextBox TextBoxh
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxh;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxh = value;
			}
		}

		internal virtual Label Label28
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label28;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label28 = value;
			}
		}

		internal virtual TextBox TextBoxb
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxb;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxb = value;
			}
		}

		internal virtual Label Label29
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label29;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label29 = value;
			}
		}

		internal virtual TextBox TextBoxL0
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxL0;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxL0 = value;
			}
		}

		internal virtual Label Label30
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label30;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label30 = value;
			}
		}

		internal virtual TextBox TextBoxDd
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxDd;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxDd = value;
			}
		}

		internal virtual Label Label31
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label31;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label31 = value;
			}
		}

		internal virtual TextBox TextBoxDh
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxDh;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxDh = value;
			}
		}

		internal virtual PictureBox PictureBox21
		{
			[DebuggerNonUserCode]
			get
			{
				return _PictureBox21;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_PictureBox21 = value;
			}
		}

		internal virtual Button ButtonRS
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonRS;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ButtonRS = value;
			}
		}

		internal virtual Button ButtoncompressionSpring
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtoncompressionSpring;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtoncompressionSpring_Click;
				if (_ButtoncompressionSpring != null)
				{
					_ButtoncompressionSpring.Click -= value2;
				}
				_ButtoncompressionSpring = value;
				if (_ButtoncompressionSpring != null)
				{
					_ButtoncompressionSpring.Click += value2;
				}
			}
		}

		internal virtual Button Buttonmoldspring
		{
			[DebuggerNonUserCode]
			get
			{
				return _Buttonmoldspring;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Buttonmoldspring_Click;
				if (_Buttonmoldspring != null)
				{
					_Buttonmoldspring.Click -= value2;
				}
				_Buttonmoldspring = value;
				if (_Buttonmoldspring != null)
				{
					_Buttonmoldspring.Click += value2;
				}
			}
		}

		internal virtual TabPage TabPage3DSplinebyEquation
		{
			[DebuggerNonUserCode]
			get
			{
				return _TabPage3DSplinebyEquation;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TabPage3DSplinebyEquation = value;
			}
		}

		internal virtual Button Button5
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button5_Click;
				if (_Button5 != null)
				{
					_Button5.Click -= value2;
				}
				_Button5 = value;
				if (_Button5 != null)
				{
					_Button5.Click += value2;
				}
			}
		}

		internal virtual Label LabeltMax
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabeltMax;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabeltMax = value;
			}
		}

		internal virtual TextBox TextBoxtMax
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxtMax;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxtMax = value;
			}
		}

		internal virtual Label LabeltMin
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabeltMin;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabeltMin = value;
			}
		}

		internal virtual TextBox TextBoxtMin
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxtMin;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxtMin = value;
			}
		}

		internal virtual Label Label32
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label32;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label32 = value;
			}
		}

		internal virtual TextBox TextBoxPNu
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxPNu;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxPNu = value;
			}
		}

		internal virtual Label LabelZ
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelZ;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelZ = value;
			}
		}

		internal virtual TextBox TextBoxZ
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxZ;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxZ = value;
			}
		}

		internal virtual Label LabelY
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelY;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelY = value;
			}
		}

		internal virtual TextBox TextBoxY
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxY;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxY = value;
			}
		}

		internal virtual Label LabelX
		{
			[DebuggerNonUserCode]
			get
			{
				return _LabelX;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_LabelX = value;
			}
		}

		internal virtual TextBox TextBoxX
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxX;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxX = value;
			}
		}

		internal virtual TextBox TextBoxInitial
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxInitial;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxInitial = value;
			}
		}

		internal virtual TextBox TextBoxAddPoint
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxAddPoint;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxAddPoint = value;
			}
		}

		internal virtual TextBox TextBoxVB
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxVB;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxVB = value;
			}
		}

		internal virtual CheckBox CheckBoxSTL
		{
			[DebuggerNonUserCode]
			get
			{
				return _CheckBoxSTL;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_CheckBoxSTL = value;
			}
		}

		internal virtual OpenFileDialog OpenFileDialog2
		{
			[DebuggerNonUserCode]
			get
			{
				return _OpenFileDialog2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_OpenFileDialog2 = value;
			}
		}

		internal virtual Label Label34
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label34;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label34 = value;
			}
		}

		internal virtual TextBox TextBoxWheelZ
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxWheelZ;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxWheelZ = value;
			}
		}

		internal virtual Button ButtonFarsiNevis
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonFarsiNevis;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonFarsiNevis_Click_2;
				if (_ButtonFarsiNevis != null)
				{
					_ButtonFarsiNevis.Click -= value2;
				}
				_ButtonFarsiNevis = value;
				if (_ButtonFarsiNevis != null)
				{
					_ButtonFarsiNevis.Click += value2;
				}
			}
		}

		internal virtual Button Button8
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button8;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button8_Click;
				if (_Button8 != null)
				{
					_Button8.Click -= value2;
				}
				_Button8 = value;
				if (_Button8 != null)
				{
					_Button8.Click += value2;
				}
			}
		}

		internal virtual TextBox TextBoxSvaeAsPathDrafting
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxSvaeAsPathDrafting;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxSvaeAsPathDrafting = value;
			}
		}

		internal virtual Label Label36
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label36;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label36 = value;
			}
		}

		internal virtual TextBox TextBoxOpenFolderDrafting
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxOpenFolderDrafting;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxOpenFolderDrafting = value;
			}
		}

		internal virtual Label Label37
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label37;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label37 = value;
			}
		}

		internal virtual Button Button6
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button6_Click_1;
				if (_Button6 != null)
				{
					_Button6.Click -= value2;
				}
				_Button6 = value;
				if (_Button6 != null)
				{
					_Button6.Click += value2;
				}
			}
		}

		internal virtual Button Button7
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button7;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button7_Click;
				if (_Button7 != null)
				{
					_Button7.Click -= value2;
				}
				_Button7 = value;
				if (_Button7 != null)
				{
					_Button7.Click += value2;
				}
			}
		}

		internal virtual Label Label33
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label33;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label33 = value;
			}
		}

		internal virtual ComboBox ComboBoxDraftingPaperOrientation
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxDraftingPaperOrientation;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ComboBoxDraftingPaperOrientation = value;
			}
		}

		internal virtual ComboBox ComboBoxPaperSize
		{
			[DebuggerNonUserCode]
			get
			{
				return _ComboBoxPaperSize;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_ComboBoxPaperSize = value;
			}
		}

		internal virtual Label Label35
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label35;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label35 = value;
			}
		}

		internal virtual Button ButtonSpureGearPairCreation
		{
			[DebuggerNonUserCode]
			get
			{
				return _ButtonSpureGearPairCreation;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = ButtonSpureGearPairCreation_Click;
				if (_ButtonSpureGearPairCreation != null)
				{
					_ButtonSpureGearPairCreation.Click -= value2;
				}
				_ButtonSpureGearPairCreation = value;
				if (_ButtonSpureGearPairCreation != null)
				{
					_ButtonSpureGearPairCreation.Click += value2;
				}
			}
		}

		internal virtual TextBox TextBoxFrameandtitleBlockPatch
		{
			[DebuggerNonUserCode]
			get
			{
				return _TextBoxFrameandtitleBlockPatch;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_TextBoxFrameandtitleBlockPatch = value;
			}
		}

		internal virtual Label Label1
		{
			[DebuggerNonUserCode]
			get
			{
				return _Label1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				_Label1 = value;
			}
		}

		internal virtual Button Button9
		{
			[DebuggerNonUserCode]
			get
			{
				return _Button9;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			[DebuggerNonUserCode]
			set
			{
				EventHandler value2 = Button9_Click;
				if (_Button9 != null)
				{
					_Button9.Click -= value2;
				}
				_Button9 = value;
				if (_Button9 != null)
				{
					_Button9.Click += value2;
				}
			}
		}

		[DebuggerNonUserCode]
		public SPF1()
		{
			base.FormClosing += SPF1_FormClosing;
			base.FormClosed += SPF1_FormClosed;
			base.Load += SPF1_Load;
			__ENCAddToList(this);
			InitializeComponent();
			MeowTheme.Apply(this);
			MeowLayout.ApplySpf1Layout(this);
		}

		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			checked
			{
				lock (__ENCList)
				{
					if (__ENCList.Count == __ENCList.Capacity)
					{
						int num = 0;
						int num2 = __ENCList.Count - 1;
						int num3 = 0;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							WeakReference weakReference = __ENCList[num3];
							if (weakReference.IsAlive)
							{
								if (num3 != num)
								{
									__ENCList[num] = __ENCList[num3];
								}
								num++;
							}
							num3++;
						}
						__ENCList.RemoveRange(num, __ENCList.Count - num);
						__ENCList.Capacity = __ENCList.Count;
					}
					__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
				}
			}
		}

		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		[System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SPCATIAV4.SPF1));
			this.TabControlSPV2 = new System.Windows.Forms.TabControl();
			this.TabPageGear = new System.Windows.Forms.TabPage();
			this.TabControlGear = new System.Windows.Forms.TabControl();
			this.TabSpureGear = new System.Windows.Forms.TabPage();
			this.ButtonSpureGearPairCreation = new System.Windows.Forms.Button();
			this.PictureBoxSpureGearPair = new System.Windows.Forms.PictureBox();
			this.LableCenterDistanceSpureGear = new System.Windows.Forms.Label();
			this.TextBoxCenterDistanceSpureGear = new System.Windows.Forms.TextBox();
			this.LableRatioSpureGear = new System.Windows.Forms.Label();
			this.TextBoxRatioSpureGear = new System.Windows.Forms.TextBox();
			this.Z2SpureGear = new System.Windows.Forms.Label();
			this.TextBoxZ2SpureGear = new System.Windows.Forms.TextBox();
			this.RadioButtonPairSpureGear = new System.Windows.Forms.RadioButton();
			this.RadioButtonSingleSpureGear = new System.Windows.Forms.RadioButton();
			this.PictureBox17 = new System.Windows.Forms.PictureBox();
			this.ButtonSpure = new System.Windows.Forms.Button();
			this.borediaSpure = new System.Windows.Forms.Label();
			this.borediameterSpureTextBox = new System.Windows.Forms.TextBox();
			this.ThickSpure = new System.Windows.Forms.Label();
			this.thickSpureTextBox = new System.Windows.Forms.TextBox();
			this.aSpure = new System.Windows.Forms.Label();
			this.aSpureTextBox = new System.Windows.Forms.TextBox();
			this.ZSpure = new System.Windows.Forms.Label();
			this.ZSpureTextBox = new System.Windows.Forms.TextBox();
			this.LabelmSpure = new System.Windows.Forms.Label();
			this.moduleSpureTextBox = new System.Windows.Forms.TextBox();
			this.TabPageHelicalGear = new System.Windows.Forms.TabPage();
			this.PictureBoxHelicalPair = new System.Windows.Forms.PictureBox();
			this.RadioButtonHelicalGearPair = new System.Windows.Forms.RadioButton();
			this.RadioButtonHelicalGearSingle = new System.Windows.Forms.RadioButton();
			this.ButtonHelicalPairCreation = new System.Windows.Forms.Button();
			this.ButtonHelicalRefresh = new System.Windows.Forms.Button();
			this.LabelHelicalCenterDistance = new System.Windows.Forms.Label();
			this.TextBoxHelicalCenterDistance = new System.Windows.Forms.TextBox();
			this.LabelHelicalGearRatio = new System.Windows.Forms.Label();
			this.TextBoxHelicalGearRatio = new System.Windows.Forms.TextBox();
			this.LabelHelicalGearZ2 = new System.Windows.Forms.Label();
			this.TextBoxHelicalGearZ2 = new System.Windows.Forms.TextBox();
			this.LabelHelicalPressureAngle = new System.Windows.Forms.Label();
			this.TextBoxHelicalPressureAngle = new System.Windows.Forms.TextBox();
			this.ComboBoxHelicalDirection = new System.Windows.Forms.ComboBox();
			this.LabelHelicalDirection = new System.Windows.Forms.Label();
			this.ButtonHelical = new System.Windows.Forms.Button();
			this.LabelHelicalBoreDia = new System.Windows.Forms.Label();
			this.TextBoxHelicalBoreDia = new System.Windows.Forms.TextBox();
			this.LabelHelicalTick = new System.Windows.Forms.Label();
			this.TextBoxHelicalTick = new System.Windows.Forms.TextBox();
			this.psiHelical = new System.Windows.Forms.Label();
			this.psiHelicalTextBox = new System.Windows.Forms.TextBox();
			this.LabelHelicalZ = new System.Windows.Forms.Label();
			this.TextBoxHelicalZ = new System.Windows.Forms.TextBox();
			this.LabelHelicalModule = new System.Windows.Forms.Label();
			this.TextBoxHelicalModule = new System.Windows.Forms.TextBox();
			this.PictureBox2 = new System.Windows.Forms.PictureBox();
			this.TabPageInternalGear = new System.Windows.Forms.TabPage();
			this.PictureBoxInternalGearPair = new System.Windows.Forms.PictureBox();
			this.ButtonInternalGearPair = new System.Windows.Forms.Button();
			this.RadioButtonInternalPair = new System.Windows.Forms.RadioButton();
			this.RadioButtonInternalSingle = new System.Windows.Forms.RadioButton();
			this.ButtonInternalGearPairRefresh = new System.Windows.Forms.Button();
			this.LabelInternalGearPairCD = new System.Windows.Forms.Label();
			this.TextBoxInternalGearPairCD = new System.Windows.Forms.TextBox();
			this.LabelInternalGearPairRatio = new System.Windows.Forms.Label();
			this.TextBoxInternalGearPairRatio = new System.Windows.Forms.TextBox();
			this.LabelInternalGearPairZ2 = new System.Windows.Forms.Label();
			this.TextBoxInternalGearPairZ2 = new System.Windows.Forms.TextBox();
			this.outerInternal = new System.Windows.Forms.Label();
			this.outerInternalTextBox = new System.Windows.Forms.TextBox();
			this.LabelInternalThick = new System.Windows.Forms.Label();
			this.TextBoxInternalThick = new System.Windows.Forms.TextBox();
			this.LabelInternalz = new System.Windows.Forms.Label();
			this.TextBoxInternalZ = new System.Windows.Forms.TextBox();
			this.Labelinternalm = new System.Windows.Forms.Label();
			this.TextBoxInternalm = new System.Windows.Forms.TextBox();
			this.ButtonInternal = new System.Windows.Forms.Button();
			this.PictureBox4 = new System.Windows.Forms.PictureBox();
			this.TabPageBevelGear = new System.Windows.Forms.TabPage();
			this.RadioButtonBevelGearPair = new System.Windows.Forms.RadioButton();
			this.RadioButtonBevelGearSingle = new System.Windows.Forms.RadioButton();
			this.ButtonBevelGearPair = new System.Windows.Forms.Button();
			this.TextBoxBevelGearPairScript = new System.Windows.Forms.TextBox();
			this.LabelBevelPressureAngle = new System.Windows.Forms.Label();
			this.TextBoxBevelPressureAngle = new System.Windows.Forms.TextBox();
			this.TextBoxBevelGearScript = new System.Windows.Forms.TextBox();
			this.LabelBevelBoreDia = new System.Windows.Forms.Label();
			this.TextBoxBevelBoreDia = new System.Windows.Forms.TextBox();
			this.Label9 = new System.Windows.Forms.Label();
			this.dzTextBox = new System.Windows.Forms.TextBox();
			this.id = new System.Windows.Forms.Label();
			this.idTextBox = new System.Windows.Forms.TextBox();
			this.Z2 = new System.Windows.Forms.Label();
			this.Z2BevelTextBox = new System.Windows.Forms.TextBox();
			this.Z1Bevel = new System.Windows.Forms.Label();
			this.Z1BevelTextBox = new System.Windows.Forms.TextBox();
			this.LabelBevelm = new System.Windows.Forms.Label();
			this.TextBoxBevelm = new System.Windows.Forms.TextBox();
			this.ButtonBevel = new System.Windows.Forms.Button();
			this.PictureBoxBevelGearPair = new System.Windows.Forms.PictureBox();
			this.PictureBox3 = new System.Windows.Forms.PictureBox();
			this.TabPageSpiralBevelGear = new System.Windows.Forms.TabPage();
			this.RadioButton1 = new System.Windows.Forms.RadioButton();
			this.RadioButton2 = new System.Windows.Forms.RadioButton();
			this.ButtonSpiralBevelGearPair = new System.Windows.Forms.Button();
			this.TextBoxHelixAngle = new System.Windows.Forms.TextBox();
			this.LabelHelixAngle = new System.Windows.Forms.Label();
			this.ComboBoxSpiralBevelDirection = new System.Windows.Forms.ComboBox();
			this.LabelDirection = new System.Windows.Forms.Label();
			this.LabelLengthOfTteeth = new System.Windows.Forms.Label();
			this.TextBoxSpiralBevelLT = new System.Windows.Forms.TextBox();
			this.LabelPressureAngle = new System.Windows.Forms.Label();
			this.TextBoxSpiralBevelPA = new System.Windows.Forms.TextBox();
			this.ButtonSpiralBevel = new System.Windows.Forms.Button();
			this.LabelBoxSpiralBevelZ2 = new System.Windows.Forms.Label();
			this.TextBoxBoxSpiralBevelZ2 = new System.Windows.Forms.TextBox();
			this.LabelBoxSpiralBevelZ1 = new System.Windows.Forms.Label();
			this.TextBoxBoxSpiralBevelZ1 = new System.Windows.Forms.TextBox();
			this.LabelSpiralBevelm = new System.Windows.Forms.Label();
			this.TextBoxSpiralBevelm = new System.Windows.Forms.TextBox();
			this.PictureBoxSpiralBevelGearPair = new System.Windows.Forms.PictureBox();
			this.PictureBox18 = new System.Windows.Forms.PictureBox();
			this.TabPageRack = new System.Windows.Forms.TabPage();
			this.RadioButtonRackAndPinion = new System.Windows.Forms.RadioButton();
			this.RadioButtonRack = new System.Windows.Forms.RadioButton();
			this.ButtonRackAndPinion = new System.Windows.Forms.Button();
			this.LabelRackZ1 = new System.Windows.Forms.Label();
			this.TextBoxRackZ1 = new System.Windows.Forms.TextBox();
			this.LabelRackThick = new System.Windows.Forms.Label();
			this.TextBoxRackThick = new System.Windows.Forms.TextBox();
			this.LabelRackN = new System.Windows.Forms.Label();
			this.TextBoxRackN = new System.Windows.Forms.TextBox();
			this.LabelRackm = new System.Windows.Forms.Label();
			this.TextBoxRackm = new System.Windows.Forms.TextBox();
			this.ButtonRack = new System.Windows.Forms.Button();
			this.PictureBoxRackAndPinion = new System.Windows.Forms.PictureBox();
			this.PictureBox5 = new System.Windows.Forms.PictureBox();
			this.TabPageWormGear = new System.Windows.Forms.TabPage();
			this.Label34 = new System.Windows.Forms.Label();
			this.TextBoxWheelZ = new System.Windows.Forms.TextBox();
			this.lableWormNW = new System.Windows.Forms.Label();
			this.TextBoxWormNW = new System.Windows.Forms.TextBox();
			this.LabelSpureGearThick = new System.Windows.Forms.Label();
			this.TextBoxWheelThick = new System.Windows.Forms.TextBox();
			this.LabelSpureGearZ = new System.Windows.Forms.Label();
			this.TextBoxSpureGearZ = new System.Windows.Forms.TextBox();
			this.LabelWormD = new System.Windows.Forms.Label();
			this.TextBoxWormD = new System.Windows.Forms.TextBox();
			this.LabelWormN = new System.Windows.Forms.Label();
			this.TextBoxWormN = new System.Windows.Forms.TextBox();
			this.LabelWormm = new System.Windows.Forms.Label();
			this.TextBoxWormm = new System.Windows.Forms.TextBox();
			this.ButtonWorm = new System.Windows.Forms.Button();
			this.PictureBox6 = new System.Windows.Forms.PictureBox();
			this.TabPageBearing = new System.Windows.Forms.TabPage();
			this.TabControlBearing = new System.Windows.Forms.TabControl();
			this.TabPageBallBearing = new System.Windows.Forms.TabPage();
			this.TabControlBallBearing = new System.Windows.Forms.TabControl();
			this.TabPageDGBB = new System.Windows.Forms.TabPage();
			this.PictureBox11 = new System.Windows.Forms.PictureBox();
			this.ButtonDGBB = new System.Windows.Forms.Button();
			this.DataGridViewDeepGrooveBallBearing = new System.Windows.Forms.DataGridView();
			this.Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DGBBInsideDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DGBBOutsideDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Width = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Fillet = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TabPageACBB = new System.Windows.Forms.TabPage();
			this.PictureBox12 = new System.Windows.Forms.PictureBox();
			this.ButtonACBB = new System.Windows.Forms.Button();
			this.DataGridViewACBB = new System.Windows.Forms.DataGridView();
			this.ACBBType = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ACBBInsideDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ACBBOutsideDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ACBBWidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ACBBFillet1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ACBBfillet2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TabPageThBB = new System.Windows.Forms.TabPage();
			this.PictureBox13 = new System.Windows.Forms.PictureBox();
			this.ButtonThBB = new System.Windows.Forms.Button();
			this.DataGridViewThBB = new System.Windows.Forms.DataGridView();
			this.ThBBType = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ThBBInsidediameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ThBBOutsideDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ThBBWidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ThBBFilletRadius = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ThBBShaftRingInsideDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ThBBShaftRingNominal = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TabPageDDTBB = new System.Windows.Forms.TabPage();
			this.PictureBox14 = new System.Windows.Forms.PictureBox();
			this.DataGridViewDDTBB = new System.Windows.Forms.DataGridView();
			this.DDTBBType = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DDTBBShaftRingInsideDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DDTBBRingOutsideDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DDTBBBearingHeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DDTBBShaftRingHeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DDTBBThroughRingNominal = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DDTBBFillet1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DDTBBFillet2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ButtonDDTBB = new System.Windows.Forms.Button();
			this.TabPageDRACBB = new System.Windows.Forms.TabPage();
			this.PictureBox15 = new System.Windows.Forms.PictureBox();
			this.DataGridViewDRACBB = new System.Windows.Forms.DataGridView();
			this.DRACBBType = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DRACBBInsideDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DRACBBOutsideDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DRACBBWidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DRACBBFillet = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ButtonDRACBB = new System.Windows.Forms.Button();
			this.TabPageSABB = new System.Windows.Forms.TabPage();
			this.PictureBox16 = new System.Windows.Forms.PictureBox();
			this.ButtonSABB = new System.Windows.Forms.Button();
			this.DataGridViewSABB = new System.Windows.Forms.DataGridView();
			this.SABBType = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.SABBInsideDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.SABBOutsideDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.SABBWidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.SABBFillet = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TabPageRollerBearing = new System.Windows.Forms.TabPage();
			this.TabControlRollerBearing = new System.Windows.Forms.TabControl();
			this.TabPageCRB = new System.Windows.Forms.TabPage();
			this.PictureBox1 = new System.Windows.Forms.PictureBox();
			this.ButtonCRB = new System.Windows.Forms.Button();
			this.DataGridViewCRB = new System.Windows.Forms.DataGridView();
			this.CRBType = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CRBInsideDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CRBOutsideDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CRBBearingWidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CRBFilletRadius = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CRBDiameterInscribedintocylinader = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CRBInsideDiameterOfRing = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CRBDiameterCircumscribedtoCylinders = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TabPageCRTB = new System.Windows.Forms.TabPage();
			this.PictureBox8 = new System.Windows.Forms.PictureBox();
			this.DataGridViewCRTB = new System.Windows.Forms.DataGridView();
			this.CRTBType = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CRTBShaftDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CRTBInnerdiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CRTBOuterDiameterOne = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CRTBOuterDiameterTow = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CRTBWidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CRTBFillet = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ButtonCRTB = new System.Windows.Forms.Button();
			this.TabPageTRB = new System.Windows.Forms.TabPage();
			this.PictureBox9 = new System.Windows.Forms.PictureBox();
			this.ButtonTRB = new System.Windows.Forms.Button();
			this.DataGridViewTRB = new System.Windows.Forms.DataGridView();
			this.TRBType = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBShaftDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBOuterDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBTotalWidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBBearingWidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBOuterBearingWidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBEdgeDistancea = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBEdgeDistanceb = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBTouchAngle = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBInnerdiameterOuterRing = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBOuterRingBoreDiamter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBShoulderdiameterInnerRing = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBMeanRollerDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBMeanRollerLength = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBRollerDistancFromOuterEdge = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TRBAngle = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TabPageSTRB = new System.Windows.Forms.TabPage();
			this.PictureBox10 = new System.Windows.Forms.PictureBox();
			this.ButtonSTRB = new System.Windows.Forms.Button();
			this.DataGridViewSTRB = new System.Windows.Forms.DataGridView();
			this.STRBType = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.STRBShaftDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.STRBOuterDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.STRBBearingWidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.STRBEdgeDiastancea = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.STRBRollerTypeDegree = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TabPageChain = new System.Windows.Forms.TabPage();
			this.TabControlChainAndSprocket = new System.Windows.Forms.TabControl();
			this.TabPageSprocket = new System.Windows.Forms.TabPage();
			this.PictureBox19 = new System.Windows.Forms.PictureBox();
			this.DataGridViewSprocketTypeA = new System.Windows.Forms.DataGridView();
			this.NoTeeth = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Pitch = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.RollerDiameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Thickness = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.PlainBore = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Insidewidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ButtonSprocketTypeA = new System.Windows.Forms.Button();
			this.TabPageChainMechanism = new System.Windows.Forms.TabPage();
			this.GroupBox3 = new System.Windows.Forms.GroupBox();
			this.Label12 = new System.Windows.Forms.Label();
			this.TextBoxSproket2PitchDia = new System.Windows.Forms.TextBox();
			this.LabelSproket2teethNo = new System.Windows.Forms.Label();
			this.TextBoxSproket2teethNo = new System.Windows.Forms.TextBox();
			this.ButtonZ2Selection = new System.Windows.Forms.Button();
			this.GroupBox4 = new System.Windows.Forms.GroupBox();
			this.LabelSproket1teethNo = new System.Windows.Forms.Label();
			this.Label13 = new System.Windows.Forms.Label();
			this.TextBoxSprocket1teethNo = new System.Windows.Forms.TextBox();
			this.TextBoxSproket1PitchDia = new System.Windows.Forms.TextBox();
			this.ButtonZ1Selection = new System.Windows.Forms.Button();
			this.LabelCenterDistance = new System.Windows.Forms.Label();
			this.TextBoxCenterDistance = new System.Windows.Forms.TextBox();
			this.Label14 = new System.Windows.Forms.Label();
			this.TextBoxThick = new System.Windows.Forms.TextBox();
			this.Label15 = new System.Windows.Forms.Label();
			this.TextBoxBoreDiaZ2 = new System.Windows.Forms.TextBox();
			this.Label16 = new System.Windows.Forms.Label();
			this.TextBoxBoreDiaZ1 = new System.Windows.Forms.TextBox();
			this.Label17 = new System.Windows.Forms.Label();
			this.TextBoxRollDia = new System.Windows.Forms.TextBox();
			this.Label18 = new System.Windows.Forms.Label();
			this.Label19 = new System.Windows.Forms.Label();
			this.TextBoxSprocketMechanismPitch = new System.Windows.Forms.TextBox();
			this.TextBoxCLN = new System.Windows.Forms.TextBox();
			this.ButtonCreateChain = new System.Windows.Forms.Button();
			this.PictureBox7 = new System.Windows.Forms.PictureBox();
			this.TabPageThreadTap = new System.Windows.Forms.TabPage();
			this.TabControl1 = new System.Windows.Forms.TabControl();
			this.TabPage1 = new System.Windows.Forms.TabPage();
			this.GroupBox2 = new System.Windows.Forms.GroupBox();
			this.TextBoxAngle = new System.Windows.Forms.TextBox();
			this.LabelAngle = new System.Windows.Forms.Label();
			this.TextBoxNutDiameter = new System.Windows.Forms.TextBox();
			this.LabelNutDiameter = new System.Windows.Forms.Label();
			this.TextBoxBoltDiameter = new System.Windows.Forms.TextBox();
			this.Label8 = new System.Windows.Forms.Label();
			this.TextBoxBoltHeight = new System.Windows.Forms.TextBox();
			this.LabelBoltHeight = new System.Windows.Forms.Label();
			this.ComboBoxBultNutNoStandard = new System.Windows.Forms.ComboBox();
			this.ComboBoxBultNutThin = new System.Windows.Forms.ComboBox();
			this.Label10 = new System.Windows.Forms.Label();
			this.TextBoxBoltPitch = new System.Windows.Forms.TextBox();
			this.RadioButton3 = new System.Windows.Forms.RadioButton();
			this.LabelBoltPitch = new System.Windows.Forms.Label();
			this.RadioButton4 = new System.Windows.Forms.RadioButton();
			this.TextBoxNutHeight = new System.Windows.Forms.TextBox();
			this.ComboBoxBultNutThick = new System.Windows.Forms.ComboBox();
			this.LabelNutHeight = new System.Windows.Forms.Label();
			this.ComboBoxBultNutType = new System.Windows.Forms.ComboBox();
			this.Label11 = new System.Windows.Forms.Label();
			this.ButtonBoltNut = new System.Windows.Forms.Button();
			this.TabPage2 = new System.Windows.Forms.TabPage();
			this.ButtonOk = new System.Windows.Forms.Button();
			this.ButtonPreveiw = new System.Windows.Forms.Button();
			this.GroupBoxGeometricalDefinition = new System.Windows.Forms.GroupBox();
			this.RadioButtonTap = new System.Windows.Forms.RadioButton();
			this.RadioButtonThread = new System.Windows.Forms.RadioButton();
			this.GroupBoxNumericalDefinition = new System.Windows.Forms.GroupBox();
			this.ComboBoxThreadDescriptionThin = new System.Windows.Forms.ComboBox();
			this.LabelType = new System.Windows.Forms.Label();
			this.ComboBoxNoStandard = new System.Windows.Forms.ComboBox();
			this.TextBoxPitch = new System.Windows.Forms.TextBox();
			this.RadioButtonLeftThreaded = new System.Windows.Forms.RadioButton();
			this.LabelPitch = new System.Windows.Forms.Label();
			this.RadioButtonRightThreaded = new System.Windows.Forms.RadioButton();
			this.TextBoxThreadDepth = new System.Windows.Forms.TextBox();
			this.ComboBoxThreadDescriptionThick = new System.Windows.Forms.ComboBox();
			this.LabelthreadDepth = new System.Windows.Forms.Label();
			this.ComboBoxType = new System.Windows.Forms.ComboBox();
			this.LabelThreadDescription = new System.Windows.Forms.Label();
			this.ButtonReverse = new System.Windows.Forms.Button();
			this.TextBoxRo1 = new System.Windows.Forms.TextBox();
			this.PictureBoxTap = new System.Windows.Forms.PictureBox();
			this.PictureBoxThread = new System.Windows.Forms.PictureBox();
			this.TabPageSpring = new System.Windows.Forms.TabPage();
			this.TabControl3 = new System.Windows.Forms.TabControl();
			this.CompressionSpring = new System.Windows.Forms.TabPage();
			this.ButtoncompressionSpring = new System.Windows.Forms.Button();
			this.PictureBox20 = new System.Windows.Forms.PictureBox();
			this.DataGridViewcompressionspring = new System.Windows.Forms.DataGridView();
			this.DataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Label22 = new System.Windows.Forms.Label();
			this.TextBoxCompspringd = new System.Windows.Forms.TextBox();
			this.Label23 = new System.Windows.Forms.Label();
			this.TextBoxCompspringL0 = new System.Windows.Forms.TextBox();
			this.Label24 = new System.Windows.Forms.Label();
			this.TextBoxCompspringDd = new System.Windows.Forms.TextBox();
			this.Label25 = new System.Windows.Forms.Label();
			this.TextBoxCompspringDh = new System.Windows.Forms.TextBox();
			this.Button4 = new System.Windows.Forms.Button();
			this.MoldSpring = new System.Windows.Forms.TabPage();
			this.Buttonmoldspring = new System.Windows.Forms.Button();
			this.Label26 = new System.Windows.Forms.Label();
			this.DataGridViewMoldSpring = new System.Windows.Forms.DataGridView();
			this.DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TextBoxPartNumber = new System.Windows.Forms.TextBox();
			this.Label27 = new System.Windows.Forms.Label();
			this.TextBoxh = new System.Windows.Forms.TextBox();
			this.Label28 = new System.Windows.Forms.Label();
			this.TextBoxb = new System.Windows.Forms.TextBox();
			this.Label29 = new System.Windows.Forms.Label();
			this.TextBoxL0 = new System.Windows.Forms.TextBox();
			this.Label30 = new System.Windows.Forms.Label();
			this.TextBoxDd = new System.Windows.Forms.TextBox();
			this.Label31 = new System.Windows.Forms.Label();
			this.TextBoxDh = new System.Windows.Forms.TextBox();
			this.ButtonRS = new System.Windows.Forms.Button();
			this.PictureBox21 = new System.Windows.Forms.PictureBox();
			this.TabPageFarsiTools = new System.Windows.Forms.TabPage();
			this.ButtonFarsiNevis = new System.Windows.Forms.Button();
			this.ComboBoxFontFarsi = new System.Windows.Forms.ComboBox();
			this.ComboBoxSizeFarsi = new System.Windows.Forms.ComboBox();
			this.Label20 = new System.Windows.Forms.Label();
			this.Label21 = new System.Windows.Forms.Label();
			this.TextBoxFarsiInDrafting = new System.Windows.Forms.TextBox();
			this.Buttoncreate = new System.Windows.Forms.Button();
			this.TextBoxFarsiTextConvertedtoChar = new System.Windows.Forms.TextBox();
			this.TextBoxconvertpersiancomment = new System.Windows.Forms.TextBox();
			this.LabelFarsiNevisi = new System.Windows.Forms.Label();
			this.TextBoxFarsi = new System.Windows.Forms.TextBox();
			this.TabPageTexttoSketch = new System.Windows.Forms.TabPage();
			this.ComboBoxFont = new System.Windows.Forms.ComboBox();
			this.ComboBoxFontSize = new System.Windows.Forms.ComboBox();
			this.Label3 = new System.Windows.Forms.Label();
			this.LabelFont = new System.Windows.Forms.Label();
			this.textLabel = new System.Windows.Forms.Label();
			this.CreateSketch = new System.Windows.Forms.Button();
			this.TextSketch = new System.Windows.Forms.TextBox();
			this.TabPageAirFoil = new System.Windows.Forms.TabPage();
			this.TextBoxAirfoilLoft = new System.Windows.Forms.TextBox();
			this.TextBoxTranslateAirfoil = new System.Windows.Forms.TextBox();
			this.TextBoxCreateSectionInitial = new System.Windows.Forms.TextBox();
			this.TextBoxCreateCircularFoil = new System.Windows.Forms.TextBox();
			this.TextBoxCreateSections = new System.Windows.Forms.TextBox();
			this.ButtonDeleteSection = new System.Windows.Forms.Button();
			this.ButtonAddSection = new System.Windows.Forms.Button();
			this.ButtonInsertAirfoil = new System.Windows.Forms.Button();
			this.DataGridViewAirFoilData = new System.Windows.Forms.DataGridView();
			this.ColumnAirfoilSectionNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Columndistance = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ColumnChord = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ColumnAirfoilAngle = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ColumnsectionType = new System.Windows.Forms.DataGridViewComboBoxColumn();
			this.ColumnAirFoilType = new System.Windows.Forms.DataGridViewComboBoxColumn();
			this.ButtonAirfoil = new System.Windows.Forms.Button();
			this.TextBox1 = new System.Windows.Forms.TextBox();
			this.DataGridViewAirfoil = new System.Windows.Forms.DataGridView();
			this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TabPage3DSplinebyEquation = new System.Windows.Forms.TabPage();
			this.TextBoxInitial = new System.Windows.Forms.TextBox();
			this.TextBoxAddPoint = new System.Windows.Forms.TextBox();
			this.TextBoxVB = new System.Windows.Forms.TextBox();
			this.Button5 = new System.Windows.Forms.Button();
			this.LabeltMax = new System.Windows.Forms.Label();
			this.TextBoxtMax = new System.Windows.Forms.TextBox();
			this.LabeltMin = new System.Windows.Forms.Label();
			this.TextBoxtMin = new System.Windows.Forms.TextBox();
			this.Label32 = new System.Windows.Forms.Label();
			this.TextBoxPNu = new System.Windows.Forms.TextBox();
			this.LabelZ = new System.Windows.Forms.Label();
			this.TextBoxZ = new System.Windows.Forms.TextBox();
			this.LabelY = new System.Windows.Forms.Label();
			this.TextBoxY = new System.Windows.Forms.TextBox();
			this.LabelX = new System.Windows.Forms.Label();
			this.TextBoxX = new System.Windows.Forms.TextBox();
			this.TextBoxFrameandtitleBlockPatch = new System.Windows.Forms.TextBox();
			this.Label1 = new System.Windows.Forms.Label();
			this.Button9 = new System.Windows.Forms.Button();
			this.Label33 = new System.Windows.Forms.Label();
			this.ComboBoxDraftingPaperOrientation = new System.Windows.Forms.ComboBox();
			this.Button8 = new System.Windows.Forms.Button();
			this.ComboBoxPaperSize = new System.Windows.Forms.ComboBox();
			this.TextBoxSvaeAsPathDrafting = new System.Windows.Forms.TextBox();
			this.Label35 = new System.Windows.Forms.Label();
			this.Label36 = new System.Windows.Forms.Label();
			this.TextBoxOpenFolderDrafting = new System.Windows.Forms.TextBox();
			this.Label37 = new System.Windows.Forms.Label();
			this.Button6 = new System.Windows.Forms.Button();
			this.Button7 = new System.Windows.Forms.Button();
			this.TabPageSaveAsAssistant = new System.Windows.Forms.TabPage();
			this.GroupBoxExoprtFiles = new System.Windows.Forms.GroupBox();
			this.CheckBoxDWG = new System.Windows.Forms.CheckBox();
			this.CheckBoxSTL = new System.Windows.Forms.CheckBox();
			this.CheckBoxStp = new System.Windows.Forms.CheckBox();
			this.CheckBoxDXF = new System.Windows.Forms.CheckBox();
			this.CheckBoxPdf = new System.Windows.Forms.CheckBox();
			this.TextBoxSvaeAsType = new System.Windows.Forms.TextBox();
			this.Label4 = new System.Windows.Forms.Label();
			this.Button2 = new System.Windows.Forms.Button();
			this.TextBoxOpenFolder = new System.Windows.Forms.TextBox();
			this.Label5 = new System.Windows.Forms.Label();
			this.Button3 = new System.Windows.Forms.Button();
			this.Button1 = new System.Windows.Forms.Button();
			this.LinkLabel1 = new System.Windows.Forms.LinkLabel();
			this.LabelMadeby = new System.Windows.Forms.Label();
			this.FolderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
			this.FolderBrowserDialog2 = new System.Windows.Forms.FolderBrowserDialog();
			this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.OpenFileDialog2 = new System.Windows.Forms.OpenFileDialog();
			this.ACBBBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
			this.ThBBBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
			this.DDTBBBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
			this.DRACBBBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
			this.SABBBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
			this.DGBBDin625BindingSource3 = new System.Windows.Forms.BindingSource(this.components);
			this.CylindricalRollerBearingBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.CylindricalRollerThrustBearingBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.TaperedRollerBearingBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.SphericalRollerThrustBearingBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.SprocketTypeABindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.DGBBDin625BindingSource2 = new System.Windows.Forms.BindingSource(this.components);
			this.ACBBBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.ThBBBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.DDTBBBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.DRACBBBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.SABBBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.DGBBDin625BindingSource1 = new System.Windows.Forms.BindingSource(this.components);
			this.DGBBDin625BindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.CBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.TabControlSPV2.SuspendLayout();
			this.TabPageGear.SuspendLayout();
			this.TabControlGear.SuspendLayout();
			this.TabSpureGear.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxSpureGearPair).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBox17).BeginInit();
			this.TabPageHelicalGear.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxHelicalPair).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
			this.TabPageInternalGear.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxInternalGearPair).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBox4).BeginInit();
			this.TabPageBevelGear.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxBevelGearPair).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBox3).BeginInit();
			this.TabPageSpiralBevelGear.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxSpiralBevelGearPair).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBox18).BeginInit();
			this.TabPageRack.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxRackAndPinion).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBox5).BeginInit();
			this.TabPageWormGear.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox6).BeginInit();
			this.TabPageBearing.SuspendLayout();
			this.TabControlBearing.SuspendLayout();
			this.TabPageBallBearing.SuspendLayout();
			this.TabControlBallBearing.SuspendLayout();
			this.TabPageDGBB.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox11).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewDeepGrooveBallBearing).BeginInit();
			this.TabPageACBB.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox12).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewACBB).BeginInit();
			this.TabPageThBB.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox13).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewThBB).BeginInit();
			this.TabPageDDTBB.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox14).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewDDTBB).BeginInit();
			this.TabPageDRACBB.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox15).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewDRACBB).BeginInit();
			this.TabPageSABB.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox16).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewSABB).BeginInit();
			this.TabPageRollerBearing.SuspendLayout();
			this.TabControlRollerBearing.SuspendLayout();
			this.TabPageCRB.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewCRB).BeginInit();
			this.TabPageCRTB.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox8).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewCRTB).BeginInit();
			this.TabPageTRB.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox9).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewTRB).BeginInit();
			this.TabPageSTRB.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox10).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewSTRB).BeginInit();
			this.TabPageChain.SuspendLayout();
			this.TabControlChainAndSprocket.SuspendLayout();
			this.TabPageSprocket.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox19).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewSprocketTypeA).BeginInit();
			this.TabPageChainMechanism.SuspendLayout();
			this.GroupBox3.SuspendLayout();
			this.GroupBox4.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox7).BeginInit();
			this.TabPageThreadTap.SuspendLayout();
			this.TabControl1.SuspendLayout();
			this.TabPage1.SuspendLayout();
			this.GroupBox2.SuspendLayout();
			this.TabPage2.SuspendLayout();
			this.GroupBoxGeometricalDefinition.SuspendLayout();
			this.GroupBoxNumericalDefinition.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxTap).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxThread).BeginInit();
			this.TabPageSpring.SuspendLayout();
			this.TabControl3.SuspendLayout();
			this.CompressionSpring.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox20).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewcompressionspring).BeginInit();
			this.MoldSpring.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewMoldSpring).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBox21).BeginInit();
			this.TabPageFarsiTools.SuspendLayout();
			this.TabPageTexttoSketch.SuspendLayout();
			this.TabPageAirFoil.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewAirFoilData).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewAirfoil).BeginInit();
			this.TabPage3DSplinebyEquation.SuspendLayout();
			this.TabPageSaveAsAssistant.SuspendLayout();
			this.GroupBoxExoprtFiles.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.ACBBBindingSource1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.ThBBBindingSource1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DDTBBBindingSource1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DRACBBBindingSource1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.SABBBindingSource1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DGBBDin625BindingSource3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.CylindricalRollerBearingBindingSource).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.CylindricalRollerThrustBearingBindingSource).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.TaperedRollerBearingBindingSource).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.SphericalRollerThrustBearingBindingSource).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.SprocketTypeABindingSource).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DGBBDin625BindingSource2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.ACBBBindingSource).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.ThBBBindingSource).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DDTBBBindingSource).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DRACBBBindingSource).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.SABBBindingSource).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DGBBDin625BindingSource1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.DGBBDin625BindingSource).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.CBindingSource).BeginInit();
			this.SuspendLayout();
			this.TabControlSPV2.Controls.Add(this.TabPageGear);
			this.TabControlSPV2.Controls.Add(this.TabPageBearing);
			this.TabControlSPV2.Controls.Add(this.TabPageChain);
			this.TabControlSPV2.Controls.Add(this.TabPageThreadTap);
			this.TabControlSPV2.Controls.Add(this.TabPageSpring);
			this.TabControlSPV2.Controls.Add(this.TabPageTexttoSketch);
			System.Windows.Forms.TabControl tabControlSPV = this.TabControlSPV2;
			System.Drawing.Point location = new System.Drawing.Point(12, 42);
			tabControlSPV.Location = location;
			this.TabControlSPV2.Name = "TabControlSPV2";
			this.TabControlSPV2.SelectedIndex = 0;
			System.Windows.Forms.TabControl tabControlSPV2 = this.TabControlSPV2;
			System.Drawing.Size size = new System.Drawing.Size(892, 268);
			tabControlSPV2.Size = size;
			this.TabControlSPV2.TabIndex = 6;
			this.TabPageGear.Controls.Add(this.TabControlGear);
			System.Windows.Forms.TabPage tabPageGear = this.TabPageGear;
			location = new System.Drawing.Point(4, 22);
			tabPageGear.Location = location;
			this.TabPageGear.Name = "TabPageGear";
			System.Windows.Forms.TabPage tabPageGear2 = this.TabPageGear;
			System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
			tabPageGear2.Padding = padding;
			System.Windows.Forms.TabPage tabPageGear3 = this.TabPageGear;
			size = new System.Drawing.Size(884, 242);
			tabPageGear3.Size = size;
			this.TabPageGear.TabIndex = 0;
			this.TabPageGear.Text = "Gear";
			this.TabPageGear.UseVisualStyleBackColor = true;
			this.TabControlGear.Alignment = System.Windows.Forms.TabAlignment.Left;
			this.TabControlGear.Controls.Add(this.TabSpureGear);
			this.TabControlGear.Controls.Add(this.TabPageHelicalGear);
			this.TabControlGear.Controls.Add(this.TabPageInternalGear);
			this.TabControlGear.Controls.Add(this.TabPageBevelGear);
			this.TabControlGear.Controls.Add(this.TabPageSpiralBevelGear);
			this.TabControlGear.Controls.Add(this.TabPageRack);
			this.TabControlGear.Controls.Add(this.TabPageWormGear);
			this.TabControlGear.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
			System.Windows.Forms.TabControl tabControlGear = this.TabControlGear;
			size = new System.Drawing.Size(30, 130);
			tabControlGear.ItemSize = size;
			System.Windows.Forms.TabControl tabControlGear2 = this.TabControlGear;
			location = new System.Drawing.Point(6, 6);
			tabControlGear2.Location = location;
			this.TabControlGear.Multiline = true;
			this.TabControlGear.Name = "TabControlGear";
			this.TabControlGear.SelectedIndex = 0;
			System.Windows.Forms.TabControl tabControlGear3 = this.TabControlGear;
			size = new System.Drawing.Size(866, 233);
			tabControlGear3.Size = size;
			this.TabControlGear.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
			this.TabControlGear.TabIndex = 7;
			this.TabSpureGear.Controls.Add(this.ButtonSpureGearPairCreation);
			this.TabSpureGear.Controls.Add(this.PictureBoxSpureGearPair);
			this.TabSpureGear.Controls.Add(this.LableCenterDistanceSpureGear);
			this.TabSpureGear.Controls.Add(this.TextBoxCenterDistanceSpureGear);
			this.TabSpureGear.Controls.Add(this.LableRatioSpureGear);
			this.TabSpureGear.Controls.Add(this.TextBoxRatioSpureGear);
			this.TabSpureGear.Controls.Add(this.Z2SpureGear);
			this.TabSpureGear.Controls.Add(this.TextBoxZ2SpureGear);
			this.TabSpureGear.Controls.Add(this.RadioButtonPairSpureGear);
			this.TabSpureGear.Controls.Add(this.RadioButtonSingleSpureGear);
			this.TabSpureGear.Controls.Add(this.PictureBox17);
			this.TabSpureGear.Controls.Add(this.ButtonSpure);
			this.TabSpureGear.Controls.Add(this.borediaSpure);
			this.TabSpureGear.Controls.Add(this.borediameterSpureTextBox);
			this.TabSpureGear.Controls.Add(this.ThickSpure);
			this.TabSpureGear.Controls.Add(this.thickSpureTextBox);
			this.TabSpureGear.Controls.Add(this.aSpure);
			this.TabSpureGear.Controls.Add(this.aSpureTextBox);
			this.TabSpureGear.Controls.Add(this.ZSpure);
			this.TabSpureGear.Controls.Add(this.ZSpureTextBox);
			this.TabSpureGear.Controls.Add(this.LabelmSpure);
			this.TabSpureGear.Controls.Add(this.moduleSpureTextBox);
			System.Windows.Forms.TabPage tabSpureGear = this.TabSpureGear;
			location = new System.Drawing.Point(104, 4);
			tabSpureGear.Location = location;
			this.TabSpureGear.Name = "TabSpureGear";
			System.Windows.Forms.TabPage tabSpureGear2 = this.TabSpureGear;
			padding = new System.Windows.Forms.Padding(3);
			tabSpureGear2.Padding = padding;
			System.Windows.Forms.TabPage tabSpureGear3 = this.TabSpureGear;
			size = new System.Drawing.Size(716, 225);
			tabSpureGear3.Size = size;
			this.TabSpureGear.TabIndex = 0;
			this.TabSpureGear.Text = "Spur Gear";
			this.TabSpureGear.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button buttonSpureGearPairCreation = this.ButtonSpureGearPairCreation;
			location = new System.Drawing.Point(583, 191);
			buttonSpureGearPairCreation.Location = location;
			this.ButtonSpureGearPairCreation.Name = "ButtonSpureGearPairCreation";
			System.Windows.Forms.Button buttonSpureGearPairCreation2 = this.ButtonSpureGearPairCreation;
			size = new System.Drawing.Size(75, 23);
			buttonSpureGearPairCreation2.Size = size;
			this.ButtonSpureGearPairCreation.TabIndex = 47;
			this.ButtonSpureGearPairCreation.Text = "Ok";
			this.ButtonSpureGearPairCreation.UseVisualStyleBackColor = true;
			this.ButtonSpureGearPairCreation.Visible = false;
			this.PictureBoxSpureGearPair.Image = (System.Drawing.Image)resources.GetObject("PictureBoxSpureGearPair.Image");
			System.Windows.Forms.PictureBox pictureBoxSpureGearPair = this.PictureBoxSpureGearPair;
			location = new System.Drawing.Point(527, 15);
			pictureBoxSpureGearPair.Location = location;
			this.PictureBoxSpureGearPair.Name = "PictureBoxSpureGearPair";
			System.Windows.Forms.PictureBox pictureBoxSpureGearPair2 = this.PictureBoxSpureGearPair;
			size = new System.Drawing.Size(183, 170);
			pictureBoxSpureGearPair2.Size = size;
			this.PictureBoxSpureGearPair.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBoxSpureGearPair.TabIndex = 46;
			this.PictureBoxSpureGearPair.TabStop = false;
			this.PictureBoxSpureGearPair.Visible = false;
			this.LableCenterDistanceSpureGear.AutoSize = true;
			System.Windows.Forms.Label lableCenterDistanceSpureGear = this.LableCenterDistanceSpureGear;
			location = new System.Drawing.Point(70, 172);
			lableCenterDistanceSpureGear.Location = location;
			this.LableCenterDistanceSpureGear.Name = "LableCenterDistanceSpureGear";
			System.Windows.Forms.Label lableCenterDistanceSpureGear2 = this.LableCenterDistanceSpureGear;
			size = new System.Drawing.Size(83, 13);
			lableCenterDistanceSpureGear2.Size = size;
			this.LableCenterDistanceSpureGear.TabIndex = 44;
			this.LableCenterDistanceSpureGear.Text = "Center Distance";
			this.LableCenterDistanceSpureGear.Visible = false;
			this.TextBoxCenterDistanceSpureGear.Enabled = false;
			System.Windows.Forms.TextBox textBoxCenterDistanceSpureGear = this.TextBoxCenterDistanceSpureGear;
			location = new System.Drawing.Point(212, 169);
			textBoxCenterDistanceSpureGear.Location = location;
			this.TextBoxCenterDistanceSpureGear.Name = "TextBoxCenterDistanceSpureGear";
			System.Windows.Forms.TextBox textBoxCenterDistanceSpureGear2 = this.TextBoxCenterDistanceSpureGear;
			size = new System.Drawing.Size(100, 20);
			textBoxCenterDistanceSpureGear2.Size = size;
			this.TextBoxCenterDistanceSpureGear.TabIndex = 43;
			this.TextBoxCenterDistanceSpureGear.Visible = false;
			this.LableRatioSpureGear.AutoSize = true;
			System.Windows.Forms.Label lableRatioSpureGear = this.LableRatioSpureGear;
			location = new System.Drawing.Point(70, 144);
			lableRatioSpureGear.Location = location;
			this.LableRatioSpureGear.Name = "LableRatioSpureGear";
			System.Windows.Forms.Label lableRatioSpureGear2 = this.LableRatioSpureGear;
			size = new System.Drawing.Size(32, 13);
			lableRatioSpureGear2.Size = size;
			this.LableRatioSpureGear.TabIndex = 42;
			this.LableRatioSpureGear.Text = "Ratio";
			this.LableRatioSpureGear.Visible = false;
			this.TextBoxRatioSpureGear.Enabled = false;
			System.Windows.Forms.TextBox textBoxRatioSpureGear = this.TextBoxRatioSpureGear;
			location = new System.Drawing.Point(212, 141);
			textBoxRatioSpureGear.Location = location;
			this.TextBoxRatioSpureGear.Name = "TextBoxRatioSpureGear";
			System.Windows.Forms.TextBox textBoxRatioSpureGear2 = this.TextBoxRatioSpureGear;
			size = new System.Drawing.Size(100, 20);
			textBoxRatioSpureGear2.Size = size;
			this.TextBoxRatioSpureGear.TabIndex = 41;
			this.TextBoxRatioSpureGear.Visible = false;
			this.Z2SpureGear.AutoSize = true;
			System.Windows.Forms.Label z2SpureGear = this.Z2SpureGear;
			location = new System.Drawing.Point(17, 109);
			z2SpureGear.Location = location;
			this.Z2SpureGear.Name = "Z2SpureGear";
			System.Windows.Forms.Label z2SpureGear2 = this.Z2SpureGear;
			size = new System.Drawing.Size(136, 13);
			z2SpureGear2.Size = size;
			this.Z2SpureGear.TabIndex = 40;
			this.Z2SpureGear.Text = "Z2(Number of teeth Driven)";
			this.Z2SpureGear.Visible = false;
			System.Windows.Forms.TextBox textBoxZ2SpureGear = this.TextBoxZ2SpureGear;
			location = new System.Drawing.Point(159, 102);
			textBoxZ2SpureGear.Location = location;
			this.TextBoxZ2SpureGear.Name = "TextBoxZ2SpureGear";
			System.Windows.Forms.TextBox textBoxZ2SpureGear2 = this.TextBoxZ2SpureGear;
			size = new System.Drawing.Size(100, 20);
			textBoxZ2SpureGear2.Size = size;
			this.TextBoxZ2SpureGear.TabIndex = 39;
			this.TextBoxZ2SpureGear.Text = "20";
			this.TextBoxZ2SpureGear.Visible = false;
			this.RadioButtonPairSpureGear.AutoSize = true;
			System.Windows.Forms.RadioButton radioButtonPairSpureGear = this.RadioButtonPairSpureGear;
			location = new System.Drawing.Point(316, 6);
			radioButtonPairSpureGear.Location = location;
			this.RadioButtonPairSpureGear.Name = "RadioButtonPairSpureGear";
			System.Windows.Forms.RadioButton radioButtonPairSpureGear2 = this.RadioButtonPairSpureGear;
			size = new System.Drawing.Size(43, 17);
			radioButtonPairSpureGear2.Size = size;
			this.RadioButtonPairSpureGear.TabIndex = 38;
			this.RadioButtonPairSpureGear.Text = "Pair";
			this.RadioButtonPairSpureGear.UseVisualStyleBackColor = true;
			this.RadioButtonSingleSpureGear.AutoSize = true;
			this.RadioButtonSingleSpureGear.Checked = true;
			System.Windows.Forms.RadioButton radioButtonSingleSpureGear = this.RadioButtonSingleSpureGear;
			location = new System.Drawing.Point(139, 6);
			radioButtonSingleSpureGear.Location = location;
			this.RadioButtonSingleSpureGear.Name = "RadioButtonSingleSpureGear";
			System.Windows.Forms.RadioButton radioButtonSingleSpureGear2 = this.RadioButtonSingleSpureGear;
			size = new System.Drawing.Size(54, 17);
			radioButtonSingleSpureGear2.Size = size;
			this.RadioButtonSingleSpureGear.TabIndex = 37;
			this.RadioButtonSingleSpureGear.TabStop = true;
			this.RadioButtonSingleSpureGear.Text = "Single";
			this.RadioButtonSingleSpureGear.UseVisualStyleBackColor = true;
			this.PictureBox17.Image = (System.Drawing.Image)resources.GetObject("PictureBox17.Image");
			System.Windows.Forms.PictureBox pictureBox = this.PictureBox17;
			location = new System.Drawing.Point(527, 15);
			pictureBox.Location = location;
			this.PictureBox17.Name = "PictureBox17";
			System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox17;
			size = new System.Drawing.Size(183, 170);
			pictureBox2.Size = size;
			this.PictureBox17.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox17.TabIndex = 35;
			this.PictureBox17.TabStop = false;
			System.Windows.Forms.Button buttonSpure = this.ButtonSpure;
			location = new System.Drawing.Point(583, 191);
			buttonSpure.Location = location;
			this.ButtonSpure.Name = "ButtonSpure";
			System.Windows.Forms.Button buttonSpure2 = this.ButtonSpure;
			size = new System.Drawing.Size(75, 23);
			buttonSpure2.Size = size;
			this.ButtonSpure.TabIndex = 34;
			this.ButtonSpure.Text = "Ok";
			this.ButtonSpure.UseVisualStyleBackColor = true;
			this.borediaSpure.AutoSize = true;
			System.Windows.Forms.Label label = this.borediaSpure;
			location = new System.Drawing.Point(277, 109);
			label.Location = location;
			this.borediaSpure.Name = "borediaSpure";
			System.Windows.Forms.Label label2 = this.borediaSpure;
			size = new System.Drawing.Size(74, 13);
			label2.Size = size;
			this.borediaSpure.TabIndex = 33;
			this.borediaSpure.Text = "Bore Diameter";
			System.Windows.Forms.TextBox textBox = this.borediameterSpureTextBox;
			location = new System.Drawing.Point(378, 102);
			textBox.Location = location;
			this.borediameterSpureTextBox.Name = "borediameterSpureTextBox";
			System.Windows.Forms.TextBox textBox2 = this.borediameterSpureTextBox;
			size = new System.Drawing.Size(100, 20);
			textBox2.Size = size;
			this.borediameterSpureTextBox.TabIndex = 32;
			this.borediameterSpureTextBox.Text = "10";
			this.ThickSpure.AutoSize = true;
			System.Windows.Forms.Label thickSpure = this.ThickSpure;
			location = new System.Drawing.Point(277, 66);
			thickSpure.Location = location;
			this.ThickSpure.Name = "ThickSpure";
			System.Windows.Forms.Label thickSpure2 = this.ThickSpure;
			size = new System.Drawing.Size(89, 13);
			thickSpure2.Size = size;
			this.ThickSpure.TabIndex = 31;
			this.ThickSpure.Text = "Thick(Thickness)";
			System.Windows.Forms.TextBox textBox3 = this.thickSpureTextBox;
			location = new System.Drawing.Point(378, 59);
			textBox3.Location = location;
			this.thickSpureTextBox.Name = "thickSpureTextBox";
			System.Windows.Forms.TextBox textBox4 = this.thickSpureTextBox;
			size = new System.Drawing.Size(100, 20);
			textBox4.Size = size;
			this.thickSpureTextBox.TabIndex = 30;
			this.thickSpureTextBox.Text = "15";
			this.aSpure.AutoSize = true;
			System.Windows.Forms.Label label3 = this.aSpure;
			location = new System.Drawing.Point(277, 87);
			label3.Location = location;
			this.aSpure.Name = "aSpure";
			System.Windows.Forms.Label label4 = this.aSpure;
			size = new System.Drawing.Size(89, 13);
			label4.Size = size;
			this.aSpure.TabIndex = 29;
			this.aSpure.Text = "a(Pressure angle)";
			System.Windows.Forms.TextBox textBox5 = this.aSpureTextBox;
			location = new System.Drawing.Point(378, 80);
			textBox5.Location = location;
			this.aSpureTextBox.Name = "aSpureTextBox";
			System.Windows.Forms.TextBox textBox6 = this.aSpureTextBox;
			size = new System.Drawing.Size(100, 20);
			textBox6.Size = size;
			this.aSpureTextBox.TabIndex = 28;
			this.aSpureTextBox.Text = "20";
			this.ZSpure.AutoSize = true;
			System.Windows.Forms.Label zSpure = this.ZSpure;
			location = new System.Drawing.Point(18, 87);
			zSpure.Location = location;
			this.ZSpure.Name = "ZSpure";
			System.Windows.Forms.Label zSpure2 = this.ZSpure;
			size = new System.Drawing.Size(96, 13);
			zSpure2.Size = size;
			this.ZSpure.TabIndex = 27;
			this.ZSpure.Text = "Z(Number of teeth)";
			System.Windows.Forms.TextBox zSpureTextBox = this.ZSpureTextBox;
			location = new System.Drawing.Point(159, 80);
			zSpureTextBox.Location = location;
			this.ZSpureTextBox.Name = "ZSpureTextBox";
			System.Windows.Forms.TextBox zSpureTextBox2 = this.ZSpureTextBox;
			size = new System.Drawing.Size(100, 20);
			zSpureTextBox2.Size = size;
			this.ZSpureTextBox.TabIndex = 26;
			this.ZSpureTextBox.Text = "13";
			this.LabelmSpure.AutoSize = true;
			System.Windows.Forms.Label labelmSpure = this.LabelmSpure;
			location = new System.Drawing.Point(18, 66);
			labelmSpure.Location = location;
			this.LabelmSpure.Name = "LabelmSpure";
			System.Windows.Forms.Label labelmSpure2 = this.LabelmSpure;
			size = new System.Drawing.Size(56, 13);
			labelmSpure2.Size = size;
			this.LabelmSpure.TabIndex = 25;
			this.LabelmSpure.Text = "m(Module)";
			System.Windows.Forms.TextBox textBox7 = this.moduleSpureTextBox;
			location = new System.Drawing.Point(159, 59);
			textBox7.Location = location;
			this.moduleSpureTextBox.Name = "moduleSpureTextBox";
			System.Windows.Forms.TextBox textBox8 = this.moduleSpureTextBox;
			size = new System.Drawing.Size(100, 20);
			textBox8.Size = size;
			this.moduleSpureTextBox.TabIndex = 24;
			this.moduleSpureTextBox.Text = "2";
			this.TabPageHelicalGear.Controls.Add(this.PictureBoxHelicalPair);
			this.TabPageHelicalGear.Controls.Add(this.RadioButtonHelicalGearPair);
			this.TabPageHelicalGear.Controls.Add(this.RadioButtonHelicalGearSingle);
			this.TabPageHelicalGear.Controls.Add(this.ButtonHelicalPairCreation);
			this.TabPageHelicalGear.Controls.Add(this.ButtonHelicalRefresh);
			this.TabPageHelicalGear.Controls.Add(this.LabelHelicalCenterDistance);
			this.TabPageHelicalGear.Controls.Add(this.TextBoxHelicalCenterDistance);
			this.TabPageHelicalGear.Controls.Add(this.LabelHelicalGearRatio);
			this.TabPageHelicalGear.Controls.Add(this.TextBoxHelicalGearRatio);
			this.TabPageHelicalGear.Controls.Add(this.LabelHelicalGearZ2);
			this.TabPageHelicalGear.Controls.Add(this.TextBoxHelicalGearZ2);
			this.TabPageHelicalGear.Controls.Add(this.LabelHelicalPressureAngle);
			this.TabPageHelicalGear.Controls.Add(this.TextBoxHelicalPressureAngle);
			this.TabPageHelicalGear.Controls.Add(this.ComboBoxHelicalDirection);
			this.TabPageHelicalGear.Controls.Add(this.LabelHelicalDirection);
			this.TabPageHelicalGear.Controls.Add(this.ButtonHelical);
			this.TabPageHelicalGear.Controls.Add(this.LabelHelicalBoreDia);
			this.TabPageHelicalGear.Controls.Add(this.TextBoxHelicalBoreDia);
			this.TabPageHelicalGear.Controls.Add(this.LabelHelicalTick);
			this.TabPageHelicalGear.Controls.Add(this.TextBoxHelicalTick);
			this.TabPageHelicalGear.Controls.Add(this.psiHelical);
			this.TabPageHelicalGear.Controls.Add(this.psiHelicalTextBox);
			this.TabPageHelicalGear.Controls.Add(this.LabelHelicalZ);
			this.TabPageHelicalGear.Controls.Add(this.TextBoxHelicalZ);
			this.TabPageHelicalGear.Controls.Add(this.LabelHelicalModule);
			this.TabPageHelicalGear.Controls.Add(this.TextBoxHelicalModule);
			this.TabPageHelicalGear.Controls.Add(this.PictureBox2);
			System.Windows.Forms.TabPage tabPageHelicalGear = this.TabPageHelicalGear;
			location = new System.Drawing.Point(104, 4);
			tabPageHelicalGear.Location = location;
			this.TabPageHelicalGear.Name = "TabPageHelicalGear";
			System.Windows.Forms.TabPage tabPageHelicalGear2 = this.TabPageHelicalGear;
			padding = new System.Windows.Forms.Padding(3);
			tabPageHelicalGear2.Padding = padding;
			System.Windows.Forms.TabPage tabPageHelicalGear3 = this.TabPageHelicalGear;
			size = new System.Drawing.Size(716, 225);
			tabPageHelicalGear3.Size = size;
			this.TabPageHelicalGear.TabIndex = 1;
			this.TabPageHelicalGear.Text = "Helical Gear";
			this.TabPageHelicalGear.UseVisualStyleBackColor = true;
			this.PictureBoxHelicalPair.Image = (System.Drawing.Image)resources.GetObject("PictureBoxHelicalPair.Image");
			System.Windows.Forms.PictureBox pictureBoxHelicalPair = this.PictureBoxHelicalPair;
			location = new System.Drawing.Point(527, 15);
			pictureBoxHelicalPair.Location = location;
			this.PictureBoxHelicalPair.Name = "PictureBoxHelicalPair";
			System.Windows.Forms.PictureBox pictureBoxHelicalPair2 = this.PictureBoxHelicalPair;
			size = new System.Drawing.Size(142, 140);
			pictureBoxHelicalPair2.Size = size;
			this.PictureBoxHelicalPair.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBoxHelicalPair.TabIndex = 76;
			this.PictureBoxHelicalPair.TabStop = false;
			this.PictureBoxHelicalPair.Visible = false;
			this.RadioButtonHelicalGearPair.AutoSize = true;
			System.Windows.Forms.RadioButton radioButtonHelicalGearPair = this.RadioButtonHelicalGearPair;
			location = new System.Drawing.Point(331, 4);
			radioButtonHelicalGearPair.Location = location;
			this.RadioButtonHelicalGearPair.Name = "RadioButtonHelicalGearPair";
			System.Windows.Forms.RadioButton radioButtonHelicalGearPair2 = this.RadioButtonHelicalGearPair;
			size = new System.Drawing.Size(43, 17);
			radioButtonHelicalGearPair2.Size = size;
			this.RadioButtonHelicalGearPair.TabIndex = 74;
			this.RadioButtonHelicalGearPair.Text = "Pair";
			this.RadioButtonHelicalGearPair.UseVisualStyleBackColor = true;
			this.RadioButtonHelicalGearSingle.AutoSize = true;
			this.RadioButtonHelicalGearSingle.Checked = true;
			System.Windows.Forms.RadioButton radioButtonHelicalGearSingle = this.RadioButtonHelicalGearSingle;
			location = new System.Drawing.Point(154, 4);
			radioButtonHelicalGearSingle.Location = location;
			this.RadioButtonHelicalGearSingle.Name = "RadioButtonHelicalGearSingle";
			System.Windows.Forms.RadioButton radioButtonHelicalGearSingle2 = this.RadioButtonHelicalGearSingle;
			size = new System.Drawing.Size(54, 17);
			radioButtonHelicalGearSingle2.Size = size;
			this.RadioButtonHelicalGearSingle.TabIndex = 73;
			this.RadioButtonHelicalGearSingle.TabStop = true;
			this.RadioButtonHelicalGearSingle.Text = "Single";
			this.RadioButtonHelicalGearSingle.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button buttonHelicalPairCreation = this.ButtonHelicalPairCreation;
			location = new System.Drawing.Point(563, 191);
			buttonHelicalPairCreation.Location = location;
			this.ButtonHelicalPairCreation.Name = "ButtonHelicalPairCreation";
			System.Windows.Forms.Button buttonHelicalPairCreation2 = this.ButtonHelicalPairCreation;
			size = new System.Drawing.Size(75, 23);
			buttonHelicalPairCreation2.Size = size;
			this.ButtonHelicalPairCreation.TabIndex = 72;
			this.ButtonHelicalPairCreation.Text = "Ok";
			this.ButtonHelicalPairCreation.UseVisualStyleBackColor = true;
			this.ButtonHelicalPairCreation.Visible = false;
			System.Windows.Forms.Button buttonHelicalRefresh = this.ButtonHelicalRefresh;
			location = new System.Drawing.Point(282, 145);
			buttonHelicalRefresh.Location = location;
			this.ButtonHelicalRefresh.Name = "ButtonHelicalRefresh";
			System.Windows.Forms.Button buttonHelicalRefresh2 = this.ButtonHelicalRefresh;
			size = new System.Drawing.Size(75, 23);
			buttonHelicalRefresh2.Size = size;
			this.ButtonHelicalRefresh.TabIndex = 71;
			this.ButtonHelicalRefresh.Text = "Refresh";
			this.ButtonHelicalRefresh.UseVisualStyleBackColor = true;
			this.ButtonHelicalRefresh.Visible = false;
			this.LabelHelicalCenterDistance.AutoSize = true;
			System.Windows.Forms.Label labelHelicalCenterDistance = this.LabelHelicalCenterDistance;
			location = new System.Drawing.Point(29, 201);
			labelHelicalCenterDistance.Location = location;
			this.LabelHelicalCenterDistance.Name = "LabelHelicalCenterDistance";
			System.Windows.Forms.Label labelHelicalCenterDistance2 = this.LabelHelicalCenterDistance;
			size = new System.Drawing.Size(83, 13);
			labelHelicalCenterDistance2.Size = size;
			this.LabelHelicalCenterDistance.TabIndex = 70;
			this.LabelHelicalCenterDistance.Text = "Center Distance";
			this.LabelHelicalCenterDistance.Visible = false;
			this.TextBoxHelicalCenterDistance.Enabled = false;
			System.Windows.Forms.TextBox textBoxHelicalCenterDistance = this.TextBoxHelicalCenterDistance;
			location = new System.Drawing.Point(171, 198);
			textBoxHelicalCenterDistance.Location = location;
			this.TextBoxHelicalCenterDistance.Name = "TextBoxHelicalCenterDistance";
			System.Windows.Forms.TextBox textBoxHelicalCenterDistance2 = this.TextBoxHelicalCenterDistance;
			size = new System.Drawing.Size(100, 20);
			textBoxHelicalCenterDistance2.Size = size;
			this.TextBoxHelicalCenterDistance.TabIndex = 69;
			this.TextBoxHelicalCenterDistance.Visible = false;
			this.LabelHelicalGearRatio.AutoSize = true;
			System.Windows.Forms.Label labelHelicalGearRatio = this.LabelHelicalGearRatio;
			location = new System.Drawing.Point(29, 173);
			labelHelicalGearRatio.Location = location;
			this.LabelHelicalGearRatio.Name = "LabelHelicalGearRatio";
			System.Windows.Forms.Label labelHelicalGearRatio2 = this.LabelHelicalGearRatio;
			size = new System.Drawing.Size(32, 13);
			labelHelicalGearRatio2.Size = size;
			this.LabelHelicalGearRatio.TabIndex = 68;
			this.LabelHelicalGearRatio.Text = "Ratio";
			this.LabelHelicalGearRatio.Visible = false;
			this.TextBoxHelicalGearRatio.Enabled = false;
			System.Windows.Forms.TextBox textBoxHelicalGearRatio = this.TextBoxHelicalGearRatio;
			location = new System.Drawing.Point(171, 170);
			textBoxHelicalGearRatio.Location = location;
			this.TextBoxHelicalGearRatio.Name = "TextBoxHelicalGearRatio";
			System.Windows.Forms.TextBox textBoxHelicalGearRatio2 = this.TextBoxHelicalGearRatio;
			size = new System.Drawing.Size(100, 20);
			textBoxHelicalGearRatio2.Size = size;
			this.TextBoxHelicalGearRatio.TabIndex = 67;
			this.TextBoxHelicalGearRatio.Visible = false;
			this.LabelHelicalGearZ2.AutoSize = true;
			System.Windows.Forms.Label labelHelicalGearZ = this.LabelHelicalGearZ2;
			location = new System.Drawing.Point(29, 151);
			labelHelicalGearZ.Location = location;
			this.LabelHelicalGearZ2.Name = "LabelHelicalGearZ2";
			System.Windows.Forms.Label labelHelicalGearZ2 = this.LabelHelicalGearZ2;
			size = new System.Drawing.Size(136, 13);
			labelHelicalGearZ2.Size = size;
			this.LabelHelicalGearZ2.TabIndex = 66;
			this.LabelHelicalGearZ2.Text = "Z2(Number of teeth Driven)";
			this.LabelHelicalGearZ2.Visible = false;
			System.Windows.Forms.TextBox textBoxHelicalGearZ = this.TextBoxHelicalGearZ2;
			location = new System.Drawing.Point(171, 148);
			textBoxHelicalGearZ.Location = location;
			this.TextBoxHelicalGearZ2.Name = "TextBoxHelicalGearZ2";
			System.Windows.Forms.TextBox textBoxHelicalGearZ2 = this.TextBoxHelicalGearZ2;
			size = new System.Drawing.Size(100, 20);
			textBoxHelicalGearZ2.Size = size;
			this.TextBoxHelicalGearZ2.TabIndex = 65;
			this.TextBoxHelicalGearZ2.Text = "20";
			this.TextBoxHelicalGearZ2.Visible = false;
			this.LabelHelicalPressureAngle.AutoSize = true;
			System.Windows.Forms.Label labelHelicalPressureAngle = this.LabelHelicalPressureAngle;
			location = new System.Drawing.Point(21, 59);
			labelHelicalPressureAngle.Location = location;
			this.LabelHelicalPressureAngle.Name = "LabelHelicalPressureAngle";
			System.Windows.Forms.Label labelHelicalPressureAngle2 = this.LabelHelicalPressureAngle;
			size = new System.Drawing.Size(105, 13);
			labelHelicalPressureAngle2.Size = size;
			this.LabelHelicalPressureAngle.TabIndex = 64;
			this.LabelHelicalPressureAngle.Text = "Pressure Angle (deg)";
			System.Windows.Forms.TextBox textBoxHelicalPressureAngle = this.TextBoxHelicalPressureAngle;
			location = new System.Drawing.Point(133, 59);
			textBoxHelicalPressureAngle.Location = location;
			this.TextBoxHelicalPressureAngle.Name = "TextBoxHelicalPressureAngle";
			System.Windows.Forms.TextBox textBoxHelicalPressureAngle2 = this.TextBoxHelicalPressureAngle;
			size = new System.Drawing.Size(100, 20);
			textBoxHelicalPressureAngle2.Size = size;
			this.TextBoxHelicalPressureAngle.TabIndex = 63;
			this.TextBoxHelicalPressureAngle.Text = "20";
			this.ComboBoxHelicalDirection.FormattingEnabled = true;
			this.ComboBoxHelicalDirection.Items.AddRange(new object[2] { "Right Hand", "Left Hand" });
			System.Windows.Forms.ComboBox comboBoxHelicalDirection = this.ComboBoxHelicalDirection;
			location = new System.Drawing.Point(230, 113);
			comboBoxHelicalDirection.Location = location;
			this.ComboBoxHelicalDirection.Name = "ComboBoxHelicalDirection";
			System.Windows.Forms.ComboBox comboBoxHelicalDirection2 = this.ComboBoxHelicalDirection;
			size = new System.Drawing.Size(100, 21);
			comboBoxHelicalDirection2.Size = size;
			this.ComboBoxHelicalDirection.TabIndex = 62;
			this.ComboBoxHelicalDirection.Text = "Right Hand";
			this.LabelHelicalDirection.AutoSize = true;
			System.Windows.Forms.Label labelHelicalDirection = this.LabelHelicalDirection;
			location = new System.Drawing.Point(149, 116);
			labelHelicalDirection.Location = location;
			this.LabelHelicalDirection.Name = "LabelHelicalDirection";
			System.Windows.Forms.Label labelHelicalDirection2 = this.LabelHelicalDirection;
			size = new System.Drawing.Size(75, 13);
			labelHelicalDirection2.Size = size;
			this.LabelHelicalDirection.TabIndex = 49;
			this.LabelHelicalDirection.Text = "Helix Direction";
			System.Windows.Forms.Button buttonHelical = this.ButtonHelical;
			location = new System.Drawing.Point(563, 191);
			buttonHelical.Location = location;
			this.ButtonHelical.Name = "ButtonHelical";
			System.Windows.Forms.Button buttonHelical2 = this.ButtonHelical;
			size = new System.Drawing.Size(75, 23);
			buttonHelical2.Size = size;
			this.ButtonHelical.TabIndex = 47;
			this.ButtonHelical.Text = "Ok";
			this.ButtonHelical.UseVisualStyleBackColor = true;
			this.LabelHelicalBoreDia.AutoSize = true;
			System.Windows.Forms.Label labelHelicalBoreDia = this.LabelHelicalBoreDia;
			location = new System.Drawing.Point(262, 93);
			labelHelicalBoreDia.Location = location;
			this.LabelHelicalBoreDia.Name = "LabelHelicalBoreDia";
			System.Windows.Forms.Label labelHelicalBoreDia2 = this.LabelHelicalBoreDia;
			size = new System.Drawing.Size(74, 13);
			labelHelicalBoreDia2.Size = size;
			this.LabelHelicalBoreDia.TabIndex = 45;
			this.LabelHelicalBoreDia.Text = "Bore Diameter";
			System.Windows.Forms.TextBox textBoxHelicalBoreDia = this.TextBoxHelicalBoreDia;
			location = new System.Drawing.Point(363, 85);
			textBoxHelicalBoreDia.Location = location;
			this.TextBoxHelicalBoreDia.Name = "TextBoxHelicalBoreDia";
			System.Windows.Forms.TextBox textBoxHelicalBoreDia2 = this.TextBoxHelicalBoreDia;
			size = new System.Drawing.Size(100, 20);
			textBoxHelicalBoreDia2.Size = size;
			this.TextBoxHelicalBoreDia.TabIndex = 44;
			this.TextBoxHelicalBoreDia.Text = "10";
			this.LabelHelicalTick.AutoSize = true;
			System.Windows.Forms.Label labelHelicalTick = this.LabelHelicalTick;
			location = new System.Drawing.Point(21, 92);
			labelHelicalTick.Location = location;
			this.LabelHelicalTick.Name = "LabelHelicalTick";
			System.Windows.Forms.Label labelHelicalTick2 = this.LabelHelicalTick;
			size = new System.Drawing.Size(89, 13);
			labelHelicalTick2.Size = size;
			this.LabelHelicalTick.TabIndex = 43;
			this.LabelHelicalTick.Text = "Thick(Thickness)";
			System.Windows.Forms.TextBox textBoxHelicalTick = this.TextBoxHelicalTick;
			location = new System.Drawing.Point(133, 85);
			textBoxHelicalTick.Location = location;
			this.TextBoxHelicalTick.Name = "TextBoxHelicalTick";
			System.Windows.Forms.TextBox textBoxHelicalTick2 = this.TextBoxHelicalTick;
			size = new System.Drawing.Size(100, 20);
			textBoxHelicalTick2.Size = size;
			this.TextBoxHelicalTick.TabIndex = 42;
			this.TextBoxHelicalTick.Text = "15";
			this.psiHelical.AutoSize = true;
			System.Windows.Forms.Label label5 = this.psiHelical;
			location = new System.Drawing.Point(262, 62);
			label5.Location = location;
			this.psiHelical.Name = "psiHelical";
			System.Windows.Forms.Label label6 = this.psiHelical;
			size = new System.Drawing.Size(87, 13);
			label6.Size = size;
			this.psiHelical.TabIndex = 41;
			this.psiHelical.Text = "Helix Angle (deg)";
			System.Windows.Forms.TextBox textBox9 = this.psiHelicalTextBox;
			location = new System.Drawing.Point(363, 55);
			textBox9.Location = location;
			this.psiHelicalTextBox.Name = "psiHelicalTextBox";
			System.Windows.Forms.TextBox textBox10 = this.psiHelicalTextBox;
			size = new System.Drawing.Size(100, 20);
			textBox10.Size = size;
			this.psiHelicalTextBox.TabIndex = 40;
			this.psiHelicalTextBox.Text = "10";
			this.LabelHelicalZ.AutoSize = true;
			System.Windows.Forms.Label labelHelicalZ = this.LabelHelicalZ;
			location = new System.Drawing.Point(262, 34);
			labelHelicalZ.Location = location;
			this.LabelHelicalZ.Name = "LabelHelicalZ";
			System.Windows.Forms.Label labelHelicalZ2 = this.LabelHelicalZ;
			size = new System.Drawing.Size(96, 13);
			labelHelicalZ2.Size = size;
			this.LabelHelicalZ.TabIndex = 39;
			this.LabelHelicalZ.Text = "Z(Number of teeth)";
			System.Windows.Forms.TextBox textBoxHelicalZ = this.TextBoxHelicalZ;
			location = new System.Drawing.Point(363, 27);
			textBoxHelicalZ.Location = location;
			this.TextBoxHelicalZ.Name = "TextBoxHelicalZ";
			System.Windows.Forms.TextBox textBoxHelicalZ2 = this.TextBoxHelicalZ;
			size = new System.Drawing.Size(100, 20);
			textBoxHelicalZ2.Size = size;
			this.TextBoxHelicalZ.TabIndex = 38;
			this.TextBoxHelicalZ.Text = "13";
			this.LabelHelicalModule.AutoSize = true;
			System.Windows.Forms.Label labelHelicalModule = this.LabelHelicalModule;
			location = new System.Drawing.Point(21, 34);
			labelHelicalModule.Location = location;
			this.LabelHelicalModule.Name = "LabelHelicalModule";
			System.Windows.Forms.Label labelHelicalModule2 = this.LabelHelicalModule;
			size = new System.Drawing.Size(56, 13);
			labelHelicalModule2.Size = size;
			this.LabelHelicalModule.TabIndex = 37;
			this.LabelHelicalModule.Text = "m(Module)";
			System.Windows.Forms.TextBox textBoxHelicalModule = this.TextBoxHelicalModule;
			location = new System.Drawing.Point(133, 27);
			textBoxHelicalModule.Location = location;
			this.TextBoxHelicalModule.Name = "TextBoxHelicalModule";
			System.Windows.Forms.TextBox textBoxHelicalModule2 = this.TextBoxHelicalModule;
			size = new System.Drawing.Size(100, 20);
			textBoxHelicalModule2.Size = size;
			this.TextBoxHelicalModule.TabIndex = 36;
			this.TextBoxHelicalModule.Text = "2.5";
			this.PictureBox2.Image = (System.Drawing.Image)resources.GetObject("PictureBox2.Image");
			System.Windows.Forms.PictureBox pictureBox3 = this.PictureBox2;
			location = new System.Drawing.Point(527, 15);
			pictureBox3.Location = location;
			this.PictureBox2.Name = "PictureBox2";
			System.Windows.Forms.PictureBox pictureBox4 = this.PictureBox2;
			size = new System.Drawing.Size(142, 140);
			pictureBox4.Size = size;
			this.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox2.TabIndex = 46;
			this.PictureBox2.TabStop = false;
			this.TabPageInternalGear.Controls.Add(this.PictureBoxInternalGearPair);
			this.TabPageInternalGear.Controls.Add(this.ButtonInternalGearPair);
			this.TabPageInternalGear.Controls.Add(this.RadioButtonInternalPair);
			this.TabPageInternalGear.Controls.Add(this.RadioButtonInternalSingle);
			this.TabPageInternalGear.Controls.Add(this.ButtonInternalGearPairRefresh);
			this.TabPageInternalGear.Controls.Add(this.LabelInternalGearPairCD);
			this.TabPageInternalGear.Controls.Add(this.TextBoxInternalGearPairCD);
			this.TabPageInternalGear.Controls.Add(this.LabelInternalGearPairRatio);
			this.TabPageInternalGear.Controls.Add(this.TextBoxInternalGearPairRatio);
			this.TabPageInternalGear.Controls.Add(this.LabelInternalGearPairZ2);
			this.TabPageInternalGear.Controls.Add(this.TextBoxInternalGearPairZ2);
			this.TabPageInternalGear.Controls.Add(this.outerInternal);
			this.TabPageInternalGear.Controls.Add(this.outerInternalTextBox);
			this.TabPageInternalGear.Controls.Add(this.LabelInternalThick);
			this.TabPageInternalGear.Controls.Add(this.TextBoxInternalThick);
			this.TabPageInternalGear.Controls.Add(this.LabelInternalz);
			this.TabPageInternalGear.Controls.Add(this.TextBoxInternalZ);
			this.TabPageInternalGear.Controls.Add(this.Labelinternalm);
			this.TabPageInternalGear.Controls.Add(this.TextBoxInternalm);
			this.TabPageInternalGear.Controls.Add(this.ButtonInternal);
			this.TabPageInternalGear.Controls.Add(this.PictureBox4);
			System.Windows.Forms.TabPage tabPageInternalGear = this.TabPageInternalGear;
			location = new System.Drawing.Point(104, 4);
			tabPageInternalGear.Location = location;
			this.TabPageInternalGear.Name = "TabPageInternalGear";
			System.Windows.Forms.TabPage tabPageInternalGear2 = this.TabPageInternalGear;
			size = new System.Drawing.Size(716, 225);
			tabPageInternalGear2.Size = size;
			this.TabPageInternalGear.TabIndex = 4;
			this.TabPageInternalGear.Text = "Internal Gear";
			this.TabPageInternalGear.UseVisualStyleBackColor = true;
			this.PictureBoxInternalGearPair.Image = (System.Drawing.Image)resources.GetObject("PictureBoxInternalGearPair.Image");
			System.Windows.Forms.PictureBox pictureBoxInternalGearPair = this.PictureBoxInternalGearPair;
			location = new System.Drawing.Point(560, 5);
			pictureBoxInternalGearPair.Location = location;
			this.PictureBoxInternalGearPair.Name = "PictureBoxInternalGearPair";
			System.Windows.Forms.PictureBox pictureBoxInternalGearPair2 = this.PictureBoxInternalGearPair;
			size = new System.Drawing.Size(125, 120);
			pictureBoxInternalGearPair2.Size = size;
			this.PictureBoxInternalGearPair.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBoxInternalGearPair.TabIndex = 58;
			this.PictureBoxInternalGearPair.TabStop = false;
			this.PictureBoxInternalGearPair.Visible = false;
			System.Windows.Forms.Button buttonInternalGearPair = this.ButtonInternalGearPair;
			location = new System.Drawing.Point(593, 175);
			buttonInternalGearPair.Location = location;
			this.ButtonInternalGearPair.Name = "ButtonInternalGearPair";
			System.Windows.Forms.Button buttonInternalGearPair2 = this.ButtonInternalGearPair;
			size = new System.Drawing.Size(75, 23);
			buttonInternalGearPair2.Size = size;
			this.ButtonInternalGearPair.TabIndex = 57;
			this.ButtonInternalGearPair.Text = "Ok";
			this.ButtonInternalGearPair.UseVisualStyleBackColor = true;
			this.RadioButtonInternalPair.AutoSize = true;
			System.Windows.Forms.RadioButton radioButtonInternalPair = this.RadioButtonInternalPair;
			location = new System.Drawing.Point(345, 5);
			radioButtonInternalPair.Location = location;
			this.RadioButtonInternalPair.Name = "RadioButtonInternalPair";
			System.Windows.Forms.RadioButton radioButtonInternalPair2 = this.RadioButtonInternalPair;
			size = new System.Drawing.Size(43, 17);
			radioButtonInternalPair2.Size = size;
			this.RadioButtonInternalPair.TabIndex = 56;
			this.RadioButtonInternalPair.Text = "Pair";
			this.RadioButtonInternalPair.UseVisualStyleBackColor = true;
			this.RadioButtonInternalSingle.AutoSize = true;
			this.RadioButtonInternalSingle.Checked = true;
			System.Windows.Forms.RadioButton radioButtonInternalSingle = this.RadioButtonInternalSingle;
			location = new System.Drawing.Point(168, 5);
			radioButtonInternalSingle.Location = location;
			this.RadioButtonInternalSingle.Name = "RadioButtonInternalSingle";
			System.Windows.Forms.RadioButton radioButtonInternalSingle2 = this.RadioButtonInternalSingle;
			size = new System.Drawing.Size(54, 17);
			radioButtonInternalSingle2.Size = size;
			this.RadioButtonInternalSingle.TabIndex = 55;
			this.RadioButtonInternalSingle.TabStop = true;
			this.RadioButtonInternalSingle.Text = "Single";
			this.RadioButtonInternalSingle.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button buttonInternalGearPairRefresh = this.ButtonInternalGearPairRefresh;
			location = new System.Drawing.Point(321, 147);
			buttonInternalGearPairRefresh.Location = location;
			this.ButtonInternalGearPairRefresh.Name = "ButtonInternalGearPairRefresh";
			System.Windows.Forms.Button buttonInternalGearPairRefresh2 = this.ButtonInternalGearPairRefresh;
			size = new System.Drawing.Size(75, 23);
			buttonInternalGearPairRefresh2.Size = size;
			this.ButtonInternalGearPairRefresh.TabIndex = 54;
			this.ButtonInternalGearPairRefresh.Text = "Refresh";
			this.ButtonInternalGearPairRefresh.UseVisualStyleBackColor = true;
			this.ButtonInternalGearPairRefresh.Visible = false;
			this.LabelInternalGearPairCD.AutoSize = true;
			System.Windows.Forms.Label labelInternalGearPairCD = this.LabelInternalGearPairCD;
			location = new System.Drawing.Point(68, 203);
			labelInternalGearPairCD.Location = location;
			this.LabelInternalGearPairCD.Name = "LabelInternalGearPairCD";
			System.Windows.Forms.Label labelInternalGearPairCD2 = this.LabelInternalGearPairCD;
			size = new System.Drawing.Size(83, 13);
			labelInternalGearPairCD2.Size = size;
			this.LabelInternalGearPairCD.TabIndex = 53;
			this.LabelInternalGearPairCD.Text = "Center Distance";
			this.LabelInternalGearPairCD.Visible = false;
			this.TextBoxInternalGearPairCD.Enabled = false;
			System.Windows.Forms.TextBox textBoxInternalGearPairCD = this.TextBoxInternalGearPairCD;
			location = new System.Drawing.Point(210, 200);
			textBoxInternalGearPairCD.Location = location;
			this.TextBoxInternalGearPairCD.Name = "TextBoxInternalGearPairCD";
			System.Windows.Forms.TextBox textBoxInternalGearPairCD2 = this.TextBoxInternalGearPairCD;
			size = new System.Drawing.Size(100, 20);
			textBoxInternalGearPairCD2.Size = size;
			this.TextBoxInternalGearPairCD.TabIndex = 52;
			this.TextBoxInternalGearPairCD.Visible = false;
			this.LabelInternalGearPairRatio.AutoSize = true;
			System.Windows.Forms.Label labelInternalGearPairRatio = this.LabelInternalGearPairRatio;
			location = new System.Drawing.Point(68, 175);
			labelInternalGearPairRatio.Location = location;
			this.LabelInternalGearPairRatio.Name = "LabelInternalGearPairRatio";
			System.Windows.Forms.Label labelInternalGearPairRatio2 = this.LabelInternalGearPairRatio;
			size = new System.Drawing.Size(32, 13);
			labelInternalGearPairRatio2.Size = size;
			this.LabelInternalGearPairRatio.TabIndex = 51;
			this.LabelInternalGearPairRatio.Text = "Ratio";
			this.LabelInternalGearPairRatio.Visible = false;
			this.TextBoxInternalGearPairRatio.Enabled = false;
			System.Windows.Forms.TextBox textBoxInternalGearPairRatio = this.TextBoxInternalGearPairRatio;
			location = new System.Drawing.Point(210, 172);
			textBoxInternalGearPairRatio.Location = location;
			this.TextBoxInternalGearPairRatio.Name = "TextBoxInternalGearPairRatio";
			System.Windows.Forms.TextBox textBoxInternalGearPairRatio2 = this.TextBoxInternalGearPairRatio;
			size = new System.Drawing.Size(100, 20);
			textBoxInternalGearPairRatio2.Size = size;
			this.TextBoxInternalGearPairRatio.TabIndex = 50;
			this.TextBoxInternalGearPairRatio.Visible = false;
			this.LabelInternalGearPairZ2.AutoSize = true;
			System.Windows.Forms.Label labelInternalGearPairZ = this.LabelInternalGearPairZ2;
			location = new System.Drawing.Point(68, 153);
			labelInternalGearPairZ.Location = location;
			this.LabelInternalGearPairZ2.Name = "LabelInternalGearPairZ2";
			System.Windows.Forms.Label labelInternalGearPairZ2 = this.LabelInternalGearPairZ2;
			size = new System.Drawing.Size(136, 13);
			labelInternalGearPairZ2.Size = size;
			this.LabelInternalGearPairZ2.TabIndex = 49;
			this.LabelInternalGearPairZ2.Text = "Z2(Number of teeth Driven)";
			this.LabelInternalGearPairZ2.Visible = false;
			System.Windows.Forms.TextBox textBoxInternalGearPairZ = this.TextBoxInternalGearPairZ2;
			location = new System.Drawing.Point(210, 150);
			textBoxInternalGearPairZ.Location = location;
			this.TextBoxInternalGearPairZ2.Name = "TextBoxInternalGearPairZ2";
			System.Windows.Forms.TextBox textBoxInternalGearPairZ2 = this.TextBoxInternalGearPairZ2;
			size = new System.Drawing.Size(100, 20);
			textBoxInternalGearPairZ2.Size = size;
			this.TextBoxInternalGearPairZ2.TabIndex = 48;
			this.TextBoxInternalGearPairZ2.Text = "20";
			this.TextBoxInternalGearPairZ2.Visible = false;
			this.outerInternal.AutoSize = true;
			System.Windows.Forms.Label label7 = this.outerInternal;
			location = new System.Drawing.Point(68, 104);
			label7.Location = location;
			this.outerInternal.Name = "outerInternal";
			System.Windows.Forms.Label label8 = this.outerInternal;
			size = new System.Drawing.Size(94, 13);
			label8.Size = size;
			this.outerInternal.TabIndex = 45;
			this.outerInternal.Text = "Outer thick from ra";
			System.Windows.Forms.TextBox textBox11 = this.outerInternalTextBox;
			location = new System.Drawing.Point(168, 104);
			textBox11.Location = location;
			this.outerInternalTextBox.Name = "outerInternalTextBox";
			System.Windows.Forms.TextBox textBox12 = this.outerInternalTextBox;
			size = new System.Drawing.Size(100, 20);
			textBox12.Size = size;
			this.outerInternalTextBox.TabIndex = 44;
			this.outerInternalTextBox.Text = "10";
			this.LabelInternalThick.AutoSize = true;
			System.Windows.Forms.Label labelInternalThick = this.LabelInternalThick;
			location = new System.Drawing.Point(67, 85);
			labelInternalThick.Location = location;
			this.LabelInternalThick.Name = "LabelInternalThick";
			System.Windows.Forms.Label labelInternalThick2 = this.LabelInternalThick;
			size = new System.Drawing.Size(89, 13);
			labelInternalThick2.Size = size;
			this.LabelInternalThick.TabIndex = 43;
			this.LabelInternalThick.Text = "Thick(Thickness)";
			System.Windows.Forms.TextBox textBoxInternalThick = this.TextBoxInternalThick;
			location = new System.Drawing.Point(168, 78);
			textBoxInternalThick.Location = location;
			this.TextBoxInternalThick.Name = "TextBoxInternalThick";
			System.Windows.Forms.TextBox textBoxInternalThick2 = this.TextBoxInternalThick;
			size = new System.Drawing.Size(100, 20);
			textBoxInternalThick2.Size = size;
			this.TextBoxInternalThick.TabIndex = 42;
			this.TextBoxInternalThick.Text = "15";
			this.LabelInternalz.AutoSize = true;
			System.Windows.Forms.Label labelInternalz = this.LabelInternalz;
			location = new System.Drawing.Point(67, 59);
			labelInternalz.Location = location;
			this.LabelInternalz.Name = "LabelInternalz";
			System.Windows.Forms.Label labelInternalz2 = this.LabelInternalz;
			size = new System.Drawing.Size(96, 13);
			labelInternalz2.Size = size;
			this.LabelInternalz.TabIndex = 41;
			this.LabelInternalz.Text = "Z(Number of teeth)";
			System.Windows.Forms.TextBox textBoxInternalZ = this.TextBoxInternalZ;
			location = new System.Drawing.Point(168, 52);
			textBoxInternalZ.Location = location;
			this.TextBoxInternalZ.Name = "TextBoxInternalZ";
			System.Windows.Forms.TextBox textBoxInternalZ2 = this.TextBoxInternalZ;
			size = new System.Drawing.Size(100, 20);
			textBoxInternalZ2.Size = size;
			this.TextBoxInternalZ.TabIndex = 40;
			this.TextBoxInternalZ.Text = "41";
			this.Labelinternalm.AutoSize = true;
			System.Windows.Forms.Label labelinternalm = this.Labelinternalm;
			location = new System.Drawing.Point(68, 35);
			labelinternalm.Location = location;
			this.Labelinternalm.Name = "Labelinternalm";
			System.Windows.Forms.Label labelinternalm2 = this.Labelinternalm;
			size = new System.Drawing.Size(56, 13);
			labelinternalm2.Size = size;
			this.Labelinternalm.TabIndex = 38;
			this.Labelinternalm.Text = "m(Module)";
			System.Windows.Forms.TextBox textBoxInternalm = this.TextBoxInternalm;
			location = new System.Drawing.Point(169, 28);
			textBoxInternalm.Location = location;
			this.TextBoxInternalm.Name = "TextBoxInternalm";
			System.Windows.Forms.TextBox textBoxInternalm2 = this.TextBoxInternalm;
			size = new System.Drawing.Size(100, 20);
			textBoxInternalm2.Size = size;
			this.TextBoxInternalm.TabIndex = 37;
			this.TextBoxInternalm.Text = "1.5";
			System.Windows.Forms.Button buttonInternal = this.ButtonInternal;
			location = new System.Drawing.Point(593, 175);
			buttonInternal.Location = location;
			this.ButtonInternal.Name = "ButtonInternal";
			System.Windows.Forms.Button buttonInternal2 = this.ButtonInternal;
			size = new System.Drawing.Size(75, 23);
			buttonInternal2.Size = size;
			this.ButtonInternal.TabIndex = 36;
			this.ButtonInternal.Text = "Ok";
			this.ButtonInternal.UseVisualStyleBackColor = true;
			this.PictureBox4.Image = (System.Drawing.Image)resources.GetObject("PictureBox4.Image");
			System.Windows.Forms.PictureBox pictureBox5 = this.PictureBox4;
			location = new System.Drawing.Point(560, 3);
			pictureBox5.Location = location;
			this.PictureBox4.Name = "PictureBox4";
			System.Windows.Forms.PictureBox pictureBox6 = this.PictureBox4;
			size = new System.Drawing.Size(125, 120);
			pictureBox6.Size = size;
			this.PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox4.TabIndex = 39;
			this.PictureBox4.TabStop = false;
			this.TabPageBevelGear.Controls.Add(this.RadioButtonBevelGearPair);
			this.TabPageBevelGear.Controls.Add(this.RadioButtonBevelGearSingle);
			this.TabPageBevelGear.Controls.Add(this.ButtonBevelGearPair);
			this.TabPageBevelGear.Controls.Add(this.TextBoxBevelGearPairScript);
			this.TabPageBevelGear.Controls.Add(this.LabelBevelPressureAngle);
			this.TabPageBevelGear.Controls.Add(this.TextBoxBevelPressureAngle);
			this.TabPageBevelGear.Controls.Add(this.TextBoxBevelGearScript);
			this.TabPageBevelGear.Controls.Add(this.LabelBevelBoreDia);
			this.TabPageBevelGear.Controls.Add(this.TextBoxBevelBoreDia);
			this.TabPageBevelGear.Controls.Add(this.Label9);
			this.TabPageBevelGear.Controls.Add(this.dzTextBox);
			this.TabPageBevelGear.Controls.Add(this.id);
			this.TabPageBevelGear.Controls.Add(this.idTextBox);
			this.TabPageBevelGear.Controls.Add(this.Z2);
			this.TabPageBevelGear.Controls.Add(this.Z2BevelTextBox);
			this.TabPageBevelGear.Controls.Add(this.Z1Bevel);
			this.TabPageBevelGear.Controls.Add(this.Z1BevelTextBox);
			this.TabPageBevelGear.Controls.Add(this.LabelBevelm);
			this.TabPageBevelGear.Controls.Add(this.TextBoxBevelm);
			this.TabPageBevelGear.Controls.Add(this.ButtonBevel);
			this.TabPageBevelGear.Controls.Add(this.PictureBoxBevelGearPair);
			this.TabPageBevelGear.Controls.Add(this.PictureBox3);
			System.Windows.Forms.TabPage tabPageBevelGear = this.TabPageBevelGear;
			location = new System.Drawing.Point(104, 4);
			tabPageBevelGear.Location = location;
			this.TabPageBevelGear.Name = "TabPageBevelGear";
			System.Windows.Forms.TabPage tabPageBevelGear2 = this.TabPageBevelGear;
			size = new System.Drawing.Size(716, 225);
			tabPageBevelGear2.Size = size;
			this.TabPageBevelGear.TabIndex = 2;
			this.TabPageBevelGear.Text = "Bevel Gear";
			this.TabPageBevelGear.UseVisualStyleBackColor = true;
			this.RadioButtonBevelGearPair.AutoSize = true;
			System.Windows.Forms.RadioButton radioButtonBevelGearPair = this.RadioButtonBevelGearPair;
			location = new System.Drawing.Point(393, 10);
			radioButtonBevelGearPair.Location = location;
			this.RadioButtonBevelGearPair.Name = "RadioButtonBevelGearPair";
			System.Windows.Forms.RadioButton radioButtonBevelGearPair2 = this.RadioButtonBevelGearPair;
			size = new System.Drawing.Size(43, 17);
			radioButtonBevelGearPair2.Size = size;
			this.RadioButtonBevelGearPair.TabIndex = 59;
			this.RadioButtonBevelGearPair.Text = "Pair";
			this.RadioButtonBevelGearPair.UseVisualStyleBackColor = true;
			this.RadioButtonBevelGearSingle.AutoSize = true;
			this.RadioButtonBevelGearSingle.Checked = true;
			System.Windows.Forms.RadioButton radioButtonBevelGearSingle = this.RadioButtonBevelGearSingle;
			location = new System.Drawing.Point(216, 10);
			radioButtonBevelGearSingle.Location = location;
			this.RadioButtonBevelGearSingle.Name = "RadioButtonBevelGearSingle";
			System.Windows.Forms.RadioButton radioButtonBevelGearSingle2 = this.RadioButtonBevelGearSingle;
			size = new System.Drawing.Size(54, 17);
			radioButtonBevelGearSingle2.Size = size;
			this.RadioButtonBevelGearSingle.TabIndex = 58;
			this.RadioButtonBevelGearSingle.TabStop = true;
			this.RadioButtonBevelGearSingle.Text = "Single";
			this.RadioButtonBevelGearSingle.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button buttonBevelGearPair = this.ButtonBevelGearPair;
			location = new System.Drawing.Point(608, 183);
			buttonBevelGearPair.Location = location;
			this.ButtonBevelGearPair.Name = "ButtonBevelGearPair";
			System.Windows.Forms.Button buttonBevelGearPair2 = this.ButtonBevelGearPair;
			size = new System.Drawing.Size(75, 23);
			buttonBevelGearPair2.Size = size;
			this.ButtonBevelGearPair.TabIndex = 56;
			this.ButtonBevelGearPair.Text = "Ok";
			this.ButtonBevelGearPair.UseVisualStyleBackColor = true;
			this.ButtonBevelGearPair.Visible = false;
			System.Windows.Forms.TextBox textBoxBevelGearPairScript = this.TextBoxBevelGearPairScript;
			location = new System.Drawing.Point(452, 87);
			textBoxBevelGearPairScript.Location = location;
			this.TextBoxBevelGearPairScript.Multiline = true;
			this.TextBoxBevelGearPairScript.Name = "TextBoxBevelGearPairScript";
			System.Windows.Forms.TextBox textBoxBevelGearPairScript2 = this.TextBoxBevelGearPairScript;
			size = new System.Drawing.Size(100, 20);
			textBoxBevelGearPairScript2.Size = size;
			this.TextBoxBevelGearPairScript.TabIndex = 55;
			this.TextBoxBevelGearPairScript.Text = resources.GetString("TextBoxBevelGearPairScript.Text");
			this.TextBoxBevelGearPairScript.Visible = false;
			this.LabelBevelPressureAngle.AutoSize = true;
			System.Windows.Forms.Label labelBevelPressureAngle = this.LabelBevelPressureAngle;
			location = new System.Drawing.Point(108, 156);
			labelBevelPressureAngle.Location = location;
			this.LabelBevelPressureAngle.Name = "LabelBevelPressureAngle";
			System.Windows.Forms.Label labelBevelPressureAngle2 = this.LabelBevelPressureAngle;
			size = new System.Drawing.Size(78, 13);
			labelBevelPressureAngle2.Size = size;
			this.LabelBevelPressureAngle.TabIndex = 54;
			this.LabelBevelPressureAngle.Text = "Pressure Angle";
			System.Windows.Forms.TextBox textBoxBevelPressureAngle = this.TextBoxBevelPressureAngle;
			location = new System.Drawing.Point(201, 150);
			textBoxBevelPressureAngle.Location = location;
			this.TextBoxBevelPressureAngle.Name = "TextBoxBevelPressureAngle";
			System.Windows.Forms.TextBox textBoxBevelPressureAngle2 = this.TextBoxBevelPressureAngle;
			size = new System.Drawing.Size(100, 20);
			textBoxBevelPressureAngle2.Size = size;
			this.TextBoxBevelPressureAngle.TabIndex = 53;
			this.TextBoxBevelPressureAngle.Text = "20";
			System.Windows.Forms.TextBox textBoxBevelGearScript = this.TextBoxBevelGearScript;
			location = new System.Drawing.Point(452, 57);
			textBoxBevelGearScript.Location = location;
			this.TextBoxBevelGearScript.Multiline = true;
			this.TextBoxBevelGearScript.Name = "TextBoxBevelGearScript";
			System.Windows.Forms.TextBox textBoxBevelGearScript2 = this.TextBoxBevelGearScript;
			size = new System.Drawing.Size(100, 20);
			textBoxBevelGearScript2.Size = size;
			this.TextBoxBevelGearScript.TabIndex = 52;
			this.TextBoxBevelGearScript.Text = resources.GetString("TextBoxBevelGearScript.Text");
			this.TextBoxBevelGearScript.Visible = false;
			this.LabelBevelBoreDia.AutoSize = true;
			System.Windows.Forms.Label labelBevelBoreDia = this.LabelBevelBoreDia;
			location = new System.Drawing.Point(108, 190);
			labelBevelBoreDia.Location = location;
			this.LabelBevelBoreDia.Name = "LabelBevelBoreDia";
			System.Windows.Forms.Label labelBevelBoreDia2 = this.LabelBevelBoreDia;
			size = new System.Drawing.Size(74, 13);
			labelBevelBoreDia2.Size = size;
			this.LabelBevelBoreDia.TabIndex = 51;
			this.LabelBevelBoreDia.Text = "Bore Diameter";
			System.Windows.Forms.TextBox textBoxBevelBoreDia = this.TextBoxBevelBoreDia;
			location = new System.Drawing.Point(201, 183);
			textBoxBevelBoreDia.Location = location;
			this.TextBoxBevelBoreDia.Name = "TextBoxBevelBoreDia";
			System.Windows.Forms.TextBox textBoxBevelBoreDia2 = this.TextBoxBevelBoreDia;
			size = new System.Drawing.Size(100, 20);
			textBoxBevelBoreDia2.Size = size;
			this.TextBoxBevelBoreDia.TabIndex = 50;
			this.TextBoxBevelBoreDia.Text = "3";
			this.Label9.AutoSize = true;
			System.Windows.Forms.Label label9 = this.Label9;
			location = new System.Drawing.Point(379, 152);
			label9.Location = location;
			this.Label9.Name = "Label9";
			System.Windows.Forms.Label label10 = this.Label9;
			size = new System.Drawing.Size(20, 13);
			label10.Size = size;
			this.Label9.TabIndex = 49;
			this.Label9.Text = "dZ";
			this.Label9.Visible = false;
			System.Windows.Forms.TextBox textBox13 = this.dzTextBox;
			location = new System.Drawing.Point(472, 149);
			textBox13.Location = location;
			this.dzTextBox.Name = "dzTextBox";
			System.Windows.Forms.TextBox textBox14 = this.dzTextBox;
			size = new System.Drawing.Size(100, 20);
			textBox14.Size = size;
			this.dzTextBox.TabIndex = 48;
			this.dzTextBox.Text = "0";
			this.dzTextBox.Visible = false;
			this.id.AutoSize = true;
			System.Windows.Forms.Label label11 = this.id;
			location = new System.Drawing.Point(379, 122);
			label11.Location = location;
			this.id.Name = "id";
			System.Windows.Forms.Label label12 = this.id;
			size = new System.Drawing.Size(16, 13);
			label12.Size = size;
			this.id.TabIndex = 47;
			this.id.Text = "Id";
			this.id.Visible = false;
			System.Windows.Forms.TextBox textBox15 = this.idTextBox;
			location = new System.Drawing.Point(472, 116);
			textBox15.Location = location;
			this.idTextBox.Name = "idTextBox";
			System.Windows.Forms.TextBox textBox16 = this.idTextBox;
			size = new System.Drawing.Size(100, 20);
			textBox16.Size = size;
			this.idTextBox.TabIndex = 46;
			this.idTextBox.Text = "10";
			this.idTextBox.Visible = false;
			this.Z2.AutoSize = true;
			System.Windows.Forms.Label z = this.Z2;
			location = new System.Drawing.Point(108, 123);
			z.Location = location;
			this.Z2.Name = "Z2";
			System.Windows.Forms.Label z2 = this.Z2;
			size = new System.Drawing.Size(91, 13);
			z2.Size = size;
			this.Z2.TabIndex = 45;
			this.Z2.Text = "Z2 (Driven Teeth)";
			System.Windows.Forms.TextBox z2BevelTextBox = this.Z2BevelTextBox;
			location = new System.Drawing.Point(201, 117);
			z2BevelTextBox.Location = location;
			this.Z2BevelTextBox.Name = "Z2BevelTextBox";
			System.Windows.Forms.TextBox z2BevelTextBox2 = this.Z2BevelTextBox;
			size = new System.Drawing.Size(100, 20);
			z2BevelTextBox2.Size = size;
			this.Z2BevelTextBox.TabIndex = 44;
			this.Z2BevelTextBox.Text = "20";
			this.Z1Bevel.AutoSize = true;
			System.Windows.Forms.Label z1Bevel = this.Z1Bevel;
			location = new System.Drawing.Point(108, 90);
			z1Bevel.Location = location;
			this.Z1Bevel.Name = "Z1Bevel";
			System.Windows.Forms.Label z1Bevel2 = this.Z1Bevel;
			size = new System.Drawing.Size(85, 13);
			z1Bevel2.Size = size;
			this.Z1Bevel.TabIndex = 43;
			this.Z1Bevel.Text = "Z1(Driver Teeth)";
			System.Windows.Forms.TextBox z1BevelTextBox = this.Z1BevelTextBox;
			location = new System.Drawing.Point(201, 84);
			z1BevelTextBox.Location = location;
			this.Z1BevelTextBox.Name = "Z1BevelTextBox";
			System.Windows.Forms.TextBox z1BevelTextBox2 = this.Z1BevelTextBox;
			size = new System.Drawing.Size(100, 20);
			z1BevelTextBox2.Size = size;
			this.Z1BevelTextBox.TabIndex = 42;
			this.Z1BevelTextBox.Text = "13";
			this.LabelBevelm.AutoSize = true;
			System.Windows.Forms.Label labelBevelm = this.LabelBevelm;
			location = new System.Drawing.Point(108, 57);
			labelBevelm.Location = location;
			this.LabelBevelm.Name = "LabelBevelm";
			System.Windows.Forms.Label labelBevelm2 = this.LabelBevelm;
			size = new System.Drawing.Size(56, 13);
			labelBevelm2.Size = size;
			this.LabelBevelm.TabIndex = 40;
			this.LabelBevelm.Text = "m(Module)";
			System.Windows.Forms.TextBox textBoxBevelm = this.TextBoxBevelm;
			location = new System.Drawing.Point(201, 51);
			textBoxBevelm.Location = location;
			this.TextBoxBevelm.Name = "TextBoxBevelm";
			System.Windows.Forms.TextBox textBoxBevelm2 = this.TextBoxBevelm;
			size = new System.Drawing.Size(100, 20);
			textBoxBevelm2.Size = size;
			this.TextBoxBevelm.TabIndex = 39;
			this.TextBoxBevelm.Text = "2";
			System.Windows.Forms.Button buttonBevel = this.ButtonBevel;
			location = new System.Drawing.Point(608, 183);
			buttonBevel.Location = location;
			this.ButtonBevel.Name = "ButtonBevel";
			System.Windows.Forms.Button buttonBevel2 = this.ButtonBevel;
			size = new System.Drawing.Size(75, 23);
			buttonBevel2.Size = size;
			this.ButtonBevel.TabIndex = 38;
			this.ButtonBevel.Text = "Ok";
			this.ButtonBevel.UseVisualStyleBackColor = true;
			this.PictureBoxBevelGearPair.Image = (System.Drawing.Image)resources.GetObject("PictureBoxBevelGearPair.Image");
			System.Windows.Forms.PictureBox pictureBoxBevelGearPair = this.PictureBoxBevelGearPair;
			location = new System.Drawing.Point(588, 10);
			pictureBoxBevelGearPair.Location = location;
			this.PictureBoxBevelGearPair.Name = "PictureBoxBevelGearPair";
			System.Windows.Forms.PictureBox pictureBoxBevelGearPair2 = this.PictureBoxBevelGearPair;
			size = new System.Drawing.Size(125, 120);
			pictureBoxBevelGearPair2.Size = size;
			this.PictureBoxBevelGearPair.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBoxBevelGearPair.TabIndex = 57;
			this.PictureBoxBevelGearPair.TabStop = false;
			this.PictureBoxBevelGearPair.Visible = false;
			this.PictureBox3.Image = (System.Drawing.Image)resources.GetObject("PictureBox3.Image");
			System.Windows.Forms.PictureBox pictureBox7 = this.PictureBox3;
			location = new System.Drawing.Point(588, 10);
			pictureBox7.Location = location;
			this.PictureBox3.Name = "PictureBox3";
			System.Windows.Forms.PictureBox pictureBox8 = this.PictureBox3;
			size = new System.Drawing.Size(125, 120);
			pictureBox8.Size = size;
			this.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox3.TabIndex = 41;
			this.PictureBox3.TabStop = false;
			this.TabPageSpiralBevelGear.Controls.Add(this.RadioButton1);
			this.TabPageSpiralBevelGear.Controls.Add(this.RadioButton2);
			this.TabPageSpiralBevelGear.Controls.Add(this.ButtonSpiralBevelGearPair);
			this.TabPageSpiralBevelGear.Controls.Add(this.TextBoxHelixAngle);
			this.TabPageSpiralBevelGear.Controls.Add(this.LabelHelixAngle);
			this.TabPageSpiralBevelGear.Controls.Add(this.ComboBoxSpiralBevelDirection);
			this.TabPageSpiralBevelGear.Controls.Add(this.LabelDirection);
			this.TabPageSpiralBevelGear.Controls.Add(this.LabelLengthOfTteeth);
			this.TabPageSpiralBevelGear.Controls.Add(this.TextBoxSpiralBevelLT);
			this.TabPageSpiralBevelGear.Controls.Add(this.LabelPressureAngle);
			this.TabPageSpiralBevelGear.Controls.Add(this.TextBoxSpiralBevelPA);
			this.TabPageSpiralBevelGear.Controls.Add(this.ButtonSpiralBevel);
			this.TabPageSpiralBevelGear.Controls.Add(this.LabelBoxSpiralBevelZ2);
			this.TabPageSpiralBevelGear.Controls.Add(this.TextBoxBoxSpiralBevelZ2);
			this.TabPageSpiralBevelGear.Controls.Add(this.LabelBoxSpiralBevelZ1);
			this.TabPageSpiralBevelGear.Controls.Add(this.TextBoxBoxSpiralBevelZ1);
			this.TabPageSpiralBevelGear.Controls.Add(this.LabelSpiralBevelm);
			this.TabPageSpiralBevelGear.Controls.Add(this.TextBoxSpiralBevelm);
			this.TabPageSpiralBevelGear.Controls.Add(this.PictureBoxSpiralBevelGearPair);
			this.TabPageSpiralBevelGear.Controls.Add(this.PictureBox18);
			System.Windows.Forms.TabPage tabPageSpiralBevelGear = this.TabPageSpiralBevelGear;
			location = new System.Drawing.Point(104, 4);
			tabPageSpiralBevelGear.Location = location;
			this.TabPageSpiralBevelGear.Name = "TabPageSpiralBevelGear";
			System.Windows.Forms.TabPage tabPageSpiralBevelGear2 = this.TabPageSpiralBevelGear;
			size = new System.Drawing.Size(716, 225);
			tabPageSpiralBevelGear2.Size = size;
			this.TabPageSpiralBevelGear.TabIndex = 3;
			this.TabPageSpiralBevelGear.Text = "Spiral Bevel Gear";
			this.TabPageSpiralBevelGear.UseVisualStyleBackColor = true;
			this.RadioButton1.AutoSize = true;
			System.Windows.Forms.RadioButton radioButton = this.RadioButton1;
			location = new System.Drawing.Point(362, 7);
			radioButton.Location = location;
			this.RadioButton1.Name = "RadioButton1";
			System.Windows.Forms.RadioButton radioButton2 = this.RadioButton1;
			size = new System.Drawing.Size(43, 17);
			radioButton2.Size = size;
			this.RadioButton1.TabIndex = 68;
			this.RadioButton1.Text = "Pair";
			this.RadioButton1.UseVisualStyleBackColor = true;
			this.RadioButton2.AutoSize = true;
			this.RadioButton2.Checked = true;
			System.Windows.Forms.RadioButton radioButton3 = this.RadioButton2;
			location = new System.Drawing.Point(185, 7);
			radioButton3.Location = location;
			this.RadioButton2.Name = "RadioButton2";
			System.Windows.Forms.RadioButton radioButton4 = this.RadioButton2;
			size = new System.Drawing.Size(54, 17);
			radioButton4.Size = size;
			this.RadioButton2.TabIndex = 67;
			this.RadioButton2.TabStop = true;
			this.RadioButton2.Text = "Single";
			this.RadioButton2.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button buttonSpiralBevelGearPair = this.ButtonSpiralBevelGearPair;
			location = new System.Drawing.Point(573, 198);
			buttonSpiralBevelGearPair.Location = location;
			this.ButtonSpiralBevelGearPair.Name = "ButtonSpiralBevelGearPair";
			System.Windows.Forms.Button buttonSpiralBevelGearPair2 = this.ButtonSpiralBevelGearPair;
			size = new System.Drawing.Size(75, 23);
			buttonSpiralBevelGearPair2.Size = size;
			this.ButtonSpiralBevelGearPair.TabIndex = 65;
			this.ButtonSpiralBevelGearPair.Text = "Ok";
			this.ButtonSpiralBevelGearPair.UseVisualStyleBackColor = true;
			this.ButtonSpiralBevelGearPair.Visible = false;
			System.Windows.Forms.TextBox textBoxHelixAngle = this.TextBoxHelixAngle;
			location = new System.Drawing.Point(166, 163);
			textBoxHelixAngle.Location = location;
			this.TextBoxHelixAngle.Name = "TextBoxHelixAngle";
			System.Windows.Forms.TextBox textBoxHelixAngle2 = this.TextBoxHelixAngle;
			size = new System.Drawing.Size(100, 20);
			textBoxHelixAngle2.Size = size;
			this.TextBoxHelixAngle.TabIndex = 63;
			this.TextBoxHelixAngle.Text = "20";
			this.LabelHelixAngle.AutoSize = true;
			System.Windows.Forms.Label labelHelixAngle = this.LabelHelixAngle;
			location = new System.Drawing.Point(67, 166);
			labelHelixAngle.Location = location;
			this.LabelHelixAngle.Name = "LabelHelixAngle";
			System.Windows.Forms.Label labelHelixAngle2 = this.LabelHelixAngle;
			size = new System.Drawing.Size(87, 13);
			labelHelixAngle2.Size = size;
			this.LabelHelixAngle.TabIndex = 62;
			this.LabelHelixAngle.Text = "Helix Angle (deg)";
			this.ComboBoxSpiralBevelDirection.FormattingEnabled = true;
			this.ComboBoxSpiralBevelDirection.Items.AddRange(new object[2] { "Right Hand", "Left Hand" });
			System.Windows.Forms.ComboBox comboBoxSpiralBevelDirection = this.ComboBoxSpiralBevelDirection;
			location = new System.Drawing.Point(166, 194);
			comboBoxSpiralBevelDirection.Location = location;
			this.ComboBoxSpiralBevelDirection.Name = "ComboBoxSpiralBevelDirection";
			System.Windows.Forms.ComboBox comboBoxSpiralBevelDirection2 = this.ComboBoxSpiralBevelDirection;
			size = new System.Drawing.Size(100, 21);
			comboBoxSpiralBevelDirection2.Size = size;
			this.ComboBoxSpiralBevelDirection.TabIndex = 61;
			this.ComboBoxSpiralBevelDirection.Text = "Right Hand";
			this.LabelDirection.AutoSize = true;
			System.Windows.Forms.Label labelDirection = this.LabelDirection;
			location = new System.Drawing.Point(103, 203);
			labelDirection.Location = location;
			this.LabelDirection.Name = "LabelDirection";
			System.Windows.Forms.Label labelDirection2 = this.LabelDirection;
			size = new System.Drawing.Size(49, 13);
			labelDirection2.Size = size;
			this.LabelDirection.TabIndex = 60;
			this.LabelDirection.Text = "Direction";
			this.LabelLengthOfTteeth.AutoSize = true;
			System.Windows.Forms.Label labelLengthOfTteeth = this.LabelLengthOfTteeth;
			location = new System.Drawing.Point(54, 139);
			labelLengthOfTteeth.Location = location;
			this.LabelLengthOfTteeth.Name = "LabelLengthOfTteeth";
			System.Windows.Forms.Label labelLengthOfTteeth2 = this.LabelLengthOfTteeth;
			size = new System.Drawing.Size(104, 13);
			labelLengthOfTteeth2.Size = size;
			this.LabelLengthOfTteeth.TabIndex = 57;
			this.LabelLengthOfTteeth.Text = "Length of teeth (mm)";
			System.Windows.Forms.TextBox textBoxSpiralBevelLT = this.TextBoxSpiralBevelLT;
			location = new System.Drawing.Point(166, 132);
			textBoxSpiralBevelLT.Location = location;
			this.TextBoxSpiralBevelLT.Name = "TextBoxSpiralBevelLT";
			System.Windows.Forms.TextBox textBoxSpiralBevelLT2 = this.TextBoxSpiralBevelLT;
			size = new System.Drawing.Size(100, 20);
			textBoxSpiralBevelLT2.Size = size;
			this.TextBoxSpiralBevelLT.TabIndex = 56;
			this.TextBoxSpiralBevelLT.Text = "20";
			this.LabelPressureAngle.AutoSize = true;
			System.Windows.Forms.Label labelPressureAngle = this.LabelPressureAngle;
			location = new System.Drawing.Point(54, 114);
			labelPressureAngle.Location = location;
			this.LabelPressureAngle.Name = "LabelPressureAngle";
			System.Windows.Forms.Label labelPressureAngle2 = this.LabelPressureAngle;
			size = new System.Drawing.Size(104, 13);
			labelPressureAngle2.Size = size;
			this.LabelPressureAngle.TabIndex = 55;
			this.LabelPressureAngle.Text = "Pressure angle (deg)";
			System.Windows.Forms.TextBox textBoxSpiralBevelPA = this.TextBoxSpiralBevelPA;
			location = new System.Drawing.Point(166, 108);
			textBoxSpiralBevelPA.Location = location;
			this.TextBoxSpiralBevelPA.Name = "TextBoxSpiralBevelPA";
			System.Windows.Forms.TextBox textBoxSpiralBevelPA2 = this.TextBoxSpiralBevelPA;
			size = new System.Drawing.Size(100, 20);
			textBoxSpiralBevelPA2.Size = size;
			this.TextBoxSpiralBevelPA.TabIndex = 54;
			this.TextBoxSpiralBevelPA.Text = "20";
			System.Windows.Forms.Button buttonSpiralBevel = this.ButtonSpiralBevel;
			location = new System.Drawing.Point(573, 198);
			buttonSpiralBevel.Location = location;
			this.ButtonSpiralBevel.Name = "ButtonSpiralBevel";
			System.Windows.Forms.Button buttonSpiralBevel2 = this.ButtonSpiralBevel;
			size = new System.Drawing.Size(75, 23);
			buttonSpiralBevel2.Size = size;
			this.ButtonSpiralBevel.TabIndex = 52;
			this.ButtonSpiralBevel.Text = "Ok";
			this.ButtonSpiralBevel.UseVisualStyleBackColor = true;
			this.LabelBoxSpiralBevelZ2.AutoSize = true;
			System.Windows.Forms.Label labelBoxSpiralBevelZ = this.LabelBoxSpiralBevelZ2;
			location = new System.Drawing.Point(67, 88);
			labelBoxSpiralBevelZ.Location = location;
			this.LabelBoxSpiralBevelZ2.Name = "LabelBoxSpiralBevelZ2";
			System.Windows.Forms.Label labelBoxSpiralBevelZ2 = this.LabelBoxSpiralBevelZ2;
			size = new System.Drawing.Size(91, 13);
			labelBoxSpiralBevelZ2.Size = size;
			this.LabelBoxSpiralBevelZ2.TabIndex = 51;
			this.LabelBoxSpiralBevelZ2.Text = "Z2 (Driven Teeth)";
			System.Windows.Forms.TextBox textBoxBoxSpiralBevelZ = this.TextBoxBoxSpiralBevelZ2;
			location = new System.Drawing.Point(164, 81);
			textBoxBoxSpiralBevelZ.Location = location;
			this.TextBoxBoxSpiralBevelZ2.Name = "TextBoxBoxSpiralBevelZ2";
			System.Windows.Forms.TextBox textBoxBoxSpiralBevelZ2 = this.TextBoxBoxSpiralBevelZ2;
			size = new System.Drawing.Size(100, 20);
			textBoxBoxSpiralBevelZ2.Size = size;
			this.TextBoxBoxSpiralBevelZ2.TabIndex = 50;
			this.TextBoxBoxSpiralBevelZ2.Text = "15";
			this.LabelBoxSpiralBevelZ1.AutoSize = true;
			System.Windows.Forms.Label labelBoxSpiralBevelZ3 = this.LabelBoxSpiralBevelZ1;
			location = new System.Drawing.Point(67, 63);
			labelBoxSpiralBevelZ3.Location = location;
			this.LabelBoxSpiralBevelZ1.Name = "LabelBoxSpiralBevelZ1";
			System.Windows.Forms.Label labelBoxSpiralBevelZ4 = this.LabelBoxSpiralBevelZ1;
			size = new System.Drawing.Size(85, 13);
			labelBoxSpiralBevelZ4.Size = size;
			this.LabelBoxSpiralBevelZ1.TabIndex = 49;
			this.LabelBoxSpiralBevelZ1.Text = "Z1(Driver Teeth)";
			System.Windows.Forms.TextBox textBoxBoxSpiralBevelZ3 = this.TextBoxBoxSpiralBevelZ1;
			location = new System.Drawing.Point(164, 56);
			textBoxBoxSpiralBevelZ3.Location = location;
			this.TextBoxBoxSpiralBevelZ1.Name = "TextBoxBoxSpiralBevelZ1";
			System.Windows.Forms.TextBox textBoxBoxSpiralBevelZ4 = this.TextBoxBoxSpiralBevelZ1;
			size = new System.Drawing.Size(100, 20);
			textBoxBoxSpiralBevelZ4.Size = size;
			this.TextBoxBoxSpiralBevelZ1.TabIndex = 48;
			this.TextBoxBoxSpiralBevelZ1.Text = "21";
			this.LabelSpiralBevelm.AutoSize = true;
			System.Windows.Forms.Label labelSpiralBevelm = this.LabelSpiralBevelm;
			location = new System.Drawing.Point(78, 33);
			labelSpiralBevelm.Location = location;
			this.LabelSpiralBevelm.Name = "LabelSpiralBevelm";
			System.Windows.Forms.Label labelSpiralBevelm2 = this.LabelSpiralBevelm;
			size = new System.Drawing.Size(56, 13);
			labelSpiralBevelm2.Size = size;
			this.LabelSpiralBevelm.TabIndex = 47;
			this.LabelSpiralBevelm.Text = "m(Module)";
			System.Windows.Forms.TextBox textBoxSpiralBevelm = this.TextBoxSpiralBevelm;
			location = new System.Drawing.Point(164, 30);
			textBoxSpiralBevelm.Location = location;
			this.TextBoxSpiralBevelm.Name = "TextBoxSpiralBevelm";
			System.Windows.Forms.TextBox textBoxSpiralBevelm2 = this.TextBoxSpiralBevelm;
			size = new System.Drawing.Size(100, 20);
			textBoxSpiralBevelm2.Size = size;
			this.TextBoxSpiralBevelm.TabIndex = 46;
			this.TextBoxSpiralBevelm.Text = "5";
			this.PictureBoxSpiralBevelGearPair.Image = (System.Drawing.Image)resources.GetObject("PictureBoxSpiralBevelGearPair.Image");
			System.Windows.Forms.PictureBox pictureBoxSpiralBevelGearPair = this.PictureBoxSpiralBevelGearPair;
			location = new System.Drawing.Point(518, 14);
			pictureBoxSpiralBevelGearPair.Location = location;
			this.PictureBoxSpiralBevelGearPair.Name = "PictureBoxSpiralBevelGearPair";
			System.Windows.Forms.PictureBox pictureBoxSpiralBevelGearPair2 = this.PictureBoxSpiralBevelGearPair;
			size = new System.Drawing.Size(167, 169);
			pictureBoxSpiralBevelGearPair2.Size = size;
			this.PictureBoxSpiralBevelGearPair.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBoxSpiralBevelGearPair.TabIndex = 66;
			this.PictureBoxSpiralBevelGearPair.TabStop = false;
			this.PictureBoxSpiralBevelGearPair.Visible = false;
			this.PictureBox18.Image = (System.Drawing.Image)resources.GetObject("PictureBox18.Image");
			System.Windows.Forms.PictureBox pictureBox9 = this.PictureBox18;
			location = new System.Drawing.Point(518, 14);
			pictureBox9.Location = location;
			this.PictureBox18.Name = "PictureBox18";
			System.Windows.Forms.PictureBox pictureBox10 = this.PictureBox18;
			size = new System.Drawing.Size(167, 169);
			pictureBox10.Size = size;
			this.PictureBox18.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox18.TabIndex = 58;
			this.PictureBox18.TabStop = false;
			this.TabPageRack.Controls.Add(this.RadioButtonRackAndPinion);
			this.TabPageRack.Controls.Add(this.RadioButtonRack);
			this.TabPageRack.Controls.Add(this.ButtonRackAndPinion);
			this.TabPageRack.Controls.Add(this.LabelRackZ1);
			this.TabPageRack.Controls.Add(this.TextBoxRackZ1);
			this.TabPageRack.Controls.Add(this.LabelRackThick);
			this.TabPageRack.Controls.Add(this.TextBoxRackThick);
			this.TabPageRack.Controls.Add(this.LabelRackN);
			this.TabPageRack.Controls.Add(this.TextBoxRackN);
			this.TabPageRack.Controls.Add(this.LabelRackm);
			this.TabPageRack.Controls.Add(this.TextBoxRackm);
			this.TabPageRack.Controls.Add(this.ButtonRack);
			this.TabPageRack.Controls.Add(this.PictureBoxRackAndPinion);
			this.TabPageRack.Controls.Add(this.PictureBox5);
			System.Windows.Forms.TabPage tabPageRack = this.TabPageRack;
			location = new System.Drawing.Point(104, 4);
			tabPageRack.Location = location;
			this.TabPageRack.Name = "TabPageRack";
			System.Windows.Forms.TabPage tabPageRack2 = this.TabPageRack;
			size = new System.Drawing.Size(716, 225);
			tabPageRack2.Size = size;
			this.TabPageRack.TabIndex = 5;
			this.TabPageRack.Text = "Rack&Pinion";
			this.TabPageRack.UseVisualStyleBackColor = true;
			this.RadioButtonRackAndPinion.AutoSize = true;
			System.Windows.Forms.RadioButton radioButtonRackAndPinion = this.RadioButtonRackAndPinion;
			location = new System.Drawing.Point(380, 20);
			radioButtonRackAndPinion.Location = location;
			this.RadioButtonRackAndPinion.Name = "RadioButtonRackAndPinion";
			System.Windows.Forms.RadioButton radioButtonRackAndPinion2 = this.RadioButtonRackAndPinion;
			size = new System.Drawing.Size(105, 17);
			radioButtonRackAndPinion2.Size = size;
			this.RadioButtonRackAndPinion.TabIndex = 70;
			this.RadioButtonRackAndPinion.Text = "Rack And Pinion";
			this.RadioButtonRackAndPinion.UseVisualStyleBackColor = true;
			this.RadioButtonRack.AutoSize = true;
			this.RadioButtonRack.Checked = true;
			System.Windows.Forms.RadioButton radioButtonRack = this.RadioButtonRack;
			location = new System.Drawing.Point(203, 20);
			radioButtonRack.Location = location;
			this.RadioButtonRack.Name = "RadioButtonRack";
			System.Windows.Forms.RadioButton radioButtonRack2 = this.RadioButtonRack;
			size = new System.Drawing.Size(51, 17);
			radioButtonRack2.Size = size;
			this.RadioButtonRack.TabIndex = 69;
			this.RadioButtonRack.TabStop = true;
			this.RadioButtonRack.Text = "Rack";
			this.RadioButtonRack.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button buttonRackAndPinion = this.ButtonRackAndPinion;
			location = new System.Drawing.Point(593, 181);
			buttonRackAndPinion.Location = location;
			this.ButtonRackAndPinion.Name = "ButtonRackAndPinion";
			System.Windows.Forms.Button buttonRackAndPinion2 = this.ButtonRackAndPinion;
			size = new System.Drawing.Size(75, 23);
			buttonRackAndPinion2.Size = size;
			this.ButtonRackAndPinion.TabIndex = 56;
			this.ButtonRackAndPinion.Text = "Ok";
			this.ButtonRackAndPinion.UseVisualStyleBackColor = true;
			this.ButtonRackAndPinion.Visible = false;
			this.LabelRackZ1.AutoSize = true;
			System.Windows.Forms.Label labelRackZ = this.LabelRackZ1;
			location = new System.Drawing.Point(80, 95);
			labelRackZ.Location = location;
			this.LabelRackZ1.Name = "LabelRackZ1";
			System.Windows.Forms.Label labelRackZ2 = this.LabelRackZ1;
			size = new System.Drawing.Size(63, 13);
			labelRackZ2.Size = size;
			this.LabelRackZ1.TabIndex = 54;
			this.LabelRackZ1.Text = "Pinion teeth";
			System.Windows.Forms.TextBox textBoxRackZ = this.TextBoxRackZ1;
			location = new System.Drawing.Point(181, 88);
			textBoxRackZ.Location = location;
			this.TextBoxRackZ1.Name = "TextBoxRackZ1";
			System.Windows.Forms.TextBox textBoxRackZ2 = this.TextBoxRackZ1;
			size = new System.Drawing.Size(100, 20);
			textBoxRackZ2.Size = size;
			this.TextBoxRackZ1.TabIndex = 53;
			this.TextBoxRackZ1.Text = "15";
			this.LabelRackThick.AutoSize = true;
			System.Windows.Forms.Label labelRackThick = this.LabelRackThick;
			location = new System.Drawing.Point(80, 145);
			labelRackThick.Location = location;
			this.LabelRackThick.Name = "LabelRackThick";
			System.Windows.Forms.Label labelRackThick2 = this.LabelRackThick;
			size = new System.Drawing.Size(89, 13);
			labelRackThick2.Size = size;
			this.LabelRackThick.TabIndex = 51;
			this.LabelRackThick.Text = "Thick(Thickness)";
			System.Windows.Forms.TextBox textBoxRackThick = this.TextBoxRackThick;
			location = new System.Drawing.Point(181, 138);
			textBoxRackThick.Location = location;
			this.TextBoxRackThick.Name = "TextBoxRackThick";
			System.Windows.Forms.TextBox textBoxRackThick2 = this.TextBoxRackThick;
			size = new System.Drawing.Size(100, 20);
			textBoxRackThick2.Size = size;
			this.TextBoxRackThick.TabIndex = 50;
			this.TextBoxRackThick.Text = "15";
			this.LabelRackN.AutoSize = true;
			System.Windows.Forms.Label labelRackN = this.LabelRackN;
			location = new System.Drawing.Point(80, 119);
			labelRackN.Location = location;
			this.LabelRackN.Name = "LabelRackN";
			System.Windows.Forms.Label labelRackN2 = this.LabelRackN;
			size = new System.Drawing.Size(97, 13);
			labelRackN2.Size = size;
			this.LabelRackN.TabIndex = 49;
			this.LabelRackN.Text = "N(Number of teeth)";
			System.Windows.Forms.TextBox textBoxRackN = this.TextBoxRackN;
			location = new System.Drawing.Point(181, 112);
			textBoxRackN.Location = location;
			this.TextBoxRackN.Name = "TextBoxRackN";
			System.Windows.Forms.TextBox textBoxRackN2 = this.TextBoxRackN;
			size = new System.Drawing.Size(100, 20);
			textBoxRackN2.Size = size;
			this.TextBoxRackN.TabIndex = 48;
			this.TextBoxRackN.Text = "20";
			this.LabelRackm.AutoSize = true;
			System.Windows.Forms.Label labelRackm = this.LabelRackm;
			location = new System.Drawing.Point(80, 69);
			labelRackm.Location = location;
			this.LabelRackm.Name = "LabelRackm";
			System.Windows.Forms.Label labelRackm2 = this.LabelRackm;
			size = new System.Drawing.Size(56, 13);
			labelRackm2.Size = size;
			this.LabelRackm.TabIndex = 46;
			this.LabelRackm.Text = "m(Module)";
			System.Windows.Forms.TextBox textBoxRackm = this.TextBoxRackm;
			location = new System.Drawing.Point(181, 62);
			textBoxRackm.Location = location;
			this.TextBoxRackm.Name = "TextBoxRackm";
			System.Windows.Forms.TextBox textBoxRackm2 = this.TextBoxRackm;
			size = new System.Drawing.Size(100, 20);
			textBoxRackm2.Size = size;
			this.TextBoxRackm.TabIndex = 45;
			this.TextBoxRackm.Text = "3";
			System.Windows.Forms.Button buttonRack = this.ButtonRack;
			location = new System.Drawing.Point(593, 181);
			buttonRack.Location = location;
			this.ButtonRack.Name = "ButtonRack";
			System.Windows.Forms.Button buttonRack2 = this.ButtonRack;
			size = new System.Drawing.Size(75, 23);
			buttonRack2.Size = size;
			this.ButtonRack.TabIndex = 44;
			this.ButtonRack.Text = "Ok";
			this.ButtonRack.UseVisualStyleBackColor = true;
			this.PictureBoxRackAndPinion.Image = (System.Drawing.Image)resources.GetObject("PictureBoxRackAndPinion.Image");
			System.Windows.Forms.PictureBox pictureBoxRackAndPinion = this.PictureBoxRackAndPinion;
			location = new System.Drawing.Point(568, 34);
			pictureBoxRackAndPinion.Location = location;
			this.PictureBoxRackAndPinion.Name = "PictureBoxRackAndPinion";
			System.Windows.Forms.PictureBox pictureBoxRackAndPinion2 = this.PictureBoxRackAndPinion;
			size = new System.Drawing.Size(125, 120);
			pictureBoxRackAndPinion2.Size = size;
			this.PictureBoxRackAndPinion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBoxRackAndPinion.TabIndex = 57;
			this.PictureBoxRackAndPinion.TabStop = false;
			this.PictureBoxRackAndPinion.Visible = false;
			this.PictureBox5.Image = (System.Drawing.Image)resources.GetObject("PictureBox5.Image");
			System.Windows.Forms.PictureBox pictureBox11 = this.PictureBox5;
			location = new System.Drawing.Point(568, 34);
			pictureBox11.Location = location;
			this.PictureBox5.Name = "PictureBox5";
			System.Windows.Forms.PictureBox pictureBox12 = this.PictureBox5;
			size = new System.Drawing.Size(125, 120);
			pictureBox12.Size = size;
			this.PictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox5.TabIndex = 47;
			this.PictureBox5.TabStop = false;
			this.TabPageWormGear.Controls.Add(this.Label34);
			this.TabPageWormGear.Controls.Add(this.TextBoxWheelZ);
			this.TabPageWormGear.Controls.Add(this.lableWormNW);
			this.TabPageWormGear.Controls.Add(this.TextBoxWormNW);
			this.TabPageWormGear.Controls.Add(this.LabelSpureGearThick);
			this.TabPageWormGear.Controls.Add(this.TextBoxWheelThick);
			this.TabPageWormGear.Controls.Add(this.LabelSpureGearZ);
			this.TabPageWormGear.Controls.Add(this.TextBoxSpureGearZ);
			this.TabPageWormGear.Controls.Add(this.LabelWormD);
			this.TabPageWormGear.Controls.Add(this.TextBoxWormD);
			this.TabPageWormGear.Controls.Add(this.LabelWormN);
			this.TabPageWormGear.Controls.Add(this.TextBoxWormN);
			this.TabPageWormGear.Controls.Add(this.LabelWormm);
			this.TabPageWormGear.Controls.Add(this.TextBoxWormm);
			this.TabPageWormGear.Controls.Add(this.ButtonWorm);
			this.TabPageWormGear.Controls.Add(this.PictureBox6);
			System.Windows.Forms.TabPage tabPageWormGear = this.TabPageWormGear;
			location = new System.Drawing.Point(104, 4);
			tabPageWormGear.Location = location;
			this.TabPageWormGear.Name = "TabPageWormGear";
			System.Windows.Forms.TabPage tabPageWormGear2 = this.TabPageWormGear;
			size = new System.Drawing.Size(716, 225);
			tabPageWormGear2.Size = size;
			this.TabPageWormGear.TabIndex = 6;
			this.TabPageWormGear.Text = "Worm Gear";
			this.TabPageWormGear.UseVisualStyleBackColor = true;
			this.Label34.AutoSize = true;
			System.Windows.Forms.Label label13 = this.Label34;
			location = new System.Drawing.Point(30, 69);
			label13.Location = location;
			this.Label34.Name = "Label34";
			System.Windows.Forms.Label label14 = this.Label34;
			size = new System.Drawing.Size(135, 13);
			label14.Size = size;
			this.Label34.TabIndex = 77;
			this.Label34.Text = "N(Number of Wheel Teeth)";
			System.Windows.Forms.TextBox textBoxWheelZ = this.TextBoxWheelZ;
			location = new System.Drawing.Point(174, 63);
			textBoxWheelZ.Location = location;
			this.TextBoxWheelZ.Name = "TextBoxWheelZ";
			System.Windows.Forms.TextBox textBoxWheelZ2 = this.TextBoxWheelZ;
			size = new System.Drawing.Size(100, 20);
			textBoxWheelZ2.Size = size;
			this.TextBoxWheelZ.TabIndex = 76;
			this.TextBoxWheelZ.Text = "20";
			this.lableWormNW.AutoSize = true;
			System.Windows.Forms.Label label15 = this.lableWormNW;
			location = new System.Drawing.Point(30, 99);
			label15.Location = location;
			this.lableWormNW.Name = "lableWormNW";
			System.Windows.Forms.Label label16 = this.lableWormNW;
			size = new System.Drawing.Size(92, 13);
			label16.Size = size;
			this.lableWormNW.TabIndex = 75;
			this.lableWormNW.Text = "N(Number of way)";
			System.Windows.Forms.TextBox textBoxWormNW = this.TextBoxWormNW;
			location = new System.Drawing.Point(174, 92);
			textBoxWormNW.Location = location;
			this.TextBoxWormNW.Name = "TextBoxWormNW";
			System.Windows.Forms.TextBox textBoxWormNW2 = this.TextBoxWormNW;
			size = new System.Drawing.Size(100, 20);
			textBoxWormNW2.Size = size;
			this.TextBoxWormNW.TabIndex = 74;
			this.TextBoxWormNW.Text = "1";
			this.LabelSpureGearThick.AutoSize = true;
			System.Windows.Forms.Label labelSpureGearThick = this.LabelSpureGearThick;
			location = new System.Drawing.Point(32, 181);
			labelSpureGearThick.Location = location;
			this.LabelSpureGearThick.Name = "LabelSpureGearThick";
			System.Windows.Forms.Label labelSpureGearThick2 = this.LabelSpureGearThick;
			size = new System.Drawing.Size(90, 13);
			labelSpureGearThick2.Size = size;
			this.LabelSpureGearThick.TabIndex = 66;
			this.LabelSpureGearThick.Text = "Wheel Thickness";
			this.LabelSpureGearThick.Visible = false;
			System.Windows.Forms.TextBox textBoxWheelThick = this.TextBoxWheelThick;
			location = new System.Drawing.Point(174, 174);
			textBoxWheelThick.Location = location;
			this.TextBoxWheelThick.Name = "TextBoxWheelThick";
			System.Windows.Forms.TextBox textBoxWheelThick2 = this.TextBoxWheelThick;
			size = new System.Drawing.Size(100, 20);
			textBoxWheelThick2.Size = size;
			this.TextBoxWheelThick.TabIndex = 65;
			this.TextBoxWheelThick.Text = "8.3";
			this.TextBoxWheelThick.Visible = false;
			this.LabelSpureGearZ.AutoSize = true;
			System.Windows.Forms.Label labelSpureGearZ = this.LabelSpureGearZ;
			location = new System.Drawing.Point(30, 151);
			labelSpureGearZ.Location = location;
			this.LabelSpureGearZ.Name = "LabelSpureGearZ";
			System.Windows.Forms.Label labelSpureGearZ2 = this.LabelSpureGearZ;
			size = new System.Drawing.Size(117, 13);
			labelSpureGearZ2.Size = size;
			this.LabelSpureGearZ.TabIndex = 63;
			this.LabelSpureGearZ.Text = "Nomber of Wheel teeth";
			this.LabelSpureGearZ.Visible = false;
			System.Windows.Forms.TextBox textBoxSpureGearZ = this.TextBoxSpureGearZ;
			location = new System.Drawing.Point(174, 148);
			textBoxSpureGearZ.Location = location;
			this.TextBoxSpureGearZ.Name = "TextBoxSpureGearZ";
			System.Windows.Forms.TextBox textBoxSpureGearZ2 = this.TextBoxSpureGearZ;
			size = new System.Drawing.Size(100, 20);
			textBoxSpureGearZ2.Size = size;
			this.TextBoxSpureGearZ.TabIndex = 62;
			this.TextBoxSpureGearZ.Text = "15";
			this.TextBoxSpureGearZ.Visible = false;
			this.LabelWormD.AutoSize = true;
			System.Windows.Forms.Label labelWormD = this.LabelWormD;
			location = new System.Drawing.Point(29, 122);
			labelWormD.Location = location;
			this.LabelWormD.Name = "LabelWormD";
			System.Windows.Forms.Label labelWormD2 = this.LabelWormD;
			size = new System.Drawing.Size(63, 13);
			labelWormD2.Size = size;
			this.LabelWormD.TabIndex = 59;
			this.LabelWormD.Text = "D(Diameter)";
			System.Windows.Forms.TextBox textBoxWormD = this.TextBoxWormD;
			location = new System.Drawing.Point(174, 115);
			textBoxWormD.Location = location;
			this.TextBoxWormD.Name = "TextBoxWormD";
			System.Windows.Forms.TextBox textBoxWormD2 = this.TextBoxWormD;
			size = new System.Drawing.Size(100, 20);
			textBoxWormD2.Size = size;
			this.TextBoxWormD.TabIndex = 58;
			this.TextBoxWormD.Text = "25";
			this.LabelWormN.AutoSize = true;
			System.Windows.Forms.Label labelWormN = this.LabelWormN;
			location = new System.Drawing.Point(29, 43);
			labelWormN.Location = location;
			this.LabelWormN.Name = "LabelWormN";
			System.Windows.Forms.Label labelWormN2 = this.LabelWormN;
			size = new System.Drawing.Size(132, 13);
			labelWormN2.Size = size;
			this.LabelWormN.TabIndex = 57;
			this.LabelWormN.Text = "N(Number of Worm Teeth)";
			System.Windows.Forms.TextBox textBoxWormN = this.TextBoxWormN;
			location = new System.Drawing.Point(174, 36);
			textBoxWormN.Location = location;
			this.TextBoxWormN.Name = "TextBoxWormN";
			System.Windows.Forms.TextBox textBoxWormN2 = this.TextBoxWormN;
			size = new System.Drawing.Size(100, 20);
			textBoxWormN2.Size = size;
			this.TextBoxWormN.TabIndex = 56;
			this.TextBoxWormN.Text = "6.5";
			this.LabelWormm.AutoSize = true;
			System.Windows.Forms.Label labelWormm = this.LabelWormm;
			location = new System.Drawing.Point(29, 19);
			labelWormm.Location = location;
			this.LabelWormm.Name = "LabelWormm";
			System.Windows.Forms.Label labelWormm2 = this.LabelWormm;
			size = new System.Drawing.Size(56, 13);
			labelWormm2.Size = size;
			this.LabelWormm.TabIndex = 54;
			this.LabelWormm.Text = "m(Module)";
			System.Windows.Forms.TextBox textBoxWormm = this.TextBoxWormm;
			location = new System.Drawing.Point(174, 12);
			textBoxWormm.Location = location;
			this.TextBoxWormm.Name = "TextBoxWormm";
			System.Windows.Forms.TextBox textBoxWormm2 = this.TextBoxWormm;
			size = new System.Drawing.Size(100, 20);
			textBoxWormm2.Size = size;
			this.TextBoxWormm.TabIndex = 53;
			this.TextBoxWormm.Text = "1.25";
			System.Windows.Forms.Button buttonWorm = this.ButtonWorm;
			location = new System.Drawing.Point(598, 181);
			buttonWorm.Location = location;
			this.ButtonWorm.Name = "ButtonWorm";
			System.Windows.Forms.Button buttonWorm2 = this.ButtonWorm;
			size = new System.Drawing.Size(75, 23);
			buttonWorm2.Size = size;
			this.ButtonWorm.TabIndex = 52;
			this.ButtonWorm.Text = "Ok";
			this.ButtonWorm.UseVisualStyleBackColor = true;
			this.PictureBox6.Image = (System.Drawing.Image)resources.GetObject("PictureBox6.Image");
			System.Windows.Forms.PictureBox pictureBox13 = this.PictureBox6;
			location = new System.Drawing.Point(569, 19);
			pictureBox13.Location = location;
			this.PictureBox6.Name = "PictureBox6";
			System.Windows.Forms.PictureBox pictureBox14 = this.PictureBox6;
			size = new System.Drawing.Size(125, 120);
			pictureBox14.Size = size;
			this.PictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox6.TabIndex = 55;
			this.PictureBox6.TabStop = false;
			this.TabPageBearing.Controls.Add(this.TabControlBearing);
			System.Windows.Forms.TabPage tabPageBearing = this.TabPageBearing;
			location = new System.Drawing.Point(4, 22);
			tabPageBearing.Location = location;
			this.TabPageBearing.Name = "TabPageBearing";
			System.Windows.Forms.TabPage tabPageBearing2 = this.TabPageBearing;
			padding = new System.Windows.Forms.Padding(3);
			tabPageBearing2.Padding = padding;
			System.Windows.Forms.TabPage tabPageBearing3 = this.TabPageBearing;
			size = new System.Drawing.Size(884, 242);
			tabPageBearing3.Size = size;
			this.TabPageBearing.TabIndex = 4;
			this.TabPageBearing.Text = "Bearing";
			this.TabPageBearing.UseVisualStyleBackColor = true;
			this.TabControlBearing.Controls.Add(this.TabPageBallBearing);
			this.TabControlBearing.Controls.Add(this.TabPageRollerBearing);
			System.Windows.Forms.TabControl tabControlBearing = this.TabControlBearing;
			location = new System.Drawing.Point(3, 3);
			tabControlBearing.Location = location;
			this.TabControlBearing.Name = "TabControlBearing";
			this.TabControlBearing.SelectedIndex = 0;
			System.Windows.Forms.TabControl tabControlBearing2 = this.TabControlBearing;
			size = new System.Drawing.Size(878, 233);
			tabControlBearing2.Size = size;
			this.TabControlBearing.TabIndex = 1;
			this.TabPageBallBearing.Controls.Add(this.TabControlBallBearing);
			System.Windows.Forms.TabPage tabPageBallBearing = this.TabPageBallBearing;
			location = new System.Drawing.Point(4, 22);
			tabPageBallBearing.Location = location;
			this.TabPageBallBearing.Name = "TabPageBallBearing";
			System.Windows.Forms.TabPage tabPageBallBearing2 = this.TabPageBallBearing;
			padding = new System.Windows.Forms.Padding(3);
			tabPageBallBearing2.Padding = padding;
			System.Windows.Forms.TabPage tabPageBallBearing3 = this.TabPageBallBearing;
			size = new System.Drawing.Size(870, 207);
			tabPageBallBearing3.Size = size;
			this.TabPageBallBearing.TabIndex = 0;
			this.TabPageBallBearing.Text = "Ball Bearing";
			this.TabPageBallBearing.UseVisualStyleBackColor = true;
			this.TabControlBallBearing.Alignment = System.Windows.Forms.TabAlignment.Left;
			this.TabControlBallBearing.Controls.Add(this.TabPageDGBB);
			this.TabControlBallBearing.Controls.Add(this.TabPageACBB);
			this.TabControlBallBearing.Controls.Add(this.TabPageThBB);
			this.TabControlBallBearing.Controls.Add(this.TabPageDDTBB);
			this.TabControlBallBearing.Controls.Add(this.TabPageDRACBB);
			this.TabControlBallBearing.Controls.Add(this.TabPageSABB);
			this.TabControlBallBearing.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
			System.Windows.Forms.TabControl tabControlBallBearing = this.TabControlBallBearing;
			size = new System.Drawing.Size(30, 180);
			tabControlBallBearing.ItemSize = size;
			System.Windows.Forms.TabControl tabControlBallBearing2 = this.TabControlBallBearing;
			location = new System.Drawing.Point(6, 6);
			tabControlBallBearing2.Location = location;
			this.TabControlBallBearing.Multiline = true;
			this.TabControlBallBearing.Name = "TabControlBallBearing";
			this.TabControlBallBearing.SelectedIndex = 0;
			System.Windows.Forms.TabControl tabControlBallBearing3 = this.TabControlBallBearing;
			size = new System.Drawing.Size(858, 194);
			tabControlBallBearing3.Size = size;
			this.TabControlBallBearing.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
			this.TabControlBallBearing.TabIndex = 0;
			this.TabPageDGBB.Controls.Add(this.PictureBox11);
			this.TabPageDGBB.Controls.Add(this.ButtonDGBB);
			this.TabPageDGBB.Controls.Add(this.DataGridViewDeepGrooveBallBearing);
			System.Windows.Forms.TabPage tabPageDGBB = this.TabPageDGBB;
			location = new System.Drawing.Point(159, 4);
			tabPageDGBB.Location = location;
			this.TabPageDGBB.Name = "TabPageDGBB";
			System.Windows.Forms.TabPage tabPageDGBB2 = this.TabPageDGBB;
			padding = new System.Windows.Forms.Padding(3);
			tabPageDGBB2.Padding = padding;
			System.Windows.Forms.TabPage tabPageDGBB3 = this.TabPageDGBB;
			size = new System.Drawing.Size(653, 186);
			tabPageDGBB3.Size = size;
			this.TabPageDGBB.TabIndex = 0;
			this.TabPageDGBB.Text = "Deep Groove ";
			this.TabPageDGBB.UseVisualStyleBackColor = true;
			this.PictureBox11.Image = (System.Drawing.Image)resources.GetObject("PictureBox11.Image");
			System.Windows.Forms.PictureBox pictureBox15 = this.PictureBox11;
			location = new System.Drawing.Point(560, 6);
			pictureBox15.Location = location;
			this.PictureBox11.Name = "PictureBox11";
			System.Windows.Forms.PictureBox pictureBox16 = this.PictureBox11;
			size = new System.Drawing.Size(105, 86);
			pictureBox16.Size = size;
			this.PictureBox11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox11.TabIndex = 4;
			this.PictureBox11.TabStop = false;
			System.Windows.Forms.Button buttonDGBB = this.ButtonDGBB;
			location = new System.Drawing.Point(217, 134);
			buttonDGBB.Location = location;
			this.ButtonDGBB.Name = "ButtonDGBB";
			System.Windows.Forms.Button buttonDGBB2 = this.ButtonDGBB;
			size = new System.Drawing.Size(75, 23);
			buttonDGBB2.Size = size;
			this.ButtonDGBB.TabIndex = 3;
			this.ButtonDGBB.Text = "Create";
			this.ButtonDGBB.UseVisualStyleBackColor = true;
			this.DataGridViewDeepGrooveBallBearing.AllowUserToAddRows = false;
			this.DataGridViewDeepGrooveBallBearing.AllowUserToDeleteRows = false;
			this.DataGridViewDeepGrooveBallBearing.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewDeepGrooveBallBearing.Columns.AddRange(this.Type, this.DGBBInsideDiameter, this.DGBBOutsideDiameter, this.Width, this.Fillet);
			System.Windows.Forms.DataGridView dataGridViewDeepGrooveBallBearing = this.DataGridViewDeepGrooveBallBearing;
			location = new System.Drawing.Point(0, 6);
			dataGridViewDeepGrooveBallBearing.Location = location;
			this.DataGridViewDeepGrooveBallBearing.Name = "DataGridViewDeepGrooveBallBearing";
			this.DataGridViewDeepGrooveBallBearing.ReadOnly = true;
			System.Windows.Forms.DataGridView dataGridViewDeepGrooveBallBearing2 = this.DataGridViewDeepGrooveBallBearing;
			size = new System.Drawing.Size(549, 115);
			dataGridViewDeepGrooveBallBearing2.Size = size;
			this.DataGridViewDeepGrooveBallBearing.TabIndex = 1;
			this.Type.DataPropertyName = "Type";
			this.Type.HeaderText = "Type";
			this.Type.Name = "Type";
			this.Type.ReadOnly = true;
			this.DGBBInsideDiameter.HeaderText = "Inside Diameter";
			this.DGBBInsideDiameter.Name = "DGBBInsideDiameter";
			this.DGBBInsideDiameter.ReadOnly = true;
			this.DGBBOutsideDiameter.HeaderText = "Outside Diameter";
			this.DGBBOutsideDiameter.Name = "DGBBOutsideDiameter";
			this.DGBBOutsideDiameter.ReadOnly = true;
			this.Width.DataPropertyName = "Width";
			this.Width.HeaderText = "Width";
			this.Width.Name = "Width";
			this.Width.ReadOnly = true;
			this.Fillet.DataPropertyName = "Fillet";
			this.Fillet.HeaderText = "Fillet";
			this.Fillet.Name = "Fillet";
			this.Fillet.ReadOnly = true;
			this.TabPageACBB.Controls.Add(this.PictureBox12);
			this.TabPageACBB.Controls.Add(this.ButtonACBB);
			this.TabPageACBB.Controls.Add(this.DataGridViewACBB);
			System.Windows.Forms.TabPage tabPageACBB = this.TabPageACBB;
			location = new System.Drawing.Point(159, 4);
			tabPageACBB.Location = location;
			this.TabPageACBB.Name = "TabPageACBB";
			System.Windows.Forms.TabPage tabPageACBB2 = this.TabPageACBB;
			padding = new System.Windows.Forms.Padding(3);
			tabPageACBB2.Padding = padding;
			System.Windows.Forms.TabPage tabPageACBB3 = this.TabPageACBB;
			size = new System.Drawing.Size(653, 186);
			tabPageACBB3.Size = size;
			this.TabPageACBB.TabIndex = 1;
			this.TabPageACBB.Text = "Angular Contact";
			this.TabPageACBB.UseVisualStyleBackColor = true;
			this.PictureBox12.Image = (System.Drawing.Image)resources.GetObject("PictureBox12.Image");
			System.Windows.Forms.PictureBox pictureBox17 = this.PictureBox12;
			location = new System.Drawing.Point(541, 6);
			pictureBox17.Location = location;
			this.PictureBox12.Name = "PictureBox12";
			System.Windows.Forms.PictureBox pictureBox18 = this.PictureBox12;
			size = new System.Drawing.Size(127, 114);
			pictureBox18.Size = size;
			this.PictureBox12.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox12.TabIndex = 3;
			this.PictureBox12.TabStop = false;
			System.Windows.Forms.Button buttonACBB = this.ButtonACBB;
			location = new System.Drawing.Point(284, 139);
			buttonACBB.Location = location;
			this.ButtonACBB.Name = "ButtonACBB";
			System.Windows.Forms.Button buttonACBB2 = this.ButtonACBB;
			size = new System.Drawing.Size(75, 23);
			buttonACBB2.Size = size;
			this.ButtonACBB.TabIndex = 2;
			this.ButtonACBB.Text = "Create";
			this.ButtonACBB.UseVisualStyleBackColor = true;
			this.DataGridViewACBB.AllowUserToAddRows = false;
			this.DataGridViewACBB.AllowUserToDeleteRows = false;
			this.DataGridViewACBB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewACBB.Columns.AddRange(this.ACBBType, this.ACBBInsideDiameter, this.ACBBOutsideDiameter, this.ACBBWidth, this.ACBBFillet1, this.ACBBfillet2);
			System.Windows.Forms.DataGridView dataGridViewACBB = this.DataGridViewACBB;
			location = new System.Drawing.Point(0, 0);
			dataGridViewACBB.Location = location;
			this.DataGridViewACBB.Name = "DataGridViewACBB";
			this.DataGridViewACBB.ReadOnly = true;
			System.Windows.Forms.DataGridView dataGridViewACBB2 = this.DataGridViewACBB;
			size = new System.Drawing.Size(531, 136);
			dataGridViewACBB2.Size = size;
			this.DataGridViewACBB.TabIndex = 0;
			this.ACBBType.HeaderText = "Type";
			this.ACBBType.Name = "ACBBType";
			this.ACBBType.ReadOnly = true;
			this.ACBBInsideDiameter.HeaderText = "Inside Diameter";
			this.ACBBInsideDiameter.Name = "ACBBInsideDiameter";
			this.ACBBInsideDiameter.ReadOnly = true;
			this.ACBBOutsideDiameter.HeaderText = "Outside Diameter";
			this.ACBBOutsideDiameter.Name = "ACBBOutsideDiameter";
			this.ACBBOutsideDiameter.ReadOnly = true;
			this.ACBBWidth.HeaderText = "Width";
			this.ACBBWidth.Name = "ACBBWidth";
			this.ACBBWidth.ReadOnly = true;
			this.ACBBFillet1.HeaderText = "Fillet1";
			this.ACBBFillet1.Name = "ACBBFillet1";
			this.ACBBFillet1.ReadOnly = true;
			this.ACBBfillet2.HeaderText = "Fillet2";
			this.ACBBfillet2.Name = "ACBBfillet2";
			this.ACBBfillet2.ReadOnly = true;
			this.TabPageThBB.Controls.Add(this.PictureBox13);
			this.TabPageThBB.Controls.Add(this.ButtonThBB);
			this.TabPageThBB.Controls.Add(this.DataGridViewThBB);
			System.Windows.Forms.TabPage tabPageThBB = this.TabPageThBB;
			location = new System.Drawing.Point(159, 4);
			tabPageThBB.Location = location;
			this.TabPageThBB.Name = "TabPageThBB";
			System.Windows.Forms.TabPage tabPageThBB2 = this.TabPageThBB;
			size = new System.Drawing.Size(653, 186);
			tabPageThBB2.Size = size;
			this.TabPageThBB.TabIndex = 2;
			this.TabPageThBB.Text = "Thrust";
			this.TabPageThBB.UseVisualStyleBackColor = true;
			this.PictureBox13.Image = (System.Drawing.Image)resources.GetObject("PictureBox13.Image");
			System.Windows.Forms.PictureBox pictureBox19 = this.PictureBox13;
			location = new System.Drawing.Point(555, 3);
			pictureBox19.Location = location;
			this.PictureBox13.Name = "PictureBox13";
			System.Windows.Forms.PictureBox pictureBox20 = this.PictureBox13;
			size = new System.Drawing.Size(123, 110);
			pictureBox20.Size = size;
			this.PictureBox13.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox13.TabIndex = 3;
			this.PictureBox13.TabStop = false;
			System.Windows.Forms.Button buttonThBB = this.ButtonThBB;
			location = new System.Drawing.Point(269, 150);
			buttonThBB.Location = location;
			this.ButtonThBB.Name = "ButtonThBB";
			System.Windows.Forms.Button buttonThBB2 = this.ButtonThBB;
			size = new System.Drawing.Size(75, 23);
			buttonThBB2.Size = size;
			this.ButtonThBB.TabIndex = 1;
			this.ButtonThBB.Text = "Create";
			this.ButtonThBB.UseVisualStyleBackColor = true;
			this.DataGridViewThBB.AllowUserToAddRows = false;
			this.DataGridViewThBB.AllowUserToDeleteRows = false;
			this.DataGridViewThBB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewThBB.Columns.AddRange(this.ThBBType, this.ThBBInsidediameter, this.ThBBOutsideDiameter, this.ThBBWidth, this.ThBBFilletRadius, this.ThBBShaftRingInsideDiameter, this.ThBBShaftRingNominal);
			System.Windows.Forms.DataGridView dataGridViewThBB = this.DataGridViewThBB;
			location = new System.Drawing.Point(4, 4);
			dataGridViewThBB.Location = location;
			this.DataGridViewThBB.Name = "DataGridViewThBB";
			this.DataGridViewThBB.ReadOnly = true;
			System.Windows.Forms.DataGridView dataGridViewThBB2 = this.DataGridViewThBB;
			size = new System.Drawing.Size(548, 126);
			dataGridViewThBB2.Size = size;
			this.DataGridViewThBB.TabIndex = 0;
			this.ThBBType.HeaderText = "Type";
			this.ThBBType.Name = "ThBBType";
			this.ThBBType.ReadOnly = true;
			this.ThBBInsidediameter.HeaderText = "Inside Diameter";
			this.ThBBInsidediameter.Name = "ThBBInsidediameter";
			this.ThBBInsidediameter.ReadOnly = true;
			this.ThBBOutsideDiameter.HeaderText = "Outside Diameter";
			this.ThBBOutsideDiameter.Name = "ThBBOutsideDiameter";
			this.ThBBOutsideDiameter.ReadOnly = true;
			this.ThBBWidth.HeaderText = "Width";
			this.ThBBWidth.Name = "ThBBWidth";
			this.ThBBWidth.ReadOnly = true;
			this.ThBBFilletRadius.HeaderText = "Fillet Radius";
			this.ThBBFilletRadius.Name = "ThBBFilletRadius";
			this.ThBBFilletRadius.ReadOnly = true;
			this.ThBBShaftRingInsideDiameter.HeaderText = "Shaft Ring Inside Diameter";
			this.ThBBShaftRingInsideDiameter.Name = "ThBBShaftRingInsideDiameter";
			this.ThBBShaftRingInsideDiameter.ReadOnly = true;
			this.ThBBShaftRingNominal.HeaderText = "Shaft Ring Nominal";
			this.ThBBShaftRingNominal.Name = "ThBBShaftRingNominal";
			this.ThBBShaftRingNominal.ReadOnly = true;
			this.TabPageDDTBB.Controls.Add(this.PictureBox14);
			this.TabPageDDTBB.Controls.Add(this.DataGridViewDDTBB);
			this.TabPageDDTBB.Controls.Add(this.ButtonDDTBB);
			System.Windows.Forms.TabPage tabPageDDTBB = this.TabPageDDTBB;
			location = new System.Drawing.Point(159, 4);
			tabPageDDTBB.Location = location;
			this.TabPageDDTBB.Name = "TabPageDDTBB";
			System.Windows.Forms.TabPage tabPageDDTBB2 = this.TabPageDDTBB;
			padding = new System.Windows.Forms.Padding(3);
			tabPageDDTBB2.Padding = padding;
			System.Windows.Forms.TabPage tabPageDDTBB3 = this.TabPageDDTBB;
			size = new System.Drawing.Size(653, 186);
			tabPageDDTBB3.Size = size;
			this.TabPageDDTBB.TabIndex = 3;
			this.TabPageDDTBB.Text = "Double Direction Thrust";
			this.TabPageDDTBB.UseVisualStyleBackColor = true;
			this.PictureBox14.Image = (System.Drawing.Image)resources.GetObject("PictureBox14.Image");
			System.Windows.Forms.PictureBox pictureBox21 = this.PictureBox14;
			location = new System.Drawing.Point(550, 3);
			pictureBox21.Location = location;
			this.PictureBox14.Name = "PictureBox14";
			System.Windows.Forms.PictureBox pictureBox22 = this.PictureBox14;
			size = new System.Drawing.Size(118, 115);
			pictureBox22.Size = size;
			this.PictureBox14.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox14.TabIndex = 3;
			this.PictureBox14.TabStop = false;
			this.DataGridViewDDTBB.AllowUserToAddRows = false;
			this.DataGridViewDDTBB.AllowUserToDeleteRows = false;
			this.DataGridViewDDTBB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewDDTBB.Columns.AddRange(this.DDTBBType, this.DDTBBShaftRingInsideDiameter, this.DDTBBRingOutsideDiameter, this.DDTBBBearingHeight, this.DDTBBShaftRingHeight, this.DDTBBThroughRingNominal, this.DDTBBFillet1, this.DDTBBFillet2);
			System.Windows.Forms.DataGridView dataGridViewDDTBB = this.DataGridViewDDTBB;
			location = new System.Drawing.Point(3, 3);
			dataGridViewDDTBB.Location = location;
			this.DataGridViewDDTBB.Name = "DataGridViewDDTBB";
			this.DataGridViewDDTBB.ReadOnly = true;
			System.Windows.Forms.DataGridView dataGridViewDDTBB2 = this.DataGridViewDDTBB;
			size = new System.Drawing.Size(542, 119);
			dataGridViewDDTBB2.Size = size;
			this.DataGridViewDDTBB.TabIndex = 2;
			this.DDTBBType.HeaderText = "Type";
			this.DDTBBType.Name = "DDTBBType";
			this.DDTBBType.ReadOnly = true;
			this.DDTBBShaftRingInsideDiameter.HeaderText = "Shaft Ring Inside Diameter";
			this.DDTBBShaftRingInsideDiameter.Name = "DDTBBShaftRingInsideDiameter";
			this.DDTBBShaftRingInsideDiameter.ReadOnly = true;
			this.DDTBBRingOutsideDiameter.HeaderText = "Ring Outside Diameter";
			this.DDTBBRingOutsideDiameter.Name = "DDTBBRingOutsideDiameter";
			this.DDTBBRingOutsideDiameter.ReadOnly = true;
			this.DDTBBBearingHeight.HeaderText = "Bearing Height";
			this.DDTBBBearingHeight.Name = "DDTBBBearingHeight";
			this.DDTBBBearingHeight.ReadOnly = true;
			this.DDTBBShaftRingHeight.HeaderText = "Shaft Ring Height";
			this.DDTBBShaftRingHeight.Name = "DDTBBShaftRingHeight";
			this.DDTBBShaftRingHeight.ReadOnly = true;
			this.DDTBBThroughRingNominal.HeaderText = "Through Ring Nominal";
			this.DDTBBThroughRingNominal.Name = "DDTBBThroughRingNominal";
			this.DDTBBThroughRingNominal.ReadOnly = true;
			this.DDTBBFillet1.HeaderText = "Fillet1";
			this.DDTBBFillet1.Name = "DDTBBFillet1";
			this.DDTBBFillet1.ReadOnly = true;
			this.DDTBBFillet2.HeaderText = "Fillet2";
			this.DDTBBFillet2.Name = "DDTBBFillet2";
			this.DDTBBFillet2.ReadOnly = true;
			System.Windows.Forms.Button buttonDDTBB = this.ButtonDDTBB;
			location = new System.Drawing.Point(277, 152);
			buttonDDTBB.Location = location;
			this.ButtonDDTBB.Name = "ButtonDDTBB";
			System.Windows.Forms.Button buttonDDTBB2 = this.ButtonDDTBB;
			size = new System.Drawing.Size(75, 23);
			buttonDDTBB2.Size = size;
			this.ButtonDDTBB.TabIndex = 1;
			this.ButtonDDTBB.Text = "Create";
			this.ButtonDDTBB.UseVisualStyleBackColor = true;
			this.TabPageDRACBB.Controls.Add(this.PictureBox15);
			this.TabPageDRACBB.Controls.Add(this.DataGridViewDRACBB);
			this.TabPageDRACBB.Controls.Add(this.ButtonDRACBB);
			System.Windows.Forms.TabPage tabPageDRACBB = this.TabPageDRACBB;
			location = new System.Drawing.Point(159, 4);
			tabPageDRACBB.Location = location;
			this.TabPageDRACBB.Name = "TabPageDRACBB";
			System.Windows.Forms.TabPage tabPageDRACBB2 = this.TabPageDRACBB;
			size = new System.Drawing.Size(653, 186);
			tabPageDRACBB2.Size = size;
			this.TabPageDRACBB.TabIndex = 4;
			this.TabPageDRACBB.Text = "Double Row Angular Contact";
			this.TabPageDRACBB.UseVisualStyleBackColor = true;
			this.PictureBox15.Image = (System.Drawing.Image)resources.GetObject("PictureBox15.Image");
			System.Windows.Forms.PictureBox pictureBox23 = this.PictureBox15;
			location = new System.Drawing.Point(558, 15);
			pictureBox23.Location = location;
			this.PictureBox15.Name = "PictureBox15";
			System.Windows.Forms.PictureBox pictureBox24 = this.PictureBox15;
			size = new System.Drawing.Size(92, 118);
			pictureBox24.Size = size;
			this.PictureBox15.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox15.TabIndex = 3;
			this.PictureBox15.TabStop = false;
			this.DataGridViewDRACBB.AllowUserToAddRows = false;
			this.DataGridViewDRACBB.AllowUserToDeleteRows = false;
			this.DataGridViewDRACBB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewDRACBB.Columns.AddRange(this.DRACBBType, this.DRACBBInsideDiameter, this.DRACBBOutsideDiameter, this.DRACBBWidth, this.DRACBBFillet);
			System.Windows.Forms.DataGridView dataGridViewDRACBB = this.DataGridViewDRACBB;
			location = new System.Drawing.Point(4, 4);
			dataGridViewDRACBB.Location = location;
			this.DataGridViewDRACBB.Name = "DataGridViewDRACBB";
			this.DataGridViewDRACBB.ReadOnly = true;
			System.Windows.Forms.DataGridView dataGridViewDRACBB2 = this.DataGridViewDRACBB;
			size = new System.Drawing.Size(548, 139);
			dataGridViewDRACBB2.Size = size;
			this.DataGridViewDRACBB.TabIndex = 2;
			this.DRACBBType.HeaderText = "Type";
			this.DRACBBType.Name = "DRACBBType";
			this.DRACBBType.ReadOnly = true;
			this.DRACBBInsideDiameter.HeaderText = "Insdie Diameter";
			this.DRACBBInsideDiameter.Name = "DRACBBInsideDiameter";
			this.DRACBBInsideDiameter.ReadOnly = true;
			this.DRACBBOutsideDiameter.HeaderText = "Outside Diameter";
			this.DRACBBOutsideDiameter.Name = "DRACBBOutsideDiameter";
			this.DRACBBOutsideDiameter.ReadOnly = true;
			this.DRACBBWidth.HeaderText = "Width";
			this.DRACBBWidth.Name = "DRACBBWidth";
			this.DRACBBWidth.ReadOnly = true;
			this.DRACBBFillet.HeaderText = "Fillet";
			this.DRACBBFillet.Name = "DRACBBFillet";
			this.DRACBBFillet.ReadOnly = true;
			System.Windows.Forms.Button buttonDRACBB = this.ButtonDRACBB;
			location = new System.Drawing.Point(232, 149);
			buttonDRACBB.Location = location;
			this.ButtonDRACBB.Name = "ButtonDRACBB";
			System.Windows.Forms.Button buttonDRACBB2 = this.ButtonDRACBB;
			size = new System.Drawing.Size(75, 23);
			buttonDRACBB2.Size = size;
			this.ButtonDRACBB.TabIndex = 0;
			this.ButtonDRACBB.Text = "Create";
			this.ButtonDRACBB.UseVisualStyleBackColor = true;
			this.TabPageSABB.Controls.Add(this.PictureBox16);
			this.TabPageSABB.Controls.Add(this.ButtonSABB);
			this.TabPageSABB.Controls.Add(this.DataGridViewSABB);
			System.Windows.Forms.TabPage tabPageSABB = this.TabPageSABB;
			location = new System.Drawing.Point(159, 4);
			tabPageSABB.Location = location;
			this.TabPageSABB.Name = "TabPageSABB";
			System.Windows.Forms.TabPage tabPageSABB2 = this.TabPageSABB;
			padding = new System.Windows.Forms.Padding(3);
			tabPageSABB2.Padding = padding;
			System.Windows.Forms.TabPage tabPageSABB3 = this.TabPageSABB;
			size = new System.Drawing.Size(653, 186);
			tabPageSABB3.Size = size;
			this.TabPageSABB.TabIndex = 5;
			this.TabPageSABB.Text = "Self Aligning";
			this.TabPageSABB.UseVisualStyleBackColor = true;
			this.PictureBox16.Image = (System.Drawing.Image)resources.GetObject("PictureBox16.Image");
			System.Windows.Forms.PictureBox pictureBox25 = this.PictureBox16;
			location = new System.Drawing.Point(553, 16);
			pictureBox25.Location = location;
			this.PictureBox16.Name = "PictureBox16";
			System.Windows.Forms.PictureBox pictureBox26 = this.PictureBox16;
			size = new System.Drawing.Size(97, 106);
			pictureBox26.Size = size;
			this.PictureBox16.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox16.TabIndex = 3;
			this.PictureBox16.TabStop = false;
			System.Windows.Forms.Button buttonSABB = this.ButtonSABB;
			location = new System.Drawing.Point(262, 142);
			buttonSABB.Location = location;
			this.ButtonSABB.Name = "ButtonSABB";
			System.Windows.Forms.Button buttonSABB2 = this.ButtonSABB;
			size = new System.Drawing.Size(75, 23);
			buttonSABB2.Size = size;
			this.ButtonSABB.TabIndex = 1;
			this.ButtonSABB.Text = "Create";
			this.ButtonSABB.UseVisualStyleBackColor = true;
			this.DataGridViewSABB.AllowUserToAddRows = false;
			this.DataGridViewSABB.AllowUserToDeleteRows = false;
			this.DataGridViewSABB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewSABB.Columns.AddRange(this.SABBType, this.SABBInsideDiameter, this.SABBOutsideDiameter, this.SABBWidth, this.SABBFillet);
			System.Windows.Forms.DataGridView dataGridViewSABB = this.DataGridViewSABB;
			location = new System.Drawing.Point(4, 4);
			dataGridViewSABB.Location = location;
			this.DataGridViewSABB.Name = "DataGridViewSABB";
			this.DataGridViewSABB.ReadOnly = true;
			System.Windows.Forms.DataGridView dataGridViewSABB2 = this.DataGridViewSABB;
			size = new System.Drawing.Size(548, 132);
			dataGridViewSABB2.Size = size;
			this.DataGridViewSABB.TabIndex = 0;
			this.SABBType.HeaderText = "Type";
			this.SABBType.Name = "SABBType";
			this.SABBType.ReadOnly = true;
			this.SABBInsideDiameter.HeaderText = "Inside Diameter";
			this.SABBInsideDiameter.Name = "SABBInsideDiameter";
			this.SABBInsideDiameter.ReadOnly = true;
			this.SABBOutsideDiameter.HeaderText = "Outside Diameter";
			this.SABBOutsideDiameter.Name = "SABBOutsideDiameter";
			this.SABBOutsideDiameter.ReadOnly = true;
			this.SABBWidth.HeaderText = "Width";
			this.SABBWidth.Name = "SABBWidth";
			this.SABBWidth.ReadOnly = true;
			this.SABBFillet.HeaderText = "Fillet";
			this.SABBFillet.Name = "SABBFillet";
			this.SABBFillet.ReadOnly = true;
			this.TabPageRollerBearing.Controls.Add(this.TabControlRollerBearing);
			System.Windows.Forms.TabPage tabPageRollerBearing = this.TabPageRollerBearing;
			location = new System.Drawing.Point(4, 22);
			tabPageRollerBearing.Location = location;
			this.TabPageRollerBearing.Name = "TabPageRollerBearing";
			System.Windows.Forms.TabPage tabPageRollerBearing2 = this.TabPageRollerBearing;
			padding = new System.Windows.Forms.Padding(3);
			tabPageRollerBearing2.Padding = padding;
			System.Windows.Forms.TabPage tabPageRollerBearing3 = this.TabPageRollerBearing;
			size = new System.Drawing.Size(870, 207);
			tabPageRollerBearing3.Size = size;
			this.TabPageRollerBearing.TabIndex = 1;
			this.TabPageRollerBearing.Text = "Roller Bearing";
			this.TabPageRollerBearing.UseVisualStyleBackColor = true;
			this.TabControlRollerBearing.Alignment = System.Windows.Forms.TabAlignment.Left;
			this.TabControlRollerBearing.Controls.Add(this.TabPageCRB);
			this.TabControlRollerBearing.Controls.Add(this.TabPageCRTB);
			this.TabControlRollerBearing.Controls.Add(this.TabPageTRB);
			this.TabControlRollerBearing.Controls.Add(this.TabPageSTRB);
			this.TabControlRollerBearing.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
			System.Windows.Forms.TabControl tabControlRollerBearing = this.TabControlRollerBearing;
			size = new System.Drawing.Size(30, 165);
			tabControlRollerBearing.ItemSize = size;
			System.Windows.Forms.TabControl tabControlRollerBearing2 = this.TabControlRollerBearing;
			location = new System.Drawing.Point(7, 7);
			tabControlRollerBearing2.Location = location;
			this.TabControlRollerBearing.Multiline = true;
			this.TabControlRollerBearing.Name = "TabControlRollerBearing";
			this.TabControlRollerBearing.SelectedIndex = 0;
			System.Windows.Forms.TabControl tabControlRollerBearing3 = this.TabControlRollerBearing;
			size = new System.Drawing.Size(858, 194);
			tabControlRollerBearing3.Size = size;
			this.TabControlRollerBearing.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
			this.TabControlRollerBearing.TabIndex = 0;
			this.TabPageCRB.Controls.Add(this.PictureBox1);
			this.TabPageCRB.Controls.Add(this.ButtonCRB);
			this.TabPageCRB.Controls.Add(this.DataGridViewCRB);
			System.Windows.Forms.TabPage tabPageCRB = this.TabPageCRB;
			location = new System.Drawing.Point(144, 4);
			tabPageCRB.Location = location;
			this.TabPageCRB.Name = "TabPageCRB";
			System.Windows.Forms.TabPage tabPageCRB2 = this.TabPageCRB;
			padding = new System.Windows.Forms.Padding(3);
			tabPageCRB2.Padding = padding;
			System.Windows.Forms.TabPage tabPageCRB3 = this.TabPageCRB;
			size = new System.Drawing.Size(668, 186);
			tabPageCRB3.Size = size;
			this.TabPageCRB.TabIndex = 0;
			this.TabPageCRB.Text = "Cylindrical";
			this.TabPageCRB.UseVisualStyleBackColor = true;
			this.PictureBox1.Image = (System.Drawing.Image)resources.GetObject("PictureBox1.Image");
			System.Windows.Forms.PictureBox pictureBox27 = this.PictureBox1;
			location = new System.Drawing.Point(551, 3);
			pictureBox27.Location = location;
			this.PictureBox1.Name = "PictureBox1";
			System.Windows.Forms.PictureBox pictureBox28 = this.PictureBox1;
			size = new System.Drawing.Size(137, 117);
			pictureBox28.Size = size;
			this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox1.TabIndex = 3;
			this.PictureBox1.TabStop = false;
			System.Windows.Forms.Button buttonCRB = this.ButtonCRB;
			location = new System.Drawing.Point(337, 127);
			buttonCRB.Location = location;
			this.ButtonCRB.Name = "ButtonCRB";
			System.Windows.Forms.Button buttonCRB2 = this.ButtonCRB;
			size = new System.Drawing.Size(75, 23);
			buttonCRB2.Size = size;
			this.ButtonCRB.TabIndex = 1;
			this.ButtonCRB.Text = "Create";
			this.ButtonCRB.UseVisualStyleBackColor = true;
			this.DataGridViewCRB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewCRB.Columns.AddRange(this.CRBType, this.CRBInsideDiameter, this.CRBOutsideDiameter, this.CRBBearingWidth, this.CRBFilletRadius, this.CRBDiameterInscribedintocylinader, this.CRBInsideDiameterOfRing, this.CRBDiameterCircumscribedtoCylinders);
			System.Windows.Forms.DataGridView dataGridViewCRB = this.DataGridViewCRB;
			location = new System.Drawing.Point(7, 8);
			dataGridViewCRB.Location = location;
			this.DataGridViewCRB.Name = "DataGridViewCRB";
			System.Windows.Forms.DataGridView dataGridViewCRB2 = this.DataGridViewCRB;
			size = new System.Drawing.Size(542, 113);
			dataGridViewCRB2.Size = size;
			this.DataGridViewCRB.TabIndex = 0;
			this.CRBType.HeaderText = "Type";
			this.CRBType.Name = "CRBType";
			this.CRBInsideDiameter.HeaderText = "Inside Diameter";
			this.CRBInsideDiameter.Name = "CRBInsideDiameter";
			this.CRBOutsideDiameter.HeaderText = "Outside Diameter";
			this.CRBOutsideDiameter.Name = "CRBOutsideDiameter";
			this.CRBBearingWidth.HeaderText = "Bearing Width";
			this.CRBBearingWidth.Name = "CRBBearingWidth";
			this.CRBFilletRadius.HeaderText = "Fillet Radius";
			this.CRBFilletRadius.Name = "CRBFilletRadius";
			this.CRBDiameterInscribedintocylinader.HeaderText = "Diameter Inscribed into cylinader";
			this.CRBDiameterInscribedintocylinader.Name = "CRBDiameterInscribedintocylinader";
			this.CRBInsideDiameterOfRing.HeaderText = "Inside Diameter Of Ring";
			this.CRBInsideDiameterOfRing.Name = "CRBInsideDiameterOfRing";
			this.CRBDiameterCircumscribedtoCylinders.HeaderText = "Diameter Circumscribed  to Cylinders";
			this.CRBDiameterCircumscribedtoCylinders.Name = "CRBDiameterCircumscribedtoCylinders";
			this.TabPageCRTB.Controls.Add(this.PictureBox8);
			this.TabPageCRTB.Controls.Add(this.DataGridViewCRTB);
			this.TabPageCRTB.Controls.Add(this.ButtonCRTB);
			System.Windows.Forms.TabPage tabPageCRTB = this.TabPageCRTB;
			location = new System.Drawing.Point(144, 4);
			tabPageCRTB.Location = location;
			this.TabPageCRTB.Name = "TabPageCRTB";
			System.Windows.Forms.TabPage tabPageCRTB2 = this.TabPageCRTB;
			padding = new System.Windows.Forms.Padding(3);
			tabPageCRTB2.Padding = padding;
			System.Windows.Forms.TabPage tabPageCRTB3 = this.TabPageCRTB;
			size = new System.Drawing.Size(668, 186);
			tabPageCRTB3.Size = size;
			this.TabPageCRTB.TabIndex = 1;
			this.TabPageCRTB.Text = "Cylindrical Roller Thrust ";
			this.TabPageCRTB.UseVisualStyleBackColor = true;
			this.PictureBox8.Image = (System.Drawing.Image)resources.GetObject("PictureBox8.Image");
			System.Windows.Forms.PictureBox pictureBox29 = this.PictureBox8;
			location = new System.Drawing.Point(566, 7);
			pictureBox29.Location = location;
			this.PictureBox8.Name = "PictureBox8";
			System.Windows.Forms.PictureBox pictureBox30 = this.PictureBox8;
			size = new System.Drawing.Size(116, 118);
			pictureBox30.Size = size;
			this.PictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox8.TabIndex = 7;
			this.PictureBox8.TabStop = false;
			this.DataGridViewCRTB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewCRTB.Columns.AddRange(this.CRTBType, this.CRTBShaftDiameter, this.CRTBInnerdiameter, this.CRTBOuterDiameterOne, this.CRTBOuterDiameterTow, this.CRTBWidth, this.CRTBFillet);
			System.Windows.Forms.DataGridView dataGridViewCRTB = this.DataGridViewCRTB;
			location = new System.Drawing.Point(4, 7);
			dataGridViewCRTB.Location = location;
			this.DataGridViewCRTB.Name = "DataGridViewCRTB";
			System.Windows.Forms.DataGridView dataGridViewCRTB2 = this.DataGridViewCRTB;
			size = new System.Drawing.Size(556, 104);
			dataGridViewCRTB2.Size = size;
			this.DataGridViewCRTB.TabIndex = 6;
			this.CRTBType.HeaderText = "Type";
			this.CRTBType.Name = "CRTBType";
			this.CRTBShaftDiameter.HeaderText = "Shaft Diameter";
			this.CRTBShaftDiameter.Name = "CRTBShaftDiameter";
			this.CRTBInnerdiameter.HeaderText = "Inner diameter";
			this.CRTBInnerdiameter.Name = "CRTBInnerdiameter";
			this.CRTBOuterDiameterOne.HeaderText = "Outer Diameter-01";
			this.CRTBOuterDiameterOne.Name = "CRTBOuterDiameterOne";
			this.CRTBOuterDiameterTow.HeaderText = "Outer Diameter-02";
			this.CRTBOuterDiameterTow.Name = "CRTBOuterDiameterTow";
			this.CRTBWidth.HeaderText = "Width";
			this.CRTBWidth.Name = "CRTBWidth";
			this.CRTBFillet.HeaderText = "Fillet";
			this.CRTBFillet.Name = "CRTBFillet";
			System.Windows.Forms.Button buttonCRTB = this.ButtonCRTB;
			location = new System.Drawing.Point(335, 133);
			buttonCRTB.Location = location;
			this.ButtonCRTB.Name = "ButtonCRTB";
			System.Windows.Forms.Button buttonCRTB2 = this.ButtonCRTB;
			size = new System.Drawing.Size(75, 23);
			buttonCRTB2.Size = size;
			this.ButtonCRTB.TabIndex = 4;
			this.ButtonCRTB.Text = "Create";
			this.ButtonCRTB.UseVisualStyleBackColor = true;
			this.TabPageTRB.Controls.Add(this.PictureBox9);
			this.TabPageTRB.Controls.Add(this.ButtonTRB);
			this.TabPageTRB.Controls.Add(this.DataGridViewTRB);
			System.Windows.Forms.TabPage tabPageTRB = this.TabPageTRB;
			location = new System.Drawing.Point(144, 4);
			tabPageTRB.Location = location;
			this.TabPageTRB.Name = "TabPageTRB";
			System.Windows.Forms.TabPage tabPageTRB2 = this.TabPageTRB;
			padding = new System.Windows.Forms.Padding(3);
			tabPageTRB2.Padding = padding;
			System.Windows.Forms.TabPage tabPageTRB3 = this.TabPageTRB;
			size = new System.Drawing.Size(668, 186);
			tabPageTRB3.Size = size;
			this.TabPageTRB.TabIndex = 2;
			this.TabPageTRB.Text = "Tapered";
			this.TabPageTRB.UseVisualStyleBackColor = true;
			this.PictureBox9.Image = (System.Drawing.Image)resources.GetObject("PictureBox9.Image");
			System.Windows.Forms.PictureBox pictureBox31 = this.PictureBox9;
			location = new System.Drawing.Point(571, 6);
			pictureBox31.Location = location;
			this.PictureBox9.Name = "PictureBox9";
			System.Windows.Forms.PictureBox pictureBox32 = this.PictureBox9;
			size = new System.Drawing.Size(114, 119);
			pictureBox32.Size = size;
			this.PictureBox9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox9.TabIndex = 3;
			this.PictureBox9.TabStop = false;
			System.Windows.Forms.Button buttonTRB = this.ButtonTRB;
			location = new System.Drawing.Point(311, 127);
			buttonTRB.Location = location;
			this.ButtonTRB.Name = "ButtonTRB";
			System.Windows.Forms.Button buttonTRB2 = this.ButtonTRB;
			size = new System.Drawing.Size(75, 23);
			buttonTRB2.Size = size;
			this.ButtonTRB.TabIndex = 2;
			this.ButtonTRB.Text = "Create";
			this.ButtonTRB.UseVisualStyleBackColor = true;
			this.DataGridViewTRB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewTRB.Columns.AddRange(this.TRBType, this.TRBShaftDiameter, this.TRBOuterDiameter, this.TRBTotalWidth, this.TRBBearingWidth, this.TRBOuterBearingWidth, this.TRBEdgeDistancea, this.TRBEdgeDistanceb, this.TRBTouchAngle, this.TRBInnerdiameterOuterRing, this.TRBOuterRingBoreDiamter, this.TRBShoulderdiameterInnerRing, this.TRBMeanRollerDiameter, this.TRBMeanRollerLength, this.TRBRollerDistancFromOuterEdge, this.TRBAngle);
			System.Windows.Forms.DataGridView dataGridViewTRB = this.DataGridViewTRB;
			location = new System.Drawing.Point(7, 4);
			dataGridViewTRB.Location = location;
			this.DataGridViewTRB.Name = "DataGridViewTRB";
			System.Windows.Forms.DataGridView dataGridViewTRB2 = this.DataGridViewTRB;
			size = new System.Drawing.Size(545, 121);
			dataGridViewTRB2.Size = size;
			this.DataGridViewTRB.TabIndex = 1;
			this.TRBType.HeaderText = "Type";
			this.TRBType.Name = "TRBType";
			this.TRBShaftDiameter.HeaderText = "Shaft Diameter";
			this.TRBShaftDiameter.Name = "TRBShaftDiameter";
			this.TRBOuterDiameter.HeaderText = "Outer Diameter";
			this.TRBOuterDiameter.Name = "TRBOuterDiameter";
			this.TRBTotalWidth.HeaderText = "Total Width";
			this.TRBTotalWidth.Name = "TRBTotalWidth";
			this.TRBBearingWidth.HeaderText = "Bearing Width";
			this.TRBBearingWidth.Name = "TRBBearingWidth";
			this.TRBOuterBearingWidth.HeaderText = "Outer Bearing Width";
			this.TRBOuterBearingWidth.Name = "TRBOuterBearingWidth";
			this.TRBEdgeDistancea.HeaderText = "Edge Distance a";
			this.TRBEdgeDistancea.Name = "TRBEdgeDistancea";
			this.TRBEdgeDistanceb.HeaderText = "Edge Distance b";
			this.TRBEdgeDistanceb.Name = "TRBEdgeDistanceb";
			this.TRBTouchAngle.HeaderText = "Touch Angle";
			this.TRBTouchAngle.Name = "TRBTouchAngle";
			this.TRBInnerdiameterOuterRing.HeaderText = "Inner diameter Outer Ring";
			this.TRBInnerdiameterOuterRing.Name = "TRBInnerdiameterOuterRing";
			this.TRBOuterRingBoreDiamter.HeaderText = "Outer Ring Bore Diamter";
			this.TRBOuterRingBoreDiamter.Name = "TRBOuterRingBoreDiamter";
			this.TRBShoulderdiameterInnerRing.HeaderText = "Shoulder diameter Inner Ring";
			this.TRBShoulderdiameterInnerRing.Name = "TRBShoulderdiameterInnerRing";
			this.TRBMeanRollerDiameter.HeaderText = "Mean Roller Diameter";
			this.TRBMeanRollerDiameter.Name = "TRBMeanRollerDiameter";
			this.TRBMeanRollerLength.HeaderText = "Mean Roller Length";
			this.TRBMeanRollerLength.Name = "TRBMeanRollerLength";
			this.TRBRollerDistancFromOuterEdge.HeaderText = "Roller Distance From Outer Edge";
			this.TRBRollerDistancFromOuterEdge.Name = "TRBRollerDistancFromOuterEdge";
			this.TRBAngle.HeaderText = "Angle";
			this.TRBAngle.Name = "TRBAngle";
			this.TabPageSTRB.Controls.Add(this.PictureBox10);
			this.TabPageSTRB.Controls.Add(this.ButtonSTRB);
			this.TabPageSTRB.Controls.Add(this.DataGridViewSTRB);
			System.Windows.Forms.TabPage tabPageSTRB = this.TabPageSTRB;
			location = new System.Drawing.Point(144, 4);
			tabPageSTRB.Location = location;
			this.TabPageSTRB.Name = "TabPageSTRB";
			System.Windows.Forms.TabPage tabPageSTRB2 = this.TabPageSTRB;
			size = new System.Drawing.Size(668, 186);
			tabPageSTRB2.Size = size;
			this.TabPageSTRB.TabIndex = 3;
			this.TabPageSTRB.Text = "Spherical Thrust";
			this.TabPageSTRB.UseVisualStyleBackColor = true;
			this.PictureBox10.Image = (System.Drawing.Image)resources.GetObject("PictureBox10.Image");
			System.Windows.Forms.PictureBox pictureBox33 = this.PictureBox10;
			location = new System.Drawing.Point(565, 4);
			pictureBox33.Location = location;
			this.PictureBox10.Name = "PictureBox10";
			System.Windows.Forms.PictureBox pictureBox34 = this.PictureBox10;
			size = new System.Drawing.Size(120, 103);
			pictureBox34.Size = size;
			this.PictureBox10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox10.TabIndex = 3;
			this.PictureBox10.TabStop = false;
			System.Windows.Forms.Button buttonSTRB = this.ButtonSTRB;
			location = new System.Drawing.Point(308, 130);
			buttonSTRB.Location = location;
			this.ButtonSTRB.Name = "ButtonSTRB";
			System.Windows.Forms.Button buttonSTRB2 = this.ButtonSTRB;
			size = new System.Drawing.Size(75, 23);
			buttonSTRB2.Size = size;
			this.ButtonSTRB.TabIndex = 2;
			this.ButtonSTRB.Text = "Create";
			this.ButtonSTRB.UseVisualStyleBackColor = true;
			this.DataGridViewSTRB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewSTRB.Columns.AddRange(this.STRBType, this.STRBShaftDiameter, this.STRBOuterDiameter, this.STRBBearingWidth, this.STRBEdgeDiastancea, this.STRBRollerTypeDegree);
			System.Windows.Forms.DataGridView dataGridViewSTRB = this.DataGridViewSTRB;
			location = new System.Drawing.Point(4, 4);
			dataGridViewSTRB.Location = location;
			this.DataGridViewSTRB.Name = "DataGridViewSTRB";
			System.Windows.Forms.DataGridView dataGridViewSTRB2 = this.DataGridViewSTRB;
			size = new System.Drawing.Size(540, 103);
			dataGridViewSTRB2.Size = size;
			this.DataGridViewSTRB.TabIndex = 0;
			this.STRBType.HeaderText = "Type";
			this.STRBType.Name = "STRBType";
			this.STRBShaftDiameter.HeaderText = "Shaft Diameter";
			this.STRBShaftDiameter.Name = "STRBShaftDiameter";
			this.STRBOuterDiameter.HeaderText = "Outer Diameter";
			this.STRBOuterDiameter.Name = "STRBOuterDiameter";
			this.STRBBearingWidth.HeaderText = "Bearing Width";
			this.STRBBearingWidth.Name = "STRBBearingWidth";
			this.STRBEdgeDiastancea.HeaderText = "Edge Diastance a";
			this.STRBEdgeDiastancea.Name = "STRBEdgeDiastancea";
			this.STRBRollerTypeDegree.HeaderText = "Roller Type Degree";
			this.STRBRollerTypeDegree.Name = "STRBRollerTypeDegree";
			this.TabPageChain.Controls.Add(this.TabControlChainAndSprocket);
			System.Windows.Forms.TabPage tabPageChain = this.TabPageChain;
			location = new System.Drawing.Point(4, 22);
			tabPageChain.Location = location;
			this.TabPageChain.Name = "TabPageChain";
			System.Windows.Forms.TabPage tabPageChain2 = this.TabPageChain;
			padding = new System.Windows.Forms.Padding(3);
			tabPageChain2.Padding = padding;
			System.Windows.Forms.TabPage tabPageChain3 = this.TabPageChain;
			size = new System.Drawing.Size(842, 242);
			tabPageChain3.Size = size;
			this.TabPageChain.TabIndex = 1;
			this.TabPageChain.Text = "Chain And Sprocket";
			this.TabPageChain.UseVisualStyleBackColor = true;
			this.TabControlChainAndSprocket.Controls.Add(this.TabPageSprocket);
			this.TabControlChainAndSprocket.Controls.Add(this.TabPageChainMechanism);
			System.Windows.Forms.TabControl tabControlChainAndSprocket = this.TabControlChainAndSprocket;
			location = new System.Drawing.Point(3, 3);
			tabControlChainAndSprocket.Location = location;
			this.TabControlChainAndSprocket.Name = "TabControlChainAndSprocket";
			this.TabControlChainAndSprocket.SelectedIndex = 0;
			System.Windows.Forms.TabControl tabControlChainAndSprocket2 = this.TabControlChainAndSprocket;
			size = new System.Drawing.Size(833, 236);
			tabControlChainAndSprocket2.Size = size;
			this.TabControlChainAndSprocket.TabIndex = 7;
			this.TabPageSprocket.Controls.Add(this.PictureBox19);
			this.TabPageSprocket.Controls.Add(this.DataGridViewSprocketTypeA);
			this.TabPageSprocket.Controls.Add(this.ButtonSprocketTypeA);
			System.Windows.Forms.TabPage tabPageSprocket = this.TabPageSprocket;
			location = new System.Drawing.Point(4, 22);
			tabPageSprocket.Location = location;
			this.TabPageSprocket.Name = "TabPageSprocket";
			System.Windows.Forms.TabPage tabPageSprocket2 = this.TabPageSprocket;
			padding = new System.Windows.Forms.Padding(3);
			tabPageSprocket2.Padding = padding;
			System.Windows.Forms.TabPage tabPageSprocket3 = this.TabPageSprocket;
			size = new System.Drawing.Size(825, 210);
			tabPageSprocket3.Size = size;
			this.TabPageSprocket.TabIndex = 0;
			this.TabPageSprocket.Text = "Sprocket";
			this.TabPageSprocket.UseVisualStyleBackColor = true;
			this.PictureBox19.Image = (System.Drawing.Image)resources.GetObject("PictureBox19.Image");
			System.Windows.Forms.PictureBox pictureBox35 = this.PictureBox19;
			location = new System.Drawing.Point(656, 3);
			pictureBox35.Location = location;
			this.PictureBox19.Name = "PictureBox19";
			System.Windows.Forms.PictureBox pictureBox36 = this.PictureBox19;
			size = new System.Drawing.Size(169, 149);
			pictureBox36.Size = size;
			this.PictureBox19.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox19.TabIndex = 10;
			this.PictureBox19.TabStop = false;
			this.DataGridViewSprocketTypeA.AllowUserToDeleteRows = false;
			this.DataGridViewSprocketTypeA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewSprocketTypeA.Columns.AddRange(this.NoTeeth, this.Pitch, this.RollerDiameter, this.Thickness, this.PlainBore, this.Insidewidth);
			System.Windows.Forms.DataGridView dataGridViewSprocketTypeA = this.DataGridViewSprocketTypeA;
			location = new System.Drawing.Point(6, 4);
			dataGridViewSprocketTypeA.Location = location;
			this.DataGridViewSprocketTypeA.Name = "DataGridViewSprocketTypeA";
			this.DataGridViewSprocketTypeA.ReadOnly = true;
			System.Windows.Forms.DataGridView dataGridViewSprocketTypeA2 = this.DataGridViewSprocketTypeA;
			size = new System.Drawing.Size(646, 150);
			dataGridViewSprocketTypeA2.Size = size;
			this.DataGridViewSprocketTypeA.TabIndex = 9;
			this.NoTeeth.HeaderText = "NoTeeth";
			this.NoTeeth.Name = "NoTeeth";
			this.NoTeeth.ReadOnly = true;
			this.Pitch.HeaderText = "Pitch";
			this.Pitch.Name = "Pitch";
			this.Pitch.ReadOnly = true;
			this.RollerDiameter.HeaderText = "Roller Diameter";
			this.RollerDiameter.Name = "RollerDiameter";
			this.RollerDiameter.ReadOnly = true;
			this.Thickness.HeaderText = "Thickness";
			this.Thickness.Name = "Thickness";
			this.Thickness.ReadOnly = true;
			this.PlainBore.HeaderText = "Plain Bore";
			this.PlainBore.Name = "PlainBore";
			this.PlainBore.ReadOnly = true;
			this.Insidewidth.HeaderText = "Inside width";
			this.Insidewidth.Name = "Insidewidth";
			this.Insidewidth.ReadOnly = true;
			System.Windows.Forms.Button buttonSprocketTypeA = this.ButtonSprocketTypeA;
			location = new System.Drawing.Point(701, 171);
			buttonSprocketTypeA.Location = location;
			this.ButtonSprocketTypeA.Name = "ButtonSprocketTypeA";
			System.Windows.Forms.Button buttonSprocketTypeA2 = this.ButtonSprocketTypeA;
			size = new System.Drawing.Size(75, 23);
			buttonSprocketTypeA2.Size = size;
			this.ButtonSprocketTypeA.TabIndex = 7;
			this.ButtonSprocketTypeA.Text = "Ok";
			this.ButtonSprocketTypeA.UseVisualStyleBackColor = true;
			this.TabPageChainMechanism.Controls.Add(this.GroupBox3);
			this.TabPageChainMechanism.Controls.Add(this.GroupBox4);
			this.TabPageChainMechanism.Controls.Add(this.LabelCenterDistance);
			this.TabPageChainMechanism.Controls.Add(this.TextBoxCenterDistance);
			this.TabPageChainMechanism.Controls.Add(this.Label14);
			this.TabPageChainMechanism.Controls.Add(this.TextBoxThick);
			this.TabPageChainMechanism.Controls.Add(this.Label15);
			this.TabPageChainMechanism.Controls.Add(this.TextBoxBoreDiaZ2);
			this.TabPageChainMechanism.Controls.Add(this.Label16);
			this.TabPageChainMechanism.Controls.Add(this.TextBoxBoreDiaZ1);
			this.TabPageChainMechanism.Controls.Add(this.Label17);
			this.TabPageChainMechanism.Controls.Add(this.TextBoxRollDia);
			this.TabPageChainMechanism.Controls.Add(this.Label18);
			this.TabPageChainMechanism.Controls.Add(this.Label19);
			this.TabPageChainMechanism.Controls.Add(this.TextBoxSprocketMechanismPitch);
			this.TabPageChainMechanism.Controls.Add(this.TextBoxCLN);
			this.TabPageChainMechanism.Controls.Add(this.ButtonCreateChain);
			this.TabPageChainMechanism.Controls.Add(this.PictureBox7);
			System.Windows.Forms.TabPage tabPageChainMechanism = this.TabPageChainMechanism;
			location = new System.Drawing.Point(4, 22);
			tabPageChainMechanism.Location = location;
			this.TabPageChainMechanism.Name = "TabPageChainMechanism";
			System.Windows.Forms.TabPage tabPageChainMechanism2 = this.TabPageChainMechanism;
			padding = new System.Windows.Forms.Padding(3);
			tabPageChainMechanism2.Padding = padding;
			System.Windows.Forms.TabPage tabPageChainMechanism3 = this.TabPageChainMechanism;
			size = new System.Drawing.Size(825, 210);
			tabPageChainMechanism3.Size = size;
			this.TabPageChainMechanism.TabIndex = 1;
			this.TabPageChainMechanism.Text = "Chain And Sprocket Mechanism";
			this.TabPageChainMechanism.UseVisualStyleBackColor = true;
			this.GroupBox3.Controls.Add(this.Label12);
			this.GroupBox3.Controls.Add(this.TextBoxSproket2PitchDia);
			this.GroupBox3.Controls.Add(this.LabelSproket2teethNo);
			this.GroupBox3.Controls.Add(this.TextBoxSproket2teethNo);
			this.GroupBox3.Controls.Add(this.ButtonZ2Selection);
			System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
			location = new System.Drawing.Point(6, 92);
			groupBox.Location = location;
			this.GroupBox3.Name = "GroupBox3";
			System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
			size = new System.Drawing.Size(285, 77);
			groupBox2.Size = size;
			this.GroupBox3.TabIndex = 44;
			this.GroupBox3.TabStop = false;
			this.GroupBox3.Text = "Sprocket 2";
			this.Label12.AutoSize = true;
			System.Windows.Forms.Label label17 = this.Label12;
			location = new System.Drawing.Point(7, 48);
			label17.Location = location;
			this.Label12.Name = "Label12";
			System.Windows.Forms.Label label18 = this.Label12;
			size = new System.Drawing.Size(99, 13);
			label18.Size = size;
			this.Label12.TabIndex = 28;
			this.Label12.Text = "Pitch diameter (mm)";
			this.TextBoxSproket2PitchDia.Enabled = false;
			System.Windows.Forms.TextBox textBoxSproket2PitchDia = this.TextBoxSproket2PitchDia;
			location = new System.Drawing.Point(110, 45);
			textBoxSproket2PitchDia.Location = location;
			this.TextBoxSproket2PitchDia.Name = "TextBoxSproket2PitchDia";
			System.Windows.Forms.TextBox textBoxSproket2PitchDia2 = this.TextBoxSproket2PitchDia;
			size = new System.Drawing.Size(100, 20);
			textBoxSproket2PitchDia2.Size = size;
			this.TextBoxSproket2PitchDia.TabIndex = 27;
			this.TextBoxSproket2PitchDia.Text = "20";
			this.LabelSproket2teethNo.AutoSize = true;
			System.Windows.Forms.Label labelSproket2teethNo = this.LabelSproket2teethNo;
			location = new System.Drawing.Point(7, 16);
			labelSproket2teethNo.Location = location;
			this.LabelSproket2teethNo.Name = "LabelSproket2teethNo";
			System.Windows.Forms.Label labelSproket2teethNo2 = this.LabelSproket2teethNo;
			size = new System.Drawing.Size(52, 13);
			labelSproket2teethNo2.Size = size;
			this.LabelSproket2teethNo.TabIndex = 9;
			this.LabelSproket2teethNo.Text = "Teeth No";
			System.Windows.Forms.TextBox textBoxSproket2teethNo = this.TextBoxSproket2teethNo;
			location = new System.Drawing.Point(110, 13);
			textBoxSproket2teethNo.Location = location;
			this.TextBoxSproket2teethNo.Name = "TextBoxSproket2teethNo";
			System.Windows.Forms.TextBox textBoxSproket2teethNo2 = this.TextBoxSproket2teethNo;
			size = new System.Drawing.Size(100, 20);
			textBoxSproket2teethNo2.Size = size;
			this.TextBoxSproket2teethNo.TabIndex = 8;
			this.TextBoxSproket2teethNo.Text = "16";
			System.Windows.Forms.Button buttonZ2Selection = this.ButtonZ2Selection;
			location = new System.Drawing.Point(223, 11);
			buttonZ2Selection.Location = location;
			this.ButtonZ2Selection.Name = "ButtonZ2Selection";
			System.Windows.Forms.Button buttonZ2Selection2 = this.ButtonZ2Selection;
			size = new System.Drawing.Size(57, 23);
			buttonZ2Selection2.Size = size;
			this.ButtonZ2Selection.TabIndex = 11;
			this.ButtonZ2Selection.Text = "Select";
			this.ButtonZ2Selection.UseVisualStyleBackColor = true;
			this.GroupBox4.Controls.Add(this.LabelSproket1teethNo);
			this.GroupBox4.Controls.Add(this.Label13);
			this.GroupBox4.Controls.Add(this.TextBoxSprocket1teethNo);
			this.GroupBox4.Controls.Add(this.TextBoxSproket1PitchDia);
			this.GroupBox4.Controls.Add(this.ButtonZ1Selection);
			System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
			location = new System.Drawing.Point(6, 7);
			groupBox3.Location = location;
			this.GroupBox4.Name = "GroupBox4";
			System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
			size = new System.Drawing.Size(288, 68);
			groupBox4.Size = size;
			this.GroupBox4.TabIndex = 43;
			this.GroupBox4.TabStop = false;
			this.GroupBox4.Text = "Sprocket 1";
			this.LabelSproket1teethNo.AutoSize = true;
			System.Windows.Forms.Label labelSproket1teethNo = this.LabelSproket1teethNo;
			location = new System.Drawing.Point(4, 21);
			labelSproket1teethNo.Location = location;
			this.LabelSproket1teethNo.Name = "LabelSproket1teethNo";
			System.Windows.Forms.Label labelSproket1teethNo2 = this.LabelSproket1teethNo;
			size = new System.Drawing.Size(52, 13);
			labelSproket1teethNo2.Size = size;
			this.LabelSproket1teethNo.TabIndex = 7;
			this.LabelSproket1teethNo.Text = "Teeth No";
			this.Label13.AutoSize = true;
			System.Windows.Forms.Label label19 = this.Label13;
			location = new System.Drawing.Point(7, 47);
			label19.Location = location;
			this.Label13.Name = "Label13";
			System.Windows.Forms.Label label20 = this.Label13;
			size = new System.Drawing.Size(99, 13);
			label20.Size = size;
			this.Label13.TabIndex = 24;
			this.Label13.Text = "Pitch diameter (mm)";
			System.Windows.Forms.TextBox textBoxSprocket1teethNo = this.TextBoxSprocket1teethNo;
			location = new System.Drawing.Point(108, 18);
			textBoxSprocket1teethNo.Location = location;
			this.TextBoxSprocket1teethNo.Name = "TextBoxSprocket1teethNo";
			System.Windows.Forms.TextBox textBoxSprocket1teethNo2 = this.TextBoxSprocket1teethNo;
			size = new System.Drawing.Size(100, 20);
			textBoxSprocket1teethNo2.Size = size;
			this.TextBoxSprocket1teethNo.TabIndex = 6;
			this.TextBoxSprocket1teethNo.Text = "20";
			this.TextBoxSproket1PitchDia.Enabled = false;
			System.Windows.Forms.TextBox textBoxSproket1PitchDia = this.TextBoxSproket1PitchDia;
			location = new System.Drawing.Point(110, 44);
			textBoxSproket1PitchDia.Location = location;
			this.TextBoxSproket1PitchDia.Name = "TextBoxSproket1PitchDia";
			System.Windows.Forms.TextBox textBoxSproket1PitchDia2 = this.TextBoxSproket1PitchDia;
			size = new System.Drawing.Size(100, 20);
			textBoxSproket1PitchDia2.Size = size;
			this.TextBoxSproket1PitchDia.TabIndex = 23;
			this.TextBoxSproket1PitchDia.Text = "20";
			System.Windows.Forms.Button buttonZ1Selection = this.ButtonZ1Selection;
			location = new System.Drawing.Point(225, 16);
			buttonZ1Selection.Location = location;
			this.ButtonZ1Selection.Name = "ButtonZ1Selection";
			System.Windows.Forms.Button buttonZ1Selection2 = this.ButtonZ1Selection;
			size = new System.Drawing.Size(57, 23);
			buttonZ1Selection2.Size = size;
			this.ButtonZ1Selection.TabIndex = 10;
			this.ButtonZ1Selection.Text = "Select";
			this.ButtonZ1Selection.UseVisualStyleBackColor = true;
			this.LabelCenterDistance.AutoSize = true;
			System.Windows.Forms.Label labelCenterDistance = this.LabelCenterDistance;
			location = new System.Drawing.Point(332, 67);
			labelCenterDistance.Location = location;
			this.LabelCenterDistance.Name = "LabelCenterDistance";
			System.Windows.Forms.Label labelCenterDistance2 = this.LabelCenterDistance;
			size = new System.Drawing.Size(83, 13);
			labelCenterDistance2.Size = size;
			this.LabelCenterDistance.TabIndex = 42;
			this.LabelCenterDistance.Text = "Center Distance";
			this.TextBoxCenterDistance.Enabled = false;
			System.Windows.Forms.TextBox textBoxCenterDistance = this.TextBoxCenterDistance;
			location = new System.Drawing.Point(436, 67);
			textBoxCenterDistance.Location = location;
			this.TextBoxCenterDistance.Name = "TextBoxCenterDistance";
			System.Windows.Forms.TextBox textBoxCenterDistance2 = this.TextBoxCenterDistance;
			size = new System.Drawing.Size(100, 20);
			textBoxCenterDistance2.Size = size;
			this.TextBoxCenterDistance.TabIndex = 41;
			this.TextBoxCenterDistance.Text = "40";
			this.Label14.AutoSize = true;
			System.Windows.Forms.Label label21 = this.Label14;
			location = new System.Drawing.Point(335, 115);
			label21.Location = location;
			this.Label14.Name = "Label14";
			System.Windows.Forms.Label label22 = this.Label14;
			size = new System.Drawing.Size(34, 13);
			label22.Size = size;
			this.Label14.TabIndex = 39;
			this.Label14.Text = "Thick";
			System.Windows.Forms.TextBox textBoxThick = this.TextBoxThick;
			location = new System.Drawing.Point(439, 112);
			textBoxThick.Location = location;
			this.TextBoxThick.Name = "TextBoxThick";
			System.Windows.Forms.TextBox textBoxThick2 = this.TextBoxThick;
			size = new System.Drawing.Size(100, 20);
			textBoxThick2.Size = size;
			this.TextBoxThick.TabIndex = 38;
			this.TextBoxThick.Text = "7.112";
			this.Label15.AutoSize = true;
			System.Windows.Forms.Label label23 = this.Label15;
			location = new System.Drawing.Point(332, 173);
			label23.Location = location;
			this.Label15.Name = "Label15";
			System.Windows.Forms.Label label24 = this.Label15;
			size = new System.Drawing.Size(58, 13);
			label24.Size = size;
			this.Label15.TabIndex = 37;
			this.Label15.Text = "BoreDiaZ2";
			System.Windows.Forms.TextBox textBoxBoreDiaZ = this.TextBoxBoreDiaZ2;
			location = new System.Drawing.Point(436, 170);
			textBoxBoreDiaZ.Location = location;
			this.TextBoxBoreDiaZ2.Name = "TextBoxBoreDiaZ2";
			System.Windows.Forms.TextBox textBoxBoreDiaZ2 = this.TextBoxBoreDiaZ2;
			size = new System.Drawing.Size(100, 20);
			textBoxBoreDiaZ2.Size = size;
			this.TextBoxBoreDiaZ2.TabIndex = 36;
			this.TextBoxBoreDiaZ2.Text = "12.7";
			this.Label16.AutoSize = true;
			System.Windows.Forms.Label label25 = this.Label16;
			location = new System.Drawing.Point(332, 142);
			label25.Location = location;
			this.Label16.Name = "Label16";
			System.Windows.Forms.Label label26 = this.Label16;
			size = new System.Drawing.Size(58, 13);
			label26.Size = size;
			this.Label16.TabIndex = 35;
			this.Label16.Text = "BoreDiaZ1";
			System.Windows.Forms.TextBox textBoxBoreDiaZ3 = this.TextBoxBoreDiaZ1;
			location = new System.Drawing.Point(436, 139);
			textBoxBoreDiaZ3.Location = location;
			this.TextBoxBoreDiaZ1.Name = "TextBoxBoreDiaZ1";
			System.Windows.Forms.TextBox textBoxBoreDiaZ4 = this.TextBoxBoreDiaZ1;
			size = new System.Drawing.Size(100, 20);
			textBoxBoreDiaZ4.Size = size;
			this.TextBoxBoreDiaZ1.TabIndex = 34;
			this.TextBoxBoreDiaZ1.Text = "15.875";
			this.Label17.AutoSize = true;
			System.Windows.Forms.Label label27 = this.Label17;
			location = new System.Drawing.Point(332, 92);
			label27.Location = location;
			this.Label17.Name = "Label17";
			System.Windows.Forms.Label label28 = this.Label17;
			size = new System.Drawing.Size(41, 13);
			label28.Size = size;
			this.Label17.TabIndex = 33;
			this.Label17.Text = "RollDia";
			System.Windows.Forms.TextBox textBoxRollDia = this.TextBoxRollDia;
			location = new System.Drawing.Point(436, 89);
			textBoxRollDia.Location = location;
			this.TextBoxRollDia.Name = "TextBoxRollDia";
			System.Windows.Forms.TextBox textBoxRollDia2 = this.TextBoxRollDia;
			size = new System.Drawing.Size(100, 20);
			textBoxRollDia2.Size = size;
			this.TextBoxRollDia.TabIndex = 32;
			this.TextBoxRollDia.Text = "7.874";
			this.Label18.AutoSize = true;
			System.Windows.Forms.Label label29 = this.Label18;
			location = new System.Drawing.Point(332, 41);
			label29.Location = location;
			this.Label18.Name = "Label18";
			System.Windows.Forms.Label label30 = this.Label18;
			size = new System.Drawing.Size(56, 13);
			label30.Size = size;
			this.Label18.TabIndex = 31;
			this.Label18.Text = "Pitch (mm)";
			this.Label19.AutoSize = true;
			System.Windows.Forms.Label label31 = this.Label19;
			location = new System.Drawing.Point(332, 11);
			label31.Location = location;
			this.Label19.Name = "Label19";
			System.Windows.Forms.Label label32 = this.Label19;
			size = new System.Drawing.Size(97, 13);
			label32.Size = size;
			this.Label19.TabIndex = 30;
			this.Label19.Text = "Chain Link Number";
			System.Windows.Forms.TextBox textBoxSprocketMechanismPitch = this.TextBoxSprocketMechanismPitch;
			location = new System.Drawing.Point(436, 38);
			textBoxSprocketMechanismPitch.Location = location;
			this.TextBoxSprocketMechanismPitch.Name = "TextBoxSprocketMechanismPitch";
			System.Windows.Forms.TextBox textBoxSprocketMechanismPitch2 = this.TextBoxSprocketMechanismPitch;
			size = new System.Drawing.Size(100, 20);
			textBoxSprocketMechanismPitch2.Size = size;
			this.TextBoxSprocketMechanismPitch.TabIndex = 29;
			this.TextBoxSprocketMechanismPitch.Text = "12.7";
			System.Windows.Forms.TextBox textBoxCLN = this.TextBoxCLN;
			location = new System.Drawing.Point(436, 11);
			textBoxCLN.Location = location;
			this.TextBoxCLN.Name = "TextBoxCLN";
			System.Windows.Forms.TextBox textBoxCLN2 = this.TextBoxCLN;
			size = new System.Drawing.Size(100, 20);
			textBoxCLN2.Size = size;
			this.TextBoxCLN.TabIndex = 28;
			this.TextBoxCLN.Text = "40";
			System.Windows.Forms.Button buttonCreateChain = this.ButtonCreateChain;
			location = new System.Drawing.Point(639, 181);
			buttonCreateChain.Location = location;
			this.ButtonCreateChain.Name = "ButtonCreateChain";
			System.Windows.Forms.Button buttonCreateChain2 = this.ButtonCreateChain;
			size = new System.Drawing.Size(122, 23);
			buttonCreateChain2.Size = size;
			this.ButtonCreateChain.TabIndex = 27;
			this.ButtonCreateChain.Text = "Create Chain";
			this.ButtonCreateChain.UseVisualStyleBackColor = true;
			this.PictureBox7.Image = SPCATIAV4.My.Resources.Resources.chain_and_sprocket;
			System.Windows.Forms.PictureBox pictureBox37 = this.PictureBox7;
			location = new System.Drawing.Point(590, 3);
			pictureBox37.Location = location;
			this.PictureBox7.Name = "PictureBox7";
			System.Windows.Forms.PictureBox pictureBox38 = this.PictureBox7;
			size = new System.Drawing.Size(198, 167);
			pictureBox38.Size = size;
			this.PictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox7.TabIndex = 40;
			this.PictureBox7.TabStop = false;
			this.TabPageThreadTap.Controls.Add(this.TabControl1);
			System.Windows.Forms.TabPage tabPageThreadTap = this.TabPageThreadTap;
			location = new System.Drawing.Point(4, 22);
			tabPageThreadTap.Location = location;
			this.TabPageThreadTap.Name = "TabPageThreadTap";
			System.Windows.Forms.TabPage tabPageThreadTap2 = this.TabPageThreadTap;
			size = new System.Drawing.Size(842, 242);
			tabPageThreadTap2.Size = size;
			this.TabPageThreadTap.TabIndex = 6;
			this.TabPageThreadTap.Text = "Thread/Tap";
			this.TabPageThreadTap.UseVisualStyleBackColor = true;
			this.TabControl1.Controls.Add(this.TabPage1);
			this.TabControl1.Controls.Add(this.TabPage2);
			System.Windows.Forms.TabControl tabControl = this.TabControl1;
			location = new System.Drawing.Point(3, 7);
			tabControl.Location = location;
			this.TabControl1.Name = "TabControl1";
			this.TabControl1.SelectedIndex = 0;
			System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
			size = new System.Drawing.Size(787, 232);
			tabControl2.Size = size;
			this.TabControl1.TabIndex = 45;
			this.TabPage1.Controls.Add(this.GroupBox2);
			this.TabPage1.Controls.Add(this.ButtonBoltNut);
			System.Windows.Forms.TabPage tabPage = this.TabPage1;
			location = new System.Drawing.Point(4, 22);
			tabPage.Location = location;
			this.TabPage1.Name = "TabPage1";
			System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
			padding = new System.Windows.Forms.Padding(3);
			tabPage2.Padding = padding;
			System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
			size = new System.Drawing.Size(779, 206);
			tabPage3.Size = size;
			this.TabPage1.TabIndex = 0;
			this.TabPage1.Text = "Bolt & Nut ";
			this.TabPage1.UseVisualStyleBackColor = true;
			this.GroupBox2.Controls.Add(this.TextBoxAngle);
			this.GroupBox2.Controls.Add(this.LabelAngle);
			this.GroupBox2.Controls.Add(this.TextBoxNutDiameter);
			this.GroupBox2.Controls.Add(this.LabelNutDiameter);
			this.GroupBox2.Controls.Add(this.TextBoxBoltDiameter);
			this.GroupBox2.Controls.Add(this.Label8);
			this.GroupBox2.Controls.Add(this.TextBoxBoltHeight);
			this.GroupBox2.Controls.Add(this.LabelBoltHeight);
			this.GroupBox2.Controls.Add(this.ComboBoxBultNutNoStandard);
			this.GroupBox2.Controls.Add(this.ComboBoxBultNutThin);
			this.GroupBox2.Controls.Add(this.Label10);
			this.GroupBox2.Controls.Add(this.TextBoxBoltPitch);
			this.GroupBox2.Controls.Add(this.RadioButton3);
			this.GroupBox2.Controls.Add(this.LabelBoltPitch);
			this.GroupBox2.Controls.Add(this.RadioButton4);
			this.GroupBox2.Controls.Add(this.TextBoxNutHeight);
			this.GroupBox2.Controls.Add(this.ComboBoxBultNutThick);
			this.GroupBox2.Controls.Add(this.LabelNutHeight);
			this.GroupBox2.Controls.Add(this.ComboBoxBultNutType);
			this.GroupBox2.Controls.Add(this.Label11);
			System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
			location = new System.Drawing.Point(6, 9);
			groupBox5.Location = location;
			this.GroupBox2.Name = "GroupBox2";
			System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
			size = new System.Drawing.Size(542, 184);
			groupBox6.Size = size;
			this.GroupBox2.TabIndex = 42;
			this.GroupBox2.TabStop = false;
			this.GroupBox2.Text = "Numerical Definition";
			System.Windows.Forms.TextBox textBoxAngle = this.TextBoxAngle;
			location = new System.Drawing.Point(369, 101);
			textBoxAngle.Location = location;
			this.TextBoxAngle.Name = "TextBoxAngle";
			System.Windows.Forms.TextBox textBoxAngle2 = this.TextBoxAngle;
			size = new System.Drawing.Size(116, 20);
			textBoxAngle2.Size = size;
			this.TextBoxAngle.TabIndex = 22;
			this.TextBoxAngle.Text = "0";
			this.LabelAngle.AutoSize = true;
			System.Windows.Forms.Label labelAngle = this.LabelAngle;
			location = new System.Drawing.Point(265, 108);
			labelAngle.Location = location;
			this.LabelAngle.Name = "LabelAngle";
			System.Windows.Forms.Label labelAngle2 = this.LabelAngle;
			size = new System.Drawing.Size(66, 13);
			labelAngle2.Size = size;
			this.LabelAngle.TabIndex = 23;
			this.LabelAngle.Text = "Angle (Deg):";
			System.Windows.Forms.TextBox textBoxNutDiameter = this.TextBoxNutDiameter;
			location = new System.Drawing.Point(368, 11);
			textBoxNutDiameter.Location = location;
			this.TextBoxNutDiameter.Name = "TextBoxNutDiameter";
			System.Windows.Forms.TextBox textBoxNutDiameter2 = this.TextBoxNutDiameter;
			size = new System.Drawing.Size(117, 20);
			textBoxNutDiameter2.Size = size;
			this.TextBoxNutDiameter.TabIndex = 20;
			this.TextBoxNutDiameter.Text = "10";
			this.LabelNutDiameter.AutoSize = true;
			System.Windows.Forms.Label labelNutDiameter = this.LabelNutDiameter;
			location = new System.Drawing.Point(264, 18);
			labelNutDiameter.Location = location;
			this.LabelNutDiameter.Name = "LabelNutDiameter";
			System.Windows.Forms.Label labelNutDiameter2 = this.LabelNutDiameter;
			size = new System.Drawing.Size(72, 13);
			labelNutDiameter2.Size = size;
			this.LabelNutDiameter.TabIndex = 21;
			this.LabelNutDiameter.Text = "Nut Diameter:";
			System.Windows.Forms.TextBox textBoxBoltDiameter = this.TextBoxBoltDiameter;
			location = new System.Drawing.Point(113, 73);
			textBoxBoltDiameter.Location = location;
			this.TextBoxBoltDiameter.Name = "TextBoxBoltDiameter";
			System.Windows.Forms.TextBox textBoxBoltDiameter2 = this.TextBoxBoltDiameter;
			size = new System.Drawing.Size(117, 20);
			textBoxBoltDiameter2.Size = size;
			this.TextBoxBoltDiameter.TabIndex = 18;
			this.TextBoxBoltDiameter.Text = "10";
			this.Label8.AutoSize = true;
			System.Windows.Forms.Label label33 = this.Label8;
			location = new System.Drawing.Point(9, 80);
			label33.Location = location;
			this.Label8.Name = "Label8";
			System.Windows.Forms.Label label34 = this.Label8;
			size = new System.Drawing.Size(73, 13);
			label34.Size = size;
			this.Label8.TabIndex = 19;
			this.Label8.Text = "Bolt Diameter:";
			System.Windows.Forms.TextBox textBoxBoltHeight = this.TextBoxBoltHeight;
			location = new System.Drawing.Point(113, 99);
			textBoxBoltHeight.Location = location;
			this.TextBoxBoltHeight.Name = "TextBoxBoltHeight";
			System.Windows.Forms.TextBox textBoxBoltHeight2 = this.TextBoxBoltHeight;
			size = new System.Drawing.Size(117, 20);
			textBoxBoltHeight2.Size = size;
			this.TextBoxBoltHeight.TabIndex = 16;
			this.TextBoxBoltHeight.Text = "100";
			this.LabelBoltHeight.AutoSize = true;
			System.Windows.Forms.Label labelBoltHeight = this.LabelBoltHeight;
			location = new System.Drawing.Point(9, 106);
			labelBoltHeight.Location = location;
			this.LabelBoltHeight.Name = "LabelBoltHeight";
			System.Windows.Forms.Label labelBoltHeight2 = this.LabelBoltHeight;
			size = new System.Drawing.Size(62, 13);
			labelBoltHeight2.Size = size;
			this.LabelBoltHeight.TabIndex = 17;
			this.LabelBoltHeight.Text = "Bolt Height:";
			this.ComboBoxBultNutNoStandard.Enabled = false;
			this.ComboBoxBultNutNoStandard.FormattingEnabled = true;
			this.ComboBoxBultNutNoStandard.Items.AddRange(new object[34]
			{
				"M1", "M1.2", "M1.4", "M1.6", "M1.8", "M2", "M2.5", "M3", "M3.5", "M4",
				"M5", "M6", "M7", "M8", "M10", "M12", "M14", "M16", "M18", "M20",
				"M22", "M24", "M27", "M30", "M33", "M36", "M39", "M42", "M45", "M48",
				"M52", "M56", "M60", "M64"
			});
			System.Windows.Forms.ComboBox comboBoxBultNutNoStandard = this.ComboBoxBultNutNoStandard;
			location = new System.Drawing.Point(110, 43);
			comboBoxBultNutNoStandard.Location = location;
			this.ComboBoxBultNutNoStandard.Name = "ComboBoxBultNutNoStandard";
			System.Windows.Forms.ComboBox comboBoxBultNutNoStandard2 = this.ComboBoxBultNutNoStandard;
			size = new System.Drawing.Size(116, 21);
			comboBoxBultNutNoStandard2.Size = size;
			this.ComboBoxBultNutNoStandard.TabIndex = 15;
			this.ComboBoxBultNutNoStandard.Text = "my custom";
			this.ComboBoxBultNutThin.FormattingEnabled = true;
			this.ComboBoxBultNutThin.Items.AddRange(new object[26]
			{
				"M8x1", "M10x1", "M10x1.25", "M12x1.25", "M12x1.5", "M14x1.5", "M16x1.5", "M18x1.5", "M18x2", "M20x1.5",
				"M20x2", "M22x1.5", "M22x2", "M24x2", "M27x2", "M30x2", "M33x2", "M36x3", "M39x3", "M42x3",
				"M45x3", "M48x3", "M52x4", "M56x4", "M60x4", "M64x4"
			});
			System.Windows.Forms.ComboBox comboBoxBultNutThin = this.ComboBoxBultNutThin;
			location = new System.Drawing.Point(112, 42);
			comboBoxBultNutThin.Location = location;
			this.ComboBoxBultNutThin.Name = "ComboBoxBultNutThin";
			System.Windows.Forms.ComboBox comboBoxBultNutThin2 = this.ComboBoxBultNutThin;
			size = new System.Drawing.Size(116, 21);
			comboBoxBultNutThin2.Size = size;
			this.ComboBoxBultNutThin.TabIndex = 11;
			this.ComboBoxBultNutThin.Text = "M10x1.5";
			this.Label10.AutoSize = true;
			System.Windows.Forms.Label label35 = this.Label10;
			location = new System.Drawing.Point(7, 25);
			label35.Location = location;
			this.Label10.Name = "Label10";
			System.Windows.Forms.Label label36 = this.Label10;
			size = new System.Drawing.Size(34, 13);
			label36.Size = size;
			this.Label10.TabIndex = 5;
			this.Label10.Text = "Type:";
			System.Windows.Forms.TextBox textBoxBoltPitch = this.TextBoxBoltPitch;
			location = new System.Drawing.Point(368, 75);
			textBoxBoltPitch.Location = location;
			this.TextBoxBoltPitch.Name = "TextBoxBoltPitch";
			System.Windows.Forms.TextBox textBoxBoltPitch2 = this.TextBoxBoltPitch;
			size = new System.Drawing.Size(116, 20);
			textBoxBoltPitch2.Size = size;
			this.TextBoxBoltPitch.TabIndex = 1;
			this.TextBoxBoltPitch.Text = "1.5";
			this.RadioButton3.AutoSize = true;
			System.Windows.Forms.RadioButton radioButton5 = this.RadioButton3;
			location = new System.Drawing.Point(134, 156);
			radioButton5.Location = location;
			this.RadioButton3.Name = "RadioButton3";
			System.Windows.Forms.RadioButton radioButton6 = this.RadioButton3;
			size = new System.Drawing.Size(92, 17);
			radioButton6.Size = size;
			this.RadioButton3.TabIndex = 10;
			this.RadioButton3.Text = "Left-Threaded";
			this.RadioButton3.UseVisualStyleBackColor = true;
			this.LabelBoltPitch.AutoSize = true;
			System.Windows.Forms.Label labelBoltPitch = this.LabelBoltPitch;
			location = new System.Drawing.Point(264, 82);
			labelBoltPitch.Location = location;
			this.LabelBoltPitch.Name = "LabelBoltPitch";
			System.Windows.Forms.Label labelBoltPitch2 = this.LabelBoltPitch;
			size = new System.Drawing.Size(50, 13);
			labelBoltPitch2.Size = size;
			this.LabelBoltPitch.TabIndex = 2;
			this.LabelBoltPitch.Text = "Pitch (P):";
			this.RadioButton4.AutoSize = true;
			this.RadioButton4.Checked = true;
			System.Windows.Forms.RadioButton radioButton7 = this.RadioButton4;
			location = new System.Drawing.Point(17, 156);
			radioButton7.Location = location;
			this.RadioButton4.Name = "RadioButton4";
			System.Windows.Forms.RadioButton radioButton8 = this.RadioButton4;
			size = new System.Drawing.Size(99, 17);
			radioButton8.Size = size;
			this.RadioButton4.TabIndex = 9;
			this.RadioButton4.TabStop = true;
			this.RadioButton4.Text = "Right-Threaded";
			this.RadioButton4.UseVisualStyleBackColor = true;
			System.Windows.Forms.TextBox textBoxNutHeight = this.TextBoxNutHeight;
			location = new System.Drawing.Point(367, 43);
			textBoxNutHeight.Location = location;
			this.TextBoxNutHeight.Name = "TextBoxNutHeight";
			System.Windows.Forms.TextBox textBoxNutHeight2 = this.TextBoxNutHeight;
			size = new System.Drawing.Size(117, 20);
			textBoxNutHeight2.Size = size;
			this.TextBoxNutHeight.TabIndex = 3;
			this.TextBoxNutHeight.Text = "10";
			this.ComboBoxBultNutThick.FormattingEnabled = true;
			this.ComboBoxBultNutThick.Items.AddRange(new object[34]
			{
				"M1", "M1.2", "M1.4", "M1.6", "M1.8", "M2", "M2.5", "M3", "M3.5", "M4",
				"M5", "M6", "M7", "M8", "M10", "M12", "M14", "M16", "M18", "M20",
				"M22", "M24", "M27", "M30", "M33", "M36", "M39", "M42", "M45", "M48",
				"M52", "M56", "M60", "M64"
			});
			System.Windows.Forms.ComboBox comboBoxBultNutThick = this.ComboBoxBultNutThick;
			location = new System.Drawing.Point(110, 42);
			comboBoxBultNutThick.Location = location;
			this.ComboBoxBultNutThick.Name = "ComboBoxBultNutThick";
			System.Windows.Forms.ComboBox comboBoxBultNutThick2 = this.ComboBoxBultNutThick;
			size = new System.Drawing.Size(116, 21);
			comboBoxBultNutThick2.Size = size;
			this.ComboBoxBultNutThick.TabIndex = 8;
			this.ComboBoxBultNutThick.Text = "M10";
			this.LabelNutHeight.AutoSize = true;
			System.Windows.Forms.Label labelNutHeight = this.LabelNutHeight;
			location = new System.Drawing.Point(263, 50);
			labelNutHeight.Location = location;
			this.LabelNutHeight.Name = "LabelNutHeight";
			System.Windows.Forms.Label labelNutHeight2 = this.LabelNutHeight;
			size = new System.Drawing.Size(58, 13);
			labelNutHeight2.Size = size;
			this.LabelNutHeight.TabIndex = 4;
			this.LabelNutHeight.Text = "NutHeight:";
			this.ComboBoxBultNutType.FormattingEnabled = true;
			this.ComboBoxBultNutType.Items.AddRange(new object[3] { "Metric Thick Pitch", "Metric Thin Pitch", "No Standard" });
			System.Windows.Forms.ComboBox comboBoxBultNutType = this.ComboBoxBultNutType;
			location = new System.Drawing.Point(111, 16);
			comboBoxBultNutType.Location = location;
			this.ComboBoxBultNutType.Name = "ComboBoxBultNutType";
			System.Windows.Forms.ComboBox comboBoxBultNutType2 = this.ComboBoxBultNutType;
			size = new System.Drawing.Size(116, 21);
			comboBoxBultNutType2.Size = size;
			this.ComboBoxBultNutType.TabIndex = 7;
			this.ComboBoxBultNutType.Text = "No Standard";
			this.Label11.AutoSize = true;
			System.Windows.Forms.Label label37 = this.Label11;
			location = new System.Drawing.Point(7, 50);
			label37.Location = location;
			this.Label11.Name = "Label11";
			System.Windows.Forms.Label label38 = this.Label11;
			size = new System.Drawing.Size(100, 13);
			label38.Size = size;
			this.Label11.TabIndex = 6;
			this.Label11.Text = "Thread Description:";
			this.ButtonBoltNut.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			System.Windows.Forms.Button buttonBoltNut = this.ButtonBoltNut;
			location = new System.Drawing.Point(641, 159);
			buttonBoltNut.Location = location;
			this.ButtonBoltNut.Name = "ButtonBoltNut";
			System.Windows.Forms.Button buttonBoltNut2 = this.ButtonBoltNut;
			size = new System.Drawing.Size(75, 23);
			buttonBoltNut2.Size = size;
			this.ButtonBoltNut.TabIndex = 41;
			this.ButtonBoltNut.Text = "Create";
			this.ButtonBoltNut.UseVisualStyleBackColor = true;
			this.TabPage2.Controls.Add(this.ButtonOk);
			this.TabPage2.Controls.Add(this.ButtonPreveiw);
			this.TabPage2.Controls.Add(this.GroupBoxGeometricalDefinition);
			this.TabPage2.Controls.Add(this.GroupBoxNumericalDefinition);
			this.TabPage2.Controls.Add(this.ButtonReverse);
			this.TabPage2.Controls.Add(this.TextBoxRo1);
			this.TabPage2.Controls.Add(this.PictureBoxTap);
			this.TabPage2.Controls.Add(this.PictureBoxThread);
			System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
			location = new System.Drawing.Point(4, 22);
			tabPage4.Location = location;
			this.TabPage2.Name = "TabPage2";
			System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
			padding = new System.Windows.Forms.Padding(3);
			tabPage5.Padding = padding;
			System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
			size = new System.Drawing.Size(779, 206);
			tabPage6.Size = size;
			this.TabPage2.TabIndex = 1;
			this.TabPage2.Text = "Thread on Part";
			this.TabPage2.UseVisualStyleBackColor = true;
			this.ButtonOk.Enabled = false;
			System.Windows.Forms.Button buttonOk = this.ButtonOk;
			location = new System.Drawing.Point(470, 177);
			buttonOk.Location = location;
			this.ButtonOk.Name = "ButtonOk";
			System.Windows.Forms.Button buttonOk2 = this.ButtonOk;
			size = new System.Drawing.Size(75, 23);
			buttonOk2.Size = size;
			this.ButtonOk.TabIndex = 33;
			this.ButtonOk.Text = "Ok";
			this.ButtonOk.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button buttonPreveiw = this.ButtonPreveiw;
			location = new System.Drawing.Point(389, 177);
			buttonPreveiw.Location = location;
			this.ButtonPreveiw.Name = "ButtonPreveiw";
			System.Windows.Forms.Button buttonPreveiw2 = this.ButtonPreveiw;
			size = new System.Drawing.Size(75, 23);
			buttonPreveiw2.Size = size;
			this.ButtonPreveiw.TabIndex = 28;
			this.ButtonPreveiw.Text = "Create";
			this.ButtonPreveiw.UseVisualStyleBackColor = true;
			this.GroupBoxGeometricalDefinition.Controls.Add(this.RadioButtonTap);
			this.GroupBoxGeometricalDefinition.Controls.Add(this.RadioButtonThread);
			System.Windows.Forms.GroupBox groupBoxGeometricalDefinition = this.GroupBoxGeometricalDefinition;
			location = new System.Drawing.Point(6, 6);
			groupBoxGeometricalDefinition.Location = location;
			this.GroupBoxGeometricalDefinition.Name = "GroupBoxGeometricalDefinition";
			System.Windows.Forms.GroupBox groupBoxGeometricalDefinition2 = this.GroupBoxGeometricalDefinition;
			size = new System.Drawing.Size(236, 35);
			groupBoxGeometricalDefinition2.Size = size;
			this.GroupBoxGeometricalDefinition.TabIndex = 29;
			this.GroupBoxGeometricalDefinition.TabStop = false;
			this.GroupBoxGeometricalDefinition.Text = "Geometrical Definition";
			this.RadioButtonTap.AutoSize = true;
			System.Windows.Forms.RadioButton radioButtonTap = this.RadioButtonTap;
			location = new System.Drawing.Point(135, 12);
			radioButtonTap.Location = location;
			this.RadioButtonTap.Name = "RadioButtonTap";
			System.Windows.Forms.RadioButton radioButtonTap2 = this.RadioButtonTap;
			size = new System.Drawing.Size(44, 17);
			radioButtonTap2.Size = size;
			this.RadioButtonTap.TabIndex = 12;
			this.RadioButtonTap.Text = "Tap";
			this.RadioButtonTap.UseVisualStyleBackColor = true;
			this.RadioButtonThread.AutoSize = true;
			this.RadioButtonThread.Checked = true;
			System.Windows.Forms.RadioButton radioButtonThread = this.RadioButtonThread;
			location = new System.Drawing.Point(14, 12);
			radioButtonThread.Location = location;
			this.RadioButtonThread.Name = "RadioButtonThread";
			System.Windows.Forms.RadioButton radioButtonThread2 = this.RadioButtonThread;
			size = new System.Drawing.Size(59, 17);
			radioButtonThread2.Size = size;
			this.RadioButtonThread.TabIndex = 11;
			this.RadioButtonThread.TabStop = true;
			this.RadioButtonThread.Text = "Thread";
			this.RadioButtonThread.UseVisualStyleBackColor = true;
			this.GroupBoxNumericalDefinition.Controls.Add(this.ComboBoxThreadDescriptionThin);
			this.GroupBoxNumericalDefinition.Controls.Add(this.LabelType);
			this.GroupBoxNumericalDefinition.Controls.Add(this.ComboBoxNoStandard);
			this.GroupBoxNumericalDefinition.Controls.Add(this.TextBoxPitch);
			this.GroupBoxNumericalDefinition.Controls.Add(this.RadioButtonLeftThreaded);
			this.GroupBoxNumericalDefinition.Controls.Add(this.LabelPitch);
			this.GroupBoxNumericalDefinition.Controls.Add(this.RadioButtonRightThreaded);
			this.GroupBoxNumericalDefinition.Controls.Add(this.TextBoxThreadDepth);
			this.GroupBoxNumericalDefinition.Controls.Add(this.ComboBoxThreadDescriptionThick);
			this.GroupBoxNumericalDefinition.Controls.Add(this.LabelthreadDepth);
			this.GroupBoxNumericalDefinition.Controls.Add(this.ComboBoxType);
			this.GroupBoxNumericalDefinition.Controls.Add(this.LabelThreadDescription);
			System.Windows.Forms.GroupBox groupBoxNumericalDefinition = this.GroupBoxNumericalDefinition;
			location = new System.Drawing.Point(6, 47);
			groupBoxNumericalDefinition.Location = location;
			this.GroupBoxNumericalDefinition.Name = "GroupBoxNumericalDefinition";
			System.Windows.Forms.GroupBox groupBoxNumericalDefinition2 = this.GroupBoxNumericalDefinition;
			size = new System.Drawing.Size(236, 163);
			groupBoxNumericalDefinition2.Size = size;
			this.GroupBoxNumericalDefinition.TabIndex = 30;
			this.GroupBoxNumericalDefinition.TabStop = false;
			this.GroupBoxNumericalDefinition.Text = "Numerical Definition";
			this.ComboBoxThreadDescriptionThin.FormattingEnabled = true;
			this.ComboBoxThreadDescriptionThin.Items.AddRange(new object[26]
			{
				"M8x1", "M10x1", "M10x1.25", "M12x1.25", "M12x1.5", "M14x1.5", "M16x1.5", "M18x1.5", "M18x2", "M20x1.5",
				"M20x2", "M22x1.5", "M22x2", "M24x2", "M27x2", "M30x2", "M33x2", "M36x3", "M39x3", "M42x3",
				"M45x3", "M48x3", "M52x4", "M56x4", "M60x4", "M64x4"
			});
			System.Windows.Forms.ComboBox comboBoxThreadDescriptionThin = this.ComboBoxThreadDescriptionThin;
			location = new System.Drawing.Point(111, 42);
			comboBoxThreadDescriptionThin.Location = location;
			this.ComboBoxThreadDescriptionThin.Name = "ComboBoxThreadDescriptionThin";
			System.Windows.Forms.ComboBox comboBoxThreadDescriptionThin2 = this.ComboBoxThreadDescriptionThin;
			size = new System.Drawing.Size(116, 21);
			comboBoxThreadDescriptionThin2.Size = size;
			this.ComboBoxThreadDescriptionThin.TabIndex = 11;
			this.ComboBoxThreadDescriptionThin.Text = "M10x1.5";
			this.LabelType.AutoSize = true;
			System.Windows.Forms.Label labelType = this.LabelType;
			location = new System.Drawing.Point(7, 25);
			labelType.Location = location;
			this.LabelType.Name = "LabelType";
			System.Windows.Forms.Label labelType2 = this.LabelType;
			size = new System.Drawing.Size(34, 13);
			labelType2.Size = size;
			this.LabelType.TabIndex = 5;
			this.LabelType.Text = "Type:";
			this.ComboBoxNoStandard.Enabled = false;
			this.ComboBoxNoStandard.FormattingEnabled = true;
			this.ComboBoxNoStandard.Items.AddRange(new object[34]
			{
				"M1", "M1.2", "M1.4", "M1.6", "M1.8", "M2", "M2.5", "M3", "M3.5", "M4",
				"M5", "M6", "M7", "M8", "M10", "M12", "M14", "M16", "M18", "M20",
				"M22", "M24", "M27", "M30", "M33", "M36", "M39", "M42", "M45", "M48",
				"M52", "M56", "M60", "M64"
			});
			System.Windows.Forms.ComboBox comboBoxNoStandard = this.ComboBoxNoStandard;
			location = new System.Drawing.Point(110, 42);
			comboBoxNoStandard.Location = location;
			this.ComboBoxNoStandard.Name = "ComboBoxNoStandard";
			System.Windows.Forms.ComboBox comboBoxNoStandard2 = this.ComboBoxNoStandard;
			size = new System.Drawing.Size(116, 21);
			comboBoxNoStandard2.Size = size;
			this.ComboBoxNoStandard.TabIndex = 15;
			System.Windows.Forms.TextBox textBoxPitch = this.TextBoxPitch;
			location = new System.Drawing.Point(111, 95);
			textBoxPitch.Location = location;
			this.TextBoxPitch.Name = "TextBoxPitch";
			System.Windows.Forms.TextBox textBoxPitch2 = this.TextBoxPitch;
			size = new System.Drawing.Size(116, 20);
			textBoxPitch2.Size = size;
			this.TextBoxPitch.TabIndex = 1;
			this.TextBoxPitch.Text = "1.5";
			this.RadioButtonLeftThreaded.AutoSize = true;
			System.Windows.Forms.RadioButton radioButtonLeftThreaded = this.RadioButtonLeftThreaded;
			location = new System.Drawing.Point(127, 130);
			radioButtonLeftThreaded.Location = location;
			this.RadioButtonLeftThreaded.Name = "RadioButtonLeftThreaded";
			System.Windows.Forms.RadioButton radioButtonLeftThreaded2 = this.RadioButtonLeftThreaded;
			size = new System.Drawing.Size(92, 17);
			radioButtonLeftThreaded2.Size = size;
			this.RadioButtonLeftThreaded.TabIndex = 10;
			this.RadioButtonLeftThreaded.Text = "Left-Threaded";
			this.RadioButtonLeftThreaded.UseVisualStyleBackColor = true;
			this.LabelPitch.AutoSize = true;
			System.Windows.Forms.Label labelPitch = this.LabelPitch;
			location = new System.Drawing.Point(7, 102);
			labelPitch.Location = location;
			this.LabelPitch.Name = "LabelPitch";
			System.Windows.Forms.Label labelPitch2 = this.LabelPitch;
			size = new System.Drawing.Size(50, 13);
			labelPitch2.Size = size;
			this.LabelPitch.TabIndex = 2;
			this.LabelPitch.Text = "Pitch (P):";
			this.RadioButtonRightThreaded.AutoSize = true;
			this.RadioButtonRightThreaded.Checked = true;
			System.Windows.Forms.RadioButton radioButtonRightThreaded = this.RadioButtonRightThreaded;
			location = new System.Drawing.Point(10, 130);
			radioButtonRightThreaded.Location = location;
			this.RadioButtonRightThreaded.Name = "RadioButtonRightThreaded";
			System.Windows.Forms.RadioButton radioButtonRightThreaded2 = this.RadioButtonRightThreaded;
			size = new System.Drawing.Size(99, 17);
			radioButtonRightThreaded2.Size = size;
			this.RadioButtonRightThreaded.TabIndex = 9;
			this.RadioButtonRightThreaded.TabStop = true;
			this.RadioButtonRightThreaded.Text = "Right-Threaded";
			this.RadioButtonRightThreaded.UseVisualStyleBackColor = true;
			System.Windows.Forms.TextBox textBoxThreadDepth = this.TextBoxThreadDepth;
			location = new System.Drawing.Point(110, 71);
			textBoxThreadDepth.Location = location;
			this.TextBoxThreadDepth.Name = "TextBoxThreadDepth";
			System.Windows.Forms.TextBox textBoxThreadDepth2 = this.TextBoxThreadDepth;
			size = new System.Drawing.Size(117, 20);
			textBoxThreadDepth2.Size = size;
			this.TextBoxThreadDepth.TabIndex = 3;
			this.TextBoxThreadDepth.Text = "10";
			this.ComboBoxThreadDescriptionThick.FormattingEnabled = true;
			this.ComboBoxThreadDescriptionThick.Items.AddRange(new object[34]
			{
				"M1", "M1.2", "M1.4", "M1.6", "M1.8", "M2", "M2.5", "M3", "M3.5", "M4",
				"M5", "M6", "M7", "M8", "M10", "M12", "M14", "M16", "M18", "M20",
				"M22", "M24", "M27", "M30", "M33", "M36", "M39", "M42", "M45", "M48",
				"M52", "M56", "M60", "M64"
			});
			System.Windows.Forms.ComboBox comboBoxThreadDescriptionThick = this.ComboBoxThreadDescriptionThick;
			location = new System.Drawing.Point(110, 42);
			comboBoxThreadDescriptionThick.Location = location;
			this.ComboBoxThreadDescriptionThick.Name = "ComboBoxThreadDescriptionThick";
			System.Windows.Forms.ComboBox comboBoxThreadDescriptionThick2 = this.ComboBoxThreadDescriptionThick;
			size = new System.Drawing.Size(116, 21);
			comboBoxThreadDescriptionThick2.Size = size;
			this.ComboBoxThreadDescriptionThick.TabIndex = 8;
			this.ComboBoxThreadDescriptionThick.Text = "M10";
			this.LabelthreadDepth.AutoSize = true;
			System.Windows.Forms.Label labelthreadDepth = this.LabelthreadDepth;
			location = new System.Drawing.Point(6, 78);
			labelthreadDepth.Location = location;
			this.LabelthreadDepth.Name = "LabelthreadDepth";
			System.Windows.Forms.Label labelthreadDepth2 = this.LabelthreadDepth;
			size = new System.Drawing.Size(76, 13);
			labelthreadDepth2.Size = size;
			this.LabelthreadDepth.TabIndex = 4;
			this.LabelthreadDepth.Text = "Thread Depth:";
			this.ComboBoxType.FormattingEnabled = true;
			this.ComboBoxType.Items.AddRange(new object[3] { "Metric Thick Pitch", "Metric Thin Pitch", "No Standard" });
			System.Windows.Forms.ComboBox comboBoxType = this.ComboBoxType;
			location = new System.Drawing.Point(111, 16);
			comboBoxType.Location = location;
			this.ComboBoxType.Name = "ComboBoxType";
			System.Windows.Forms.ComboBox comboBoxType2 = this.ComboBoxType;
			size = new System.Drawing.Size(116, 21);
			comboBoxType2.Size = size;
			this.ComboBoxType.TabIndex = 7;
			this.ComboBoxType.Text = "Metric Thick Pitch";
			this.LabelThreadDescription.AutoSize = true;
			System.Windows.Forms.Label labelThreadDescription = this.LabelThreadDescription;
			location = new System.Drawing.Point(7, 50);
			labelThreadDescription.Location = location;
			this.LabelThreadDescription.Name = "LabelThreadDescription";
			System.Windows.Forms.Label labelThreadDescription2 = this.LabelThreadDescription;
			size = new System.Drawing.Size(100, 13);
			labelThreadDescription2.Size = size;
			this.LabelThreadDescription.TabIndex = 6;
			this.LabelThreadDescription.Text = "Thread Description:";
			this.ButtonReverse.Enabled = false;
			System.Windows.Forms.Button buttonReverse = this.ButtonReverse;
			location = new System.Drawing.Point(254, 177);
			buttonReverse.Location = location;
			this.ButtonReverse.Name = "ButtonReverse";
			System.Windows.Forms.Button buttonReverse2 = this.ButtonReverse;
			size = new System.Drawing.Size(129, 23);
			buttonReverse2.Size = size;
			this.ButtonReverse.TabIndex = 34;
			this.ButtonReverse.Text = "Reverse Direction";
			this.ButtonReverse.UseVisualStyleBackColor = true;
			System.Windows.Forms.TextBox textBoxRo = this.TextBoxRo1;
			location = new System.Drawing.Point(254, 125);
			textBoxRo.Location = location;
			this.TextBoxRo1.Name = "TextBoxRo1";
			System.Windows.Forms.TextBox textBoxRo2 = this.TextBoxRo1;
			size = new System.Drawing.Size(100, 20);
			textBoxRo2.Size = size;
			this.TextBoxRo1.TabIndex = 35;
			this.TextBoxRo1.Visible = false;
			this.PictureBoxTap.Image = (System.Drawing.Image)resources.GetObject("PictureBoxTap.Image");
			System.Windows.Forms.PictureBox pictureBoxTap = this.PictureBoxTap;
			location = new System.Drawing.Point(254, 18);
			pictureBoxTap.Location = location;
			this.PictureBoxTap.Name = "PictureBoxTap";
			System.Windows.Forms.PictureBox pictureBoxTap2 = this.PictureBoxTap;
			size = new System.Drawing.Size(90, 91);
			pictureBoxTap2.Size = size;
			this.PictureBoxTap.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.PictureBoxTap.TabIndex = 31;
			this.PictureBoxTap.TabStop = false;
			this.PictureBoxTap.Visible = false;
			this.PictureBoxThread.Image = (System.Drawing.Image)resources.GetObject("PictureBoxThread.Image");
			System.Windows.Forms.PictureBox pictureBoxThread = this.PictureBoxThread;
			location = new System.Drawing.Point(254, 21);
			pictureBoxThread.Location = location;
			this.PictureBoxThread.Name = "PictureBoxThread";
			System.Windows.Forms.PictureBox pictureBoxThread2 = this.PictureBoxThread;
			size = new System.Drawing.Size(91, 88);
			pictureBoxThread2.Size = size;
			this.PictureBoxThread.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.PictureBoxThread.TabIndex = 32;
			this.PictureBoxThread.TabStop = false;
			this.TabPageSpring.Controls.Add(this.TabControl3);
			System.Windows.Forms.TabPage tabPageSpring = this.TabPageSpring;
			location = new System.Drawing.Point(4, 22);
			tabPageSpring.Location = location;
			this.TabPageSpring.Name = "TabPageSpring";
			System.Windows.Forms.TabPage tabPageSpring2 = this.TabPageSpring;
			padding = new System.Windows.Forms.Padding(3);
			tabPageSpring2.Padding = padding;
			System.Windows.Forms.TabPage tabPageSpring3 = this.TabPageSpring;
			size = new System.Drawing.Size(842, 242);
			tabPageSpring3.Size = size;
			this.TabPageSpring.TabIndex = 8;
			this.TabPageSpring.Text = "Spring";
			this.TabPageSpring.UseVisualStyleBackColor = true;
			this.TabControl3.Controls.Add(this.CompressionSpring);
			this.TabControl3.Controls.Add(this.MoldSpring);
			System.Windows.Forms.TabControl tabControl3 = this.TabControl3;
			location = new System.Drawing.Point(3, 3);
			tabControl3.Location = location;
			this.TabControl3.Name = "TabControl3";
			this.TabControl3.SelectedIndex = 0;
			System.Windows.Forms.TabControl tabControl4 = this.TabControl3;
			size = new System.Drawing.Size(833, 233);
			tabControl4.Size = size;
			this.TabControl3.TabIndex = 17;
			this.CompressionSpring.Controls.Add(this.ButtoncompressionSpring);
			this.CompressionSpring.Controls.Add(this.PictureBox20);
			this.CompressionSpring.Controls.Add(this.DataGridViewcompressionspring);
			this.CompressionSpring.Controls.Add(this.Label22);
			this.CompressionSpring.Controls.Add(this.TextBoxCompspringd);
			this.CompressionSpring.Controls.Add(this.Label23);
			this.CompressionSpring.Controls.Add(this.TextBoxCompspringL0);
			this.CompressionSpring.Controls.Add(this.Label24);
			this.CompressionSpring.Controls.Add(this.TextBoxCompspringDd);
			this.CompressionSpring.Controls.Add(this.Label25);
			this.CompressionSpring.Controls.Add(this.TextBoxCompspringDh);
			this.CompressionSpring.Controls.Add(this.Button4);
			System.Windows.Forms.TabPage tabPage7 = this.CompressionSpring;
			location = new System.Drawing.Point(4, 22);
			tabPage7.Location = location;
			this.CompressionSpring.Name = "CompressionSpring";
			System.Windows.Forms.TabPage tabPage8 = this.CompressionSpring;
			padding = new System.Windows.Forms.Padding(3);
			tabPage8.Padding = padding;
			System.Windows.Forms.TabPage tabPage9 = this.CompressionSpring;
			size = new System.Drawing.Size(825, 207);
			tabPage9.Size = size;
			this.CompressionSpring.TabIndex = 1;
			this.CompressionSpring.Text = "Compression Spring";
			this.CompressionSpring.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button buttoncompressionSpring = this.ButtoncompressionSpring;
			location = new System.Drawing.Point(109, 172);
			buttoncompressionSpring.Location = location;
			this.ButtoncompressionSpring.Name = "ButtoncompressionSpring";
			System.Windows.Forms.Button buttoncompressionSpring2 = this.ButtoncompressionSpring;
			size = new System.Drawing.Size(101, 23);
			buttoncompressionSpring2.Size = size;
			this.ButtoncompressionSpring.TabIndex = 25;
			this.ButtoncompressionSpring.Text = "Create Spring";
			this.ButtoncompressionSpring.UseVisualStyleBackColor = true;
			this.PictureBox20.Image = (System.Drawing.Image)resources.GetObject("PictureBox20.Image");
			System.Windows.Forms.PictureBox pictureBox39 = this.PictureBox20;
			location = new System.Drawing.Point(3, 3);
			pictureBox39.Location = location;
			this.PictureBox20.Name = "PictureBox20";
			System.Windows.Forms.PictureBox pictureBox40 = this.PictureBox20;
			size = new System.Drawing.Size(278, 102);
			pictureBox40.Size = size;
			this.PictureBox20.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox20.TabIndex = 24;
			this.PictureBox20.TabStop = false;
			this.DataGridViewcompressionspring.AllowUserToDeleteRows = false;
			this.DataGridViewcompressionspring.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewcompressionspring.Columns.AddRange(this.DataGridViewTextBoxColumn7, this.DataGridViewTextBoxColumn8, this.DataGridViewTextBoxColumn9, this.DataGridViewTextBoxColumn10);
			System.Windows.Forms.DataGridView dataGridViewcompressionspring = this.DataGridViewcompressionspring;
			location = new System.Drawing.Point(313, 4);
			dataGridViewcompressionspring.Location = location;
			this.DataGridViewcompressionspring.Name = "DataGridViewcompressionspring";
			this.DataGridViewcompressionspring.ReadOnly = true;
			System.Windows.Forms.DataGridView dataGridViewcompressionspring2 = this.DataGridViewcompressionspring;
			size = new System.Drawing.Size(489, 191);
			dataGridViewcompressionspring2.Size = size;
			this.DataGridViewcompressionspring.TabIndex = 23;
			this.DataGridViewTextBoxColumn7.HeaderText = "d(mm)";
			this.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
			this.DataGridViewTextBoxColumn7.ReadOnly = true;
			this.DataGridViewTextBoxColumn8.HeaderText = "Dh(mm)";
			this.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
			this.DataGridViewTextBoxColumn8.ReadOnly = true;
			this.DataGridViewTextBoxColumn9.HeaderText = "Dd(mm)";
			this.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9";
			this.DataGridViewTextBoxColumn9.ReadOnly = true;
			this.DataGridViewTextBoxColumn10.HeaderText = "L0(mm)";
			this.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10";
			this.DataGridViewTextBoxColumn10.ReadOnly = true;
			this.Label22.AutoSize = true;
			System.Windows.Forms.Label label39 = this.Label22;
			location = new System.Drawing.Point(9, 117);
			label39.Location = location;
			this.Label22.Name = "Label22";
			System.Windows.Forms.Label label40 = this.Label22;
			size = new System.Drawing.Size(35, 13);
			label40.Size = size;
			this.Label22.TabIndex = 22;
			this.Label22.Text = "d(mm)";
			System.Windows.Forms.TextBox textBoxCompspringd = this.TextBoxCompspringd;
			location = new System.Drawing.Point(56, 114);
			textBoxCompspringd.Location = location;
			this.TextBoxCompspringd.Name = "TextBoxCompspringd";
			System.Windows.Forms.TextBox textBoxCompspringd2 = this.TextBoxCompspringd;
			size = new System.Drawing.Size(100, 20);
			textBoxCompspringd2.Size = size;
			this.TextBoxCompspringd.TabIndex = 21;
			this.TextBoxCompspringd.Text = "0.2";
			this.Label23.AutoSize = true;
			System.Windows.Forms.Label label41 = this.Label23;
			location = new System.Drawing.Point(167, 138);
			label41.Location = location;
			this.Label23.Name = "Label23";
			System.Windows.Forms.Label label42 = this.Label23;
			size = new System.Drawing.Size(41, 13);
			label42.Size = size;
			this.Label23.TabIndex = 20;
			this.Label23.Text = "L0(mm)";
			System.Windows.Forms.TextBox textBoxCompspringL = this.TextBoxCompspringL0;
			location = new System.Drawing.Point(210, 135);
			textBoxCompspringL.Location = location;
			this.TextBoxCompspringL0.Name = "TextBoxCompspringL0";
			System.Windows.Forms.TextBox textBoxCompspringL2 = this.TextBoxCompspringL0;
			size = new System.Drawing.Size(100, 20);
			textBoxCompspringL2.Size = size;
			this.TextBoxCompspringL0.TabIndex = 19;
			this.TextBoxCompspringL0.Text = "5.4";
			this.Label24.AutoSize = true;
			System.Windows.Forms.Label label43 = this.Label24;
			location = new System.Drawing.Point(167, 116);
			label43.Location = location;
			this.Label24.Name = "Label24";
			System.Windows.Forms.Label label44 = this.Label24;
			size = new System.Drawing.Size(43, 13);
			label44.Size = size;
			this.Label24.TabIndex = 18;
			this.Label24.Text = "Dd(mm)";
			System.Windows.Forms.TextBox textBoxCompspringDd = this.TextBoxCompspringDd;
			location = new System.Drawing.Point(210, 113);
			textBoxCompspringDd.Location = location;
			this.TextBoxCompspringDd.Name = "TextBoxCompspringDd";
			System.Windows.Forms.TextBox textBoxCompspringDd2 = this.TextBoxCompspringDd;
			size = new System.Drawing.Size(100, 20);
			textBoxCompspringDd2.Size = size;
			this.TextBoxCompspringDd.TabIndex = 17;
			this.TextBoxCompspringDd.Text = "2";
			this.Label25.AutoSize = true;
			System.Windows.Forms.Label label45 = this.Label25;
			location = new System.Drawing.Point(9, 138);
			label45.Location = location;
			this.Label25.Name = "Label25";
			System.Windows.Forms.Label label46 = this.Label25;
			size = new System.Drawing.Size(43, 13);
			label46.Size = size;
			this.Label25.TabIndex = 16;
			this.Label25.Text = "Dh(mm)";
			System.Windows.Forms.TextBox textBoxCompspringDh = this.TextBoxCompspringDh;
			location = new System.Drawing.Point(56, 135);
			textBoxCompspringDh.Location = location;
			this.TextBoxCompspringDh.Name = "TextBoxCompspringDh";
			System.Windows.Forms.TextBox textBoxCompspringDh2 = this.TextBoxCompspringDh;
			size = new System.Drawing.Size(100, 20);
			textBoxCompspringDh2.Size = size;
			this.TextBoxCompspringDh.TabIndex = 15;
			this.TextBoxCompspringDh.Text = "3.1";
			System.Windows.Forms.Button button = this.Button4;
			location = new System.Drawing.Point(84, 342);
			button.Location = location;
			this.Button4.Name = "Button4";
			System.Windows.Forms.Button button2 = this.Button4;
			size = new System.Drawing.Size(75, 23);
			button2.Size = size;
			this.Button4.TabIndex = 0;
			this.Button4.Text = "Create";
			this.Button4.UseVisualStyleBackColor = true;
			this.MoldSpring.Controls.Add(this.Buttonmoldspring);
			this.MoldSpring.Controls.Add(this.Label26);
			this.MoldSpring.Controls.Add(this.DataGridViewMoldSpring);
			this.MoldSpring.Controls.Add(this.TextBoxPartNumber);
			this.MoldSpring.Controls.Add(this.Label27);
			this.MoldSpring.Controls.Add(this.TextBoxh);
			this.MoldSpring.Controls.Add(this.Label28);
			this.MoldSpring.Controls.Add(this.TextBoxb);
			this.MoldSpring.Controls.Add(this.Label29);
			this.MoldSpring.Controls.Add(this.TextBoxL0);
			this.MoldSpring.Controls.Add(this.Label30);
			this.MoldSpring.Controls.Add(this.TextBoxDd);
			this.MoldSpring.Controls.Add(this.Label31);
			this.MoldSpring.Controls.Add(this.TextBoxDh);
			this.MoldSpring.Controls.Add(this.ButtonRS);
			this.MoldSpring.Controls.Add(this.PictureBox21);
			System.Windows.Forms.TabPage moldSpring = this.MoldSpring;
			location = new System.Drawing.Point(4, 22);
			moldSpring.Location = location;
			this.MoldSpring.Name = "MoldSpring";
			System.Windows.Forms.TabPage moldSpring2 = this.MoldSpring;
			padding = new System.Windows.Forms.Padding(3);
			moldSpring2.Padding = padding;
			System.Windows.Forms.TabPage moldSpring3 = this.MoldSpring;
			size = new System.Drawing.Size(825, 207);
			moldSpring3.Size = size;
			this.MoldSpring.TabIndex = 0;
			this.MoldSpring.Text = "Mold Spring";
			this.MoldSpring.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button buttonmoldspring = this.Buttonmoldspring;
			location = new System.Drawing.Point(142, 178);
			buttonmoldspring.Location = location;
			this.Buttonmoldspring.Name = "Buttonmoldspring";
			System.Windows.Forms.Button buttonmoldspring2 = this.Buttonmoldspring;
			size = new System.Drawing.Size(101, 23);
			buttonmoldspring2.Size = size;
			this.Buttonmoldspring.TabIndex = 26;
			this.Buttonmoldspring.Text = "Create Spring";
			this.Buttonmoldspring.UseVisualStyleBackColor = true;
			this.Label26.AutoSize = true;
			System.Windows.Forms.Label label47 = this.Label26;
			location = new System.Drawing.Point(11, 119);
			label47.Location = location;
			this.Label26.Name = "Label26";
			System.Windows.Forms.Label label48 = this.Label26;
			size = new System.Drawing.Size(66, 13);
			label48.Size = size;
			this.Label26.TabIndex = 18;
			this.Label26.Text = "Part Number";
			this.DataGridViewMoldSpring.AllowUserToDeleteRows = false;
			this.DataGridViewMoldSpring.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewMoldSpring.Columns.AddRange(this.DataGridViewTextBoxColumn1, this.DataGridViewTextBoxColumn2, this.DataGridViewTextBoxColumn3, this.DataGridViewTextBoxColumn4, this.DataGridViewTextBoxColumn5, this.DataGridViewTextBoxColumn6, this.Column5);
			System.Windows.Forms.DataGridView dataGridViewMoldSpring = this.DataGridViewMoldSpring;
			location = new System.Drawing.Point(335, 0);
			dataGridViewMoldSpring.Location = location;
			this.DataGridViewMoldSpring.Name = "DataGridViewMoldSpring";
			this.DataGridViewMoldSpring.ReadOnly = true;
			System.Windows.Forms.DataGridView dataGridViewMoldSpring2 = this.DataGridViewMoldSpring;
			size = new System.Drawing.Size(484, 198);
			dataGridViewMoldSpring2.Size = size;
			this.DataGridViewMoldSpring.TabIndex = 5;
			this.DataGridViewTextBoxColumn1.HeaderText = "PartNumber";
			this.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
			this.DataGridViewTextBoxColumn1.ReadOnly = true;
			this.DataGridViewTextBoxColumn2.HeaderText = "Dh(mm)";
			this.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
			this.DataGridViewTextBoxColumn2.ReadOnly = true;
			this.DataGridViewTextBoxColumn3.HeaderText = "Dd(mm)";
			this.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
			this.DataGridViewTextBoxColumn3.ReadOnly = true;
			this.DataGridViewTextBoxColumn4.HeaderText = "L0(mm)";
			this.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
			this.DataGridViewTextBoxColumn4.ReadOnly = true;
			this.DataGridViewTextBoxColumn5.HeaderText = "b(mm)";
			this.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
			this.DataGridViewTextBoxColumn5.ReadOnly = true;
			this.DataGridViewTextBoxColumn6.HeaderText = "h(mm)";
			this.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
			this.DataGridViewTextBoxColumn6.ReadOnly = true;
			this.Column5.HeaderText = "R(N.mm)";
			this.Column5.Name = "Column5";
			this.Column5.ReadOnly = true;
			System.Windows.Forms.TextBox textBoxPartNumber = this.TextBoxPartNumber;
			location = new System.Drawing.Point(81, 116);
			textBoxPartNumber.Location = location;
			this.TextBoxPartNumber.Name = "TextBoxPartNumber";
			System.Windows.Forms.TextBox textBoxPartNumber2 = this.TextBoxPartNumber;
			size = new System.Drawing.Size(100, 20);
			textBoxPartNumber2.Size = size;
			this.TextBoxPartNumber.TabIndex = 17;
			this.Label27.AutoSize = true;
			System.Windows.Forms.Label label49 = this.Label27;
			location = new System.Drawing.Point(45, 310);
			label49.Location = location;
			this.Label27.Name = "Label27";
			System.Windows.Forms.Label label50 = this.Label27;
			size = new System.Drawing.Size(35, 13);
			label50.Size = size;
			this.Label27.TabIndex = 16;
			this.Label27.Text = "h(mm)";
			System.Windows.Forms.TextBox textBoxh = this.TextBoxh;
			location = new System.Drawing.Point(123, 307);
			textBoxh.Location = location;
			this.TextBoxh.Name = "TextBoxh";
			System.Windows.Forms.TextBox textBoxh2 = this.TextBoxh;
			size = new System.Drawing.Size(100, 20);
			textBoxh2.Size = size;
			this.TextBoxh.TabIndex = 15;
			this.Label28.AutoSize = true;
			System.Windows.Forms.Label label51 = this.Label28;
			location = new System.Drawing.Point(45, 280);
			label51.Location = location;
			this.Label28.Name = "Label28";
			System.Windows.Forms.Label label52 = this.Label28;
			size = new System.Drawing.Size(35, 13);
			label52.Size = size;
			this.Label28.TabIndex = 14;
			this.Label28.Text = "b(mm)";
			System.Windows.Forms.TextBox textBoxb = this.TextBoxb;
			location = new System.Drawing.Point(123, 277);
			textBoxb.Location = location;
			this.TextBoxb.Name = "TextBoxb";
			System.Windows.Forms.TextBox textBoxb2 = this.TextBoxb;
			size = new System.Drawing.Size(100, 20);
			textBoxb2.Size = size;
			this.TextBoxb.TabIndex = 13;
			this.Label29.AutoSize = true;
			System.Windows.Forms.Label label53 = this.Label29;
			location = new System.Drawing.Point(45, 252);
			label53.Location = location;
			this.Label29.Name = "Label29";
			System.Windows.Forms.Label label54 = this.Label29;
			size = new System.Drawing.Size(41, 13);
			label54.Size = size;
			this.Label29.TabIndex = 12;
			this.Label29.Text = "L0(mm)";
			System.Windows.Forms.TextBox textBoxL = this.TextBoxL0;
			location = new System.Drawing.Point(123, 249);
			textBoxL.Location = location;
			this.TextBoxL0.Name = "TextBoxL0";
			System.Windows.Forms.TextBox textBoxL2 = this.TextBoxL0;
			size = new System.Drawing.Size(100, 20);
			textBoxL2.Size = size;
			this.TextBoxL0.TabIndex = 11;
			this.Label30.AutoSize = true;
			System.Windows.Forms.Label label55 = this.Label30;
			location = new System.Drawing.Point(190, 146);
			label55.Location = location;
			this.Label30.Name = "Label30";
			System.Windows.Forms.Label label56 = this.Label30;
			size = new System.Drawing.Size(43, 13);
			label56.Size = size;
			this.Label30.TabIndex = 10;
			this.Label30.Text = "Dd(mm)";
			System.Windows.Forms.TextBox textBoxDd = this.TextBoxDd;
			location = new System.Drawing.Point(239, 143);
			textBoxDd.Location = location;
			this.TextBoxDd.Name = "TextBoxDd";
			System.Windows.Forms.TextBox textBoxDd2 = this.TextBoxDd;
			size = new System.Drawing.Size(90, 20);
			textBoxDd2.Size = size;
			this.TextBoxDd.TabIndex = 9;
			this.Label31.AutoSize = true;
			System.Windows.Forms.Label label57 = this.Label31;
			location = new System.Drawing.Point(11, 146);
			label57.Location = location;
			this.Label31.Name = "Label31";
			System.Windows.Forms.Label label58 = this.Label31;
			size = new System.Drawing.Size(43, 13);
			label58.Size = size;
			this.Label31.TabIndex = 8;
			this.Label31.Text = "Dh(mm)";
			System.Windows.Forms.TextBox textBoxDh = this.TextBoxDh;
			location = new System.Drawing.Point(81, 143);
			textBoxDh.Location = location;
			this.TextBoxDh.Name = "TextBoxDh";
			System.Windows.Forms.TextBox textBoxDh2 = this.TextBoxDh;
			size = new System.Drawing.Size(100, 20);
			textBoxDh2.Size = size;
			this.TextBoxDh.TabIndex = 7;
			System.Windows.Forms.Button buttonRS = this.ButtonRS;
			location = new System.Drawing.Point(87, 342);
			buttonRS.Location = location;
			this.ButtonRS.Name = "ButtonRS";
			System.Windows.Forms.Button buttonRS2 = this.ButtonRS;
			size = new System.Drawing.Size(75, 23);
			buttonRS2.Size = size;
			this.ButtonRS.TabIndex = 0;
			this.ButtonRS.Text = "Create";
			this.ButtonRS.UseVisualStyleBackColor = true;
			this.PictureBox21.Image = (System.Drawing.Image)resources.GetObject("PictureBox21.Image");
			System.Windows.Forms.PictureBox pictureBox41 = this.PictureBox21;
			location = new System.Drawing.Point(3, 6);
			pictureBox41.Location = location;
			this.PictureBox21.Name = "PictureBox21";
			System.Windows.Forms.PictureBox pictureBox42 = this.PictureBox21;
			size = new System.Drawing.Size(220, 106);
			pictureBox42.Size = size;
			this.PictureBox21.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox21.TabIndex = 6;
			this.PictureBox21.TabStop = false;
			this.TabPageFarsiTools.Controls.Add(this.ButtonFarsiNevis);
			this.TabPageFarsiTools.Controls.Add(this.ComboBoxFontFarsi);
			this.TabPageFarsiTools.Controls.Add(this.ComboBoxSizeFarsi);
			this.TabPageFarsiTools.Controls.Add(this.Label20);
			this.TabPageFarsiTools.Controls.Add(this.Label21);
			this.TabPageFarsiTools.Controls.Add(this.TextBoxFarsiInDrafting);
			this.TabPageFarsiTools.Controls.Add(this.Buttoncreate);
			this.TabPageFarsiTools.Controls.Add(this.TextBoxFarsiTextConvertedtoChar);
			this.TabPageFarsiTools.Controls.Add(this.TextBoxconvertpersiancomment);
			this.TabPageFarsiTools.Controls.Add(this.LabelFarsiNevisi);
			this.TabPageFarsiTools.Controls.Add(this.TextBoxFarsi);
			System.Windows.Forms.TabPage tabPageFarsiTools = this.TabPageFarsiTools;
			location = new System.Drawing.Point(4, 22);
			tabPageFarsiTools.Location = location;
			this.TabPageFarsiTools.Name = "TabPageFarsiTools";
			System.Windows.Forms.TabPage tabPageFarsiTools2 = this.TabPageFarsiTools;
			padding = new System.Windows.Forms.Padding(3);
			tabPageFarsiTools2.Padding = padding;
			System.Windows.Forms.TabPage tabPageFarsiTools3 = this.TabPageFarsiTools;
			size = new System.Drawing.Size(842, 242);
			tabPageFarsiTools3.Size = size;
			this.TabPageFarsiTools.TabIndex = 7;
			this.TabPageFarsiTools.Text = "Farsi Tools";
			this.TabPageFarsiTools.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button buttonFarsiNevis = this.ButtonFarsiNevis;
			location = new System.Drawing.Point(200, 59);
			buttonFarsiNevis.Location = location;
			this.ButtonFarsiNevis.Name = "ButtonFarsiNevis";
			System.Windows.Forms.Button buttonFarsiNevis2 = this.ButtonFarsiNevis;
			size = new System.Drawing.Size(158, 23);
			buttonFarsiNevis2.Size = size;
			this.ButtonFarsiNevis.TabIndex = 36;
			this.ButtonFarsiNevis.Text = "Text To Sketch (Persian)";
			this.ButtonFarsiNevis.UseVisualStyleBackColor = true;
			this.ComboBoxFontFarsi.FormattingEnabled = true;
			System.Windows.Forms.ComboBox comboBoxFontFarsi = this.ComboBoxFontFarsi;
			location = new System.Drawing.Point(483, 31);
			comboBoxFontFarsi.Location = location;
			this.ComboBoxFontFarsi.Name = "ComboBoxFontFarsi";
			System.Windows.Forms.ComboBox comboBoxFontFarsi2 = this.ComboBoxFontFarsi;
			size = new System.Drawing.Size(121, 21);
			comboBoxFontFarsi2.Size = size;
			this.ComboBoxFontFarsi.TabIndex = 35;
			this.ComboBoxFontFarsi.Text = "F_zar Bold";
			this.ComboBoxSizeFarsi.FormattingEnabled = true;
			this.ComboBoxSizeFarsi.Items.AddRange(new object[3] { "2", "3", "5" });
			System.Windows.Forms.ComboBox comboBoxSizeFarsi = this.ComboBoxSizeFarsi;
			location = new System.Drawing.Point(624, 31);
			comboBoxSizeFarsi.Location = location;
			this.ComboBoxSizeFarsi.Name = "ComboBoxSizeFarsi";
			System.Windows.Forms.ComboBox comboBoxSizeFarsi2 = this.ComboBoxSizeFarsi;
			size = new System.Drawing.Size(121, 21);
			comboBoxSizeFarsi2.Size = size;
			this.ComboBoxSizeFarsi.TabIndex = 34;
			this.ComboBoxSizeFarsi.Text = "10";
			this.Label20.AutoSize = true;
			System.Windows.Forms.Label label59 = this.Label20;
			location = new System.Drawing.Point(666, 15);
			label59.Location = location;
			this.Label20.Name = "Label20";
			System.Windows.Forms.Label label60 = this.Label20;
			size = new System.Drawing.Size(51, 13);
			label60.Size = size;
			this.Label20.TabIndex = 33;
			this.Label20.Text = "Font Size";
			this.Label21.AutoSize = true;
			System.Windows.Forms.Label label61 = this.Label21;
			location = new System.Drawing.Point(503, 15);
			label61.Location = location;
			this.Label21.Name = "Label21";
			System.Windows.Forms.Label label62 = this.Label21;
			size = new System.Drawing.Size(28, 13);
			label62.Size = size;
			this.Label21.TabIndex = 32;
			this.Label21.Text = "Font";
			System.Windows.Forms.TextBox textBoxFarsiInDrafting = this.TextBoxFarsiInDrafting;
			location = new System.Drawing.Point(406, 116);
			textBoxFarsiInDrafting.Location = location;
			this.TextBoxFarsiInDrafting.Multiline = true;
			this.TextBoxFarsiInDrafting.Name = "TextBoxFarsiInDrafting";
			System.Windows.Forms.TextBox textBoxFarsiInDrafting2 = this.TextBoxFarsiInDrafting;
			size = new System.Drawing.Size(100, 20);
			textBoxFarsiInDrafting2.Size = size;
			this.TextBoxFarsiInDrafting.TabIndex = 31;
			this.TextBoxFarsiInDrafting.Text = resources.GetString("TextBoxFarsiInDrafting.Text");
			this.TextBoxFarsiInDrafting.Visible = false;
			System.Windows.Forms.Button buttoncreate = this.Buttoncreate;
			location = new System.Drawing.Point(58, 58);
			buttoncreate.Location = location;
			this.Buttoncreate.Name = "Buttoncreate";
			System.Windows.Forms.Button buttoncreate2 = this.Buttoncreate;
			size = new System.Drawing.Size(118, 23);
			buttoncreate2.Size = size;
			this.Buttoncreate.TabIndex = 30;
			this.Buttoncreate.Text = "Farsi Text In Drafting";
			this.Buttoncreate.UseVisualStyleBackColor = true;
			System.Windows.Forms.TextBox textBoxFarsiTextConvertedtoChar = this.TextBoxFarsiTextConvertedtoChar;
			location = new System.Drawing.Point(48, 116);
			textBoxFarsiTextConvertedtoChar.Location = location;
			this.TextBoxFarsiTextConvertedtoChar.Name = "TextBoxFarsiTextConvertedtoChar";
			System.Windows.Forms.TextBox textBoxFarsiTextConvertedtoChar2 = this.TextBoxFarsiTextConvertedtoChar;
			size = new System.Drawing.Size(311, 20);
			textBoxFarsiTextConvertedtoChar2.Size = size;
			this.TextBoxFarsiTextConvertedtoChar.TabIndex = 29;
			this.TextBoxFarsiTextConvertedtoChar.Visible = false;
			System.Windows.Forms.TextBox textBoxconvertpersiancomment = this.TextBoxconvertpersiancomment;
			location = new System.Drawing.Point(96, 162);
			textBoxconvertpersiancomment.Location = location;
			this.TextBoxconvertpersiancomment.Multiline = true;
			this.TextBoxconvertpersiancomment.Name = "TextBoxconvertpersiancomment";
			this.TextBoxconvertpersiancomment.ReadOnly = true;
			System.Windows.Forms.TextBox textBoxconvertpersiancomment2 = this.TextBoxconvertpersiancomment;
			size = new System.Drawing.Size(568, 45);
			textBoxconvertpersiancomment2.Size = size;
			this.TextBoxconvertpersiancomment.TabIndex = 27;
			this.TextBoxconvertpersiancomment.Text = "To convert Farsi or Arabic to Sketch please typing your text in the following textbox, then press \"Farsi Nevis\" bottom ,\r\n for \"Font type\" select F_xxx Type ,finally press \" Create Sketch\".";
			this.LabelFarsiNevisi.AutoSize = true;
			this.LabelFarsiNevisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 178);
			System.Windows.Forms.Label labelFarsiNevisi = this.LabelFarsiNevisi;
			location = new System.Drawing.Point(128, 139);
			labelFarsiNevisi.Location = location;
			this.LabelFarsiNevisi.Name = "LabelFarsiNevisi";
			this.LabelFarsiNevisi.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			System.Windows.Forms.Label labelFarsiNevisi2 = this.LabelFarsiNevisi;
			size = new System.Drawing.Size(480, 20);
			labelFarsiNevisi2.Size = size;
			this.LabelFarsiNevisi.TabIndex = 26;
			this.LabelFarsiNevisi.Text = "Ø¨Ø±Ø§ÛŒ ÙØ§Ø±Ø³ÛŒ Ù†ÙˆÛŒØ³ÛŒ Ù¾Ø³ Ø§Ø² ØªØ¨Ø¯ÛŒÙ„ Ù…ØªÙ†ØŒ ÙÙ‚Ø·  Ø§Ø² ÙÙˆÙ†Øª Ù‡Ø§ÛŒ F-xxx Ø§Ø³ØªÙØ§Ø¯Ù‡ Ù†Ù…Ø§ÛŒÛŒØ¯";
			System.Windows.Forms.TextBox textBoxFarsi = this.TextBoxFarsi;
			location = new System.Drawing.Point(48, 21);
			textBoxFarsi.Location = location;
			this.TextBoxFarsi.Name = "TextBoxFarsi";
			System.Windows.Forms.TextBox textBoxFarsi2 = this.TextBoxFarsi;
			size = new System.Drawing.Size(311, 20);
			textBoxFarsi2.Size = size;
			this.TextBoxFarsi.TabIndex = 24;
			this.TextBoxFarsi.Text = "Ø³Ù‡ Ù†Ù…Ø§";
			this.TabPageTexttoSketch.Controls.Add(this.ComboBoxFont);
			this.TabPageTexttoSketch.Controls.Add(this.ComboBoxFontSize);
			this.TabPageTexttoSketch.Controls.Add(this.Label3);
			this.TabPageTexttoSketch.Controls.Add(this.LabelFont);
			this.TabPageTexttoSketch.Controls.Add(this.textLabel);
			this.TabPageTexttoSketch.Controls.Add(this.CreateSketch);
			this.TabPageTexttoSketch.Controls.Add(this.TextSketch);
			System.Windows.Forms.TabPage tabPageTexttoSketch = this.TabPageTexttoSketch;
			location = new System.Drawing.Point(4, 22);
			tabPageTexttoSketch.Location = location;
			this.TabPageTexttoSketch.Name = "TabPageTexttoSketch";
			System.Windows.Forms.TabPage tabPageTexttoSketch2 = this.TabPageTexttoSketch;
			padding = new System.Windows.Forms.Padding(3);
			tabPageTexttoSketch2.Padding = padding;
			System.Windows.Forms.TabPage tabPageTexttoSketch3 = this.TabPageTexttoSketch;
			size = new System.Drawing.Size(842, 242);
			tabPageTexttoSketch3.Size = size;
			this.TabPageTexttoSketch.TabIndex = 2;
			this.TabPageTexttoSketch.Text = "Text to Sketch";
			this.TabPageTexttoSketch.UseVisualStyleBackColor = true;
			this.ComboBoxFont.FormattingEnabled = true;
			System.Windows.Forms.ComboBox comboBoxFont = this.ComboBoxFont;
			location = new System.Drawing.Point(149, 73);
			comboBoxFont.Location = location;
			this.ComboBoxFont.Name = "ComboBoxFont";
			System.Windows.Forms.ComboBox comboBoxFont2 = this.ComboBoxFont;
			size = new System.Drawing.Size(121, 21);
			comboBoxFont2.Size = size;
			this.ComboBoxFont.TabIndex = 14;
			this.ComboBoxFont.Text = "Arial Unicode MS";
			this.ComboBoxFontSize.FormattingEnabled = true;
			this.ComboBoxFontSize.Items.AddRange(new object[3] { "2", "3", "5" });
			System.Windows.Forms.ComboBox comboBoxFontSize = this.ComboBoxFontSize;
			location = new System.Drawing.Point(290, 73);
			comboBoxFontSize.Location = location;
			this.ComboBoxFontSize.Name = "ComboBoxFontSize";
			System.Windows.Forms.ComboBox comboBoxFontSize2 = this.ComboBoxFontSize;
			size = new System.Drawing.Size(121, 21);
			comboBoxFontSize2.Size = size;
			this.ComboBoxFontSize.TabIndex = 13;
			this.ComboBoxFontSize.Text = "10";
			this.Label3.AutoSize = true;
			System.Windows.Forms.Label label63 = this.Label3;
			location = new System.Drawing.Point(332, 57);
			label63.Location = location;
			this.Label3.Name = "Label3";
			System.Windows.Forms.Label label64 = this.Label3;
			size = new System.Drawing.Size(51, 13);
			label64.Size = size;
			this.Label3.TabIndex = 12;
			this.Label3.Text = "Font Size";
			this.LabelFont.AutoSize = true;
			System.Windows.Forms.Label labelFont = this.LabelFont;
			location = new System.Drawing.Point(169, 57);
			labelFont.Location = location;
			this.LabelFont.Name = "LabelFont";
			System.Windows.Forms.Label labelFont2 = this.LabelFont;
			size = new System.Drawing.Size(28, 13);
			labelFont2.Size = size;
			this.LabelFont.TabIndex = 10;
			this.LabelFont.Text = "Font";
			this.textLabel.AutoSize = true;
			System.Windows.Forms.Label label65 = this.textLabel;
			location = new System.Drawing.Point(62, 31);
			label65.Location = location;
			this.textLabel.Name = "textLabel";
			System.Windows.Forms.Label label66 = this.textLabel;
			size = new System.Drawing.Size(53, 13);
			label66.Size = size;
			this.textLabel.TabIndex = 3;
			this.textLabel.Text = "Your Text";
			System.Windows.Forms.Button createSketch = this.CreateSketch;
			location = new System.Drawing.Point(491, 71);
			createSketch.Location = location;
			this.CreateSketch.Name = "CreateSketch";
			System.Windows.Forms.Button createSketch2 = this.CreateSketch;
			size = new System.Drawing.Size(158, 23);
			createSketch2.Size = size;
			this.CreateSketch.TabIndex = 1;
			this.CreateSketch.Text = "Text to Sketch (English)";
			this.CreateSketch.UseVisualStyleBackColor = true;
			System.Windows.Forms.TextBox textSketch = this.TextSketch;
			location = new System.Drawing.Point(124, 28);
			textSketch.Location = location;
			this.TextSketch.Name = "TextSketch";
			System.Windows.Forms.TextBox textSketch2 = this.TextSketch;
			size = new System.Drawing.Size(472, 20);
			textSketch2.Size = size;
			this.TextSketch.TabIndex = 0;
			this.TextSketch.Text = "Meowchanic";
			this.TabPageAirFoil.Controls.Add(this.TextBoxAirfoilLoft);
			this.TabPageAirFoil.Controls.Add(this.TextBoxTranslateAirfoil);
			this.TabPageAirFoil.Controls.Add(this.TextBoxCreateSectionInitial);
			this.TabPageAirFoil.Controls.Add(this.TextBoxCreateCircularFoil);
			this.TabPageAirFoil.Controls.Add(this.TextBoxCreateSections);
			this.TabPageAirFoil.Controls.Add(this.ButtonDeleteSection);
			this.TabPageAirFoil.Controls.Add(this.ButtonAddSection);
			this.TabPageAirFoil.Controls.Add(this.ButtonInsertAirfoil);
			this.TabPageAirFoil.Controls.Add(this.DataGridViewAirFoilData);
			this.TabPageAirFoil.Controls.Add(this.ButtonAirfoil);
			this.TabPageAirFoil.Controls.Add(this.TextBox1);
			this.TabPageAirFoil.Controls.Add(this.DataGridViewAirfoil);
			System.Windows.Forms.TabPage tabPageAirFoil = this.TabPageAirFoil;
			location = new System.Drawing.Point(4, 22);
			tabPageAirFoil.Location = location;
			this.TabPageAirFoil.Name = "TabPageAirFoil";
			System.Windows.Forms.TabPage tabPageAirFoil2 = this.TabPageAirFoil;
			padding = new System.Windows.Forms.Padding(3);
			tabPageAirFoil2.Padding = padding;
			System.Windows.Forms.TabPage tabPageAirFoil3 = this.TabPageAirFoil;
			size = new System.Drawing.Size(842, 242);
			tabPageAirFoil3.Size = size;
			this.TabPageAirFoil.TabIndex = 3;
			this.TabPageAirFoil.Text = "Airfoil";
			this.TabPageAirFoil.UseVisualStyleBackColor = true;
			System.Windows.Forms.TextBox textBoxAirfoilLoft = this.TextBoxAirfoilLoft;
			location = new System.Drawing.Point(450, 6);
			textBoxAirfoilLoft.Location = location;
			this.TextBoxAirfoilLoft.Multiline = true;
			this.TextBoxAirfoilLoft.Name = "TextBoxAirfoilLoft";
			System.Windows.Forms.TextBox textBoxAirfoilLoft2 = this.TextBoxAirfoilLoft;
			size = new System.Drawing.Size(100, 20);
			textBoxAirfoilLoft2.Size = size;
			this.TextBoxAirfoilLoft.TabIndex = 13;
			this.TextBoxAirfoilLoft.Text = resources.GetString("TextBoxAirfoilLoft.Text");
			this.TextBoxAirfoilLoft.Visible = false;
			System.Windows.Forms.TextBox textBoxTranslateAirfoil = this.TextBoxTranslateAirfoil;
			location = new System.Drawing.Point(683, 123);
			textBoxTranslateAirfoil.Location = location;
			this.TextBoxTranslateAirfoil.Multiline = true;
			this.TextBoxTranslateAirfoil.Name = "TextBoxTranslateAirfoil";
			System.Windows.Forms.TextBox textBoxTranslateAirfoil2 = this.TextBoxTranslateAirfoil;
			size = new System.Drawing.Size(100, 20);
			textBoxTranslateAirfoil2.Size = size;
			this.TextBoxTranslateAirfoil.TabIndex = 12;
			this.TextBoxTranslateAirfoil.Text = resources.GetString("TextBoxTranslateAirfoil.Text");
			this.TextBoxTranslateAirfoil.Visible = false;
			this.TextBoxCreateSectionInitial.AutoCompleteCustomSource.AddRange(new string[7] { "Language=\"VBSCRIPT\"", "", "Sub CATMain()", "", "Set partDocument1 = CATIA.ActiveDocument", "", "Set part1 = partDocument1.Part" });
			System.Windows.Forms.TextBox textBoxCreateSectionInitial = this.TextBoxCreateSectionInitial;
			location = new System.Drawing.Point(730, 84);
			textBoxCreateSectionInitial.Location = location;
			this.TextBoxCreateSectionInitial.Multiline = true;
			this.TextBoxCreateSectionInitial.Name = "TextBoxCreateSectionInitial";
			System.Windows.Forms.TextBox textBoxCreateSectionInitial2 = this.TextBoxCreateSectionInitial;
			size = new System.Drawing.Size(100, 20);
			textBoxCreateSectionInitial2.Size = size;
			this.TextBoxCreateSectionInitial.TabIndex = 11;
			this.TextBoxCreateSectionInitial.Text = resources.GetString("TextBoxCreateSectionInitial.Text");
			this.TextBoxCreateSectionInitial.Visible = false;
			System.Windows.Forms.TextBox textBoxCreateCircularFoil = this.TextBoxCreateCircularFoil;
			location = new System.Drawing.Point(568, 123);
			textBoxCreateCircularFoil.Location = location;
			this.TextBoxCreateCircularFoil.Multiline = true;
			this.TextBoxCreateCircularFoil.Name = "TextBoxCreateCircularFoil";
			System.Windows.Forms.TextBox textBoxCreateCircularFoil2 = this.TextBoxCreateCircularFoil;
			size = new System.Drawing.Size(100, 20);
			textBoxCreateCircularFoil2.Size = size;
			this.TextBoxCreateCircularFoil.TabIndex = 10;
			this.TextBoxCreateCircularFoil.Text = resources.GetString("TextBoxCreateCircularFoil.Text");
			this.TextBoxCreateCircularFoil.Visible = false;
			this.TextBoxCreateSections.AutoCompleteCustomSource.AddRange(new string[7] { "Language=\"VBSCRIPT\"", "", "Sub CATMain()", "", "Set partDocument1 = CATIA.ActiveDocument", "", "Set part1 = partDocument1.Part" });
			System.Windows.Forms.TextBox textBoxCreateSections = this.TextBoxCreateSections;
			location = new System.Drawing.Point(584, 84);
			textBoxCreateSections.Location = location;
			this.TextBoxCreateSections.Multiline = true;
			this.TextBoxCreateSections.Name = "TextBoxCreateSections";
			System.Windows.Forms.TextBox textBoxCreateSections2 = this.TextBoxCreateSections;
			size = new System.Drawing.Size(100, 20);
			textBoxCreateSections2.Size = size;
			this.TextBoxCreateSections.TabIndex = 9;
			this.TextBoxCreateSections.Text = resources.GetString("TextBoxCreateSections.Text");
			this.TextBoxCreateSections.Visible = false;
			System.Windows.Forms.Button buttonDeleteSection = this.ButtonDeleteSection;
			location = new System.Drawing.Point(283, 24);
			buttonDeleteSection.Location = location;
			this.ButtonDeleteSection.Name = "ButtonDeleteSection";
			System.Windows.Forms.Button buttonDeleteSection2 = this.ButtonDeleteSection;
			size = new System.Drawing.Size(120, 23);
			buttonDeleteSection2.Size = size;
			this.ButtonDeleteSection.TabIndex = 7;
			this.ButtonDeleteSection.Text = "Delete Section";
			this.ButtonDeleteSection.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button buttonAddSection = this.ButtonAddSection;
			location = new System.Drawing.Point(13, 24);
			buttonAddSection.Location = location;
			this.ButtonAddSection.Name = "ButtonAddSection";
			System.Windows.Forms.Button buttonAddSection2 = this.ButtonAddSection;
			size = new System.Drawing.Size(120, 23);
			buttonAddSection2.Size = size;
			this.ButtonAddSection.TabIndex = 6;
			this.ButtonAddSection.Text = "Add Section ";
			this.ButtonAddSection.UseVisualStyleBackColor = true;
			System.Windows.Forms.Button buttonInsertAirfoil = this.ButtonInsertAirfoil;
			location = new System.Drawing.Point(148, 24);
			buttonInsertAirfoil.Location = location;
			this.ButtonInsertAirfoil.Name = "ButtonInsertAirfoil";
			System.Windows.Forms.Button buttonInsertAirfoil2 = this.ButtonInsertAirfoil;
			size = new System.Drawing.Size(120, 23);
			buttonInsertAirfoil2.Size = size;
			this.ButtonInsertAirfoil.TabIndex = 5;
			this.ButtonInsertAirfoil.Text = "Insert Section ";
			this.ButtonInsertAirfoil.UseVisualStyleBackColor = true;
			this.DataGridViewAirFoilData.AllowUserToAddRows = false;
			this.DataGridViewAirFoilData.AllowUserToDeleteRows = false;
			this.DataGridViewAirFoilData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewAirFoilData.Columns.AddRange(this.ColumnAirfoilSectionNo, this.Columndistance, this.ColumnChord, this.ColumnAirfoilAngle, this.ColumnsectionType, this.ColumnAirFoilType);
			System.Windows.Forms.DataGridView dataGridViewAirFoilData = this.DataGridViewAirFoilData;
			location = new System.Drawing.Point(13, 53);
			dataGridViewAirFoilData.Location = location;
			this.DataGridViewAirFoilData.Name = "DataGridViewAirFoilData";
			System.Windows.Forms.DataGridView dataGridViewAirFoilData2 = this.DataGridViewAirFoilData;
			size = new System.Drawing.Size(527, 183);
			dataGridViewAirFoilData2.Size = size;
			this.DataGridViewAirFoilData.TabIndex = 4;
			this.ColumnAirfoilSectionNo.HeaderText = "No";
			this.ColumnAirfoilSectionNo.Name = "ColumnAirfoilSectionNo";
			this.ColumnAirfoilSectionNo.ReadOnly = true;
			this.ColumnAirfoilSectionNo.Width = 40;
			this.Columndistance.HeaderText = "Distance (mm)";
			this.Columndistance.Name = "Columndistance";
			this.ColumnChord.HeaderText = "Chord (mm)";
			this.ColumnChord.Name = "ColumnChord";
			this.ColumnChord.Width = 90;
			this.ColumnAirfoilAngle.HeaderText = "Angle";
			this.ColumnAirfoilAngle.Name = "ColumnAirfoilAngle";
			this.ColumnAirfoilAngle.Width = 50;
			this.ColumnsectionType.HeaderText = "Section Type";
			this.ColumnsectionType.Items.AddRange("Circular Foil", "Airfoil");
			this.ColumnsectionType.Name = "ColumnsectionType";
			this.ColumnAirFoilType.HeaderText = "AirFoil Type";
			this.ColumnAirFoilType.Name = "ColumnAirFoilType";
			System.Windows.Forms.Button buttonAirfoil = this.ButtonAirfoil;
			location = new System.Drawing.Point(568, 192);
			buttonAirfoil.Location = location;
			this.ButtonAirfoil.Name = "ButtonAirfoil";
			System.Windows.Forms.Button buttonAirfoil2 = this.ButtonAirfoil;
			size = new System.Drawing.Size(75, 23);
			buttonAirfoil2.Size = size;
			this.ButtonAirfoil.TabIndex = 2;
			this.ButtonAirfoil.Text = "Create";
			this.ButtonAirfoil.UseVisualStyleBackColor = true;
			System.Windows.Forms.TextBox textBox17 = this.TextBox1;
			location = new System.Drawing.Point(613, 149);
			textBox17.Location = location;
			this.TextBox1.Multiline = true;
			this.TextBox1.Name = "TextBox1";
			System.Windows.Forms.TextBox textBox18 = this.TextBox1;
			size = new System.Drawing.Size(229, 45);
			textBox18.Size = size;
			this.TextBox1.TabIndex = 1;
			this.TextBox1.Text = resources.GetString("TextBox1.Text");
			this.TextBox1.Visible = false;
			this.DataGridViewAirfoil.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridViewAirfoil.Columns.AddRange(this.Column1, this.Column2, this.Column3, this.Column4);
			System.Windows.Forms.DataGridView dataGridViewAirfoil = this.DataGridViewAirfoil;
			location = new System.Drawing.Point(568, 6);
			dataGridViewAirfoil.Location = location;
			this.DataGridViewAirfoil.Name = "DataGridViewAirfoil";
			System.Windows.Forms.DataGridView dataGridViewAirfoil2 = this.DataGridViewAirfoil;
			size = new System.Drawing.Size(268, 72);
			dataGridViewAirfoil2.Size = size;
			this.DataGridViewAirfoil.TabIndex = 0;
			this.DataGridViewAirfoil.Visible = false;
			this.Column1.HeaderText = "No";
			this.Column1.Name = "Column1";
			this.Column1.Width = 30;
			this.Column2.HeaderText = "X";
			this.Column2.Name = "Column2";
			this.Column2.Width = 60;
			this.Column3.HeaderText = "Y";
			this.Column3.Name = "Column3";
			this.Column3.Width = 60;
			this.Column4.HeaderText = "Z";
			this.Column4.Name = "Column4";
			this.Column4.Width = 60;
			this.TabPage3DSplinebyEquation.Controls.Add(this.TextBoxInitial);
			this.TabPage3DSplinebyEquation.Controls.Add(this.TextBoxAddPoint);
			this.TabPage3DSplinebyEquation.Controls.Add(this.TextBoxVB);
			this.TabPage3DSplinebyEquation.Controls.Add(this.Button5);
			this.TabPage3DSplinebyEquation.Controls.Add(this.LabeltMax);
			this.TabPage3DSplinebyEquation.Controls.Add(this.TextBoxtMax);
			this.TabPage3DSplinebyEquation.Controls.Add(this.LabeltMin);
			this.TabPage3DSplinebyEquation.Controls.Add(this.TextBoxtMin);
			this.TabPage3DSplinebyEquation.Controls.Add(this.Label32);
			this.TabPage3DSplinebyEquation.Controls.Add(this.TextBoxPNu);
			this.TabPage3DSplinebyEquation.Controls.Add(this.LabelZ);
			this.TabPage3DSplinebyEquation.Controls.Add(this.TextBoxZ);
			this.TabPage3DSplinebyEquation.Controls.Add(this.LabelY);
			this.TabPage3DSplinebyEquation.Controls.Add(this.TextBoxY);
			this.TabPage3DSplinebyEquation.Controls.Add(this.LabelX);
			this.TabPage3DSplinebyEquation.Controls.Add(this.TextBoxX);
			System.Windows.Forms.TabPage tabPage3DSplinebyEquation = this.TabPage3DSplinebyEquation;
			location = new System.Drawing.Point(4, 22);
			tabPage3DSplinebyEquation.Location = location;
			this.TabPage3DSplinebyEquation.Name = "TabPage3DSplinebyEquation";
			System.Windows.Forms.TabPage tabPage3DSplinebyEquation2 = this.TabPage3DSplinebyEquation;
			padding = new System.Windows.Forms.Padding(3);
			tabPage3DSplinebyEquation2.Padding = padding;
			System.Windows.Forms.TabPage tabPage3DSplinebyEquation3 = this.TabPage3DSplinebyEquation;
			size = new System.Drawing.Size(842, 242);
			tabPage3DSplinebyEquation3.Size = size;
			this.TabPage3DSplinebyEquation.TabIndex = 9;
			this.TabPage3DSplinebyEquation.Text = "3D Spline by Equation";
			this.TabPage3DSplinebyEquation.UseVisualStyleBackColor = true;
			System.Windows.Forms.TextBox textBoxInitial = this.TextBoxInitial;
			location = new System.Drawing.Point(291, 13);
			textBoxInitial.Location = location;
			this.TextBoxInitial.Name = "TextBoxInitial";
			System.Windows.Forms.TextBox textBoxInitial2 = this.TextBoxInitial;
			size = new System.Drawing.Size(120, 20);
			textBoxInitial2.Size = size;
			this.TextBoxInitial.TabIndex = 28;
			this.TextBoxInitial.Text = resources.GetString("TextBoxInitial.Text");
			this.TextBoxInitial.Visible = false;
			System.Windows.Forms.TextBox textBoxAddPoint = this.TextBoxAddPoint;
			location = new System.Drawing.Point(291, 69);
			textBoxAddPoint.Location = location;
			this.TextBoxAddPoint.Name = "TextBoxAddPoint";
			System.Windows.Forms.TextBox textBoxAddPoint2 = this.TextBoxAddPoint;
			size = new System.Drawing.Size(120, 20);
			textBoxAddPoint2.Size = size;
			this.TextBoxAddPoint.TabIndex = 27;
			this.TextBoxAddPoint.Text = resources.GetString("TextBoxAddPoint.Text");
			this.TextBoxAddPoint.Visible = false;
			System.Windows.Forms.TextBox textBoxVB = this.TextBoxVB;
			location = new System.Drawing.Point(291, 39);
			textBoxVB.Location = location;
			this.TextBoxVB.Name = "TextBoxVB";
			System.Windows.Forms.TextBox textBoxVB2 = this.TextBoxVB;
			size = new System.Drawing.Size(120, 20);
			textBoxVB2.Size = size;
			this.TextBoxVB.TabIndex = 26;
			this.TextBoxVB.Text = resources.GetString("TextBoxVB.Text");
			this.TextBoxVB.Visible = false;
			System.Windows.Forms.Button button3 = this.Button5;
			location = new System.Drawing.Point(266, 199);
			button3.Location = location;
			this.Button5.Name = "Button5";
			System.Windows.Forms.Button button4 = this.Button5;
			size = new System.Drawing.Size(75, 23);
			button4.Size = size;
			this.Button5.TabIndex = 25;
			this.Button5.Text = "Create";
			this.Button5.UseVisualStyleBackColor = true;
			this.LabeltMax.AutoSize = true;
			System.Windows.Forms.Label labeltMax = this.LabeltMax;
			location = new System.Drawing.Point(39, 158);
			labeltMax.Location = location;
			this.LabeltMax.Name = "LabeltMax";
			System.Windows.Forms.Label labeltMax2 = this.LabeltMax;
			size = new System.Drawing.Size(33, 13);
			labeltMax2.Size = size;
			this.LabeltMax.TabIndex = 24;
			this.LabeltMax.Text = "t Max";
			System.Windows.Forms.TextBox textBoxtMax = this.TextBoxtMax;
			location = new System.Drawing.Point(116, 155);
			textBoxtMax.Location = location;
			this.TextBoxtMax.Name = "TextBoxtMax";
			System.Windows.Forms.TextBox textBoxtMax2 = this.TextBoxtMax;
			size = new System.Drawing.Size(100, 20);
			textBoxtMax2.Size = size;
			this.TextBoxtMax.TabIndex = 20;
			this.TextBoxtMax.Text = "5";
			this.LabeltMin.AutoSize = true;
			System.Windows.Forms.Label labeltMin = this.LabeltMin;
			location = new System.Drawing.Point(39, 116);
			labeltMin.Location = location;
			this.LabeltMin.Name = "LabeltMin";
			System.Windows.Forms.Label labeltMin2 = this.LabeltMin;
			size = new System.Drawing.Size(30, 13);
			labeltMin2.Size = size;
			this.LabeltMin.TabIndex = 23;
			this.LabeltMin.Text = "t Min";
			System.Windows.Forms.TextBox textBoxtMin = this.TextBoxtMin;
			location = new System.Drawing.Point(116, 113);
			textBoxtMin.Location = location;
			this.TextBoxtMin.Name = "TextBoxtMin";
			System.Windows.Forms.TextBox textBoxtMin2 = this.TextBoxtMin;
			size = new System.Drawing.Size(100, 20);
			textBoxtMin2.Size = size;
			this.TextBoxtMin.TabIndex = 18;
			this.TextBoxtMin.Text = "-5";
			this.Label32.AutoSize = true;
			System.Windows.Forms.Label label67 = this.Label32;
			location = new System.Drawing.Point(39, 204);
			label67.Location = location;
			this.Label32.Name = "Label32";
			System.Windows.Forms.Label label68 = this.Label32;
			size = new System.Drawing.Size(71, 13);
			label68.Size = size;
			this.Label32.TabIndex = 21;
			this.Label32.Text = "Point Number";
			System.Windows.Forms.TextBox textBoxPNu = this.TextBoxPNu;
			location = new System.Drawing.Point(116, 197);
			textBoxPNu.Location = location;
			this.TextBoxPNu.Name = "TextBoxPNu";
			System.Windows.Forms.TextBox textBoxPNu2 = this.TextBoxPNu;
			size = new System.Drawing.Size(100, 20);
			textBoxPNu2.Size = size;
			this.TextBoxPNu.TabIndex = 22;
			this.TextBoxPNu.Text = "20";
			this.LabelZ.AutoSize = true;
			System.Windows.Forms.Label labelZ = this.LabelZ;
			location = new System.Drawing.Point(39, 79);
			labelZ.Location = location;
			this.LabelZ.Name = "LabelZ";
			System.Windows.Forms.Label labelZ2 = this.LabelZ;
			size = new System.Drawing.Size(14, 13);
			labelZ2.Size = size;
			this.LabelZ.TabIndex = 19;
			this.LabelZ.Text = "Z";
			System.Windows.Forms.TextBox textBoxZ = this.TextBoxZ;
			location = new System.Drawing.Point(116, 72);
			textBoxZ.Location = location;
			this.TextBoxZ.Name = "TextBoxZ";
			System.Windows.Forms.TextBox textBoxZ2 = this.TextBoxZ;
			size = new System.Drawing.Size(100, 20);
			textBoxZ2.Size = size;
			this.TextBoxZ.TabIndex = 17;
			this.TextBoxZ.Text = "t";
			this.LabelY.AutoSize = true;
			System.Windows.Forms.Label labelY = this.LabelY;
			location = new System.Drawing.Point(39, 46);
			labelY.Location = location;
			this.LabelY.Name = "LabelY";
			System.Windows.Forms.Label labelY2 = this.LabelY;
			size = new System.Drawing.Size(14, 13);
			labelY2.Size = size;
			this.LabelY.TabIndex = 16;
			this.LabelY.Text = "Y";
			System.Windows.Forms.TextBox textBoxY = this.TextBoxY;
			location = new System.Drawing.Point(116, 42);
			textBoxY.Location = location;
			this.TextBoxY.Name = "TextBoxY";
			System.Windows.Forms.TextBox textBoxY2 = this.TextBoxY;
			size = new System.Drawing.Size(100, 20);
			textBoxY2.Size = size;
			this.TextBoxY.TabIndex = 15;
			this.TextBoxY.Text = "cos(t)";
			this.LabelX.AutoSize = true;
			System.Windows.Forms.Label labelX = this.LabelX;
			location = new System.Drawing.Point(39, 20);
			labelX.Location = location;
			this.LabelX.Name = "LabelX";
			System.Windows.Forms.Label labelX2 = this.LabelX;
			size = new System.Drawing.Size(14, 13);
			labelX2.Size = size;
			this.LabelX.TabIndex = 14;
			this.LabelX.Text = "X";
			System.Windows.Forms.TextBox textBoxX = this.TextBoxX;
			location = new System.Drawing.Point(116, 13);
			textBoxX.Location = location;
			this.TextBoxX.Name = "TextBoxX";
			System.Windows.Forms.TextBox textBoxX2 = this.TextBoxX;
			size = new System.Drawing.Size(100, 20);
			textBoxX2.Size = size;
			this.TextBoxX.TabIndex = 13;
			this.TextBoxX.Text = "sin(t)";
			location = new System.Drawing.Point(4, 22);
			padding = new System.Windows.Forms.Padding(2);
			padding = new System.Windows.Forms.Padding(2);
			size = new System.Drawing.Size(842, 242);
			System.Windows.Forms.TextBox textBoxFrameandtitleBlockPatch = this.TextBoxFrameandtitleBlockPatch;
			location = new System.Drawing.Point(148, 89);
			textBoxFrameandtitleBlockPatch.Location = location;
			this.TextBoxFrameandtitleBlockPatch.Name = "TextBoxFrameandtitleBlockPatch";
			System.Windows.Forms.TextBox textBoxFrameandtitleBlockPatch2 = this.TextBoxFrameandtitleBlockPatch;
			size = new System.Drawing.Size(244, 20);
			textBoxFrameandtitleBlockPatch2.Size = size;
			this.TextBoxFrameandtitleBlockPatch.TabIndex = 32;
			this.Label1.AutoSize = true;
			this.Label1.ForeColor = System.Drawing.Color.Black;
			System.Windows.Forms.Label label69 = this.Label1;
			location = new System.Drawing.Point(5, 92);
			label69.Location = location;
			this.Label1.Name = "Label1";
			System.Windows.Forms.Label label70 = this.Label1;
			size = new System.Drawing.Size(137, 13);
			label70.Size = size;
			this.Label1.TabIndex = 31;
			this.Label1.Text = "Frame and title Block Patch";
			this.Button9.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			this.Button9.ForeColor = System.Drawing.Color.Black;
			this.Button9.Image = (System.Drawing.Image)resources.GetObject("Button9.Image");
			System.Windows.Forms.Button button5 = this.Button9;
			location = new System.Drawing.Point(400, 81);
			button5.Location = location;
			this.Button9.Name = "Button9";
			System.Windows.Forms.Button button6 = this.Button9;
			size = new System.Drawing.Size(158, 35);
			button6.Size = size;
			this.Button9.TabIndex = 33;
			this.Button9.Text = "Frame and title Block ";
			this.Button9.UseVisualStyleBackColor = false;
			this.Label33.AutoSize = true;
			System.Windows.Forms.Label label71 = this.Label33;
			location = new System.Drawing.Point(5, 178);
			label71.Location = location;
			this.Label33.Name = "Label33";
			System.Windows.Forms.Label label72 = this.Label33;
			size = new System.Drawing.Size(89, 13);
			label72.Size = size;
			this.Label33.TabIndex = 21;
			this.Label33.Text = "Paper Orientation";
			this.ComboBoxDraftingPaperOrientation.FormattingEnabled = true;
			this.ComboBoxDraftingPaperOrientation.Items.AddRange(new object[2] { "Landscape", "Portrait" });
			System.Windows.Forms.ComboBox comboBoxDraftingPaperOrientation = this.ComboBoxDraftingPaperOrientation;
			location = new System.Drawing.Point(110, 178);
			comboBoxDraftingPaperOrientation.Location = location;
			this.ComboBoxDraftingPaperOrientation.Name = "ComboBoxDraftingPaperOrientation";
			System.Windows.Forms.ComboBox comboBoxDraftingPaperOrientation2 = this.ComboBoxDraftingPaperOrientation;
			size = new System.Drawing.Size(121, 21);
			comboBoxDraftingPaperOrientation2.Size = size;
			this.ComboBoxDraftingPaperOrientation.TabIndex = 20;
			this.ComboBoxDraftingPaperOrientation.Text = "Landscape";
			this.Button8.BackColor = System.Drawing.Color.Transparent;
			this.Button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			System.Windows.Forms.Button button7 = this.Button8;
			location = new System.Drawing.Point(605, 22);
			button7.Location = location;
			this.Button8.Name = "Button8";
			System.Windows.Forms.Button button8 = this.Button8;
			size = new System.Drawing.Size(164, 51);
			button8.Size = size;
			this.Button8.TabIndex = 30;
			this.Button8.Text = "Run Drawing Creation";
			this.Button8.UseVisualStyleBackColor = false;
			this.ComboBoxPaperSize.FormattingEnabled = true;
			this.ComboBoxPaperSize.Items.AddRange(new object[5] { "A4", "A3", "A2", "A1", "A0" });
			System.Windows.Forms.ComboBox comboBoxPaperSize = this.ComboBoxPaperSize;
			location = new System.Drawing.Point(110, 149);
			comboBoxPaperSize.Location = location;
			this.ComboBoxPaperSize.Name = "ComboBoxPaperSize";
			System.Windows.Forms.ComboBox comboBoxPaperSize2 = this.ComboBoxPaperSize;
			size = new System.Drawing.Size(121, 21);
			comboBoxPaperSize2.Size = size;
			this.ComboBoxPaperSize.TabIndex = 18;
			this.ComboBoxPaperSize.Text = "A4";
			System.Windows.Forms.TextBox textBoxSvaeAsPathDrafting = this.TextBoxSvaeAsPathDrafting;
			location = new System.Drawing.Point(148, 52);
			textBoxSvaeAsPathDrafting.Location = location;
			this.TextBoxSvaeAsPathDrafting.Name = "TextBoxSvaeAsPathDrafting";
			System.Windows.Forms.TextBox textBoxSvaeAsPathDrafting2 = this.TextBoxSvaeAsPathDrafting;
			size = new System.Drawing.Size(244, 20);
			textBoxSvaeAsPathDrafting2.Size = size;
			this.TextBoxSvaeAsPathDrafting.TabIndex = 28;
			this.Label35.AutoSize = true;
			System.Windows.Forms.Label label73 = this.Label35;
			location = new System.Drawing.Point(7, 155);
			label73.Location = location;
			this.Label35.Name = "Label35";
			System.Windows.Forms.Label label74 = this.Label35;
			size = new System.Drawing.Size(58, 13);
			label74.Size = size;
			this.Label35.TabIndex = 19;
			this.Label35.Text = "Paper Size";
			this.Label36.AutoSize = true;
			this.Label36.ForeColor = System.Drawing.Color.Black;
			System.Windows.Forms.Label label75 = this.Label36;
			location = new System.Drawing.Point(5, 55);
			label75.Location = location;
			this.Label36.Name = "Label36";
			System.Windows.Forms.Label label76 = this.Label36;
			size = new System.Drawing.Size(110, 13);
			label76.Size = size;
			this.Label36.TabIndex = 27;
			this.Label36.Text = "Save As Folder Patch";
			System.Windows.Forms.TextBox textBoxOpenFolderDrafting = this.TextBoxOpenFolderDrafting;
			location = new System.Drawing.Point(148, 17);
			textBoxOpenFolderDrafting.Location = location;
			this.TextBoxOpenFolderDrafting.Name = "TextBoxOpenFolderDrafting";
			System.Windows.Forms.TextBox textBoxOpenFolderDrafting2 = this.TextBoxOpenFolderDrafting;
			size = new System.Drawing.Size(244, 20);
			textBoxOpenFolderDrafting2.Size = size;
			this.TextBoxOpenFolderDrafting.TabIndex = 26;
			this.Label37.AutoSize = true;
			this.Label37.ForeColor = System.Drawing.Color.Black;
			System.Windows.Forms.Label label77 = this.Label37;
			location = new System.Drawing.Point(5, 20);
			label77.Location = location;
			this.Label37.Name = "Label37";
			System.Windows.Forms.Label label78 = this.Label37;
			size = new System.Drawing.Size(67, 13);
			label78.Size = size;
			this.Label37.TabIndex = 25;
			this.Label37.Text = "Folder Patch";
			this.Button6.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			this.Button6.ForeColor = System.Drawing.Color.Black;
			this.Button6.Image = (System.Drawing.Image)resources.GetObject("Button6.Image");
			System.Windows.Forms.Button button9 = this.Button6;
			location = new System.Drawing.Point(400, 44);
			button9.Location = location;
			this.Button6.Name = "Button6";
			System.Windows.Forms.Button button10 = this.Button6;
			size = new System.Drawing.Size(158, 35);
			button10.Size = size;
			this.Button6.TabIndex = 29;
			this.Button6.Text = " Save As Folder";
			this.Button6.UseVisualStyleBackColor = false;
			this.Button7.BackColor = System.Drawing.Color.FromArgb(255, 255, 128);
			this.Button7.ForeColor = System.Drawing.Color.Black;
			this.Button7.Image = (System.Drawing.Image)resources.GetObject("Button7.Image");
			System.Windows.Forms.Button button11 = this.Button7;
			location = new System.Drawing.Point(400, 8);
			button11.Location = location;
			this.Button7.Name = "Button7";
			System.Windows.Forms.Button button12 = this.Button7;
			size = new System.Drawing.Size(158, 35);
			button12.Size = size;
			this.Button7.TabIndex = 24;
			this.Button7.Text = "Open Folder";
			this.Button7.UseVisualStyleBackColor = true;
			this.TabPageSaveAsAssistant.Controls.Add(this.GroupBoxExoprtFiles);
			this.TabPageSaveAsAssistant.Controls.Add(this.TextBoxSvaeAsType);
			this.TabPageSaveAsAssistant.Controls.Add(this.Label4);
			this.TabPageSaveAsAssistant.Controls.Add(this.Button2);
			this.TabPageSaveAsAssistant.Controls.Add(this.TextBoxOpenFolder);
			this.TabPageSaveAsAssistant.Controls.Add(this.Label5);
			this.TabPageSaveAsAssistant.Controls.Add(this.Button3);
			this.TabPageSaveAsAssistant.Controls.Add(this.Button1);
			System.Windows.Forms.TabPage tabPageSaveAsAssistant = this.TabPageSaveAsAssistant;
			location = new System.Drawing.Point(4, 22);
			tabPageSaveAsAssistant.Location = location;
			this.TabPageSaveAsAssistant.Name = "TabPageSaveAsAssistant";
			System.Windows.Forms.TabPage tabPageSaveAsAssistant2 = this.TabPageSaveAsAssistant;
			padding = new System.Windows.Forms.Padding(3);
			tabPageSaveAsAssistant2.Padding = padding;
			System.Windows.Forms.TabPage tabPageSaveAsAssistant3 = this.TabPageSaveAsAssistant;
			size = new System.Drawing.Size(842, 242);
			tabPageSaveAsAssistant3.Size = size;
			this.TabPageSaveAsAssistant.TabIndex = 5;
			this.TabPageSaveAsAssistant.Text = "Save As Assistant";
			this.TabPageSaveAsAssistant.UseVisualStyleBackColor = true;
			this.GroupBoxExoprtFiles.BackColor = System.Drawing.SystemColors.Control;
			this.GroupBoxExoprtFiles.Controls.Add(this.CheckBoxDWG);
			this.GroupBoxExoprtFiles.Controls.Add(this.CheckBoxSTL);
			this.GroupBoxExoprtFiles.Controls.Add(this.CheckBoxStp);
			this.GroupBoxExoprtFiles.Controls.Add(this.CheckBoxDXF);
			this.GroupBoxExoprtFiles.Controls.Add(this.CheckBoxPdf);
			System.Windows.Forms.GroupBox groupBoxExoprtFiles = this.GroupBoxExoprtFiles;
			location = new System.Drawing.Point(35, 82);
			groupBoxExoprtFiles.Location = location;
			this.GroupBoxExoprtFiles.Name = "GroupBoxExoprtFiles";
			System.Windows.Forms.GroupBox groupBoxExoprtFiles2 = this.GroupBoxExoprtFiles;
			size = new System.Drawing.Size(499, 40);
			groupBoxExoprtFiles2.Size = size;
			this.GroupBoxExoprtFiles.TabIndex = 17;
			this.GroupBoxExoprtFiles.TabStop = false;
			this.GroupBoxExoprtFiles.Text = "Export files";
			this.CheckBoxDWG.AutoSize = true;
			System.Windows.Forms.CheckBox checkBoxDWG = this.CheckBoxDWG;
			location = new System.Drawing.Point(272, 17);
			checkBoxDWG.Location = location;
			this.CheckBoxDWG.Name = "CheckBoxDWG";
			System.Windows.Forms.CheckBox checkBoxDWG2 = this.CheckBoxDWG;
			size = new System.Drawing.Size(56, 17);
			checkBoxDWG2.Size = size;
			this.CheckBoxDWG.TabIndex = 10;
			this.CheckBoxDWG.Text = ".DWG";
			this.CheckBoxDWG.UseVisualStyleBackColor = true;
			this.CheckBoxSTL.AutoSize = true;
			System.Windows.Forms.CheckBox checkBoxSTL = this.CheckBoxSTL;
			location = new System.Drawing.Point(80, 19);
			checkBoxSTL.Location = location;
			this.CheckBoxSTL.Name = "CheckBoxSTL";
			System.Windows.Forms.CheckBox checkBoxSTL2 = this.CheckBoxSTL;
			size = new System.Drawing.Size(49, 17);
			checkBoxSTL2.Size = size;
			this.CheckBoxSTL.TabIndex = 9;
			this.CheckBoxSTL.Text = ".STL";
			this.CheckBoxSTL.UseVisualStyleBackColor = true;
			this.CheckBoxStp.AutoSize = true;
			System.Windows.Forms.CheckBox checkBoxStp = this.CheckBoxStp;
			location = new System.Drawing.Point(17, 19);
			checkBoxStp.Location = location;
			this.CheckBoxStp.Name = "CheckBoxStp";
			System.Windows.Forms.CheckBox checkBoxStp2 = this.CheckBoxStp;
			size = new System.Drawing.Size(50, 17);
			checkBoxStp2.Size = size;
			this.CheckBoxStp.TabIndex = 8;
			this.CheckBoxStp.Text = ".STP";
			this.CheckBoxStp.UseVisualStyleBackColor = true;
			this.CheckBoxDXF.AutoSize = true;
			System.Windows.Forms.CheckBox checkBoxDXF = this.CheckBoxDXF;
			location = new System.Drawing.Point(203, 17);
			checkBoxDXF.Location = location;
			this.CheckBoxDXF.Name = "CheckBoxDXF";
			System.Windows.Forms.CheckBox checkBoxDXF2 = this.CheckBoxDXF;
			size = new System.Drawing.Size(50, 17);
			checkBoxDXF2.Size = size;
			this.CheckBoxDXF.TabIndex = 9;
			this.CheckBoxDXF.Text = ".DXF";
			this.CheckBoxDXF.UseVisualStyleBackColor = true;
			this.CheckBoxPdf.AutoSize = true;
			System.Windows.Forms.CheckBox checkBoxPdf = this.CheckBoxPdf;
			location = new System.Drawing.Point(139, 19);
			checkBoxPdf.Location = location;
			this.CheckBoxPdf.Name = "CheckBoxPdf";
			System.Windows.Forms.CheckBox checkBoxPdf2 = this.CheckBoxPdf;
			size = new System.Drawing.Size(50, 17);
			checkBoxPdf2.Size = size;
			this.CheckBoxPdf.TabIndex = 7;
			this.CheckBoxPdf.Text = ".PDF";
			this.CheckBoxPdf.UseVisualStyleBackColor = true;
			System.Windows.Forms.TextBox textBoxSvaeAsType = this.TextBoxSvaeAsType;
			location = new System.Drawing.Point(128, 49);
			textBoxSvaeAsType.Location = location;
			this.TextBoxSvaeAsType.Name = "TextBoxSvaeAsType";
			System.Windows.Forms.TextBox textBoxSvaeAsType2 = this.TextBoxSvaeAsType;
			size = new System.Drawing.Size(244, 20);
			textBoxSvaeAsType2.Size = size;
			this.TextBoxSvaeAsType.TabIndex = 15;
			this.Label4.AutoSize = true;
			this.Label4.ForeColor = System.Drawing.Color.Black;
			System.Windows.Forms.Label label79 = this.Label4;
			location = new System.Drawing.Point(12, 49);
			label79.Location = location;
			this.Label4.Name = "Label4";
			System.Windows.Forms.Label label80 = this.Label4;
			size = new System.Drawing.Size(104, 13);
			label80.Size = size;
			this.Label4.TabIndex = 14;
			this.Label4.Text = "Save As Folder Path";
			this.Button2.BackColor = System.Drawing.Color.Transparent;
			this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			System.Windows.Forms.Button button13 = this.Button2;
			location = new System.Drawing.Point(625, 41);
			button13.Location = location;
			this.Button2.Name = "Button2";
			System.Windows.Forms.Button button14 = this.Button2;
			size = new System.Drawing.Size(144, 51);
			button14.Size = size;
			this.Button2.TabIndex = 13;
			this.Button2.Text = "Start";
			this.Button2.UseVisualStyleBackColor = false;
			System.Windows.Forms.TextBox textBoxOpenFolder = this.TextBoxOpenFolder;
			location = new System.Drawing.Point(128, 13);
			textBoxOpenFolder.Location = location;
			this.TextBoxOpenFolder.Name = "TextBoxOpenFolder";
			System.Windows.Forms.TextBox textBoxOpenFolder2 = this.TextBoxOpenFolder;
			size = new System.Drawing.Size(244, 20);
			textBoxOpenFolder2.Size = size;
			this.TextBoxOpenFolder.TabIndex = 12;
			this.Label5.AutoSize = true;
			this.Label5.ForeColor = System.Drawing.Color.Black;
			System.Windows.Forms.Label label81 = this.Label5;
			location = new System.Drawing.Point(12, 13);
			label81.Location = location;
			this.Label5.Name = "Label5";
			System.Windows.Forms.Label label82 = this.Label5;
			size = new System.Drawing.Size(61, 13);
			label82.Size = size;
			this.Label5.TabIndex = 11;
			this.Label5.Text = "Folder Path";
			this.Button3.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			this.Button3.ForeColor = System.Drawing.Color.Black;
			this.Button3.Image = (System.Drawing.Image)resources.GetObject("Button3.Image");
			System.Windows.Forms.Button button15 = this.Button3;
			location = new System.Drawing.Point(380, 41);
			button15.Location = location;
			this.Button3.Name = "Button3";
			System.Windows.Forms.Button button16 = this.Button3;
			size = new System.Drawing.Size(158, 35);
			button16.Size = size;
			this.Button3.TabIndex = 16;
			this.Button3.Text = " Save As Folder";
			this.Button3.UseVisualStyleBackColor = false;
			this.Button1.BackColor = System.Drawing.Color.FromArgb(255, 255, 128);
			this.Button1.ForeColor = System.Drawing.Color.Black;
			this.Button1.Image = (System.Drawing.Image)resources.GetObject("Button1.Image");
			System.Windows.Forms.Button button17 = this.Button1;
			location = new System.Drawing.Point(380, 5);
			button17.Location = location;
			this.Button1.Name = "Button1";
			System.Windows.Forms.Button button18 = this.Button1;
			size = new System.Drawing.Size(158, 35);
			button18.Size = size;
			this.Button1.TabIndex = 10;
			this.Button1.Text = "Open Folder";
			this.Button1.UseVisualStyleBackColor = true;
			this.LinkLabel1.AutoSize = true;
			this.LinkLabel1.BackColor = System.Drawing.Color.Transparent;
			System.Windows.Forms.LinkLabel linkLabel = this.LinkLabel1;
			location = new System.Drawing.Point(520, 313);
			linkLabel.Location = location;
			this.LinkLabel1.Name = "LinkLabel1";
			System.Windows.Forms.LinkLabel linkLabel2 = this.LinkLabel1;
			size = new System.Drawing.Size(55, 13);
			linkLabel2.Size = size;
			this.LinkLabel1.TabIndex = 15;
			this.LinkLabel1.TabStop = true;
			this.LinkLabel1.Text = "LinkedIn";
			this.LabelMadeby.AutoSize = true;
			this.LabelMadeby.BackColor = System.Drawing.Color.Transparent;
			System.Windows.Forms.Label labelMadeby = this.LabelMadeby;
			location = new System.Drawing.Point(255, 313);
			labelMadeby.Location = location;
			this.LabelMadeby.Name = "LabelMadeby";
			System.Windows.Forms.Label labelMadeby2 = this.LabelMadeby;
			size = new System.Drawing.Size(260, 13);
			labelMadeby2.Size = size;
			this.LabelMadeby.TabIndex = 14;
			this.LabelMadeby.Text = "Meowchanic v1.0.0  •  Open Source by Abdeljalil HOUMMADA";
			this.OpenFileDialog1.FileName = "OpenFileDialog1";
			this.OpenFileDialog2.FileName = "OpenFileDialog2";
			this.DGBBDin625BindingSource3.DataMember = "DGBB-Din 625";
			System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleDimensions = sizeF;
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			size = new System.Drawing.Size(916, 344);
			this.ClientSize = size;
			this.Controls.Add(this.LinkLabel1);
			this.Controls.Add(this.LabelMadeby);
			this.Controls.Add(this.TabControlSPV2);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.Name = "SPF1";
			this.Text = "Meowchanic — CATIA V5 Plugin v1.0.0";
			this.TabControlSPV2.ResumeLayout(false);
			this.TabPageGear.ResumeLayout(false);
			this.TabControlGear.ResumeLayout(false);
			this.TabSpureGear.ResumeLayout(false);
			this.TabSpureGear.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxSpureGearPair).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBox17).EndInit();
			this.TabPageHelicalGear.ResumeLayout(false);
			this.TabPageHelicalGear.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxHelicalPair).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
			this.TabPageInternalGear.ResumeLayout(false);
			this.TabPageInternalGear.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxInternalGearPair).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBox4).EndInit();
			this.TabPageBevelGear.ResumeLayout(false);
			this.TabPageBevelGear.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxBevelGearPair).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBox3).EndInit();
			this.TabPageSpiralBevelGear.ResumeLayout(false);
			this.TabPageSpiralBevelGear.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxSpiralBevelGearPair).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBox18).EndInit();
			this.TabPageRack.ResumeLayout(false);
			this.TabPageRack.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxRackAndPinion).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBox5).EndInit();
			this.TabPageWormGear.ResumeLayout(false);
			this.TabPageWormGear.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox6).EndInit();
			this.TabPageBearing.ResumeLayout(false);
			this.TabControlBearing.ResumeLayout(false);
			this.TabPageBallBearing.ResumeLayout(false);
			this.TabControlBallBearing.ResumeLayout(false);
			this.TabPageDGBB.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.PictureBox11).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewDeepGrooveBallBearing).EndInit();
			this.TabPageACBB.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.PictureBox12).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewACBB).EndInit();
			this.TabPageThBB.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.PictureBox13).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewThBB).EndInit();
			this.TabPageDDTBB.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.PictureBox14).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewDDTBB).EndInit();
			this.TabPageDRACBB.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.PictureBox15).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewDRACBB).EndInit();
			this.TabPageSABB.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.PictureBox16).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewSABB).EndInit();
			this.TabPageRollerBearing.ResumeLayout(false);
			this.TabControlRollerBearing.ResumeLayout(false);
			this.TabPageCRB.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewCRB).EndInit();
			this.TabPageCRTB.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.PictureBox8).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewCRTB).EndInit();
			this.TabPageTRB.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.PictureBox9).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewTRB).EndInit();
			this.TabPageSTRB.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.PictureBox10).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewSTRB).EndInit();
			this.TabPageChain.ResumeLayout(false);
			this.TabControlChainAndSprocket.ResumeLayout(false);
			this.TabPageSprocket.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.PictureBox19).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewSprocketTypeA).EndInit();
			this.TabPageChainMechanism.ResumeLayout(false);
			this.TabPageChainMechanism.PerformLayout();
			this.GroupBox3.ResumeLayout(false);
			this.GroupBox3.PerformLayout();
			this.GroupBox4.ResumeLayout(false);
			this.GroupBox4.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox7).EndInit();
			this.TabPageThreadTap.ResumeLayout(false);
			this.TabControl1.ResumeLayout(false);
			this.TabPage1.ResumeLayout(false);
			this.GroupBox2.ResumeLayout(false);
			this.GroupBox2.PerformLayout();
			this.TabPage2.ResumeLayout(false);
			this.TabPage2.PerformLayout();
			this.GroupBoxGeometricalDefinition.ResumeLayout(false);
			this.GroupBoxGeometricalDefinition.PerformLayout();
			this.GroupBoxNumericalDefinition.ResumeLayout(false);
			this.GroupBoxNumericalDefinition.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxTap).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBoxThread).EndInit();
			this.TabPageSpring.ResumeLayout(false);
			this.TabControl3.ResumeLayout(false);
			this.CompressionSpring.ResumeLayout(false);
			this.CompressionSpring.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PictureBox20).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewcompressionspring).EndInit();
			this.MoldSpring.ResumeLayout(false);
			this.MoldSpring.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewMoldSpring).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PictureBox21).EndInit();
			this.TabPageFarsiTools.ResumeLayout(false);
			this.TabPageFarsiTools.PerformLayout();
			this.TabPageTexttoSketch.ResumeLayout(false);
			this.TabPageTexttoSketch.PerformLayout();
			this.TabPageAirFoil.ResumeLayout(false);
			this.TabPageAirFoil.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewAirFoilData).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DataGridViewAirfoil).EndInit();
			this.TabPage3DSplinebyEquation.ResumeLayout(false);
			this.TabPage3DSplinebyEquation.PerformLayout();
			this.TabPageSaveAsAssistant.ResumeLayout(false);
			this.TabPageSaveAsAssistant.PerformLayout();
			this.GroupBoxExoprtFiles.ResumeLayout(false);
			this.GroupBoxExoprtFiles.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.ACBBBindingSource1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.ThBBBindingSource1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DDTBBBindingSource1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DRACBBBindingSource1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.SABBBindingSource1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DGBBDin625BindingSource3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.CylindricalRollerBearingBindingSource).EndInit();
			((System.ComponentModel.ISupportInitialize)this.CylindricalRollerThrustBearingBindingSource).EndInit();
			((System.ComponentModel.ISupportInitialize)this.TaperedRollerBearingBindingSource).EndInit();
			((System.ComponentModel.ISupportInitialize)this.SphericalRollerThrustBearingBindingSource).EndInit();
			((System.ComponentModel.ISupportInitialize)this.SprocketTypeABindingSource).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DGBBDin625BindingSource2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.ACBBBindingSource).EndInit();
			((System.ComponentModel.ISupportInitialize)this.ThBBBindingSource).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DDTBBBindingSource).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DRACBBBindingSource).EndInit();
			((System.ComponentModel.ISupportInitialize)this.SABBBindingSource).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DGBBDin625BindingSource1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.DGBBDin625BindingSource).EndInit();
			((System.ComponentModel.ISupportInitialize)this.CBindingSource).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		private void SPF1_FormClosing(object sender, FormClosingEventArgs e)
		{
			// Reuse SPF1 in memory across opens to eliminate the ~2s recreate lag and paint flicker.
			if (e.CloseReason == CloseReason.UserClosing && MyProject.Forms.SPF2 != null && !MyProject.Forms.SPF2.IsDisposed)
			{
				e.Cancel = true;
				MeowFoundations.SaveFormInputs(this);
				Hide();
				MyProject.Forms.SPF2.Show();
				MyProject.Forms.SPF2.BringToFront();
			}
		}

		private void SPF1_FormClosed(object sender, FormClosedEventArgs e)
		{
			if (MyProject.Forms.SPF2 != null && !MyProject.Forms.SPF2.IsDisposed)
			{
				MyProject.Forms.SPF2.Show();
			}
		}

		private void SPF1_Load(object sender, EventArgs e)
		{
			MeowLayout.SetRedraw(this, false);
			try
			{
				MeowLayout.DockToRightHalf(this);
				MeowLayout.ApplySpf1Layout(this);
				MeowFoundations.RestoreFormInputs(this);
			}
			finally
			{
				MeowLayout.SetRedraw(this, true);
			}
		}

		private void TabControl2_DrawItem(object sender, DrawItemEventArgs e)
		{
			MeowTheme.DrawTabItem(sender, e);
		}

		private void Button1_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Spur Gear (Single)", delegate
			{
				ModuleSpurGearSingle.SpurGearSingle();
			}, () => MeowValidation.ValidateSpur(false));
		}

		private void CreateSketch_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "CreateSketch_Click", delegate
			{
			moduleTextToSketch.Sketch();
			});
		}

		private void ButtonHelical_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Helical Gear (Single)", delegate
			{
				ModuleHelicalGearSingle.HelicalGearSingle();
			}, () => MeowValidation.ValidateHelical(false));
		}

		private void ButtonBevel_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Bevel Gear (Single)", delegate
			{
				ModuleBevelGear.BevelGearSingle();
			}, () => MeowValidation.ValidateBevel(false));
		}

		private void ButtonInternal_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Internal Gear (Single)", delegate
			{
				ModuleSpureInternalGearSingle.SpurinternalGearSingle();
			}, () => MeowValidation.ValidateInternal(false));
		}

		private void ButtonRack_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Rack (Single)", delegate
			{
				ModuleRack.RackSingle();
			}, () => MeowValidation.ValidateRack(false));
		}

		private void ButtonWorm_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Worm Gear Pair", delegate
			{
				ModuleWormGear.WormGearCreation();
			}, () => MeowValidation.ValidateWorm());
		}

		private void ComboBoxAirfoil_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void Button1_Click_1(object sender, EventArgs e)
		{
		}

		private void TabControl3_DrawItem(object sender, DrawItemEventArgs e)
		{
			MeowTheme.DrawTabItem(sender, e);
		}

		private void TabControl4_DrawItem(object sender, DrawItemEventArgs e)
		{
			MeowTheme.DrawTabItem(sender, e);
		}

		private void ButtonDGBB_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "ButtonDGBB_Click", delegate
			{
			DGBBreadData.DGBBdatareader();
			});
		}

		private void ButtonACBB_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "ButtonACBB_Click", delegate
			{
			ACBBdataRead.ACBBdatareder();
			});
		}

		private void ButtonThBB_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "ButtonThBB_Click", delegate
			{
			ThBBdataRead.ThBBdatareader();
			});
		}

		private void ButtonDDTBB_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "ButtonDDTBB_Click", delegate
			{
			DDTBBdataRead.DDTBBdataReader();
			});
		}

		private void ButtonDRACBB_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "ButtonDRACBB_Click", delegate
			{
			DRACBBdataRead.DRACBBdataReader();
			});
		}

		private void ButtonSABB_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "ButtonSABB_Click", delegate
			{
			SABBdataRead.SABBdataReader();
			});
		}

		private void ButtonCRB_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "ButtonCRB_Click", delegate
			{
			CRBdataRead.CRBdataReader();
			});
		}

		private void ButtonCRTB_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "ButtonCRTB_Click", delegate
			{
			CRTBdataRead.CRTBdataReader();
			});
		}

		private void ButtonTRB_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "ButtonTRB_Click", delegate
			{
			TrBdataRead.TRBdataReader();
			});
		}

		private void ButtonSTRB_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "ButtonSTRB_Click", delegate
			{
			STRBdataRead.STRBdataReader();
			});
		}

		private void ButtonSpiralBevel_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Spiral Bevel Gear (Single)", delegate
			{
				ModuleSpiralBevelSingle.SpriralBevelSingle();
			}, () => MeowValidation.ValidateSpiralBevel(false));
		}

		private void ButtonFontDialog_Click(object sender, EventArgs e)
		{
			font_windows.fonttype();
		}

		private void ComboBoxFont_SelectedIndexChanged(object sender, EventArgs e)
		{
			font_windows.fonttype();
		}

		private void ButtonFarsiNevis_Click(object sender, EventArgs e)
		{
		}

		private void DataGridViewAirFoilData_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void ButtonInsertSectionAfter_Click(object sender, EventArgs e)
		{
		}

		private void ButtonInsertAirfoil_Click(object sender, EventArgs e)
		{
		}

		private void ButtonDeleteSection_Click(object sender, EventArgs e)
		{
		}

		private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Process.Start("https://www.linkedin.com/in/abdeljalil-hoummada-936367297/?lipi=urn%3Ali%3Apage%3Ad_flagship3_profile_view_base_contact_details%3BnemIEJ50SGOLV2VeWLfp3g%3D%3D");
		}

		private void RadioButtonPairSpureGear_CheckedChanged(object sender, EventArgs e)
		{
			SpureGearPairRadioModule.spuregearpairRadio();
		}

		private void RadioButtonSingleSpureGear_CheckedChanged(object sender, EventArgs e)
		{
			Z2SpureGear.Visible = false;
			TextBoxZ2SpureGear.Visible = false;
			LableRatioSpureGear.Visible = false;
			TextBoxRatioSpureGear.Visible = false;
			LableCenterDistanceSpureGear.Visible = false;
			TextBoxCenterDistanceSpureGear.Visible = false;
			PictureBoxSpureGearPair.Visible = false;
			ButtonSpureGearPairCreation.Visible = false;
		}

		private void ButtonSpurGearPairRefresh_Click(object sender, EventArgs e)
		{
			SpureGearPairRadioModule.spuregearpairRadio();
		}

		private void ButtonSpureGearPairCreation_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Spur Gear (Pair)", delegate
			{
				SpureGearPairRadioModule.spuregearpairRadio();
				ModuleSpureGearPair.SpureGearPair();
			}, () => MeowValidation.ValidateSpur(true));
		}

		private void RadioButtonHelicalGearPair_CheckedChanged(object sender, EventArgs e)
		{
			HelicalGearpairRadioModule.HelicalGearpairRadio();
		}

		private void RadioButtonHelicalGearSingle_CheckedChanged(object sender, EventArgs e)
		{
			LabelHelicalGearZ2.Visible = false;
			TextBoxHelicalGearZ2.Visible = false;
			LabelHelicalGearRatio.Visible = false;
			TextBoxHelicalGearRatio.Visible = false;
			LabelHelicalCenterDistance.Visible = false;
			TextBoxHelicalCenterDistance.Visible = false;
			ButtonHelicalRefresh.Visible = false;
			PictureBoxHelicalPair.Visible = false;
			ButtonHelicalPairCreation.Visible = false;
		}

		private void ButtonHelicalPairCreation_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Helical Gear (Pair)", delegate
			{
				HelicalGearpairRadioModule.HelicalGearpairRadio();
				ModuleHelicalGearPair.HelicalGearPair();
			}, () => MeowValidation.ValidateHelical(true));
		}

		private void ButtonHelicalRefresh_Click(object sender, EventArgs e)
		{
			HelicalGearpairRadioModule.HelicalGearpairRadio();
		}

		private void RadioButton1_CheckedChanged(object sender, EventArgs e)
		{
			InternalGearPairRadioModule.InternalGearPairRadio();
		}

		private void RadioButton2_CheckedChanged(object sender, EventArgs e)
		{
			LabelInternalGearPairZ2.Visible = false;
			TextBoxInternalGearPairZ2.Visible = false;
			LabelInternalGearPairRatio.Visible = false;
			TextBoxInternalGearPairRatio.Visible = false;
			LabelInternalGearPairCD.Visible = false;
			TextBoxInternalGearPairCD.Visible = false;
			ButtonInternalGearPairRefresh.Visible = false;
			PictureBoxInternalGearPair.Visible = false;
			ButtonInternalGearPair.Visible = false;
		}

		private void ButtonInternalGearPair_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Internal Gear (Pair)", delegate
			{
				InternalGearPairRadioModule.InternalGearPairRadio();
				ModuleInternalGearPair.InternalGearPair();
			}, () => MeowValidation.ValidateInternal(true));
		}

		private void ButtonInternalGearPairRefresh_Click(object sender, EventArgs e)
		{
			InternalGearPairRadioModule.InternalGearPairRadio();
		}

		private void ButtonBevelGearPair_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Bevel Gear (Pair)", delegate
			{
				ModuleBevelGearPair.BevelGearPair();
			}, () => MeowValidation.ValidateBevel(true));
		}

		private void RadioButtonBevelGearPair_CheckedChanged(object sender, EventArgs e)
		{
			BevelGearPairRadioModule.BevelGearPairRadio();
		}

		private void RadioButtonBevelGearSingle_CheckedChanged(object sender, EventArgs e)
		{
			PictureBoxBevelGearPair.Visible = false;
			ButtonBevelGearPair.Visible = false;
		}

		private void ButtonSpiralBevelGearPair_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Spiral Bevel Gear (Pair)", delegate
			{
				ModuleSprialBevelGearPair.SprialBevelGearPair();
			}, () => MeowValidation.ValidateSpiralBevel(true));
		}

		private void RadioButton1_CheckedChanged_1(object sender, EventArgs e)
		{
			SpiralBevelGearPairRadioModule.SpiralBevelGearPairRadio();
		}

		private void RadioButton2_CheckedChanged_1(object sender, EventArgs e)
		{
			ButtonSpiralBevelGearPair.Visible = false;
			PictureBoxSpiralBevelGearPair.Visible = false;
			LabelDirection.Visible = true;
			ComboBoxSpiralBevelDirection.Visible = true;
		}

		private void ButtonRackAndPinion_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Rack and Pinion (Pair)", delegate
			{
				ModuleRackAndPinion.RackAndPinionPair();
			}, () => MeowValidation.ValidateRack(true));
		}

		private void RadioButtonRackAndPinion_CheckedChanged(object sender, EventArgs e)
		{
			PictureBoxRackAndPinion.Visible = true;
			ButtonRackAndPinion.Visible = true;
		}

		private void RadioButtonRack_CheckedChanged(object sender, EventArgs e)
		{
			PictureBoxRackAndPinion.Visible = false;
			ButtonRackAndPinion.Visible = false;
		}

		private void Button2_Click(object sender, EventArgs e)
		{
		}

		private void Button1_Click_3(object sender, EventArgs e)
		{
			FolderBrowserDialog1.ShowDialog();
			TextBoxOpenFolder.Text = FolderBrowserDialog1.SelectedPath.ToString();
			TextBoxSvaeAsType.Text = FolderBrowserDialog1.SelectedPath.ToString();
		}

		private void Button3_Click(object sender, EventArgs e)
		{
			FolderBrowserDialog2.ShowDialog();
			TextBoxSvaeAsType.Text = FolderBrowserDialog2.SelectedPath.ToString();
		}

		private void ButtonBoltNut_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Bolt & Nut", delegate
			{
				ModuleThreadTap.BoltNutCreation();
			}, () => MeowValidation.ValidateBoltNut());
		}

		private void ComboBoxThreadDescription_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (Operators.CompareString(ComboBoxType.Text, "Metric Thick Pitch", false) == 0)
			{
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M1", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(0.25);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M1.2", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(0.25);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M1.4", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(0.3);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M1.6", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(0.35);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M1.8", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(0.35);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M2", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(0.4);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M2.5", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(0.45);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M3", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(0.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M3.5", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(0.6);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M4", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(0.7);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M5", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(0.8);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M6", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(1.0);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M7", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(1.0);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M8", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(1.25);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M10", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(1.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M12", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(1.75);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M14", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(2.0);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M16", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(2.0);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M18", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(2.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M20", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(2.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M22", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(2.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M24", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(3);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M27", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(3);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M30", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(3.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M33", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(3.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M36", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(4);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M39", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(4);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M42", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(4.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M45", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(4.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M48", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M52", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M56", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(5.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M60", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(5.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThick.Text, "M64", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(6);
				}
			}
		}

		private void ComboBoxThreadDescriptionThin_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (Operators.CompareString(ComboBoxType.Text, "Metric Thin Pitch", false) == 0)
			{
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M8x1", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(1);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M10x1", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(1);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M10x1.25", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(1.25);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M12x1.25", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(1.25);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M12x1.5", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(1.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M14x1.5", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(1.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M16x1.5", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(1.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M18x1.5", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(1.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M18x2", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(2);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M20x1.5", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(1.5);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M20x2", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(2);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M22x2", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(2);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M24x2", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(2);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M27x2", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(2);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M30x2", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(2);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M33x2", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(2);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M36x3", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(3);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M39x3", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(3);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M42x3", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(3);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M45x3", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(3);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M48x3", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(3);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M52x4", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(4);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M56x4", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(4);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M60x4", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(4);
				}
				if (Operators.CompareString(ComboBoxThreadDescriptionThin.Text, "M64x4", false) == 0)
				{
					TextBoxPitch.Text = Conversions.ToString(4);
				}
			}
		}

		private void ComboBox4_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (Operators.CompareString(ComboBoxBultNutType.Text, "No Standard", false) == 0)
			{
				ComboBoxBultNutThin.Visible = false;
				ComboBoxBultNutThick.Visible = false;
				ComboBoxBultNutNoStandard.Visible = true;
			}
			if (Operators.CompareString(ComboBoxBultNutType.Text, "Metric Thick Pitch", false) == 0)
			{
				ComboBoxBultNutThin.Visible = false;
				ComboBoxBultNutThick.Visible = true;
				ComboBoxBultNutNoStandard.Visible = false;
			}
			if (Operators.CompareString(ComboBoxBultNutType.Text, "Metric Thin Pitch", false) == 0)
			{
				ComboBoxBultNutThin.Visible = true;
				ComboBoxBultNutThick.Visible = false;
				ComboBoxBultNutNoStandard.Visible = false;
			}
		}

		private void ComboBoxBultNutThin_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (Operators.CompareString(ComboBoxBultNutType.Text, "Metric Thin Pitch", false) == 0)
			{
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M8x1", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1);
					TextBoxBoltDiameter.Text = Conversions.ToString(8);
					TextBoxNutDiameter.Text = Conversions.ToString(6.917);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M10x1", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1);
					TextBoxBoltDiameter.Text = Conversions.ToString(10);
					TextBoxNutDiameter.Text = Conversions.ToString(8.917);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M10x1.25", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1.25);
					TextBoxBoltDiameter.Text = Conversions.ToString(10);
					TextBoxNutDiameter.Text = Conversions.ToString(8.647);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M12x1.25", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1.25);
					TextBoxBoltDiameter.Text = Conversions.ToString(12);
					TextBoxNutDiameter.Text = Conversions.ToString(10.647);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M12x1.5", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(12);
					TextBoxNutDiameter.Text = Conversions.ToString(10.376);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M14x1.5", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(14);
					TextBoxNutDiameter.Text = Conversions.ToString(12.376);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M16x1.5", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(16);
					TextBoxNutDiameter.Text = Conversions.ToString(14.376);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M18x1.5", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(18);
					TextBoxNutDiameter.Text = Conversions.ToString(16.376);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M18x2", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(2);
					TextBoxBoltDiameter.Text = Conversions.ToString(18);
					TextBoxNutDiameter.Text = Conversions.ToString(15.835);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M20x1.5", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(20);
					TextBoxNutDiameter.Text = Conversions.ToString(18.376);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M20x2", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(2);
					TextBoxBoltDiameter.Text = Conversions.ToString(20);
					TextBoxNutDiameter.Text = Conversions.ToString(17.835);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M22x1.5", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(22);
					TextBoxNutDiameter.Text = Conversions.ToString(20.376);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M22x2", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(2);
					TextBoxBoltDiameter.Text = Conversions.ToString(22);
					TextBoxNutDiameter.Text = Conversions.ToString(19.835);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M24x2", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(2);
					TextBoxBoltDiameter.Text = Conversions.ToString(24);
					TextBoxNutDiameter.Text = Conversions.ToString(21.835);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M27x2", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(2);
					TextBoxBoltDiameter.Text = Conversions.ToString(27);
					TextBoxNutDiameter.Text = Conversions.ToString(24.835);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M30x2", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(2);
					TextBoxBoltDiameter.Text = Conversions.ToString(30);
					TextBoxNutDiameter.Text = Conversions.ToString(27.835);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M33x2", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(2);
					TextBoxBoltDiameter.Text = Conversions.ToString(33);
					TextBoxNutDiameter.Text = Conversions.ToString(30.835);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M36x3", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(3);
					TextBoxBoltDiameter.Text = Conversions.ToString(36);
					TextBoxNutDiameter.Text = Conversions.ToString(32.752);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M39x3", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(3);
					TextBoxBoltDiameter.Text = Conversions.ToString(39);
					TextBoxNutDiameter.Text = Conversions.ToString(35.752);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M42x3", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(3);
					TextBoxBoltDiameter.Text = Conversions.ToString(42);
					TextBoxNutDiameter.Text = Conversions.ToString(38.752);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M45x3", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(3);
					TextBoxBoltDiameter.Text = Conversions.ToString(45);
					TextBoxNutDiameter.Text = Conversions.ToString(41.752);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M48x3", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(3);
					TextBoxBoltDiameter.Text = Conversions.ToString(48);
					TextBoxNutDiameter.Text = Conversions.ToString(44.752);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M52x4", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(4);
					TextBoxBoltDiameter.Text = Conversions.ToString(52);
					TextBoxNutDiameter.Text = Conversions.ToString(47.67);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M56x4", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(4);
					TextBoxBoltDiameter.Text = Conversions.ToString(56);
					TextBoxNutDiameter.Text = Conversions.ToString(51.67);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M60x4", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(4);
					TextBoxBoltDiameter.Text = Conversions.ToString(60);
					TextBoxNutDiameter.Text = Conversions.ToString(55.67);
				}
				if (Operators.CompareString(ComboBoxBultNutThin.Text, "M64x4", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(4);
					TextBoxBoltDiameter.Text = Conversions.ToString(64);
					TextBoxNutDiameter.Text = Conversions.ToString(59.67);
				}
			}
		}

		private void ComboBoxBultNutThick_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (Operators.CompareString(ComboBoxBultNutType.Text, "Metric Thick Pitch", false) == 0)
			{
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M1", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(0.25);
					TextBoxBoltDiameter.Text = Conversions.ToString(1);
					TextBoxNutDiameter.Text = Conversions.ToString(0.729);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M1.2", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(0.25);
					TextBoxBoltDiameter.Text = Conversions.ToString(1.2);
					TextBoxNutDiameter.Text = Conversions.ToString(0.929);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M1.4", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(0.3);
					TextBoxBoltDiameter.Text = Conversions.ToString(1.4);
					TextBoxNutDiameter.Text = Conversions.ToString(1.075);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M1.6", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(0.35);
					TextBoxBoltDiameter.Text = Conversions.ToString(1.6);
					TextBoxNutDiameter.Text = Conversions.ToString(1.221);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M1.8", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(0.35);
					TextBoxBoltDiameter.Text = Conversions.ToString(1.8);
					TextBoxNutDiameter.Text = Conversions.ToString(1.421);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M2", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(0.4);
					TextBoxBoltDiameter.Text = Conversions.ToString(2);
					TextBoxNutDiameter.Text = Conversions.ToString(1.567);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M2.5", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(0.45);
					TextBoxBoltDiameter.Text = Conversions.ToString(2.5);
					TextBoxNutDiameter.Text = Conversions.ToString(2.013);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M3", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(0.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(3);
					TextBoxNutDiameter.Text = Conversions.ToString(2.459);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M3.5", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(0.6);
					TextBoxBoltDiameter.Text = Conversions.ToString(3.5);
					TextBoxNutDiameter.Text = Conversions.ToString(2.85);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M4", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(0.7);
					TextBoxBoltDiameter.Text = Conversions.ToString(4);
					TextBoxNutDiameter.Text = Conversions.ToString(3.242);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M5", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(0.8);
					TextBoxBoltDiameter.Text = Conversions.ToString(5);
					TextBoxNutDiameter.Text = Conversions.ToString(4.134);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M6", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1.0);
					TextBoxBoltDiameter.Text = Conversions.ToString(6);
					TextBoxNutDiameter.Text = Conversions.ToString(4.917);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M7", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1.0);
					TextBoxBoltDiameter.Text = Conversions.ToString(7);
					TextBoxNutDiameter.Text = Conversions.ToString(5.917);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M8", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1.25);
					TextBoxBoltDiameter.Text = Conversions.ToString(8);
					TextBoxNutDiameter.Text = Conversions.ToString(6.647);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M10", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(10);
					TextBoxNutDiameter.Text = Conversions.ToString(8.376);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M12", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(1.75);
					TextBoxBoltDiameter.Text = Conversions.ToString(12);
					TextBoxNutDiameter.Text = Conversions.ToString(10.106);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M14", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(2.0);
					TextBoxBoltDiameter.Text = Conversions.ToString(14);
					TextBoxNutDiameter.Text = Conversions.ToString(11.835);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M16", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(2.0);
					TextBoxBoltDiameter.Text = Conversions.ToString(16);
					TextBoxNutDiameter.Text = Conversions.ToString(13.835);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M18", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(2.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(18);
					TextBoxNutDiameter.Text = Conversions.ToString(15.294);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M20", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(2.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(20);
					TextBoxNutDiameter.Text = Conversions.ToString(17.294);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M22", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(2.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(22);
					TextBoxNutDiameter.Text = Conversions.ToString(19.294);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M24", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(3);
					TextBoxBoltDiameter.Text = Conversions.ToString(24);
					TextBoxNutDiameter.Text = Conversions.ToString(20.752);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M27", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(3);
					TextBoxBoltDiameter.Text = Conversions.ToString(27);
					TextBoxNutDiameter.Text = Conversions.ToString(23.752);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M30", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(3.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(30);
					TextBoxNutDiameter.Text = Conversions.ToString(26.211);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M33", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(3.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(33);
					TextBoxNutDiameter.Text = Conversions.ToString(29.211);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M36", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(4);
					TextBoxBoltDiameter.Text = Conversions.ToString(36);
					TextBoxNutDiameter.Text = Conversions.ToString(31.67);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M39", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(4);
					TextBoxBoltDiameter.Text = Conversions.ToString(39);
					TextBoxNutDiameter.Text = Conversions.ToString(34.67);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M42", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(4.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(42);
					TextBoxNutDiameter.Text = Conversions.ToString(37.129);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M45", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(4.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(45);
					TextBoxNutDiameter.Text = Conversions.ToString(40.129);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M48", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(5);
					TextBoxBoltDiameter.Text = Conversions.ToString(48);
					TextBoxNutDiameter.Text = Conversions.ToString(42.587);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M52", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(5);
					TextBoxBoltDiameter.Text = Conversions.ToString(52);
					TextBoxNutDiameter.Text = Conversions.ToString(46.587);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M56", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(5.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(56);
					TextBoxNutDiameter.Text = Conversions.ToString(50.046);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M60", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(5.5);
					TextBoxBoltDiameter.Text = Conversions.ToString(60);
					TextBoxNutDiameter.Text = Conversions.ToString(54.046);
				}
				if (Operators.CompareString(ComboBoxBultNutThick.Text, "M64", false) == 0)
				{
					TextBoxBoltPitch.Text = Conversions.ToString(6);
					TextBoxBoltDiameter.Text = Conversions.ToString(64);
					TextBoxNutDiameter.Text = Conversions.ToString(57.505);
				}
			}
		}

		private void ComboBoxType_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (Operators.CompareString(ComboBoxType.Text, "No Standard", false) == 0)
			{
				ComboBoxThreadDescriptionThick.Visible = false;
				ComboBoxThreadDescriptionThin.Visible = false;
				ComboBoxNoStandard.Visible = true;
			}
			if (Operators.CompareString(ComboBoxType.Text, "Metric Thick Pitch", false) == 0)
			{
				ComboBoxThreadDescriptionThick.Visible = true;
				ComboBoxThreadDescriptionThin.Visible = false;
				ComboBoxNoStandard.Visible = false;
			}
			if (Operators.CompareString(ComboBoxType.Text, "Metric Thin Pitch", false) == 0)
			{
				ComboBoxThreadDescriptionThick.Visible = false;
				ComboBoxThreadDescriptionThin.Visible = true;
				ComboBoxNoStandard.Visible = false;
			}
		}

		private void RadioButtonThread_CheckedChanged(object sender, EventArgs e)
		{
			PictureBoxThread.Visible = true;
			PictureBoxTap.Visible = false;
		}

		private void RadioButtonTap_CheckedChanged(object sender, EventArgs e)
		{
			PictureBoxThread.Visible = false;
			PictureBoxTap.Visible = true;
		}

		private void ButtonOk_Click(object sender, EventArgs e)
		{
			ButtonOk.Enabled = false;
			ButtonPreveiw.Enabled = true;
			ButtonReverse.Enabled = false;
			TopMost = true;
		}

		private void ButtonPreveiw_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Thread on Part", delegate
			{
				ModuleThreadOnPart.ThreadOnPart();
			}, () => MeowValidation.ValidateThreadOnPart(), false);
		}

		private void ButtonReverse_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Thread on Part (Reverse)", delegate
			{
				ModuleThreadOnPart.ThreadOnPartReverse();
			}, null, false);
		}

		private void ButtonSprocketTypeA_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Sprocket (Type A)", delegate
			{
				Spocket.sprock();
			});
		}

		private void ButtonZ1Selection_Click(object sender, EventArgs e)
		{
			MyProject.Forms.FormChainSelection.Show();
			MyProject.Forms.FormChainSelection.TextBox1or2.Text = Conversions.ToString(1);
			SprocketDB.sprocketdatabase();
		}

		private void ButtonZ2Selection_Click(object sender, EventArgs e)
		{
			MyProject.Forms.FormChainSelection.Show();
			MyProject.Forms.FormChainSelection.TextBox1or2.Text = Conversions.ToString(2);
			SprocketDB.sprocketdatabase();
		}

		private void ButtonCreateChain_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "ButtonCreateChain_Click", delegate
			{
			INFITF.Application application = (INFITF.Application)Interaction.CreateObject("CATIA.application");
			ModuleChainMechanismRoot.RootCreator();
			ModuleSprocket1Creator.Sprocket1Creator();
			ModuleSprocket2Creator.Sprocket2Creator();
			ModuleRollerCreator.RollerCreator();
			ModuleCopyRollerCreator.CopyRollerCreator();
			ModuleLinkCreator.LinkCreator();
			ModuleCopyLinkCreator.CopyLinkCreator();
			ModuleDMURoller.DMURollerCreator();
			});
		}

		private void TabPageChainMechanism_Enter(object sender, EventArgs e)
		{
			ModuleSprocketMechanismCalculate.SprocketMechanismCalculate();
		}

		private void Buttoncreate_Click(object sender, EventArgs e)
		{
		}

		private void ButtonFarsiNevis_Click_2(object sender, EventArgs e)
		{
		}

		private void ComboBoxFontFarsi_SelectedIndexChanged(object sender, EventArgs e)
		{
			font_windows.fonttype();
		}

		private void DataGridViewMoldSpring_CurrentCellChanged(object sender, EventArgs e)
		{
			filltexboxmoldspring.filltextboxmoldspring();
		}

		private void DataGridViewcompressionspring_CurrentCellChanged(object sender, EventArgs e)
		{
			FilltexboxCompressionSpring.FilltextboxCompressionSpring();
		}

		private void Buttonmoldspring_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "Buttonmoldspring_Click", delegate
			{
			RectangularSpring.recspring();
			});
		}

		private void ButtoncompressionSpring_Click(object sender, EventArgs e)
		{
			MeowFoundations.RunModule(this, "ButtoncompressionSpring_Click", delegate
			{
			compressionSpring.compressionspringcreate();
			});
		}

		private void Button5_Click(object sender, EventArgs e)
		{
		}

		private void ZSpureTextBox_TextChanged(object sender, EventArgs e)
		{
			if (RadioButtonPairSpureGear.Checked)
			{
				SpureGearPairRadioModule.spuregearpairRadio();
			}
		}

		private void TextBoxZ2SpureGear_TextChanged(object sender, EventArgs e)
		{
			if (RadioButtonPairSpureGear.Checked)
			{
				SpureGearPairRadioModule.spuregearpairRadio();
			}
		}

		private void Button6_Click(object sender, EventArgs e)
		{
			Documents documents = CATIA().Documents;
			string docType = "Part";
			Document document = CatiaCompat.AddDocument(documents, ref docType);
		}

		private void Button7_Click(object sender, EventArgs e)
		{
			FolderBrowserDialog1.ShowDialog();
			TextBoxOpenFolderDrafting.Text = FolderBrowserDialog1.SelectedPath.ToString();
			TextBoxSvaeAsPathDrafting.Text = FolderBrowserDialog1.SelectedPath.ToString();
		}

		private void Button6_Click_1(object sender, EventArgs e)
		{
			FolderBrowserDialog2.ShowDialog();
			TextBoxSvaeAsPathDrafting.Text = FolderBrowserDialog2.SelectedPath.ToString();
		}

		private void Button8_Click(object sender, EventArgs e)
		{
		}

		public INFITF.Application CATIA()
		{
			INFITF.Application result;
			try
			{
				result = (INFITF.Application)Marshal.GetActiveObject("CATIA.Application");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = (INFITF.Application)Marshal.GetActiveObject("CNEXT");
				ProjectData.ClearProjectError();
			}
			return result;
		}

		private void Button9_Click(object sender, EventArgs e)
		{
			OpenFileDialog1.ShowDialog();
			TextBoxFrameandtitleBlockPatch.Text = OpenFileDialog1.FileName.ToString();
		}
	}
}

