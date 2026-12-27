using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using ProductStructureTypeLib;

namespace CATAssemblyTypeLib
{
	[ComImport]
	[CompilerGenerated]
	[Guid("749CB904-9543-11D4-9349-006094EB72E6")]
	[TypeIdentifier]
	public interface AssemblyFeature : AnyObject
	{
		void _VtblGap1_15();

		[DispId(1610940416)]
		void AddAffectedComponent([In][MarshalAs(UnmanagedType.Interface)] Product iComponent);
	}
}
