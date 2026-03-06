#region copyright

/*****************************************************************************************
*                                     ______________________________________________     *
*                              o O   |                                              |    *
*                     (((((  o      <                 Globalization                 |    *
*                    ( o o )         |______________________________________________|    *
* ------------oOOO-----(_)-----OOOo----------------------------------------------------- *
*             Project: Globalization.WPF                                                 *
*            Filename: ImportModule.cs                                                   *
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
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;

namespace Globalization.WPF.ViewModel;

public class ImportModule
{
    [ImportMany(typeof(ResourceDictionary))]
    public IEnumerable<Lazy<ResourceDictionary, IDictionary<string, object>>> ResourceDictionaryList { get; set; }
}