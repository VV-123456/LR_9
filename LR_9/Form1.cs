using System;
using System.Linq;
using System.Windows.Forms;

namespace LR_9
{
    public class Form1 : Form  // Убрано "partial"
    {
        private DataGridView dgvMatrix;
        private NumericUpDown nudRows, nudCols;
        private Button btnCreate, btnAutoFill, btnProcess;
        private RadioButton rbRows, rbCols;
        private TextBox txtResultArray, txtResultValue;
        private ComboBox cmbFillMethod;

        private double[,] matrix;
        private int rows, cols;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Обработка матрицы (Вариант 4)";
            this.Size = new System.Drawing.Size(900, 600);

            // Строки
            Label lblRows = new Label() { Text = "Строки:", Location = new System.Drawing.Point(10, 10), Size = new System.Drawing.Size(50, 25) };
            nudRows = new NumericUpDown() { Location = new System.Drawing.Point(70, 10), Width = 60, Minimum = 1, Maximum = 10, Value = 3 };

            // Столбцы
            Label lblCols = new Label() { Text = "Столбцы:", Location = new System.Drawing.Point(150, 10), Size = new System.Drawing.Size(60, 25) };
            nudCols = new NumericUpDown() { Location = new System.Drawing.Point(220, 10), Width = 60, Minimum = 1, Maximum = 10, Value = 4 };

            // Кнопка создания
            btnCreate = new Button() { Text = "Создать матрицу", Location = new System.Drawing.Point(300, 8), Size = new System.Drawing.Size(120, 30) };
            btnCreate.Click += BtnCreate_Click;

            // Заполнение
            Label lblFill = new Label() { Text = "Заполнение:", Location = new System.Drawing.Point(440, 10), Size = new System.Drawing.Size(80, 25) };
            cmbFillMethod = new ComboBox() { Location = new System.Drawing.Point(520, 8), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFillMethod.Items.AddRange(new object[] { "Автоматически", "Вручную (3-й столбец авто)" });
            cmbFillMethod.SelectedIndex = 0;

            // Кнопка заполнения
            btnAutoFill = new Button() { Text = "Заполнить матрицу", Location = new System.Drawing.Point(660, 8), Size = new System.Drawing.Size(120, 30) };
            btnAutoFill.Click += BtnAutoFill_Click;

            // DataGridView
            dgvMatrix = new DataGridView()
            {
                Location = new System.Drawing.Point(10, 50),
                Size = new System.Drawing.Size(850, 300),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                EditMode = DataGridViewEditMode.EditOnEnter
            };
            dgvMatrix.CellValueChanged += DgvMatrix_CellValueChanged;

            // Способ селекции
            GroupBox gbSelect = new GroupBox() { Text = "Способ селекции", Location = new System.Drawing.Point(10, 360), Size = new System.Drawing.Size(200, 60) };
            rbRows = new RadioButton() { Text = "По строкам", Location = new System.Drawing.Point(10, 20), Checked = true };
            rbCols = new RadioButton() { Text = "По столбцам", Location = new System.Drawing.Point(110, 20) };
            gbSelect.Controls.Add(rbRows);
            gbSelect.Controls.Add(rbCols);

            // Кнопка обработки
            btnProcess = new Button() { Text = "Вычислить селекцию и сортировку", Location = new System.Drawing.Point(230, 370), Size = new System.Drawing.Size(200, 40) };
            btnProcess.Click += BtnProcess_Click;

            // Результаты
            Label lblArray = new Label() { Text = "Одномерный массив (отобранные элементы):", Location = new System.Drawing.Point(10, 430), Size = new System.Drawing.Size(250, 25) };
            txtResultArray = new TextBox() { Location = new System.Drawing.Point(270, 430), Width = 550, ReadOnly = true };

            Label lblValue = new Label() { Text = "Среднее арифметическое отрицательных:", Location = new System.Drawing.Point(10, 470), Size = new System.Drawing.Size(220, 25) };
            txtResultValue = new TextBox() { Location = new System.Drawing.Point(240, 470), Width = 150, ReadOnly = true };

            // Добавление на форму
            this.Controls.Add(lblRows);
            this.Controls.Add(nudRows);
            this.Controls.Add(lblCols);
            this.Controls.Add(nudCols);
            this.Controls.Add(btnCreate);
            this.Controls.Add(lblFill);
            this.Controls.Add(cmbFillMethod);
            this.Controls.Add(btnAutoFill);
            this.Controls.Add(dgvMatrix);
            this.Controls.Add(gbSelect);
            this.Controls.Add(btnProcess);
            this.Controls.Add(lblArray);
            this.Controls.Add(txtResultArray);
            this.Controls.Add(lblValue);
            this.Controls.Add(txtResultValue);
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            rows = (int)nudRows.Value;
            cols = (int)nudCols.Value;
            matrix = new double[rows, cols];

            dgvMatrix.RowCount = rows;
            dgvMatrix.ColumnCount = cols;

            for (int i = 0; i < cols; i++)
                dgvMatrix.Columns[i].HeaderText = $"Столбец {i + 1}";
            for (int i = 0; i < rows; i++)
                dgvMatrix.Rows[i].HeaderCell.Value = $"Строка {i + 1}";

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    dgvMatrix.Rows[i].Cells[j].Value = 0;

            if (cols > 2)
                dgvMatrix.Columns[2].ReadOnly = true;
        }

        private void BtnAutoFill_Click(object sender, EventArgs e)
        {
            if (dgvMatrix.RowCount == 0 || dgvMatrix.ColumnCount == 0)
            {
                MessageBox.Show("Сначала создайте матрицу!");
                return;
            }

            Random rand = new Random();
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (j == 2 && cmbFillMethod.SelectedIndex == 1)
                        continue;
                    dgvMatrix.Rows[i].Cells[j].Value = rand.Next(-50, 51);
                }
            }

            if (cmbFillMethod.SelectedIndex == 1 && cols > 2)
                RecalcThirdColumn();
        }

        private void DgvMatrix_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (cmbFillMethod.SelectedIndex == 1 && e.ColumnIndex != 2 && e.RowIndex >= 0 && e.ColumnIndex >= 0 && cols > 2)
            {
                RecalcThirdColumn();
            }
        }

        private void RecalcThirdColumn()
        {
            if (cols < 3) return;
            for (int i = 0; i < rows; i++)
            {
                if (dgvMatrix.Rows[i].Cells[0].Value != null && dgvMatrix.Rows[i].Cells[1].Value != null)
                {
                    if (double.TryParse(dgvMatrix.Rows[i].Cells[0].Value.ToString(), out double val1) &&
                        double.TryParse(dgvMatrix.Rows[i].Cells[1].Value.ToString(), out double val2))
                    {
                        dgvMatrix.Rows[i].Cells[2].Value = val1 - val2;
                    }
                }
            }
        }

        private void BtnProcess_Click(object sender, EventArgs e)
        {
            if (dgvMatrix.RowCount == 0 || dgvMatrix.ColumnCount == 0)
            {
                MessageBox.Show("Матрица не создана!");
                return;
            }

            try
            {
                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < cols; j++)
                        matrix[i, j] = Convert.ToDouble(dgvMatrix.Rows[i].Cells[j].Value);
            }
            catch
            {
                MessageBox.Show("Ошибка в данных матрицы!");
                return;
            }

            double[] selectedElements = new double[rows * cols];
            int index = 0;

            if (rbRows.Checked)
            {
                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < cols; j++)
                        selectedElements[index++] = matrix[i, j];
            }
            else
            {
                for (int j = 0; j < cols; j++)
                    for (int i = 0; i < rows; i++)
                        selectedElements[index++] = matrix[i, j];
            }

            ShellSort(selectedElements);
            txtResultArray.Text = string.Join("; ", selectedElements);

            var negatives = selectedElements.Where(x => x < 0).ToArray();
            txtResultValue.Text = negatives.Length == 0 ? "Нет отрицательных элементов" : negatives.Average().ToString("F3");
        }

        private void ShellSort(double[] arr)
        {
            int n = arr.Length;
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    double temp = arr[i];
                    int j;
                    for (j = i; j >= gap && arr[j - gap] > temp; j -= gap)
                        arr[j] = arr[j - gap];
                    arr[j] = temp;
                }
            }
        }
    }
}