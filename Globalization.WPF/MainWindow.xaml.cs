#region copyright

/*****************************************************************************************
*                                     ______________________________________________     *
*                              o O   |                                              |    *
*                     (((((  o      <                 Globalization                 |    *
*                    ( o o )         |______________________________________________|    *
* ------------oOOO-----(_)-----OOOo----------------------------------------------------- *
*             Project: Globalization.WPF                                                 *
*            Filename: MainWindow.xaml.cs                                                *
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

using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Globalization.WPF.ViewModel;
using System.Globalization;
using System.Threading;
using System.Windows.Markup;

namespace Globalization.WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow
{
    private readonly MainWindowViewModel _vm;		
    public MainWindow()
    {
        InitializeComponent();
        _vm = new MainWindowViewModel();
        DataContext = _vm;
    }

    private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var currentResourceDictionary = (from d in BaseModel.Instance.ImportCatalog.ResourceDictionaryList
            where d.Metadata.ContainsKey("Culture")
                  && d.Metadata["Culture"].ToString()!.Equals(_vm.SelectedLanguage.Code)
            select d).FirstOrDefault();

        if (currentResourceDictionary == null) return;

        var previousResourceDictionary = (from d in BaseModel.Instance.ImportCatalog.ResourceDictionaryList
            where d.Metadata.ContainsKey("Culture")
                  && d.Metadata["Culture"].ToString()!.Equals(_vm.PreviousLanguage.Code)
            select d).FirstOrDefault();

        if (previousResourceDictionary == null || previousResourceDictionary == currentResourceDictionary) return;

        Application.Current.Resources.MergedDictionaries.Remove(previousResourceDictionary.Value);
        Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary.Value);
        CultureInfo cultureInfo = new CultureInfo(_vm.SelectedLanguage.Code);
        Thread.CurrentThread.CurrentCulture = cultureInfo;
        Thread.CurrentThread.CurrentUICulture = cultureInfo;

        if (Application.Current.MainWindow != null)
        {
            Application.Current.MainWindow.Language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag);
        }

        _vm.PreviousLanguage = _vm.SelectedLanguage;
    }
}