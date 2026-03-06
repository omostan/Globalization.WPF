using System.ComponentModel.Composition;
using System.Windows;

namespace WPF_Globalization.Resources
{
	[ExportMetadata("Culture", "en-US")]
	[Export(typeof(ResourceDictionary))]
	public partial class EnglishLanguage
    {
		public EnglishLanguage()
		{
			InitializeComponent();
		}
	}
}
