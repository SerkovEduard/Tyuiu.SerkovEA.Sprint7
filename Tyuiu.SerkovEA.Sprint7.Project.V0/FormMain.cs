using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.SerkovEA.Sprint7.Project.V0.Lib;

namespace Tyuiu.SerkovEA.Sprint7.Project.V0
{
    public partial class FormMain : Form
    {
        private DataService ds = new DataService();
        private List<VideoClip> currentClips = new List<VideoClip>();
        private string currentFilePath = "";

        public FormMain()
        {
            InitializeComponent();
        }

        // ==========================================
        // 1. МЕНЮ "СПРАВКА"
        // ==========================================

        private void menuItemManual_Click(object sender, EventArgs e)
        {
            // Открываем окно руководства пользователя
            FormManual manualForm = new FormManual();
            manualForm.ShowDialog();
        }

        private void menuItemAbout_Click(object sender, EventArgs e)
        {
            // Открываем окно "О программе"
            FormAbout aboutForm = new FormAbout();
            aboutForm.ShowDialog();
        }

        // ==========================================
        // 2. ФАЙЛОВЫЕ ОПЕРАЦИИ (ОТКРЫТЬ / СОХРАНИТЬ)
        // ==========================================

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = ofd.FileName;
                currentClips = ds.LoadFromCsv(currentFilePath);
                UpdateGridAndChart();
            }
        }

        private void buttonSaveFile_Click(object sender, EventArgs e)
        {
            if (currentClips.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV файлы (*.csv)|*.csv", FileName = "clips.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ds.SaveToCsv(sfd.FileName, currentClips);
                MessageBox.Show("Файл успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void menuItemExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ==========================================
        // 3. ОБНОВЛЕНИЕ ИНТЕРФЕЙСА (ТАБЛИЦА, ГРАФИК, СТАТИСТИКА)
        // ==========================================

        private void UpdateGridAndChart()
        {
            // Привязка данных к таблице
            dataGridViewClips_SEA.DataSource = null;
            dataGridViewClips_SEA.DataSource = currentClips;

            // Обновление статистики
            if (currentClips.Count > 0)
            {
                labelStats_SEA.Text = $"Статистика:\r\n" +
                                      $"Количество: {currentClips.Count}\r\n" +
                                      $"Сумма: {ds.GetTotalCost(currentClips):F2}\r\n" +
                                      $"Средняя длит.: {ds.GetAverageDuration(currentClips):F1}\r\n" +
                                      $"Max стоимость: {ds.GetMaxCost(currentClips):F2}\r\n" +
                                      $"Min стоимость: {ds.GetMinCost(currentClips):F2}";
            }
            else
            {
                labelStats_SEA.Text = "Статистика:\r\nНет данных";
            }

            // Обновление графика
            chartCosts_SEA.Series[0].Points.Clear();
            foreach (var clip in currentClips)
            {
                chartCosts_SEA.Series[0].Points.AddXY(clip.Code, clip.Cost);
            }
        }

        // ==========================================
        // 4. ПОИСК И СБРОС ФИЛЬТРА
        // ==========================================

        private void buttonSearch_SEA_Click(object sender, EventArgs e)
        {
            string query = textBoxSearchTopic_SEA.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                UpdateGridAndChart();
                return;
            }

            var filtered = ds.SearchByTopic(currentClips, query);
            dataGridViewClips_SEA.DataSource = null;
            dataGridViewClips_SEA.DataSource = filtered;

            if (filtered.Count == 0)
                MessageBox.Show("По вашему запросу ничего не найдено.", "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonResetSearch_SEA_Click(object sender, EventArgs e)
        {
            textBoxSearchTopic_SEA.Clear();
            UpdateGridAndChart();
        }

        // ==========================================
        // 5. ДОБАВЛЕНИЕ И УДАЛЕНИЕ ЗАПИСЕЙ
        // ==========================================

        private void buttonAddRecord_SEA_Click(object sender, EventArgs e)
        {
            // Простейшая валидация
            if (string.IsNullOrWhiteSpace(textBoxCode_SEA.Text) || string.IsNullOrWhiteSpace(textBoxTopic_SEA.Text))
            {
                MessageBox.Show("Заполните хотя бы Код и Тему видеоклипа!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            VideoClip newClip = new VideoClip
            {
                Code = textBoxCode_SEA.Text,
                Date = dateTimePickerDate_SEA.Value.ToString("yyyy-MM-dd"),
                Duration = (double)numericUpDownDuration_SEA.Value,
                Topic = textBoxTopic_SEA.Text,
                Cost = (double)numericUpDownCost_SEA.Value,
                ActorName = textBoxActorName_SEA.Text,
                ActorRole = textBoxActorRole_SEA.Text
            };

            currentClips.Add(newClip);
            UpdateGridAndChart();

            // Очистка полей после добавления
            textBoxCode_SEA.Clear();
            textBoxTopic_SEA.Clear();
            textBoxActorName_SEA.Clear();
            textBoxActorRole_SEA.Clear();
            numericUpDownCost_SEA.Value = 0;
            numericUpDownDuration_SEA.Value = 0;
        }

        private void buttonDeleteRecord_SEA_Click(object sender, EventArgs e)
        {
            if (dataGridViewClips_SEA.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись в таблице для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Вы уверены, что хотите удалить эту запись?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                // Получаем выбранный объект из таблицы
                VideoClip selectedClip = (VideoClip)dataGridViewClips_SEA.CurrentRow.DataBoundItem;

                // Удаляем из списка
                currentClips.Remove(selectedClip);

                // Обновляем интерфейс
                UpdateGridAndChart();
            }
        }

        // ==========================================
        // 6. ЗАПОЛНЕНИЕ ПОЛЕЙ ПРИ КЛИКЕ НА ТАБЛИЦУ
        // ==========================================

        // Чтобы можно было редактировать, нужно добавить событие CellClick в DataGridView
        // (Если его нет, дважды кликни по DataGridView в дизайнере и вставь этот код внутрь созданного метода)
        private void dataGridViewClips_SEA_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridViewClips_SEA.CurrentRow != null)
            {
                VideoClip selectedClip = (VideoClip)dataGridViewClips_SEA.CurrentRow.DataBoundItem;

                textBoxCode_SEA.Text = selectedClip.Code;
                textBoxTopic_SEA.Text = selectedClip.Topic;
                textBoxActorName_SEA.Text = selectedClip.ActorName;
                textBoxActorRole_SEA.Text = selectedClip.ActorRole;
                numericUpDownDuration_SEA.Value = (decimal)selectedClip.Duration;
                numericUpDownCost_SEA.Value = (decimal)selectedClip.Cost;

                // Пытаемся установить дату
                if (DateTime.TryParse(selectedClip.Date, out DateTime parsedDate))
                {
                    dateTimePickerDate_SEA.Value = parsedDate;
                }
            }
        }
    }
}