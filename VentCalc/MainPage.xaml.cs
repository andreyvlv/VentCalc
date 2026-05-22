using System;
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
            ShapePicker.SelectedIndex = 0; // Прямоугольное сечение по умолчанию
            WidthUnitPicker.SelectedIndex = 1; // см
            HeightUnitPicker.SelectedIndex = 1; // см
            DiameterUnitPicker.SelectedIndex = 1; // см
        }

        private void OnModeChanged(object sender, EventArgs e)
        {
            if (ModePicker.SelectedIndex == 0)
            {
                DynamicParamLabel.Text = "Объем воздушного потока (м³/ч):";
                ResultUnitLabel.Text = "м/с (скорость)";
            }
            else
            {
                DynamicParamLabel.Text = "Скорость потока воздуха (м/с):";
                ResultUnitLabel.Text = "м³/ч (объем)";
            }
            ResultLabel.Text = "0.00";
        }

        // Событие переключения формы сечения
        private void OnShapeChanged(object sender, EventArgs e)
        {
            if (ShapePicker.SelectedIndex == 0)
            {
                // Показываем прямоугольные поля, прячем круглые
                RectangularLayout.IsVisible = true;
                CircularLayout.IsVisible = false;
            }
            else
            {
                // Показываем круглые поля, прячем прямоугольные
                RectangularLayout.IsVisible = false;
                CircularLayout.IsVisible = true;
            }
            ResultLabel.Text = "0.00";
        }

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            double area = 0;

            // Высчитываем площадь в зависимости от формы сечения
            if (ShapePicker.SelectedIndex == 0) // Прямоугольное
            {
                double width = ParseToDouble(WidthEntry.Text);
                double height = ParseToDouble(HeightEntry.Text);

                if (width <= 0 || height <= 0)
                {
                    DisplayAlert("Ошибка", "Ширина и высота должны быть больше нуля.", "ОК");
                    return;
                }

                double widthInMeters = width * GetMultiplier(WidthUnitPicker.SelectedIndex);
                double heightInMeters = height * GetMultiplier(HeightUnitPicker.SelectedIndex);

                area = widthInMeters * heightInMeters; // Площадь прямоугольника
            }
            else // Круглое
            {
                double diameter = ParseToDouble(DiameterEntry.Text);

                if (diameter <= 0)
                {
                    DisplayAlert("Ошибка", "Диаметр должен быть больше нуля.", "ОК");
                    return;
                }

                double diameterInMeters = diameter * GetMultiplier(DiameterUnitPicker.SelectedIndex);
                double radius = diameterInMeters / 2.0;

                area = Math.PI * radius * radius; // Площадь круга (Пи * R^2)
            }

            // Основной расчет (он един, так как зависит только от площади 'area')
            double dynamicParam = ParseToDouble(DynamicParamEntry.Text);

            if (ModePicker.SelectedIndex == 0)
            {
                // Ищем скорость: V = L / (S * 3600)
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
                // Ищем объем: L = V * S * 3600
                if (dynamicParam < 0)
                {
                    DisplayAlert("Ошибка", "Скорость не может быть отрицательной.", "ОК");
                    return;
                }

                double volume = dynamicParam * area * 3600.0;
                ResultLabel.Text = volume.ToString("0.00");
            }
        }

        private double GetMultiplier(int selectedIndex)
        {
            return selectedIndex switch
            {
                0 => 0.001, // мм -> м
                1 => 0.01,  // см -> м
                2 => 1.0,   // м -> м
                _ => 1.0
            };
        }

        private double ParseToDouble(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return 0;
            input = input.Replace(',', '.');
            if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
            {
                return result;
            }
            return 0;
        }
    }
}