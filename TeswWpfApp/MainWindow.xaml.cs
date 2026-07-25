using Microsoft.Win32;
using System.Windows;

namespace TeswWpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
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
                    // TODO: Implementace logiky pro zpracování XML souboru a uložení dat do databáze.
                    StatusTextBlock.Text = "Import byl úspěšně dokončen.";
                }
                catch (Exception ex)
                {
                    StatusTextBlock.Text = "Chyba při importu.";
                }
            }
        }
    }
}