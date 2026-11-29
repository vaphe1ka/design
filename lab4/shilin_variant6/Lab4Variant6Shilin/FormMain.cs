using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace Lab4Variant6Shilin
{
    public partial class FormMain : Form
    {
        // При пакетном изменении строк откладываем синхронизацию полей ввода.
        private bool _changingRows;

        // Запоминаем выбранную запись, чтобы восстановить выделение при попытке его снять.
        private DataGridViewRow _lastSelectedSong;
        private bool _selectionRestorePending;

        public FormMain()
        {
            InitializeComponent();
            SyncEditorWithSelection();
        }

        /// <summary>
        /// Возвращает единственную выделенную строку либо null.
        /// </summary>
        private DataGridViewRow SelectedSong()
        {
            return GridSongs.SelectedRows.Count == 1 ? GridSongs.SelectedRows[0] : null;
        }

        /// <summary>
        /// Проверяет заполнение полей и формирует значения ячеек новой или изменённой записи.
        /// </summary>
        private bool TryGetEditorValues(out object[] values)
        {
            values = null;
            TextBox[] inputs = { TextBoxTitle, TextBoxAuthor, TextBoxPerformer, TextBoxGenre };
            foreach (TextBox input in inputs)
            {
                if (string.IsNullOrWhiteSpace(input.Text))
                {
                    MessageBox.Show(this, "Заполните все поля записи.", "Проверка данных",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    input.Focus();
                    return false;
                }
            }

            int year;
            if (!int.TryParse(TextBoxYear.Text.Trim(), out year) || year < 1 || year > 9999)
            {
                MessageBox.Show(this, "Укажите год выпуска целым числом от 1 до 9999.",
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TextBoxYear.Focus();
                return false;
            }

            values = new object[] { TextBoxTitle.Text.Trim(), TextBoxAuthor.Text.Trim(),
                TextBoxPerformer.Text.Trim(), TextBoxGenre.Text.Trim(), year };
            return true;
        }

        /// <summary>
        /// Синхронизирует поля ввода с выделенной строкой; при пустой таблице очищает поля.
        /// </summary>
        private void SyncEditorWithSelection()
        {
            DataGridViewRow row = SelectedSong();
            _lastSelectedSong = row;
            TextBoxTitle.Text = row == null ? "" : Convert.ToString(row.Cells["ColumnTitle"].Value);
            TextBoxAuthor.Text = row == null ? "" : Convert.ToString(row.Cells["ColumnAuthor"].Value);
            TextBoxPerformer.Text = row == null ? "" : Convert.ToString(row.Cells["ColumnPerformer"].Value);
            TextBoxGenre.Text = row == null ? "" : Convert.ToString(row.Cells["ColumnGenre"].Value);
            TextBoxYear.Text = row == null ? "" : Convert.ToString(row.Cells["ColumnYear"].Value);

            ButtonEdit.Enabled = ButtonDelete.Enabled = row != null;
            MenuItemEdit.Enabled = MenuItemDelete.Enabled = row != null;
            ButtonClear.Enabled = MenuItemClear.Enabled = GridSongs.Rows.Count > 0;
            StatusLabelCount.Text = "Количество песен: " + GridSongs.Rows.Count;
        }

        /// <summary>
        /// Выделяет указанную строку и делает её текущей.
        /// </summary>
        private void SelectSong(int index)
        {
            if (GridSongs.Rows.Count == 0)
            {
                GridSongs.CurrentCell = null;
                GridSongs.ClearSelection();
                return;
            }

            DataGridViewRow row = GridSongs.Rows[Math.Max(0, Math.Min(index, GridSongs.Rows.Count - 1))];
            GridSongs.CurrentCell = row.Cells[0];
            // MultiSelect = false: выделение новой строки снимает выделение старой.
            row.Selected = true;
        }

        /// <summary>
        /// Восстанавливает единственное выделение, если в непустой таблице оно было снято.
        /// </summary>
        private void EnsureSelectedSong()
        {
            if (GridSongs.Rows.Count == 0 || SelectedSong() != null)
            {
                return;
            }

            DataGridViewRow row = _lastSelectedSong;
            if (row == null || row.DataGridView != GridSongs || row.Index < 0)
            {
                row = GridSongs.CurrentRow;
            }

            SelectSong(row == null ? 0 : row.Index);
        }

        /// <summary>
        /// Выполняет изменение таблицы и затем обновляет редактор по конечному выделению.
        /// </summary>
        private void ChangeRows(Action action)
        {
            _changingRows = true;
            try
            {
                action();
            }
            finally
            {
                // Сначала восстанавливаем выделение, затем обновляем поля по итоговой строке.
                try
                {
                    EnsureSelectedSong();
                }
                finally
                {
                    _changingRows = false;
                    SyncEditorWithSelection();
                }
            }
        }

        /// <summary>
        /// Отображает данные при выборе другой строки мышью или клавиатурой.
        /// </summary>
        private void GridSongs_SelectionChanged(object sender, EventArgs e)
        {
            // Во время пакетных изменений промежуточные выделения игнорируются.
            if (_changingRows)
            {
                return;
            }

            if (GridSongs.Rows.Count > 0 && SelectedSong() == null)
            {
                // Восстанавливаем выбор после завершения текущего события DataGridView.
                // Это предотвращает повторный вход в обработчик при смене CurrentCell.
                if (!_selectionRestorePending && IsHandleCreated && !IsDisposed)
                {
                    _selectionRestorePending = true;
                    BeginInvoke((MethodInvoker)delegate
                    {
                        _selectionRestorePending = false;
                        if (!IsDisposed && !_changingRows &&
                            GridSongs.Rows.Count > 0 && SelectedSong() == null)
                        {
                            ChangeRows(EnsureSelectedSong);
                        }
                    });
                }

                return;
            }

            SyncEditorWithSelection();
        }

        /// <summary>
        /// Добавляет новую запись из полей ввода.
        /// </summary>
        private void AddSong_Click(object sender, EventArgs e)
        {
            // Порядок значений соответствует порядку пяти столбцов.
            object[] values;
            if (!TryGetEditorValues(out values))
            {
                return;
            }

            ChangeRows(() =>
            {
                int index = GridSongs.Rows.Add(values);
                SelectSong(index);
            });
        }

        /// <summary>
        /// Изменяет только выделенную запись на основе полей ввода.
        /// </summary>
        private void EditSong_Click(object sender, EventArgs e)
        {
            // Сохраняем ссылку на выделенную строку перед изменением.
            DataGridViewRow row = SelectedSong();
            object[] values;
            if (row == null || !TryGetEditorValues(out values))
            {
                return;
            }

            ChangeRows(() =>
            {
                row.SetValues(values);
                SelectSong(row.Index);
            });
        }

        /// <summary>
        /// Удаляет выбранную запись после подтверждения.
        /// </summary>
        private void DeleteSong_Click(object sender, EventArgs e)
        {
            // После удаления выбираем предыдущую строку; для первой записи — новую первую.
            DataGridViewRow row = SelectedSong();
            if (row == null || MessageBox.Show(this, "Удалить выбранную песню?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            ChangeRows(() =>
            {
                int index = row.Index;
                GridSongs.Rows.Remove(row);
                SelectSong(index - 1);
            });
        }

        /// <summary>
        /// Выполняет поиск по автору и открывает независимый модальный диалог результатов.
        /// </summary>
        private void SearchSongs_Click(object sender, EventArgs e)
        {
            // Поиск по части имени автора без учёта регистра; исходная таблица не меняется.
            string query = TextBoxSearchAuthor.Text.Trim();
            if (query.Length == 0)
            {
                MessageBox.Show(this, "Введите имя автора или его часть.", "Поиск песен",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TextBoxSearchAuthor.Focus();
                return;
            }

            using (DataTable results = SongXmlStorage.CreateTable())
            {
                foreach (DataGridViewRow row in GridSongs.Rows)
                {
                    string author = Convert.ToString(row.Cells["ColumnAuthor"].Value);
                    if (author.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0)
                    {
                        results.Rows.Add(GetRowValues(row));
                    }
                }

                using (FormSearch dialog = new FormSearch())
                {
                    // Передаём копии данных через публичный метод, без связи с главной формой.
                    dialog.SetResults(results, query);
                    dialog.ShowDialog(this);
                }
            }
        }

        /// <summary>
        /// Возвращает значения пяти ячеек строки в порядке структуры каталога.
        /// </summary>
        private object[] GetRowValues(DataGridViewRow row)
        {
            return new object[] { row.Cells["ColumnTitle"].Value, row.Cells["ColumnAuthor"].Value,
                row.Cells["ColumnPerformer"].Value, row.Cells["ColumnGenre"].Value,
                Convert.ToInt32(row.Cells["ColumnYear"].Value, CultureInfo.InvariantCulture) };
        }

        /// <summary>
        /// Сохраняет текущие строки таблицы во внешний XML-файл.
        /// </summary>
        private void SaveXml_Click(object sender, EventArgs e)
        {
            // Пользователь сам выбирает путь сохранения; отмена ничего не изменяет.
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Сохранить каталог песен";
                dialog.Filter = "XML-файлы (*.xml)|*.xml";
                dialog.DefaultExt = "xml";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = true;
                dialog.InitialDirectory = Application.StartupPath;
                dialog.FileName = "songs.xml";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    using (DataTable table = SongXmlStorage.CreateTable())
                    {
                        // Переносим каждую строку DataGridView в DataTable.
                        foreach (DataGridViewRow row in GridSongs.Rows)
                        {
                            table.Rows.Add(GetRowValues(row));
                        }

                        SongXmlStorage.Save(table, dialog.FileName);
                    }

                    MessageBox.Show(this, "Каталог успешно сохранён.", "Сохранение XML",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Не удалось сохранить XML: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Загружает XML только в пустую таблицу.
        /// </summary>
        private void LoadXml_Click(object sender, EventArgs e)
        {
            // Согласно методичке запрещаем загрузку поверх имеющихся записей.
            if (GridSongs.Rows.Count != 0)
            {
                MessageBox.Show(this, "Таблица непуста. Сначала сохраните нужные данные и очистите таблицу.",
                    "Загрузка XML", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Загрузить каталог песен";
                dialog.Filter = "XML-файлы (*.xml)|*.xml";
                dialog.InitialDirectory = Application.StartupPath;
                dialog.CheckFileExists = true;
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    // Сначала полностью проверяем файл, затем заполняем интерфейс.
                    using (DataTable songs = SongXmlStorage.Load(dialog.FileName))
                    {
                        ChangeRows(() =>
                        {
                            foreach (DataRow row in songs.Rows)
                            {
                                GridSongs.Rows.Add(row.ItemArray);
                            }

                            SelectSong(0);
                        });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Не удалось загрузить XML: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Очищает таблицу без изменения внешнего XML-файла.
        /// </summary>
        private void ClearTable_Click(object sender, EventArgs e)
        {
            // Подтверждаем удаление всех строк только из текущего окна.
            if (GridSongs.Rows.Count == 0 || MessageBox.Show(this,
                "Очистить таблицу? Внешний XML-файл не изменится.", "Очистка таблицы",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            ChangeRows(() =>
            {
                GridSongs.Rows.Clear();
                TextBoxSearchAuthor.Clear();
            });
        }

        /// <summary>
        /// Закрывает главную форму.
        /// </summary>
        private void Exit_Click(object sender, EventArgs e)
        {
            // Завершение работы главной формы завершает приложение.
            Close();
        }

        /// <summary>
        /// Показывает справку по работе с каталогом.
        /// </summary>
        private void About_Click(object sender, EventArgs e)
        {
            // Справка открывается модально относительно главной формы.
            MessageBox.Show(this,
                "Лабораторная работа №4, вариант 6 — Песни.\nШилин В.А.\n\n" +
                "Заполните поля и нажмите «Добавить». Выберите строку для изменения или удаления.\n" +
                "Поиск по автору открывает отдельную таблицу результатов.\n" +
                "Загрузка XML возможна только в пустую таблицу.",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
