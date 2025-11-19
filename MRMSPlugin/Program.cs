using MRMSPlugin;
using System;
using System.Windows.Forms;

namespace Scripting
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            AutoCount.MainEntry.MainStartup.Default.OnInitializeDBSetting += Startup_OnInitializeDBSetting;
            AutoCount.MainEntry.MainStartup.Default.Start(true);
        }

        private static void Startup_OnInitializeDBSetting(AutoCount.Data.DBSetting dbSetting)
        {
            AutoCount.Scripting.ScriptManager scriptMngr = AutoCount.Scripting.ScriptManager.GetOrCreate(dbSetting);


            scriptMngr.RegisterByType("FrmSyncData", typeof(FrmSyncData));
            //scriptMngr.RegisterByType("FrmBG", typeof(FrmBG));
        }
    }
}
