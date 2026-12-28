using System;
using System.Data;
using System.ComponentModel;
using System.Transactions;
using System.Windows.Forms;

namespace Hotel
{
    internal sealed class TablePage
    {
        private readonly TabPage _page;
        private readonly DataTable _table;
        private readonly Func<DataTable> _load;
        private readonly Func<DataRow[], int> _update;
        private readonly BindingSource _source;
        private readonly DataGridView _grid;
        private readonly Label _status;

        public TablePage(IContainer components, TabPage page, DataGridView grid, Label status,
            Button save, Button add, Button delete, Button refresh, Button password,
            DataTable table, Func<DataTable> load, Func<DataRow[], int> update, bool canAdd = true)
        {
            _page = page;
            _grid = grid;
            _status = status;
            _table = table;
            _load = load;
            _update = update;
            _source = new BindingSource(components);
            _grid.AutoGenerateColumns = false;
            _grid.DataError += Grid_DataError;
            _source.DataSource = table;
            _grid.DataSource = _source;
            save.Click += Save_Click;
            if (canAdd)
                add.Click += Add_Click;
            else
            {
                add.Enabled = false;
                _source.AllowNew = false;
            }
            delete.Click += Delete_Click;
            refresh.Click += Refresh_Click;
            if (password != null)
                password.Click += Password_Click;
            _status.TextChanged += Status_TextChanged;
            Reload();
        }

        private void Status_TextChanged(object sender, EventArgs e)
        {
            _status.Visible = _status.Text.Length > 0;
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
                _status.Text = "Не удалось загрузить " + _table.TableName + ". " + ex.Message;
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
                MessageBox.Show(_page, ex.Message, "Сохранить не удалось");
                return;
            }

            _status.Text = Reload()
                ? _table.TableName + "   •   Изменения сохранены."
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
            return MessageBox.Show(_page, question, _page.Text, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private void Password_Click(object sender, EventArgs e)
        {
            var account = _source.Current as DataRowView;
            if (account == null)
                return;

            using (var dialog = new PasswordForm())
            {
                if (dialog.ShowDialog(_page) != DialogResult.OK)
                    return;

                dialog.SetPassword(account);
                _status.Text = "Для записи пароля в базу нажмите «Сохранить».";
            }
        }
    }
}
