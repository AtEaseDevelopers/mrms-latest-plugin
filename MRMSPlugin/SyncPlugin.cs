using AutoCount.PlugIn;
using MRMSPlugin.Controllers;
using System;

namespace MRMSPlugin
{
    public class SyncPlugin : BasePlugIn
    {
        //private FrmBG _frmBG;

        public SyncPlugin() : base(new Guid("ba96d1a1-22da-46de-a4b3-7ba187986b6e"), "mrms-plugin-jx", "1.0", "kelvin@ykitconsultancy.com")
        {
            SetManufacturer("YKIT CONSULTANCY");
            SetManufacturerUrl("https://www.ykitconsultancy.com");
            SetCopyright("Copyright 2024 © YKIT CONSULTANCY.");
            SetSalesPhone("+60127752765");
            SetSupportPhone("+60127752765");
            SetMinimumAccountingVersionRequired("2.0.0.55");
            SetDevExpressComponentVersionRequired("22.2.7");
            SetIsFreeLicense(true);
        }

        public override bool BeforeLoad(BeforeLoadArgs e)
        {
            e.MainMenuCaption = "MRMS Plugin";
            return base.BeforeLoad(e);
        }

        //public virtual bool BeforeUnload(BaseArgs e)
        //{
        //    if (_frmBG != null)
        //    {
        //        _frmBG.Close();
        //        _frmBG.Dispose();
        //        _frmBG = null;
        //    }

        //    return true;
        //}

        public override async void AfterLoad(AfterLoadArgs e)
        {
            //await InitializeScheduler();

            //_frmBG = new FrmBG(e.UserSession);
            //_frmBG.Show();
            //_frmBG.Hide();

            await TokenController.GetTokenAsync();
        }
    }
}
