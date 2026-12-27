using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace SPCATIAV4.My
{
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "11.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal sealed class MySettings : ApplicationSettingsBase
	{
		private static MySettings defaultInstance = (MySettings)SettingsBase.Synchronized(new MySettings());

		private static bool addedHandler;

		private static object addedHandlerLockObject = RuntimeHelpers.GetObjectValue(new object());

		public static MySettings Default
		{
			get
			{
				if (!addedHandler)
				{
					object obj = addedHandlerLockObject;
					ObjectFlowControl.CheckForSyncLockOnValueType(obj);
					bool lockTaken = false;
					try
					{
						Monitor.Enter(obj, ref lockTaken);
						if (!addedHandler)
						{
							MyProject.Application.Shutdown += new ShutdownEventHandler(AutoSaveSettings);
							addedHandler = true;
						}
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(obj);
						}
					}
				}
				return defaultInstance;
			}
		}

		[DebuggerNonUserCode]
		[DefaultSettingValue("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=\"|DataDirectory|\\ball bearing.mdb\"")]
		[ApplicationScopedSetting]
		[SpecialSetting(SpecialSetting.ConnectionString)]
		public string BearingConnectionString
		{
			get
			{
				return Conversions.ToString(this["BearingConnectionString"]);
			}
		}

		[DebuggerNonUserCode]
		[DefaultSettingValue("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\\Sprocket.accdb")]
		[SpecialSetting(SpecialSetting.ConnectionString)]
		[ApplicationScopedSetting]
		public string SprocketConnectionString
		{
			get
			{
				return Conversions.ToString(this["SprocketConnectionString"]);
			}
		}

		[SpecialSetting(SpecialSetting.ConnectionString)]
		[ApplicationScopedSetting]
		[DefaultSettingValue("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=\"|DataDirectory|\\Roller Bearing.accdb\"")]
		[DebuggerNonUserCode]
		public string Roller_BearingConnectionString
		{
			get
			{
				return Conversions.ToString(this["Roller_BearingConnectionString"]);
			}
		}

		[SpecialSetting(SpecialSetting.ConnectionString)]
		[ApplicationScopedSetting]
		[DefaultSettingValue("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=\"|DataDirectory|\\ball bearing.accdb\"")]
		[DebuggerNonUserCode]
		public string ball_bearingConnectionString
		{
			get
			{
				return Conversions.ToString(this["ball_bearingConnectionString"]);
			}
		}

		[UserScopedSetting]
		[DefaultSettingValue("0")]
		[DebuggerNonUserCode]
		public int trial_use
		{
			get
			{
				return Conversions.ToInteger(this["trial_use"]);
			}
			set
			{
				this["trial_use"] = value;
			}
		}

		[DebuggerNonUserCode]
		[ApplicationScopedSetting]
		public DateTime InstallDate
		{
			get
			{
				return Conversions.ToDate(this["InstallDate"]);
			}
		}

		[DebuggerNonUserCode]
		public MySettings()
		{
		}

		[DebuggerNonUserCode]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		private static void AutoSaveSettings(object sender, EventArgs e)
		{
			if (MyProject.Application.SaveMySettingsOnExit)
			{
				MySettingsProperty.Settings.Save();
			}
		}
	}
}
