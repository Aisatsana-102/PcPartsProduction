using System.Windows;
using Microsoft.EntityFrameworkCore;
using PcPartsProduction.Data;

namespace PcPartsProduction
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            using var db = new ApplicationContext();
            db.Database.Migrate();
        }
    }
}