using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic; // для InputBox

namespace SortingVisualizer
{
    public partial class Form1 : Form
    {
        private const int MaxElements = 100;      // максимум элементов
        private const int VisualDelayMs = 15;     // задержка между шагами визуализации
        private readonly Random _rand = new Random();

        public Form1()
        {
            InitializeComponent();

            // Настройка DataGridView
            if (dgvData.Columns.Count == 0)
            {
                dgvData.Columns.Add("Value", "Value");
            }

            dgvData.RowHeadersVisible = false;
        }

        #region Меню: Загрузка / Генерация / Очистка / Запуск сортировок

        private void miLoadCsv_Click(object sender, EventArgs e)
        {
            try
            {
                using OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                ofd.Title = "Выберите CSV файл (из Excel или Google Таблиц)";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadFromCsv(ofd.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке файла: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void miGenerateData_Click(object sender, EventArgs e)
        {
            try
            {
                GenerateRandomData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при генерации данных: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void miClear_Click(object sender, EventArgs e)
        {
            dgvData.Rows.Clear();

            ClearPicture(pbBubble, lblBubbleTime);
            ClearPicture(pbInsertion, lblInsertionTime);
            ClearPicture(pbShaker, lblShakerTime);
            ClearPicture(pbQuick, lblQuickTime);
            ClearPicture(pbBogo, lblBogoTime);
        }

        private async void miRunSort_Click(object sender, EventArgs e)
        {
            try
            {
                await RunSortsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сортировке: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Чтение / генерация данных

        private int[]? ReadDataFromGrid()
        {
            List<int> values = new List<int>();

            foreach (DataGridViewRow row in dgvData.Rows)
            {
                if (row.IsNewRow) continue;

                object cellValue = row.Cells[0].Value;
                if (cellValue == null) continue;

                string text = cellValue.ToString()!.Trim();
                if (string.IsNullOrWhiteSpace(text))
                    continue;

                if (!int.TryParse(text, out int val))
                {
                    MessageBox.Show("Обнаружено некорректное значение: \"" + text +
                                    "\".\nПроверьте, что все значения — целые числа.",
                        "Неверный ввод", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                values.Add(val);
            }

            if (values.Count < 2)
            {
                MessageBox.Show("Введите минимум два числа для сортировки.",
                    "Недостаточно данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            if (values.Count > MaxElements)
            {
                MessageBox.Show($"Слишком много элементов ({values.Count}). Максимум: {MaxElements}.",
                    "Слишком много данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return values.ToArray();
        }

        private void LoadFromCsv(string path)
        {
            string[] lines = File.ReadAllLines(path);

            dgvData.Rows.Clear();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string part in parts)
                {
                    string trimmed = part.Trim();
                    if (string.IsNullOrEmpty(trimmed)) continue;

                    dgvData.Rows.Add(trimmed);
                }
            }
        }

        private void GenerateRandomData()
        {
            string countStr = Interaction.InputBox(
                "Введите количество элементов (1 - 100):",
                "Генерация данных", "20");

            if (string.IsNullOrWhiteSpace(countStr)) return;

            if (!int.TryParse(countStr, out int count) || count < 1 || count > MaxElements)
            {
                MessageBox.Show("Некорректное количество элементов.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string minStr = Interaction.InputBox(
                "Минимальное значение:",
                "Генерация данных", "0");

            if (!int.TryParse(minStr, out int minVal))
            {
                MessageBox.Show("Некорректное минимальное значение.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maxStr = Interaction.InputBox(
                "Максимальное значение:",
                "Генерация данных", "100");

            if (!int.TryParse(maxStr, out int maxVal) || maxVal <= minVal)
            {
                MessageBox.Show("Максимальное значение должно быть больше минимального.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvData.Rows.Clear();

            for (int i = 0; i < count; i++)
            {
                int val = _rand.Next(minVal, maxVal + 1);
                dgvData.Rows.Add(val.ToString());
            }
        }

        #endregion

        #region Запуск сортировок

        private async Task RunSortsAsync()
        {
            int[]? source = ReadDataFromGrid();
            if (source == null) return;

            if (!cbBubble.Checked && !cbInsertion.Checked &&
                !cbShaker.Checked && !cbQuick.Checked && !cbBogo.Checked)
            {
                MessageBox.Show("Выберите хотя бы один алгоритм сортировки.",
                    "Нет выбранных алгоритмов", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool ascending = rbAscending.Checked;

            ClearPicture(pbBubble, lblBubbleTime);
            ClearPicture(pbInsertion, lblInsertionTime);
            ClearPicture(pbShaker, lblShakerTime);
            ClearPicture(pbQuick, lblQuickTime);
            ClearPicture(pbBogo, lblBogoTime);

            List<Task> tasks = new List<Task>();

            if (cbBubble.Checked)
            {
                int[] data = (int[])source.Clone();
                tasks.Add(RunAlgorithmAsync("Bubble", data, pbBubble, lblBubbleTime, ascending));
            }

            if (cbInsertion.Checked)
            {
                int[] data = (int[])source.Clone();
                tasks.Add(RunAlgorithmAsync("Insertion", data, pbInsertion, lblInsertionTime, ascending));
            }

            if (cbShaker.Checked)
            {
                int[] data = (int[])source.Clone();
                tasks.Add(RunAlgorithmAsync("Shaker", data, pbShaker, lblShakerTime, ascending));
            }

            if (cbQuick.Checked)
            {
                int[] data = (int[])source.Clone();
                tasks.Add(RunAlgorithmAsync("Quick", data, pbQuick, lblQuickTime, ascending));
            }

            if (cbBogo.Checked)
            {
                if (source.Length > 9)
                {
                    MessageBox.Show("Для Bogo-сортировки ограничим массив до 9 элементов, иначе она может работать очень долго.",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                int[] data = source.Take(Math.Min(9, source.Length)).ToArray();
                tasks.Add(RunAlgorithmAsync("Bogo", data, pbBogo, lblBogoTime, ascending));
            }

            await Task.WhenAll(tasks);
        }

        private async Task RunAlgorithmAsync(
            string name,
            int[] data,
            PictureBox pictureBox,
            Label timeLabel,
            bool ascending)
        {
            var sw = new Stopwatch();
            sw.Start();

            DrawArray(pictureBox, data);
            await Task.Delay(VisualDelayMs);

            switch (name)
            {
                case "Bubble":
                    await BubbleSortAsync(data, pictureBox, ascending);
                    break;
                case "Insertion":
                    await InsertionSortAsync(data, pictureBox, ascending);
                    break;
                case "Shaker":
                    await ShakerSortAsync(data, pictureBox, ascending);
                    break;
                case "Quick":
                    await QuickSortAsync(data, 0, data.Length - 1, pictureBox, ascending);
                    break;
                case "Bogo":
                    await BogoSortAsync(data, pictureBox, ascending);
                    break;
            }

            sw.Stop();
            timeLabel.Text = $"{sw.ElapsedMilliseconds} мс";
        }

        #endregion

        #region Алгоритмы сортировки

        private int CompareWithDirection(int a, int b, bool ascending)
        {
            return ascending ? a.CompareTo(b) : b.CompareTo(a);
        }

        private async Task BubbleSortAsync(int[] arr, PictureBox pb, bool ascending)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (CompareWithDirection(arr[j], arr[j + 1], ascending) > 0)
                    {
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                        DrawArray(pb, arr);
                        await Task.Delay(VisualDelayMs);
                    }
                }
            }
        }

        private async Task InsertionSortAsync(int[] arr, PictureBox pb, bool ascending)
        {
            int n = arr.Length;
            for (int i = 1; i < n; i++)
            {
                int key = arr[i];
                int j = i - 1;

                while (j >= 0 && CompareWithDirection(arr[j], key, ascending) > 0)
                {
                    arr[j + 1] = arr[j];
                    j--;
                    DrawArray(pb, arr);
                    await Task.Delay(VisualDelayMs);
                }

                arr[j + 1] = key;
                DrawArray(pb, arr);
                await Task.Delay(VisualDelayMs);
            }
        }

        private async Task ShakerSortAsync(int[] arr, PictureBox pb, bool ascending)
        {
            int left = 0;
            int right = arr.Length - 1;
            bool swapped = true;

            while (left < right && swapped)
            {
                swapped = false;

                for (int i = left; i < right; i++)
                {
                    if (CompareWithDirection(arr[i], arr[i + 1], ascending) > 0)
                    {
                        (arr[i], arr[i + 1]) = (arr[i + 1], arr[i]);
                        swapped = true;
                        DrawArray(pb, arr);
                        await Task.Delay(VisualDelayMs);
                    }
                }

                right--;

                for (int i = right; i > left; i--)
                {
                    if (CompareWithDirection(arr[i - 1], arr[i], ascending) > 0)
                    {
                        (arr[i], arr[i - 1]) = (arr[i - 1], arr[i]);
                        swapped = true;
                        DrawArray(pb, arr);
                        await Task.Delay(VisualDelayMs);
                    }
                }

                left++;
            }
        }

        private async Task QuickSortAsync(int[] arr, int left, int right, PictureBox pb, bool ascending)
        {
            if (left >= right) return;

            int pivotIndex = (left + right) / 2;
            int pivot = arr[pivotIndex];

            int i = left;
            int j = right;

            while (i <= j)
            {
                while (CompareWithDirection(arr[i], pivot, ascending) < 0) i++;
                while (CompareWithDirection(arr[j], pivot, ascending) > 0) j--;

                if (i <= j)
                {
                    (arr[i], arr[j]) = (arr[j], arr[i]);
                    DrawArray(pb, arr);
                    await Task.Delay(VisualDelayMs);

                    i++;
                    j--;
                }
            }

            if (left < j)
                await QuickSortAsync(arr, left, j, pb, ascending);
            if (i < right)
                await QuickSortAsync(arr, i, right, pb, ascending);
        }

        private bool IsSorted(int[] arr, bool ascending)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                if (CompareWithDirection(arr[i], arr[i + 1], ascending) > 0)
                    return false;
            }
            return true;
        }

        private void Shuffle(int[] arr)
        {
            for (int i = arr.Length - 1; i > 0; i--)
            {
                int j = _rand.Next(i + 1);
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
        }

        private async Task BogoSortAsync(int[] arr, PictureBox pb, bool ascending)
        {
            const int maxIterations = 100000;
            int iterations = 0;

            while (!IsSorted(arr, ascending) && iterations < maxIterations)
            {
                Shuffle(arr);
                iterations++;
                DrawArray(pb, arr);
                await Task.Delay(VisualDelayMs);
            }
        }

        #endregion

        #region Визуализация

        private void DrawArray(PictureBox pb, int[] arr)
        {
            if (pb.Width <= 0 || pb.Height <= 0 || arr.Length == 0)
                return;

            int width = pb.Width;
            int height = pb.Height;

            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                int n = arr.Length;
                int barWidth = Math.Max(1, width / n);

                int min = arr.Min();
                int max = arr.Max();
                int range = Math.Max(1, max - min);

                for (int i = 0; i < n; i++)
                {
                    double norm = (double)(arr[i] - min) / range;
                    int barHeight = (int)(norm * (height - 10));
                    if (barHeight < 2) barHeight = 2;

                    int x = i * barWidth;
                    int y = height - barHeight;

                    g.FillRectangle(Brushes.SteelBlue, x, y, barWidth - 1, barHeight);
                }
            }

            Image? old = pb.Image;
            pb.Image = bmp;
            old?.Dispose();
        }

        private void ClearPicture(PictureBox pb, Label? lbl)
        {
            if (pb.Image != null)
            {
                pb.Image.Dispose();
                pb.Image = null;
            }

            if (lbl != null)
                lbl.Text = "-";
        }

        #endregion
    }
}
