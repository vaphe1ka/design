using System;
using System.Data;
using System.Windows.Forms;

namespace Lab4Variant6Shilin
{
    public partial class FormSearch : Form
    {
        public FormSearch()
        {
            InitializeComponent();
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
