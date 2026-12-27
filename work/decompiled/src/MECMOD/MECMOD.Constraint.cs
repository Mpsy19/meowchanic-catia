using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("CAC0042A-6BD0-11D1-A280-0000F87546FD")]
	public interface Constraint : AnyObject
	{
		void _VtblGap1_17();

		[DispId(1610940418)]
		CatConstraintMode Mode
		{
			[DispId(1610940418)]
			get;
			[DispId(1610940418)]
			[param: In]
			set;
		}

		void _VtblGap2_16();

		[DispId(1610940436)]
		void SetConstraintVisuLocation([In] double iNewX, [In] double iNewY, [In] double iNewZ);
	}
}
