using Microsoft.VisualBasic.CompilerServices;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class callDB
	{
		public static void calldatabase()
		{
			CylindricalRollerBearingDB.cylindricalRollerBearingDataBase();
			CylindricalRollerThrustBearingDB.CylindricalRollerThrustBearingDataBase();
			TaperedRollerBearingDB.TaperedRollerBearingDatabase();
			SphericalRollerThrustbearingDB.SphericalRollerThrustbearingDatabase();
			DGBBDin625DB.DGBBDin625DataBase();
			ACBBDB.ACBBdatabase();
			DDTBBDB.DDTBBdatabase();
			ThBBDB.ThBBdatabase();
			SABBDB.SABBdatabase();
			DRACBBDB.DRACBBdatabase();
			SprocketDB.sprocketdatabase();
			compresssionSpringDB.CompressionSpringdatabase();
			MoldSpringDB.Moldspringdatabase();
		}
	}
}
