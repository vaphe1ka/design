using System;
using System.Data;
using System.Windows.Forms;

namespace Lab4Variant6Shilin
{
    public partial class FormSearch : Form
    {
        // При снятии выделения сохраняем выбор и восстанавливаем его после события таблицы.
        private DataGridViewRow _lastSelectedResult;
        private bool _restoringSelection;
        private bool _selectionRestorePending;

        public FormSearch()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Не позволяет оставить непустую таблицу результатов без выделенной записи.
        /// </summary>
        private void GridResults_SelectionChanged(object sender, EventArgs e)
        {
            if (_restoringSelection)
            {
                return;
            }

            if (GridResults.SelectedRows.Count == 1)
            {
                _lastSelectedResult = GridResults.SelectedRows[0];
                return;
            }

            if (GridResults.Rows.Count == 0 || _selectionRestorePending || !IsHandleCreated || IsDisposed)
            {
                return;
            }

            // Не меняем текущую ячейку внутри незавершённого события выделения.
            _selectionRestorePending = true;
            BeginInvoke((MethodInvoker)delegate
            {
                _selectionRestorePending = false;
                if (IsDisposed || GridResults.Rows.Count == 0 || GridResults.SelectedRows.Count != 0)
                {
                    return;
                }

                DataGridViewRow row = _lastSelectedResult;
                if (row == null || row.DataGridView != GridResults || row.Index < 0)
                {
                    row = GridResults.CurrentRow ?? GridResults.Rows[0];
                }

                _restoringSelection = true;
                try
                {
                    GridResults.CurrentCell = row.Cells[0];
                    row.Selected = true;
                    _lastSelectedResult = row;
                }
                finally
                {
                    _restoringSelection = false;
                }
            });
        }

        /// <summary>
        /// Заполняет таблицу результатов поиска. Диалог не обращается к главной форме.
        /// </summary>
        /// <param name="results">Таблица найденных песен.</param>
        /// <param name="author">Строка поиска по автору.</param>
        public void SetResults(DataTable results, string author)
        {
            GridResults.Rows.Clear();
            foreach (DataRow row in results.Rows)
            {
                GridResults.Rows.Add(row.ItemArray);
            }

            LabelResultInfo.Text = "Поиск по автору: " + author +
                "  |  Найдено: " + GridResults.Rows.Count;
            if (GridResults.Rows.Count > 0)
            {
                GridResults.CurrentCell = GridResults.Rows[0].Cells[0];
                GridResults.Rows[0].Selected = true;
            }
        }
    }
}
