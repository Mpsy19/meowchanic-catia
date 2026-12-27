using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using INFITF;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class checkcatiarunning
	{
		public static void checkcatia()
		{
			Process[] processesByName = Process.GetProcessesByName("CNEXT");
			Process[] processesByName2 = Process.GetProcessesByName("CATIA");
			if (checked(processesByName.Length + processesByName2.Length) > 0)
			{
				try
				{
					Application application = (Application)Marshal.GetActiveObject("CATIA.Application");
					CatiaCompat.DetectCatiaEnvironment(application);
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					Application application = (Application)Marshal.GetActiveObject("CNEXT");
					CatiaCompat.DetectCatiaEnvironment(application);
					ProjectData.ClearProjectError();
					return;
				}
			}
			Interaction.MsgBox("CATIA is not running.To use tis plugin you need to open CATIA ");
		}
	}
}
