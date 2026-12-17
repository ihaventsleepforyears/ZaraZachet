using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Hotel.HotelDBDataSetTableAdapters;

namespace Hotel
{
    public class MainForm : Form
    {
        private readonly Container _components = new Container();
        private readonly HotelDBDataSet _data = new HotelDBDataSet();
        private readonly TabControl _tabs = new TabControl();

        public MainForm()
        {
            Text = "Гостиница / HotelDB";
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1160, 615);
            MinimumSize = new Size(820, 450);

            _tabs.Dock = DockStyle.Fill;
            _tabs.Multiline = true;
            Controls.Add(_tabs);

            _components.Add(_data);
            _data.EnforceConstraints = false;
            CreateTabs();
            FormClosing += MainForm_FormClosing;
        }

        private void CreateTabs()
        {
            var bookings = new BookingsTableAdapter();
            var rooms = new RoomsTableAdapter();
            var roomTypes = new RoomTypesTableAdapter();
            var guests = new GuestsTableAdapter();
            var employees = new EmployeesTableAdapter();
            var services = new ServicesTableAdapter();
            var bookingServices = new BookingServicesTableAdapter();
            var payments = new PaymentsTableAdapter();
            var accounts = new AccountsTableAdapter();

            _components.Add(bookings);
            _components.Add(rooms);
            _components.Add(roomTypes);
            _components.Add(guests);
            _components.Add(employees);
            _components.Add(services);
            _components.Add(bookingServices);
            _components.Add(payments);
            _components.Add(accounts);

            _data.Bookings.StatusColumn.DefaultValue = "Забронировано";
            _data.Rooms.IsInServiceColumn.DefaultValue = true;
            _data.Accounts.IsActiveColumn.DefaultValue = true;
            _data.BookingServices.QuantityColumn.DefaultValue = 1;
            _data.Payments.TableNewRow += (sender, e) => e.Row["PaymentDate"] = DateTime.Today;

            _tabs.TabPages.Add(new TablePage("Брони", _data.Bookings, bookings.GetData, bookings.Update));
            _tabs.TabPages.Add(new TablePage("Номера", _data.Rooms, rooms.GetData, rooms.Update));
            _tabs.TabPages.Add(new TablePage("Типы номеров", _data.RoomTypes, roomTypes.GetData, roomTypes.Update));
            _tabs.TabPages.Add(new TablePage("Гости", _data.Guests, guests.GetData, guests.Update));
            _tabs.TabPages.Add(new TablePage("Сотрудники", _data.Employees, employees.GetData, employees.Update));
            _tabs.TabPages.Add(new TablePage("Услуги", _data.Services, services.GetData, services.Update));
            _tabs.TabPages.Add(new TablePage("Услуги по броням", _data.BookingServices, bookingServices.GetData, bookingServices.Update));
            _tabs.TabPages.Add(new TablePage("Платежи", _data.Payments, payments.GetData, payments.Update));
            _tabs.TabPages.Add(new TablePage("Учётные записи", _data.Accounts, accounts.GetData, accounts.Update));
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (TablePage page in _tabs.TabPages)
            {
                if (!page.HasChanges)
                    continue;

                var answer = MessageBox.Show(this, "Закрыть окно без сохранения изменений?",
                    Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                e.Cancel = answer != DialogResult.Yes;
                return;
            }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
                _components.Dispose();
        }
    }
}
