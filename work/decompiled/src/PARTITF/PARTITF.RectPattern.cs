using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace PARTITF
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("322F5870-669C-11D1-A27F-0000F87546FD")]
	public interface RectPattern : Pattern
	{
		void _VtblGap1_26();

		[DispId(1611137030)]
		LinearRepartition FirstDirectionRepartition
		{
			[DispId(1611137030)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap2_2();

		[DispId(1611137033)]
		void SetFirstDirection([In][MarshalAs(UnmanagedType.Interface)] Reference iFirstDirection);

		void _VtblGap3_4();

		[DispId(1611137038)]
		CatRectangularPatternParameters FirstRectangularPatternParameters
		{
			[DispId(1611137038)]
			get;
			[DispId(1611137038)]
			[param: In]
			set;
		}

		[DispId(1611137040)]
		CatRectangularPatternParameters SecondRectangularPatternParameters
		{
			[DispId(1611137040)]
			get;
			[DispId(1611137040)]
			[param: In]
			set;
		}
	}
}
