using System;
using System.Collections.Generic;
using System.IO;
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
using System.Windows.Shapes;
using System.Xml.Serialization;
using WpfAppPr9_10.Classes;
using WpfAppPr9_10.DataModel;

namespace WpfAppPr9_10.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddWeatherWindow.xaml
    /// </summary>
    public partial class AddWeatherWindow : Window
    {
        private Model1 model = new Model1();
        private List<ComplexWeatherInfo> listweather = new List<ComplexWeatherInfo>();
        private DateTime? selectdate;
        public AddWeatherWindow()
        {
            InitializeComponent();
            ComboBoxDataLoad();
            calendar1.SelectedDate = DateTime.Now.Date;
            selectdate = calendar1.SelectedDate;
        }

        private void ComboBoxDataLoad()
        {
            comboboxTypes.Items.Clear();
            model.Type_of_weather.ToList().ForEach(type => comboboxTypes.Items.Add(type));
            comboboxTypes.SelectedIndex = 0;

            comboboxTime.Items.Clear();
            for (int i = 0; i < 24; i++)
                comboboxTime.Items.Add((i < 10 ? $"0{i}" : $"{i}" + ":00"));
            comboboxTime.SelectedIndex = 0;
        }
        private Prognosis CreatePrognosis()
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<ComplexWeatherInfo>));
            string serializedXML;

            using (StringWriter writer = new StringWriter())
            {
                var orderedWeather = listweather.OrderBy(x => x.Time).ToList();
                xmlSerializer.Serialize(writer, orderedWeather);
                serializedXML = writer.ToString();
            }

            return new Prognosis
            {
                Date = calendar1.SelectedDate ?? DateTime.Now,
                Time = serializedXML
            };
        }

        private void UpdatePrognosis(Prognosis prognosis)
        {
            if (prognosis == null)
                throw new ArgumentNullException(nameof(prognosis));

            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<ComplexWeatherInfo>));
            string serializedXML;

            using (StringWriter writer = new StringWriter())
            {
                var orderedWeather = listweather.OrderBy(x => x.Time).ToList();
                xmlSerializer.Serialize(writer, orderedWeather);
                serializedXML = writer.ToString();
            }

            prognosis.Date = calendar1.SelectedDate ?? prognosis.Date;
            prognosis.Time = serializedXML;
        }

        private void RemoveSelect()
        {
            listweather = new List<ComplexWeatherInfo>();
            comboboxTime.SelectedIndex = 0;
        }

        private void buttonAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(textBoxTemperature.Text, out double temperature))
            {
                MessageBox.Show("В поле Температура данные вводятся в вещественном формате!");
                return;
            }

            if (!double.TryParse(textBoxHumidity.Text, out double humidity))
            {
                MessageBox.Show("В поле Влажность данные вводятся в вещественном формате!");
                return;
            }

            if (humidity > 100 || humidity < 0)
            {
                MessageBox.Show("В поле Влажность можно вводить данные от 0 до 100!");
                return;
            }

            if (comboboxTime.SelectedValue == null)
            {
                MessageBox.Show("Выберите время!");
                return;
            }

            if (comboboxTypes.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип погоды!");
                return;
            }

            ComplexWeatherInfo complexWeatherInfo = new ComplexWeatherInfo(
                comboboxTime.SelectedValue.ToString(),
                model.Type_of_weather.First(x => comboboxTypes.SelectedItem.ToString() == x.Name),
                temperature,
                humidity);

            for (int i = 0; i < listweather.Count; i++)
            {
                if (listweather[i].Time == complexWeatherInfo.Time)
                {
                    listweather[i] = complexWeatherInfo;
                    MessageBox.Show($"Данные на {complexWeatherInfo.Time} обновлены!");
                    return;
                }
            }

            listweather.Add(complexWeatherInfo);
            return;
        }

        private void buttonSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (listweather == null || listweather.Count == 0)
                {
                    MessageBox.Show("Добавьте данные о погоде!",
                        "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (calendar1.SelectedDate == null)
                {
                    MessageBox.Show("Выберите дату!",
                        "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DateTime selectedDate = calendar1.SelectedDate.Value.Date;

                using (Model1 model = new Model1())
                {
                    Prognosis existingPrognosis = model.Prognosis
                        .FirstOrDefault(x => x.Date.HasValue && x.Date.Value.Date == selectedDate);

                    if (existingPrognosis != null)
                    {
                        MessageBoxResult result = MessageBox.Show(
                            $"На дату {selectedDate:dd.MM.yyyy} уже существует запись.\n\nХотите перезаписать её?",
                            "Подтверждение перезаписи",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            UpdatePrognosis(existingPrognosis);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else
                    {
                        Prognosis newPrognosis = CreatePrognosis();
                        newPrognosis.Date = selectedDate;
                        model.Prognosis.Add(newPrognosis);
                    }

                    model.SaveChanges();
                }

                MessageBox.Show("Данные успешно сохранены!",
                    "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);

                RemoveSelect();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении данных: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void buttonShowWeather_Click(object sender, RoutedEventArgs e)
        {
            if (listweather.Count == 0)
            {
                MessageBox.Show($"Данные на {calendar1.SelectedDate.Value.ToShortDateString()} не добавлены!");
                return;
            }
            ShowWeatherAtTimeWindow window = new ShowWeatherAtTimeWindow(CreatePrognosis());
            window.ShowDialog();
        }

        private void buttonBack_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void textBoxHumidity_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void comboboxTime_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void calendar1_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (selectdate != calendar1.SelectedDate && listweather.Count != 0)
            {
                MessageBoxResult messageBox = MessageBox.Show(
                    "При изменении даты несохраненные данные будут удалены!\n" +
                    "Вы действительно хотите выбрать новую дату?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (messageBox == MessageBoxResult.No)
                {
                    calendar1.SelectedDate = selectdate;
                }
                else if (messageBox == MessageBoxResult.Yes)
                {
                    listweather = new List<ComplexWeatherInfo>();
                    selectdate = calendar1.SelectedDate;
                }
            }
        }
    }
}
