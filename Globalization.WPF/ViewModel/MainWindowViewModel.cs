using System.Collections.Generic;
using System.Linq;
using Globalization.WPF.Model;

namespace Globalization.WPF.ViewModel
{
	public class MainWindowViewModel : ViewModelBase
	{
		public MainWindowViewModel()
		{
			LoadLanguageResources();
			SelectedLanguage = LanguageList.FirstOrDefault();
			PreviousLanguage = SelectedLanguage;
		}

		private List<Languages> _languageList;
		public List<Languages> LanguageList
		{
			get => _languageList;
			set
			{
				_languageList = value;
				RaisePropertyChanged("LanguageList");
			}
		}

		private Languages _selectedLanguage;
		public Languages SelectedLanguage
		{
			get => _selectedLanguage;
            set
			{
				_selectedLanguage = value;
				RaisePropertyChanged("SelectedLanguage");
			}
		}

		private Languages _previousLanguage;
		public Languages PreviousLanguage
		{
			get => _previousLanguage;
            set
			{
				_previousLanguage = value;
				RaisePropertyChanged("PreviousLanguage");
			}
		}

		private void LoadLanguageResources()
		{
			LanguageList = new List<Languages>
            {
                new Languages() { Code = "en-US", Name = "English" },
                new Languages() { Code = "fr-FR", Name = "French" }
            };
        }
		
	}
}
