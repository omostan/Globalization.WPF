using System.ComponentModel.Composition;
using System.Windows;

namespace Globalization.WPF.Resources
{
	[ExportMetadata("Culture", "fr-FR")]
	[Export(typeof(ResourceDictionary))]
	public partial class FrenchLanguage
    {
		public FrenchLanguage()
		{
			InitializeComponent();
		}
	}
}
