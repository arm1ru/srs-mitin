using System.Linq;
using System.Windows;
using RegexSearch.Core;

namespace RegexSearch.WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InputText.Text =
                "Договоры: ДОГ-1234-567, ДОГ-0001-001 и ДОГ-9876-543.\n" +
                "Ошибочные: ДОГ-123-456, ДОГ-12345-678, ДОГ-1234-56А.";
        }

        private void Regex_Click(object sender, RoutedEventArgs e) =>
            ResultsGrid.ItemsSource = RecognitionService.FindByRegex(InputText.Text);

        private void Automaton_Click(object sender, RoutedEventArgs e) =>
            ResultsGrid.ItemsSource = RecognitionService.FindByAutomaton(InputText.Text);

        private void Compare_Click(object sender, RoutedEventArgs e)
        {
            var a = RecognitionService.FindByRegex(InputText.Text);
            var b = RecognitionService.FindByAutomaton(InputText.Text);
            bool equal = a.Count == b.Count &&
                a.Zip(b, (x,y) => x.Value == y.Value && x.Position == y.Position).All(v => v);
            MessageBox.Show(equal ? "Результаты совпадают." : "Обнаружено расхождение.",
                "Сравнение алгоритмов");
            ResultsGrid.ItemsSource = a;
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            InputText.Clear();
            ResultsGrid.ItemsSource = null;
        }
    }
}