namespace Lab4Variant6Shilin
{
    partial class FormSearch
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel LayoutResults;
        private System.Windows.Forms.Label LabelResultInfo;
        private System.Windows.Forms.DataGridView GridResults;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnAuthor;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnPerformer;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnGenre;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnYear;
        private System.Windows.Forms.TableLayoutPanel LayoutClose;
        private System.Windows.Forms.Button ButtonClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.LayoutResults = new System.Windows.Forms.TableLayoutPanel();
            this.LabelResultInfo = new System.Windows.Forms.Label();
            this.GridResults = new System.Windows.Forms.DataGridView();
            this.ColumnTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnAuthor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnPerformer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnGenre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnYear = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LayoutClose = new System.Windows.Forms.TableLayoutPanel();
            this.ButtonClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.LayoutResults.Name = "LayoutResults";
            this.LayoutResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LayoutResults.Margin = new System.Windows.Forms.Padding(0);
            this.LayoutResults.Padding = new System.Windows.Forms.Padding(12);
            this.LayoutResults.ColumnCount = 1;
            this.LayoutResults.RowCount = 3;
            this.LayoutResults.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.LayoutResults.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.LayoutResults.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.LayoutResults.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.LayoutResults.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.LabelResultInfo.Name = "LabelResultInfo";
            this.LabelResultInfo.Text = "Результаты поиска";
            this.LabelResultInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LabelResultInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LabelResultInfo.AutoEllipsis = true;
            this.GridResults.Name = "GridResults";
            this.GridResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GridResults.Margin = new System.Windows.Forms.Padding(4);
            this.GridResults.AllowUserToAddRows = false;
            this.GridResults.AllowUserToDeleteRows = false;
            this.GridResults.AllowUserToOrderColumns = false;
            this.GridResults.AllowUserToResizeRows = false;
            this.GridResults.AutoGenerateColumns = false;
            this.GridResults.MultiSelect = false;
            this.GridResults.ReadOnly = true;
            this.GridResults.RowHeadersVisible = true;
            this.GridResults.BackgroundColor = System.Drawing.SystemColors.Window;
            this.GridResults.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.GridResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GridResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridResults.RowTemplate.Height = 26;
            this.ColumnTitle.Name = "ColumnTitle";
            this.ColumnTitle.HeaderText = "Название";
            this.ColumnTitle.FillWeight = 135F;
            this.ColumnTitle.MinimumWidth = 100;
            this.ColumnTitle.ReadOnly = true;
            this.ColumnTitle.ValueType = typeof(string);
            this.ColumnTitle.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ColumnAuthor.Name = "ColumnAuthor";
            this.ColumnAuthor.HeaderText = "Автор";
            this.ColumnAuthor.FillWeight = 105F;
            this.ColumnAuthor.MinimumWidth = 85;
            this.ColumnAuthor.ReadOnly = true;
            this.ColumnAuthor.ValueType = typeof(string);
            this.ColumnAuthor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ColumnPerformer.Name = "ColumnPerformer";
            this.ColumnPerformer.HeaderText = "Исполнитель";
            this.ColumnPerformer.FillWeight = 115F;
            this.ColumnPerformer.MinimumWidth = 100;
            this.ColumnPerformer.ReadOnly = true;
            this.ColumnPerformer.ValueType = typeof(string);
            this.ColumnPerformer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ColumnGenre.Name = "ColumnGenre";
            this.ColumnGenre.HeaderText = "Жанр";
            this.ColumnGenre.FillWeight = 75F;
            this.ColumnGenre.MinimumWidth = 65;
            this.ColumnGenre.ReadOnly = true;
            this.ColumnGenre.ValueType = typeof(string);
            this.ColumnGenre.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ColumnYear.Name = "ColumnYear";
            this.ColumnYear.HeaderText = "Год выпуска";
            this.ColumnYear.FillWeight = 65F;
            this.ColumnYear.MinimumWidth = 90;
            this.ColumnYear.ReadOnly = true;
            this.ColumnYear.ValueType = typeof(int);
            this.ColumnYear.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.GridResults.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.ColumnTitle, this.ColumnAuthor, this.ColumnPerformer, this.ColumnGenre, this.ColumnYear });
            this.LayoutClose.Name = "LayoutClose";
            this.LayoutClose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LayoutClose.Margin = new System.Windows.Forms.Padding(0);
            this.LayoutClose.Padding = new System.Windows.Forms.Padding(0);
            this.LayoutClose.ColumnCount = 2;
            this.LayoutClose.RowCount = 1;
            this.LayoutClose.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.LayoutClose.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.LayoutClose.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.LayoutClose.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ButtonClose.Name = "ButtonClose";
            this.ButtonClose.Text = "Закрыть";
            this.ButtonClose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ButtonClose.Margin = new System.Windows.Forms.Padding(4);
            this.ButtonClose.TabIndex = 0;
            this.ButtonClose.UseVisualStyleBackColor = true;
            this.ButtonClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.LayoutClose.Controls.Add(this.ButtonClose, 1, 0);
            this.LayoutResults.Controls.Add(this.LabelResultInfo, 0, 0);
            this.LayoutResults.Controls.Add(this.GridResults, 0, 1);
            this.LayoutResults.Controls.Add(this.LayoutClose, 0, 2);
            this.GridResults.SelectionChanged += new System.EventHandler(this.GridResults_SelectionChanged);
            this.AcceptButton = this.ButtonClose;
            this.CancelButton = this.ButtonClose;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(870, 420);
            this.MinimumSize = new System.Drawing.Size(630, 300);
            this.Controls.Add(this.LayoutResults);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "FormSearch";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Результаты поиска песен по автору";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
