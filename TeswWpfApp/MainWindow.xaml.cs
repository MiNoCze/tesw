using CoreClassLibrary.Fasade;
using Microsoft.Win32;
using System.IO;
using System.Windows;

namespace TeswWpfApp
{
    public partial class MainWindow : Window
    {
        private readonly CoreApi coreApi;

        public MainWindow(CoreApi coreApi)
        {
            InitializeComponent();
            this.coreApi = coreApi;
        }

        private void VybratSouborButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "XML soubory (*.xml)|*.xml|Všechny soubory (*.*)|*.*",
                Title = "Vyberte XML soubor prodejů"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                SouborCestaTextBlock.Text = System.IO.Path.GetFileName(openFileDialog.FileName);
                StatusTextBlock.Text = "Zpracovávám data...";
                try
                {
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        using FileStream fileStream = new(openFileDialog.FileName, FileMode.Open, FileAccess.Read);
                        fileStream.CopyTo(memoryStream);
                        string result = coreApi.ImportujXml(memoryStream);
                        StatusTextBlock.Text = result;
                    }
                    ObnovStatistiky();
                }
                catch (Exception ex)
                {
                    ListStatistiky.Items.Clear();
                    StatusTextBlock.Text = "Chyba při importu.";
                    MessageBox.Show($"Chyba při importu XML souboru: {ex.Message}", "Chyba", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ObnovStatistiky()
        {
            try
            {
                var data = coreApi.NactiVikendoveProdeje();
                ListStatistiky.ItemsSource = data;

                StatusTextBlock.Text = $"Statistiky zobrazeny. Počet modelů: {data.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Chyba při načítání statistik: {ex.Message}", "Chyba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ObnovStatistiky();
        }
    }
}