using CoreClassLibrary.Fasade;
using Microsoft.Win32;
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
                    string result = coreApi.ImportujXml(openFileDialog.FileName);
                    StatusTextBlock.Text = result;
                }
                catch (Exception ex)
                {
                    StatusTextBlock.Text = "Chyba při importu.";
                    MessageBox.Show($"Chyba při importu XML souboru: {ex.Message}", "Chyba", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}