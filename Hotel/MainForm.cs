using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Windows.Forms;
using Hotel.HotelDBDataSetTableAdapters;

namespace Hotel
{
    public partial class MainForm : Form
    {
        private readonly bool canAddAccounts;
        private readonly List<TablePage> _pages = new List<TablePage>();

        public MainForm()
        {
            InitializeComponent();
        }

        internal MainForm(bool canAddAccounts) : this()
        {
            this.canAddAccounts = canAddAccounts;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || _pages.Count != 0)
                return;

            if (components == null)
                components = new Container();

            var data = new HotelDBDataSet();
            components.Add(data);
            data.EnforceConstraints = false;
            var bookings = new BookingsTableAdapter();
            var rooms = new RoomsTableAdapter();
            var roomTypes = new RoomTypesTableAdapter();
            var guests = new GuestsTableAdapter();
            var employees = new EmployeesTableAdapter();
            var services = new ServicesTableAdapter();
            var bookingServices = new BookingServicesTableAdapter();
            var payments = new PaymentsTableAdapter();
            var accounts = new AccountsTableAdapter();

            components.Add(bookings);
            components.Add(rooms);
            components.Add(roomTypes);
            components.Add(guests);
            components.Add(employees);
            components.Add(services);
            components.Add(bookingServices);
            components.Add(payments);
            components.Add(accounts);

            data.Bookings.StatusColumn.DefaultValue = "Забронировано";
            data.Rooms.IsInServiceColumn.DefaultValue = true;
            data.Accounts.IsActiveColumn.DefaultValue = true;
            data.BookingServices.QuantityColumn.DefaultValue = 1;
            data.Payments.TableNewRow += (tableSender, rowArgs) => rowArgs.Row["PaymentDate"] = DateTime.Today;

            _pages.Add(new TablePage(components, this.Bookings, bookingsGrid, bookingsStatus,
                bookingsSaveButton, bookingsAddButton, bookingsDeleteButton, bookingsRefreshButton,
                null, data.Bookings, bookings.GetData, bookings.Update));
            _pages.Add(new TablePage(components, this.Rooms, roomsGrid, roomsStatus,
                roomsSaveButton, roomsAddButton, roomsDeleteButton, roomsRefreshButton,
                null, data.Rooms, rooms.GetData, rooms.Update));
            _pages.Add(new TablePage(components, this.RoomTypes, roomTypesGrid, roomTypesStatus,
                roomTypesSaveButton, roomTypesAddButton, roomTypesDeleteButton, roomTypesRefreshButton,
                null, data.RoomTypes, roomTypes.GetData, roomTypes.Update));
            _pages.Add(new TablePage(components, this.Guests, guestsGrid, guestsStatus,
                guestsSaveButton, guestsAddButton, guestsDeleteButton, guestsRefreshButton,
                null, data.Guests, guests.GetData, guests.Update));
            _pages.Add(new TablePage(components, this.Employees, employeesGrid, employeesStatus,
                employeesSaveButton, employeesAddButton, employeesDeleteButton, employeesRefreshButton,
                null, data.Employees, employees.GetData, employees.Update));
            _pages.Add(new TablePage(components, this.Services, servicesGrid, servicesStatus,
                servicesSaveButton, servicesAddButton, servicesDeleteButton, servicesRefreshButton,
                null, data.Services, services.GetData, services.Update));
            _pages.Add(new TablePage(components, this.BookingServices, bookingServicesGrid, bookingServicesStatus,
                bookingServicesSaveButton, bookingServicesAddButton, bookingServicesDeleteButton, bookingServicesRefreshButton,
                null, data.BookingServices, bookingServices.GetData, bookingServices.Update));
            _pages.Add(new TablePage(components, this.Payments, paymentsGrid, paymentsStatus,
                paymentsSaveButton, paymentsAddButton, paymentsDeleteButton, paymentsRefreshButton,
                null, data.Payments, payments.GetData, payments.Update));
            _pages.Add(new TablePage(components, this.Accounts, accountsGrid, accountsStatus,
                accountsSaveButton, accountsAddButton, accountsDeleteButton, accountsRefreshButton,
                accountsPasswordButton, data.Accounts, accounts.GetData, accounts.Update, canAddAccounts));
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (TablePage page in _pages)
            {
                if (!page.HasChanges)
                    continue;

                var answer = MessageBox.Show(this, "Закрыть окно без сохранения изменений?",
                    Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                e.Cancel = answer != DialogResult.Yes;
                return;
            }
        }
    }
}
