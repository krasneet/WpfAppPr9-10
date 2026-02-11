using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfAppPr9_10.DataModel;
using WpfAppPr9_10.Windows;

namespace WpfAppPr9_10.CustomControls
{
    /// <summary>
    /// Логика взаимодействия для PrognosisWeather.xaml
    /// </summary>
    public partial class PrognosisWeather : UserControl
    {
        private Prognosis _thisprognosis;
        public Prognosis prognosis
        {
            get { return _thisprognosis; }
            set
            {
                _thisprognosis = value
                ?? throw new ArgumentNullException(nameof(_thisprognosis));
            }
        }
        public PrognosisWeather(Prognosis prog)
        {
            InitializeComponent();
            prognosis = prog;
            Fill();
        }

        private void Fill()
        {
            label_ID.Content = prognosis.ID;
            label_Date.Content = prognosis.Date.Value.ToShortDateString();
        }

        private void buttonShowWeather_Click(object sender, RoutedEventArgs e)
        {
            ShowWeatherAtTimeWindow window = new ShowWeatherAtTimeWindow(prognosis);
            window.ShowDialog();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            Prognosis prognosis = DataContext as Prognosis;

            if (prognosis == null)
                return;

            string message = $"Вы действительно хотите удалить запись с ID - {prognosis.ID}?";

            MessageBoxResult result = MessageBox.Show(
                message,
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (Model1 model = new Model1())
                    {
                        Prognosis entityToDelete = model.Prognosis
                            .FirstOrDefault(x => x.ID == prognosis.ID);

                        if (entityToDelete != null)
                        {
                            model.Prognosis.Remove(entityToDelete);
                            model.SaveChanges();

                            this.Visibility = Visibility.Collapsed;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        //private void Grid_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        //{
        //    if (Button_Delete != null)
        //    {
        //        Button_Delete.Visibility = Visibility.Visible;
        //        e.Handled = true;
        //    }
        //}

        //private void PrognosisWeatherControl_MouseLeave(object sender, MouseEventArgs e)
        //{
        //    if (Button_Delete != null)
        //    {
        //        Button_Delete.Visibility = Visibility.Collapsed; 
        //    }
        //}
    }
}
