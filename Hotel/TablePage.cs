using System;
using System.Data;
using System.Drawing;
using System.Transactions;
using System.Windows.Forms;

namespace Hotel
{
    internal class TablePage : TabPage
    {
        private readonly DataTable _table;
        private readonly Func<DataTable> _load;
        private readonly Func<DataRow[], int> _update;
        private readonly BindingSource _source = new BindingSource();
        private readonly DataGridView _grid = new DataGridView();
        private readonly FlowLayoutPanel _toolbar = new FlowLayoutPanel();
        private readonly Label _status = new Label();

        public TablePage(string title, DataTable table, Func<DataTable> load, Func<DataRow[], int> update)
            : base(title)
        {
            _table = table;
            _load = load;
            _update = update;
            Name = table.TableName;
            Padding = new Padding(8);

            SetupGrid();
            SetupToolbar();

            _status.Dock = DockStyle.Bottom;
            _status.Visible = false;
            _status.TextChanged += (sender, e) => _status.Visible = _status.Text.Length > 0;
            _status.Height = 36;
            _status.Padding = new Padding(4, 8, 0, 0);
            _status.ForeColor = Color.FromArgb(32, 75, 110);

            Controls.Add(_grid);
            Controls.Add(_toolbar);
            Controls.Add(_status);
            Reload();
        }

        public bool HasChanges
        {
            get
            {
                if (_grid.IsCurrentCellDirty || _grid.IsCurrentRowDirty)
                    return true;

                foreach (DataRow row in _table.Rows)
                {
                    if (row.RowState != DataRowState.Unchanged || row.HasVersion(DataRowVersion.Proposed))
                        return true;
                }
                return false;
            }
        }

        private void SetupToolbar()
        {
            _toolbar.Dock = DockStyle.Top;
            _toolbar.Height = 50;
            AddButton("Сохранить", Save_Click);
            AddButton("Добавить", Add_Click);
            AddButton("Удалить", Delete_Click);
            AddButton("Обновить", Refresh_Click);

            if (_table.TableName == "Accounts")
                AddButton("Задать пароль", Password_Click);
        }

        private void AddButton(string text, EventHandler onClick)
        {
            var button = new Button
            {
                Text = text,
                AutoSize = true,
                Height = 32,
                Padding = new Padding(6, 1, 6, 1)
            };
            button.Click += onClick;
            _toolbar.Controls.Add(button);
        }

        private void SetupGrid()
        {
            _grid.Dock = DockStyle.Fill;
            _grid.BackgroundColor = Color.White;
            _grid.BorderStyle = BorderStyle.None;
            _grid.AutoGenerateColumns = false;
            _grid.MultiSelect = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToAddRows = false;
            _grid.RowHeadersWidth = 36;
            _grid.RowTemplate.Height = 29;
            _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 247, 252);
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _grid.DataError += Grid_DataError;

            foreach (DataColumn field in _table.Columns)
            {
                if (field.ColumnName == "Password" ||
                    field.ColumnName == "FailedAttempts" || field.ColumnName == "LockedUntilUtc")
                    continue;

                var column = CreateColumn(field);
                column.Name = field.ColumnName;
                column.HeaderText = field.ColumnName;
                column.DataPropertyName = field.ColumnName;
                column.ReadOnly = field.AutoIncrement;
                column.MinimumWidth = field.ColumnName == "Status" ? 160 : 111;

                if (field.AutoIncrement)
                    column.DefaultCellStyle.ForeColor = Color.SlateGray;

                if (field.DataType == typeof(DateTime))
                    column.DefaultCellStyle.Format = "dd.MM.yyyy";

                _grid.Columns.Add(column);
            }

            _source.DataSource = _table;
            _grid.DataSource = _source;
        }

        private static DataGridViewColumn CreateColumn(DataColumn field)
        {
            switch (field.ColumnName)
            {
                case "Status":
                    return new DataGridViewComboBoxColumn
                    {
                        Items = { "Забронировано", "Заселён", "Завершено", "Отменено" }
                    };
                case "Method":
                    return new DataGridViewComboBoxColumn
                    {
                        Items = { "Карта", "Наличные", "Перевод" }
                    };
            }

            if (field.DataType == typeof(bool))
                return new DataGridViewCheckBoxColumn();

            return new DataGridViewTextBoxColumn();
        }

        private void Grid_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            _status.Text = "Проверьте значение. Даты вводите в формате дд.мм.гггг.";
        }

        private bool Reload()
        {
            try
            {
                using (var fresh = _load())
                {
                    _grid.CancelEdit();
                    _source.CancelEdit();
                    _table.Clear();
                    foreach (DataRow row in fresh.Rows)
                        _table.ImportRow(row);
                }
                _status.Text = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                _status.Text = "Не удалось загрузить " + Name + ". " + ex.Message;
                return false;
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (!_grid.EndEdit())
                return;

            try
            {
                _source.EndEdit();
                using (var changes = _table.GetChanges())
                {
                    if (changes == null)
                    {
                        _status.Text = "Нет изменений.";
                        return;
                    }

                    var rows = new DataRow[changes.Rows.Count];
                    changes.Rows.CopyTo(rows, 0);
                    using (var transaction = new TransactionScope())
                    {
                        _update(rows);
                        transaction.Complete();
                    }
                }
                _table.AcceptChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Сохранить не удалось");
                return;
            }

            _status.Text = Reload()
                ? Name + "   •   Изменения сохранены."
                : "Изменения сохранены. Обновите таблицу, чтобы получить новые номера записей.";
        }

        private void Add_Click(object sender, EventArgs e)
        {
            if (!_grid.EndEdit())
                return;

            _source.AddNew();
            _grid.Focus();
            _grid.CurrentCell = _grid.Rows[_source.Position].Cells[1];
            _grid.BeginEdit(true);
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (_source.Current != null && Confirm("Убрать запись? Она будет удалена из базы после сохранения."))
                _source.RemoveCurrent();
        }

        private void Refresh_Click(object sender, EventArgs e)
        {
            if (!HasChanges || Confirm("Отменить правки в этой таблице?"))
                Reload();
        }

        private bool Confirm(string question)
        {
            return MessageBox.Show(this, question, Text, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private void Password_Click(object sender, EventArgs e)
        {
            var account = _source.Current as DataRowView;
            if (account == null)
                return;

            using (var dialog = new PasswordForm())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                dialog.SetPassword(account);
                _status.Text = "Для записи пароля в базу нажмите «Сохранить».";
            }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
                _source.Dispose();
        }
    }
}



