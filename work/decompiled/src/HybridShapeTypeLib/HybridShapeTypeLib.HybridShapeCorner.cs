using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using KnowledgewareTypeLib;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("8C89B24D-2D21-0000-0280-020E60000000")]
	public interface HybridShapeCorner : HybridShape
	{
		void _VtblGap1_26();

		[DispId(1611005960)]
		Length Radius
		{
			[DispId(1611005960)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap2_4();

		[DispId(1611005965)]
		int DiscriminationIndex
		{
			[DispId(1611005965)]
			get;
			[DispId(1611005965)]
			[param: In]
			set;
		}

		void _VtblGap3_2();

		[DispId(1611005969)]
		int TrimMode
		{
			[DispId(1611005969)]
			get;
			[DispId(1611005969)]
			[param: In]
			set;
		}

		void _VtblGap4_2();

		[DispId(1611005973)]
		int BeginOfCorner
		{
			[DispId(1611005973)]
			get;
			[DispId(1611005973)]
			[param: In]
			set;
		}

		[DispId(1611005975)]
		int FirstTangentOrientation
		{
			[DispId(1611005975)]
			get;
			[DispId(1611005975)]
			[param: In]
			set;
		}

		[DispId(1611005977)]
		int SecondTangentOrientation
		{
			[DispId(1611005977)]
			get;
			[DispId(1611005977)]
			[param: In]
			set;
		}
	}
}
