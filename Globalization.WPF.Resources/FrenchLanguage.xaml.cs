#region copyright

/*****************************************************************************************
*                                     ______________________________________________     *
*                              o O   |                                              |    *
*                     (((((  o      <                 Globalization                 |    *
*                    ( o o )         |______________________________________________|    *
* ------------oOOO-----(_)-----OOOo----------------------------------------------------- *
*             Project: Globalization.WPF.Resources                                       *
*            Filename: FrenchLanguage.xaml.cs                                            *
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

[ExportMetadata("Culture", "fr-FR")]
[Export(typeof(ResourceDictionary))]
public partial class FrenchLanguage
{
    public FrenchLanguage()
    {
        InitializeComponent();
    }
}