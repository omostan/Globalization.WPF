#region copyright

/*****************************************************************************************
*                                     ______________________________________________     *
*                              o O   |                                              |    *
*                     (((((  o      <                 Globalization                 |    *
*                    ( o o )         |______________________________________________|    *
* ------------oOOO-----(_)-----OOOo----------------------------------------------------- *
*             Project: Globalization.WPF                                                 *
*            Filename: App.xaml.cs                                                       *
*              Author: Stanley Omoregie                                                  *
*        Created Date: 06.03.2026                                                        *
*       Modified Date: 06.03.2026                                                        *
*          Created By: Stanley Omoregie                                                  *
*    Last Modified By: Stanley Omoregie                                                  *
*           CopyRight: copyright © 2026 Omotech Digital Solutions                        *
*                  .oooO  Oooo.                                                          *
*                  (   )  (   )                                                          *
* ------------------\ (----) /---------------------------------------------------------- *
*                    \_)  (_/                                                            *
*****************************************************************************************/

#endregion copyright

using System;
using System.Linq;
using System.Windows;
using System.Threading;
using System.Globalization;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using Globalization.WPF.ViewModel;

namespace Globalization.WPF;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        SetImportCatalog();
        SetLanguage();
    }

    private static void SetImportCatalog()
    {
        try
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;
            DirectoryCatalog catalog = new DirectoryCatalog(path);
            CompositionContainer container = new CompositionContainer(catalog);
            container.ComposeParts(BaseModel.Instance.ImportCatalog);

        }
        catch (Exception ex)
        {
            MessageBox.Show("An error occurred: " + ex.Message);
        }
    }

    private void SetLanguage()
    {
        try
        {
            const string cultureCode = "en-US";
            CultureInfo cultureInfo = new CultureInfo(cultureCode);
            Thread.CurrentThread.CurrentCulture = cultureInfo;
            Thread.CurrentThread.CurrentUICulture = cultureInfo;
            var dictionary = (from d in BaseModel.Instance.ImportCatalog.ResourceDictionaryList
                where d.Metadata.ContainsKey("Culture")
                      && d.Metadata["Culture"].ToString()!.Equals(cultureCode)
                select d).FirstOrDefault();
            if (dictionary?.Value != null)
            {
                this.Resources.MergedDictionaries.Add(dictionary.Value);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("An error occurred: " + ex.Message);
        }
    }
}