#region copyright

/*****************************************************************************************
*                                     ______________________________________________     *
*                              o O   |                                              |    *
*                     (((((  o      <                 Globalization                 |    *
*                    ( o o )         |______________________________________________|    *
* ------------oOOO-----(_)-----OOOo----------------------------------------------------- *
*             Project: Globalization.WPF.Resources                                       *
*            Filename: EnglishLanguage.xaml.cs                                           *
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

using System.ComponentModel.Composition;
using System.Windows;

namespace Globalization.WPF.Resources;

[ExportMetadata("Culture", "en-US")]
[Export(typeof(ResourceDictionary))]
public partial class EnglishLanguage
{
    public EnglishLanguage()
    {
        InitializeComponent();
    }
}