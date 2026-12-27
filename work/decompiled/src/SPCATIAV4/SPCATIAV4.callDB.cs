using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class callDB
	{
		private static WeakReference _ownerForm;
		private static readonly HashSet<string> _loaded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		private static void EnsureOwner(SPF1 form)
		{
			if (form == null) return;
			if (_ownerForm == null || !_ownerForm.IsAlive || !ReferenceEquals(_ownerForm.Target, form))
			{
				_ownerForm = new WeakReference(form);
				_loaded.Clear();
			}
		}

		public static bool IsLoaded(string key, SPF1 form = null)
		{
			SPF1 target = form ?? MyProject.Forms.SPF1;
			EnsureOwner(target);
			return _loaded.Contains(key ?? "");
		}

		public static void EnsureLoaded(string key, SPF1 form = null)
		{
			if (string.IsNullOrEmpty(key)) return;
			SPF1 target = form ?? MyProject.Forms.SPF1;
			EnsureOwner(target);
			if (_loaded.Contains(key)) return;

			DataGridView dgv = GetGrid(key, target);
			bool wasVisible = dgv != null && dgv.Visible;
			if (dgv != null)
			{
				MeowLayout.SetRedraw(dgv, false);
				dgv.SuspendLayout();
			}
			try
			{
				_loaded.Add(key);
				switch (key)
				{
					case "CRB":               CylindricalRollerBearingDB.cylindricalRollerBearingDataBase(); break;
					case "CRTB":              CylindricalRollerThrustBearingDB.CylindricalRollerThrustBearingDataBase(); break;
					case "TRB":               TaperedRollerBearingDB.TaperedRollerBearingDatabase(); break;
					case "STRB":              SphericalRollerThrustbearingDB.SphericalRollerThrustbearingDatabase(); break;
					case "DGBB":              DGBBDin625DB.DGBBDin625DataBase(); break;
					case "ACBB":              ACBBDB.ACBBdatabase(); break;
					case "DDTBB":             DDTBBDB.DDTBBdatabase(); break;
					case "ThBB":              ThBBDB.ThBBdatabase(); break;
					case "SABB":              SABBDB.SABBdatabase(); break;
					case "DRACBB":            DRACBBDB.DRACBBdatabase(); break;
					case "Sprocket":          SprocketDB.sprocketdatabase(); break;
					case "CompressionSpring": compresssionSpringDB.CompressionSpringdatabase(); break;
					case "MoldSpring":        MoldSpringDB.Moldspringdatabase(); break;
					default:                  _loaded.Remove(key); break;
				}
				if (dgv != null)
				{
					MeowCatalogTable.ApplyLoadedRowsFormatting(dgv, key == "MoldSpring");
				}
			}
			catch
			{
				_loaded.Remove(key);
				throw;
			}
			finally
			{
				if (dgv != null)
				{
					dgv.ResumeLayout(wasVisible);
					MeowLayout.SetRedraw(dgv, true);
				}
			}
		}

		private static DataGridView GetGrid(string key, SPF1 f)
		{
			switch (key)
			{
				case "CRB":               return f.DataGridViewCRB;
				case "CRTB":              return f.DataGridViewCRTB;
				case "TRB":               return f.DataGridViewTRB;
				case "STRB":              return f.DataGridViewSTRB;
				case "DGBB":              return f.DataGridViewDeepGrooveBallBearing;
				case "ACBB":              return f.DataGridViewACBB;
				case "DDTBB":             return f.DataGridViewDDTBB;
				case "ThBB":              return f.DataGridViewThBB;
				case "SABB":              return f.DataGridViewSABB;
				case "DRACBB":            return f.DataGridViewDRACBB;
				case "Sprocket":          return f.DataGridViewSprocketTypeA;
				case "CompressionSpring": return f.DataGridViewcompressionspring;
				case "MoldSpring":        return f.DataGridViewMoldSpring;
				default:                  return null;
			}
		}

		public static void calldatabase()
		{
			SPF1 target = MyProject.Forms.SPF1;
			EnsureLoaded("CRB", target);
			EnsureLoaded("CRTB", target);
			EnsureLoaded("TRB", target);
			EnsureLoaded("STRB", target);
			EnsureLoaded("DGBB", target);
			EnsureLoaded("ACBB", target);
			EnsureLoaded("DDTBB", target);
			EnsureLoaded("ThBB", target);
			EnsureLoaded("SABB", target);
			EnsureLoaded("DRACBB", target);
			EnsureLoaded("Sprocket", target);
			EnsureLoaded("CompressionSpring", target);
			EnsureLoaded("MoldSpring", target);
		}
	}
}
