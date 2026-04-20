using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
namespace Praktika
{
    public partial class MetodNyton : Form
    {
        private TextBox txtX0;
        private TextBox txtEpsilon;
        private ComboBox cmbFunctions;
        private Button btnCalculate;
        private Button btnBack;
        private Label lblResult;
        private Label lblIterations;
        private Chart chart;
        private Funktion_x function;
        public MetodNyton()
        {
            InitializeComponent();
            function = new Funktion_x();
        }
        private void InitializeComponent()
        {
            this.Text = "Метод Ньютона";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(230, 230, 250);
            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "Метод Ньютона для нахождения корней";
            lblTitle.Font = new Font("Arial", 14, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 20);
            this.Controls.Add(lblTitle);
            // Метка и поле для x0
            Label lblX0 = new Label();
            lblX0.Text = "Начальное приближение x0:";
            lblX0.Location = new Point(20, 60);
            lblX0.AutoSize = true;
            this.Controls.Add(lblX0);
            txtX0 = new TextBox();
            txtX0.Location = new Point(20, 85);
            txtX0.Size = new Size(150, 25);
            txtX0.Text = "0";
            this.Controls.Add(txtX0);
            // Метка и поле для точности
            Label lblEps = new Label();
            lblEps.Text = "Точность ε:";
            lblEps.Location = new Point(20, 120);
            lblEps.AutoSize = true;
            this.Controls.Add(lblEps);
            txtEpsilon = new TextBox();
            txtEpsilon.Location = new Point(20, 145);
            txtEpsilon.Size = new Size(150, 25);
            txtEpsilon.Text = "0.0001";
            this.Controls.Add(txtEpsilon);
            // Выбор функции
            Label lblFunc = new Label();
            lblFunc.Text = "Выберите функцию:";
            lblFunc.Location = new Point(20, 180);
            lblFunc.AutoSize = true;
            this.Controls.Add(lblFunc);
            cmbFunctions = new ComboBox();
            cmbFunctions.Location = new Point(20, 205);
            cmbFunctions.Size = new Size(300, 25);
            cmbFunctions.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFunctions.Items.Add("f(x) = x³ - 12x + 6");
            cmbFunctions.Items.Add("f(x) = x³ + 3x² - 24x + 10");
            cmbFunctions.Items.Add("f(x) = x³ - 3x² + 3");
            cmbFunctions.Items.Add("f(x) = x³ + 3x² - 3");
            cmbFunctions.SelectedIndex = 0;
            cmbFunctions.SelectedIndexChanged += new EventHandler(cmbFunctions_SelectedIndexChanged);
            this.Controls.Add(cmbFunctions);
            // Кнопка вычисления
            btnCalculate = new Button();
            btnCalculate.Text = "Вычислить корень";
            btnCalculate.Location = new Point(20, 250);
            btnCalculate.Size = new Size(150, 35);
            btnCalculate.BackColor = Color.LightSteelBlue;
            btnCalculate.Click += new EventHandler(btnCalculate_Click);
            this.Controls.Add(btnCalculate);
            // Кнопка назад
            btnBack = new Button();
            btnBack.Text = "Назад";
            btnBack.Location = new Point(180, 250);
            btnBack.Size = new Size(100, 35);
            btnBack.BackColor = Color.LightGray;
            btnBack.Click += new EventHandler(btnBack_Click);
            this.Controls.Add(btnBack);
            // Результат
            lblResult = new Label();
            lblResult.Text = "Результат: ";
            lblResult.Location = new Point(20, 300);
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Arial", 10, FontStyle.Bold);
            this.Controls.Add(lblResult);
            lblIterations = new Label();
            lblIterations.Text = "Количество итераций: ";
            lblIterations.Location = new Point(20, 330);
            lblIterations.AutoSize = true;
            this.Controls.Add(lblIterations);
            // График
            chart = new Chart();
            chart.Location = new Point(350, 60);
            chart.Size = new Size(500, 450);
            chart.BackColor = Color.White;
            chart.BorderlineColor = Color.Black;
            chart.BorderlineDashStyle = ChartDashStyle.Solid;
            chart.BorderlineWidth = 1;
            ChartArea chartArea = new ChartArea();
            chartArea.Name = "MainArea";
            chartArea.AxisX.Title = "X";
            chartArea.AxisY.Title = "Y";
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisX.Crossing = 0;
            chartArea.AxisY.Crossing = 0;
            chartArea.AxisX.LineColor = Color.Black;
            chartArea.AxisY.LineColor = Color.Black;
            chartArea.AxisX.ArrowStyle = AxisArrowStyle.Triangle;
            chartArea.AxisY.ArrowStyle = AxisArrowStyle.Triangle;
            chart.ChartAreas.Add(chartArea);
            // Серия для графика функции
            Series funcSeries = new Series();
            funcSeries.Name = "Function";
            funcSeries.ChartType = SeriesChartType.Line;
            funcSeries.Color = Color.Blue;
            funcSeries.BorderWidth = 2;
            chart.Series.Add(funcSeries);
            // Серия для начальной точки
            Series startPointSeries = new Series();
            startPointSeries.Name = "StartPoint";
            startPointSeries.ChartType = SeriesChartType.Point;
            startPointSeries.Color = Color.Orange;
            startPointSeries.MarkerSize = 10;
            startPointSeries.MarkerStyle = MarkerStyle.Circle;
            chart.Series.Add(startPointSeries);
            // Серия для корня
            Series rootSeries = new Series();
            rootSeries.Name = "Root";
            rootSeries.ChartType = SeriesChartType.Point;
            rootSeries.Color = Color.Red;
            rootSeries.MarkerSize = 12;
            rootSeries.MarkerStyle = MarkerStyle.Diamond;
            chart.Series.Add(rootSeries);
            this.Controls.Add(chart);
        }
        private void cmbFunctions_SelectedIndexChanged(object sender, EventArgs e)
        {
            GlobalData.SelectedIndex = cmbFunctions.SelectedIndex;
            GlobalData.SelectedDerivativeIndex = cmbFunctions.SelectedIndex;
        }
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double x0 = double.Parse(txtX0.Text.Replace('.', ','));
                double epsilon = double.Parse(txtEpsilon.Text.Replace('.', ','));
                int selectedIndex = cmbFunctions.SelectedIndex;
                GlobalData.SelectedIndex = selectedIndex;
                GlobalData.SelectedDerivativeIndex = selectedIndex;
                // Построение графика
                PlotFunction(x0);
                // Вычисление корня методом Ньютона
                NewtonResult result = CalculateNewton(x0, epsilon);
                if (result.Found)
                {
                    lblResult.Text = $"Результат: x = {result.Root:F6}";
                    lblResult.ForeColor = Color.Green;
                    lblIterations.Text = $"Количество итераций: {result.Iterations}";
                    // Отображение корня на графике
                    chart.Series["Root"].Points.Clear();
                    chart.Series["Root"].Points.AddXY(result.Root, function.FuncX(result.Root));
                }
                else
                {
                    lblResult.Text = "Результат: корни не найдены";
                    lblResult.ForeColor = Color.Red;
                    lblIterations.Text = $"Количество итераций: {result.Iterations}";
                    chart.Series["Root"].Points.Clear();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные числовые значения!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private NewtonResult CalculateNewton(double x0, double epsilon)
        {
            double x = x0;
            int maxIterations = 1000;
            int iterations = 0;
            for (int i = 0; i < maxIterations; i++)
            {
                double fx = function.FuncX(x);
                double dfx = function.Derivative(x);
                // Проверка на нулевую производную
                if (Math.Abs(dfx) < 1e-10)
                {
                    return new NewtonResult { Found = false, Iterations = i };
                }
                double xNew = x - fx / dfx;
                iterations++;
                // Проверка сходимости
                if (Math.Abs(xNew - x) < epsilon)
                {
                    return new NewtonResult { Found = true, Root = xNew, Iterations = iterations };
                }
                // Проверка на расходимость
                if (Math.Abs(xNew) > 1e10)
                {
                    return new NewtonResult { Found = false, Iterations = iterations };
                }
                x = xNew;
            }
            return new NewtonResult { Found = false, Iterations = iterations };
        }
        private void PlotFunction(double centerX)
        {
            chart.Series["Function"].Points.Clear();
            chart.Series["StartPoint"].Points.Clear();
            chart.Series["Root"].Points.Clear();
            // Диапазон построения графика
            double range = 10;
            double step = 0.1;
            for (double x = centerX - range; x <= centerX + range; x += step)
            {
                double y = function.FuncX(x);
                // Ограничиваем значения y для избежания выхода за пределы
                if (Math.Abs(y) < 1000)
                {
                    chart.Series["Function"].Points.AddXY(x, y);
                }
            }
            // Отображение начальной точки
            double y0 = function.FuncX(centerX);
            chart.Series["StartPoint"].Points.AddXY(centerX, y0);
            // Автомасштабирование
            chart.ChartAreas["MainArea"].AxisX.Minimum = centerX - range;
            chart.ChartAreas["MainArea"].AxisX.Maximum = centerX + range;
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            Metod f = new Metod();
            f.Show();
        }
    }
    // Класс для хранения результата
    public class NewtonResult
    {
        public bool Found { get; set; }
        public double Root { get; set; }
        public int Iterations { get; set; }
    }
    // Глобальные данные
    public static class GlobalData
    {
        public static int SelectedIndex { get; set; }
        public static int SelectedDerivativeIndex { get; set; }
    }
    // Класс функций
    public class Funktion_x
    {
        public double FuncX(double x0)
        {
            switch (GlobalData.SelectedIndex)
            {
                case 0:
                    return Math.Pow(x0, 3) - 12 * x0 + 6;
                case 1:
                    return Math.Pow(x0, 3) + 3 * Math.Pow(x0, 2) - 24 * x0 + 10;
                case 2:
                    return Math.Pow(x0, 3) - 3 * Math.Pow(x0, 2) + 3;
                case 3:
                    return Math.Pow(x0, 3) + 3 * Math.Pow(x0, 2) - 3;
                default:
                    return 0;
            }
        }
        public double Derivative(double x0)
        {
            switch (GlobalData.SelectedDerivativeIndex)
            {
                case 0:
                    return 3 * Math.Pow(x0, 2) - 12;
                case 1:
                    return 3 * Math.Pow(x0, 2) + 6 * x0 - 24;
                case 2:
                    return 3 * Math.Pow(x0, 2) - 6 * x0;
                case 3:
                    return 3 * Math.Pow(x0, 2) + 6 * x0;
                default:
                    return 0;
            }
        }
    }
}
