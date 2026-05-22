using System.Globalization;

namespace VentCalc
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            // Установка значений по умолчанию
            ModePicker.SelectedIndex = 0; // Расчет скорости
            WidthUnitPicker.SelectedIndex = 1; // см
            HeightUnitPicker.SelectedIndex = 1; // см
        }

        private void OnModeChanged(object sender, EventArgs e)
        {
            // Меняем интерфейс в зависимости от того, что ищем
            if (ModePicker.SelectedIndex == 0)
            {
                // Ищем скорость, значит вводим расход
                DynamicParamLabel.Text = "Объем воздушного потока (м³/ч):";
                ResultUnitLabel.Text = "м/с (скорость)";
            }
            else
            {
                // Ищем расход, значит вводим скорость
                DynamicParamLabel.Text = "Скорость потока воздуха (м/с):";
                ResultUnitLabel.Text = "м³/ч (объем)";
            }

            ResultLabel.Text = "0.00";
        }

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            // Считываем ширину и высоту
            double width = ParseToDouble(WidthEntry.Text);
            double height = ParseToDouble(HeightEntry.Text);
            double dynamicParam = ParseToDouble(DynamicParamEntry.Text);

            if (width <= 0 || height <= 0)
            {
                DisplayAlert("Ошибка", "Ширина и высота должны быть больше нуля.", "ОК");
                return;
            }

            // Переводим размеры в метры в зависимости от выбранных единиц
            double widthInMeters = width * GetMultiplier(WidthUnitPicker.SelectedIndex);
            double heightInMeters = height * GetMultiplier(HeightUnitPicker.SelectedIndex);

            // Площадь сечения (м²)
            double area = widthInMeters * heightInMeters;

            if (ModePicker.SelectedIndex == 0)
            {
                // Формула: Скорость = Объем / (Площадь * 3600)
                if (dynamicParam < 0)
                {
                    DisplayAlert("Ошибка", "Объем потока не может быть отрицательным.", "ОК");
                    return;
                }

                double velocity = dynamicParam / (area * 3600.0);
                ResultLabel.Text = velocity.ToString("0.00");
            }
            else
            {
                // Формула: Объем = Скорость * Площадь * 3600
                if (dynamicParam < 0)
                {
                    DisplayAlert("Ошибка", "Скорость не может быть отрицательной.", "ОК");
                    return;
                }

                double volume = dynamicParam * area * 3600.0;
                ResultLabel.Text = volume.ToString("0.00");
            }
        }

        // Метод для получения коэффициента перевода в метры
        private double GetMultiplier(int selectedIndex)
        {
            return selectedIndex switch
            {
                0 => 0.001, // миллиметры в метры
                1 => 0.01,  // сантиметры в метры
                2 => 1.0,   // метры (без изменений)
                _ => 1.0
            };
        }

        // Безопасный парсинг числа (понимает и точку, и запятую)
        private double ParseToDouble(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return 0;

            // Заменяем запятую на точку для независимости от культуры телефона
            input = input.Replace(',', '.');

            if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
            {
                return result;
            }

            return 0;
        }
    }
}
