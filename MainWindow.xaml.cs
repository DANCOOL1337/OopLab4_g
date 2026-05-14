using System.Windows;

namespace lab4
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Установим значения по умолчанию
            InputA_X.Text = "0"; InputA_Y.Text = "10";
            InputB_X.Text = "5"; InputB_Y.Text = "15";
        }

        private LineSegment CreateFromInputs(System.Windows.Controls.TextBox x, System.Windows.Controls.TextBox y)
        {
            if (double.TryParse(x.Text, out double start) && double.TryParse(y.Text, out double end))
            {
                return new LineSegment(start, end);
            }
            return null;
        }

        private void BtnIntersect(object sender, RoutedEventArgs e)
        {
            var seg1 = CreateFromInputs(InputA_X, InputA_Y);
            var seg2 = CreateFromInputs(InputB_X, InputB_Y);

            if (seg1 != null && seg2 != null)
            {
                var cross = LineSegment.Intersection(seg1, seg2);
                TxtStatus.Text = cross != null ? $"Пересечение в области: {cross}" : "Точек пересечения не обнаружено.";
            }
        }

        private void BtnInvert(object sender, RoutedEventArgs e)
        {
            var seg = CreateFromInputs(InputA_X, InputA_Y);
            if (seg != null)
            {
                var inverted = !seg;
                TxtStatus.Text = $"Результат инвертирования: {inverted}";
            }
        }

        private void BtnCompare(object sender, RoutedEventArgs e)
        {
            var a = CreateFromInputs(InputA_X, InputA_Y);
            var b = CreateFromInputs(InputB_X, InputB_Y);
            
            if (a != null && b != null)
            {
                if (a > b) TxtStatus.Text = "Первый отрезок поглощает второй.";
                else if (b > a) TxtStatus.Text = "Второй отрезок поглощает первый.";
                else TxtStatus.Text = "Взаимного поглощения не выявлено.";
            }
        }

        private void BtnShift(object sender, RoutedEventArgs e)
        {
            var a = CreateFromInputs(InputA_X, InputA_Y);
            if (a != null)
            {
                var shifted = a + 5;
                TxtStatus.Text = $"Отрезок смещен на 5 единиц: {shifted}";
            }
        }
    }
}