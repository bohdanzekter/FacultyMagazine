using System.Xml.Linq;
using System.Xml.Xsl;

namespace FacilityMagazine
{
    public partial class MainPage : ContentPage
    {
        private string _currentFilePath;
        private IXmlSearchStrategy _currentStrategy;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnLoadFileClicked(object sender, EventArgs e)
        {
            try
            {
                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "Оберіть XML файл",
                    FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                    {
                        { DevicePlatform.WinUI, new[] { ".xml" } },
                    })
                });

                if (result != null)
                {
                    _currentFilePath = result.FullPath;
                    FilePathLabel.Text = _currentFilePath;

                    LoadAttributesFromFile(_currentFilePath);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Помилка", $"Не вдалося відкрити файл: {ex.Message}", "OK");
            }
        }

        private async void LoadAttributesFromFile(string path)
        {
            try
            {
                var doc = XDocument.Load(path);
                var authors = doc.Descendants("Article")
                                 .Select(x => (string)x.Attribute("Author"))
                                 .Where(x => !string.IsNullOrEmpty(x))
                                 .Distinct()
                                 .ToList();

                AuthorPicker.ItemsSource = authors;

                await DisplayAlert("Успіх", "Файл завантажено, список авторів оновлено.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Помилка парсингу", ex.Message, "OK");
            }
        }

        private async void OnSearchClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath))
            {
                await DisplayAlert("Увага", "Спочатку завантажте XML файл!", "OK");
                return;
            }

            switch (StrategyPicker.SelectedIndex)
            {
                case 0: 
                    _currentStrategy = new SaxSearchStrategy(); 
                    break;
                case 1:
                    _currentStrategy = new DomSearchStrategy(); 
                    break;
                case 2: 
                    _currentStrategy = new LinqSearchStrategy(); 
                    break;
                default: 
                    _currentStrategy = new LinqSearchStrategy(); 
                    break;
            }

            var criteria = new SearchCriteria
            {
                Author = AuthorPicker.SelectedItem as string,
                Keyword = KeywordEntry.Text
            };

            try
            {
                var results = _currentStrategy.Search(_currentFilePath, criteria);

                if (results.Count > 0)
                {
                    string output = "";
                    foreach (var item in results)
                    {
                        output += item.ToString();
                    }
                    ResultsEditor.Text = output;
                }
                else
                {
                    ResultsEditor.Text = "Нічого не знайдено.";
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Помилка пошуку", ex.Message, "OK");
            }
        }

        private async void OnTransformClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath)) return;

            try
            {
                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "Оберіть XSL файл стилів"
                });

                if (result == null) return;

                string xslPath = result.FullPath;
                string htmlPath = Path.Combine(FileSystem.CacheDirectory, "output.html");

                XslCompiledTransform transform = new XslCompiledTransform();
                transform.Load(xslPath);
                transform.Transform(_currentFilePath, htmlPath);

                await DisplayAlert("Успіх", $"Файл збережено: {htmlPath}", "OK");

                await Launcher.Default.OpenAsync(new OpenFileRequest
                {
                    Title = "Відкрити звіт",
                    File = new ReadOnlyFile(htmlPath)
                });
            }
            catch (Exception ex)
            {
                await DisplayAlert("Помилка трансформації", ex.Message, "OK");
            }
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            AuthorPicker.SelectedIndex = -1;
            KeywordEntry.Text = string.Empty;
            ResultsEditor.Text = string.Empty;
            StrategyPicker.SelectedIndex = 0;
        }

        private async void OnExitClicked(object sender, EventArgs e)
        {
            bool answer = await DisplayAlert("Вихід", "Чи дійсно ви хочете завершити роботу з програмою?", "Так", "Ні");
            if (answer)
            {
                Application.Current.Quit();
            }
        }
    }
}