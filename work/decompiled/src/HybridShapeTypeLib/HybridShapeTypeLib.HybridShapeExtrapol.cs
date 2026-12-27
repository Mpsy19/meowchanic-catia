using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using KnowledgewareTypeLib;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[Guid("8C89B23A-36A7-0000-0280-020E60000000")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface HybridShapeExtrapol : HybridShape
	{
		void _VtblGap1_24();

		[DispId(1611005958)]
		Length Length
		{
			[DispId(1611005958)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1611005959)]
		int LimitType
		{
			[DispId(1611005959)]
			get;
			[DispId(1611005959)]
			[param: In]
			set;
		}

		[DispId(1611005961)]
		int ContinuityType
		{
			[DispId(1611005961)]
			get;
			[DispId(1611005961)]
			[param: In]
			set;
		}

		[DispId(1611005963)]
		int BorderType
		{
			[DispId(1611005963)]
			get;
			[DispId(1611005963)]
			[param: In]
			set;
		}

		void _VtblGap2_1();

		[DispId(1611005966)]
		void SetAssemble([In] bool iAssemble);

		void _VtblGap3_2();

		[DispId(1611005969)]
		int PropagationMode
		{
			[DispId(1611005969)]
			get;
			[DispId(1611005969)]
			[param: In]
			set;
		}

		void _VtblGap4_2();

		[DispId(1611005973)]
		bool ExtendEdgesMode
		{
			[DispId(1611005973)]
			get;
			[DispId(1611005973)]
			[param: In]
			set;
		}

		[DispId(1611005975)]
		bool ConstantLengthMode
		{
			[DispId(1611005975)]
			get;
			[DispId(1611005975)]
			[param: In]
			set;
		}
	}
}
