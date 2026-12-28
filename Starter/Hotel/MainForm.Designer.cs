namespace Hotel
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle bookingsAlternateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle bookingsBookingIDColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle bookingsCheckInDateColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle bookingsCheckOutDateColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle roomsAlternateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle roomsRoomIDColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle roomTypesAlternateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle roomTypesRoomTypeIDColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle guestsAlternateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle guestsGuestIDColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle employeesAlternateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle employeesEmployeeIDColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle employeesHireDateColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle servicesAlternateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle servicesServiceIDColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle bookingServicesAlternateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle bookingServicesBookingServiceIDColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle bookingServicesServiceDateColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle paymentsAlternateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle paymentsPaymentIDColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle paymentsPaymentDateColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle accountsAlternateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle accountsAccountIDColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this._tabs = new System.Windows.Forms.TabControl();
            this.Bookings = new System.Windows.Forms.TabPage();
            this.bookingsGrid = new System.Windows.Forms.DataGridView();
            this.bookingsToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.bookingsStatus = new System.Windows.Forms.Label();
            this.bookingsSaveButton = new System.Windows.Forms.Button();
            this.bookingsAddButton = new System.Windows.Forms.Button();
            this.bookingsDeleteButton = new System.Windows.Forms.Button();
            this.bookingsRefreshButton = new System.Windows.Forms.Button();
            this.bookingsBookingIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingsGuestIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingsRoomIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingsEmployeeIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingsCheckInDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingsCheckOutDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingsGuestCountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingsNightRateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingsStatusColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Rooms = new System.Windows.Forms.TabPage();
            this.roomsGrid = new System.Windows.Forms.DataGridView();
            this.roomsToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.roomsStatus = new System.Windows.Forms.Label();
            this.roomsSaveButton = new System.Windows.Forms.Button();
            this.roomsAddButton = new System.Windows.Forms.Button();
            this.roomsDeleteButton = new System.Windows.Forms.Button();
            this.roomsRefreshButton = new System.Windows.Forms.Button();
            this.roomsRoomIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roomsRoomNumberColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roomsFloorNumberColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roomsRoomTypeIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roomsIsInServiceColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.RoomTypes = new System.Windows.Forms.TabPage();
            this.roomTypesGrid = new System.Windows.Forms.DataGridView();
            this.roomTypesToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.roomTypesStatus = new System.Windows.Forms.Label();
            this.roomTypesSaveButton = new System.Windows.Forms.Button();
            this.roomTypesAddButton = new System.Windows.Forms.Button();
            this.roomTypesDeleteButton = new System.Windows.Forms.Button();
            this.roomTypesRefreshButton = new System.Windows.Forms.Button();
            this.roomTypesRoomTypeIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roomTypesTypeNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roomTypesCapacityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roomTypesBaseRateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Guests = new System.Windows.Forms.TabPage();
            this.guestsGrid = new System.Windows.Forms.DataGridView();
            this.guestsToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.guestsStatus = new System.Windows.Forms.Label();
            this.guestsSaveButton = new System.Windows.Forms.Button();
            this.guestsAddButton = new System.Windows.Forms.Button();
            this.guestsDeleteButton = new System.Windows.Forms.Button();
            this.guestsRefreshButton = new System.Windows.Forms.Button();
            this.guestsGuestIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.guestsLastNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.guestsFirstNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.guestsMiddleNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.guestsPhoneColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.guestsEmailColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Employees = new System.Windows.Forms.TabPage();
            this.employeesGrid = new System.Windows.Forms.DataGridView();
            this.employeesToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.employeesStatus = new System.Windows.Forms.Label();
            this.employeesSaveButton = new System.Windows.Forms.Button();
            this.employeesAddButton = new System.Windows.Forms.Button();
            this.employeesDeleteButton = new System.Windows.Forms.Button();
            this.employeesRefreshButton = new System.Windows.Forms.Button();
            this.employeesEmployeeIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.employeesFullNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.employeesJobTitleColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.employeesHireDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Services = new System.Windows.Forms.TabPage();
            this.servicesGrid = new System.Windows.Forms.DataGridView();
            this.servicesToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.servicesStatus = new System.Windows.Forms.Label();
            this.servicesSaveButton = new System.Windows.Forms.Button();
            this.servicesAddButton = new System.Windows.Forms.Button();
            this.servicesDeleteButton = new System.Windows.Forms.Button();
            this.servicesRefreshButton = new System.Windows.Forms.Button();
            this.servicesServiceIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.servicesServiceNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.servicesPriceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BookingServices = new System.Windows.Forms.TabPage();
            this.bookingServicesGrid = new System.Windows.Forms.DataGridView();
            this.bookingServicesToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.bookingServicesStatus = new System.Windows.Forms.Label();
            this.bookingServicesSaveButton = new System.Windows.Forms.Button();
            this.bookingServicesAddButton = new System.Windows.Forms.Button();
            this.bookingServicesDeleteButton = new System.Windows.Forms.Button();
            this.bookingServicesRefreshButton = new System.Windows.Forms.Button();
            this.bookingServicesBookingServiceIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingServicesBookingIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingServicesServiceIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingServicesServiceDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingServicesQuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingServicesUnitPriceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Payments = new System.Windows.Forms.TabPage();
            this.paymentsGrid = new System.Windows.Forms.DataGridView();
            this.paymentsToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.paymentsStatus = new System.Windows.Forms.Label();
            this.paymentsSaveButton = new System.Windows.Forms.Button();
            this.paymentsAddButton = new System.Windows.Forms.Button();
            this.paymentsDeleteButton = new System.Windows.Forms.Button();
            this.paymentsRefreshButton = new System.Windows.Forms.Button();
            this.paymentsPaymentIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paymentsBookingIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paymentsPaymentDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paymentsAmountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paymentsMethodColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Accounts = new System.Windows.Forms.TabPage();
            this.accountsGrid = new System.Windows.Forms.DataGridView();
            this.accountsToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.accountsStatus = new System.Windows.Forms.Label();
            this.accountsSaveButton = new System.Windows.Forms.Button();
            this.accountsAddButton = new System.Windows.Forms.Button();
            this.accountsDeleteButton = new System.Windows.Forms.Button();
            this.accountsRefreshButton = new System.Windows.Forms.Button();
            this.accountsPasswordButton = new System.Windows.Forms.Button();
            this.accountsAccountIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.accountsEmployeeIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.accountsLoginColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.accountsIsActiveColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this._tabs.SuspendLayout();
            this.Bookings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bookingsGrid)).BeginInit();
            this.bookingsToolbar.SuspendLayout();
            this.Rooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.roomsGrid)).BeginInit();
            this.roomsToolbar.SuspendLayout();
            this.RoomTypes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.roomTypesGrid)).BeginInit();
            this.roomTypesToolbar.SuspendLayout();
            this.Guests.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guestsGrid)).BeginInit();
            this.guestsToolbar.SuspendLayout();
            this.Employees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.employeesGrid)).BeginInit();
            this.employeesToolbar.SuspendLayout();
            this.Services.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.servicesGrid)).BeginInit();
            this.servicesToolbar.SuspendLayout();
            this.BookingServices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bookingServicesGrid)).BeginInit();
            this.bookingServicesToolbar.SuspendLayout();
            this.Payments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.paymentsGrid)).BeginInit();
            this.paymentsToolbar.SuspendLayout();
            this.Accounts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.accountsGrid)).BeginInit();
            this.accountsToolbar.SuspendLayout();
            this.SuspendLayout();
            //
            // _tabs
            //
            this._tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tabs.Location = new System.Drawing.Point(0, 0);
            this._tabs.Multiline = true;
            this._tabs.Name = "_tabs";
            this._tabs.SelectedIndex = 0;
            this._tabs.Size = new System.Drawing.Size(1160, 615);
            this._tabs.TabIndex = 0;
            this._tabs.Controls.Add(this.Bookings);
            this._tabs.Controls.Add(this.Rooms);
            this._tabs.Controls.Add(this.RoomTypes);
            this._tabs.Controls.Add(this.Guests);
            this._tabs.Controls.Add(this.Employees);
            this._tabs.Controls.Add(this.Services);
            this._tabs.Controls.Add(this.BookingServices);
            this._tabs.Controls.Add(this.Payments);
            this._tabs.Controls.Add(this.Accounts);
            //
            // Bookings
            //
            this.Bookings.Location = new System.Drawing.Point(4, 26);
            this.Bookings.Name = "Bookings";
            this.Bookings.Padding = new System.Windows.Forms.Padding(8);
            this.Bookings.Size = new System.Drawing.Size(1152, 585);
            this.Bookings.TabIndex = 0;
            this.Bookings.Text = "Брони";
            this.Bookings.Controls.Add(this.bookingsGrid);
            this.Bookings.Controls.Add(this.bookingsToolbar);
            this.Bookings.Controls.Add(this.bookingsStatus);
            //
            // bookingsGrid
            //
            this.bookingsGrid.AllowUserToAddRows = false;
            this.bookingsGrid.AllowUserToDeleteRows = false;
            this.bookingsGrid.AutoGenerateColumns = false;
            this.bookingsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.bookingsGrid.BackgroundColor = System.Drawing.Color.White;
            this.bookingsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.bookingsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.bookingsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bookingsGrid.Location = new System.Drawing.Point(8, 58);
            this.bookingsGrid.MultiSelect = false;
            this.bookingsGrid.Name = "bookingsGrid";
            this.bookingsGrid.RowHeadersWidth = 36;
            this.bookingsGrid.RowTemplate.Height = 29;
            this.bookingsGrid.Size = new System.Drawing.Size(1136, 519);
            this.bookingsGrid.TabIndex = 0;
            bookingsAlternateStyle.BackColor = System.Drawing.Color.FromArgb(242, 247, 252);
            this.bookingsGrid.AlternatingRowsDefaultCellStyle = bookingsAlternateStyle;
            //
            // bookingsBookingIDColumn
            //
            this.bookingsBookingIDColumn.DataPropertyName = "BookingID";
            this.bookingsBookingIDColumn.HeaderText = "BookingID";
            this.bookingsBookingIDColumn.MinimumWidth = 111;
            this.bookingsBookingIDColumn.Name = "bookingsBookingIDColumn";
            this.bookingsBookingIDColumn.ReadOnly = true;
            bookingsBookingIDColumnStyle.ForeColor = System.Drawing.Color.SlateGray;
            this.bookingsBookingIDColumn.DefaultCellStyle = bookingsBookingIDColumnStyle;
            //
            // bookingsGuestIDColumn
            //
            this.bookingsGuestIDColumn.DataPropertyName = "GuestID";
            this.bookingsGuestIDColumn.HeaderText = "GuestID";
            this.bookingsGuestIDColumn.MinimumWidth = 111;
            this.bookingsGuestIDColumn.Name = "bookingsGuestIDColumn";
            //
            // bookingsRoomIDColumn
            //
            this.bookingsRoomIDColumn.DataPropertyName = "RoomID";
            this.bookingsRoomIDColumn.HeaderText = "RoomID";
            this.bookingsRoomIDColumn.MinimumWidth = 111;
            this.bookingsRoomIDColumn.Name = "bookingsRoomIDColumn";
            //
            // bookingsEmployeeIDColumn
            //
            this.bookingsEmployeeIDColumn.DataPropertyName = "EmployeeID";
            this.bookingsEmployeeIDColumn.HeaderText = "EmployeeID";
            this.bookingsEmployeeIDColumn.MinimumWidth = 111;
            this.bookingsEmployeeIDColumn.Name = "bookingsEmployeeIDColumn";
            //
            // bookingsCheckInDateColumn
            //
            this.bookingsCheckInDateColumn.DataPropertyName = "CheckInDate";
            this.bookingsCheckInDateColumn.HeaderText = "CheckInDate";
            this.bookingsCheckInDateColumn.MinimumWidth = 111;
            this.bookingsCheckInDateColumn.Name = "bookingsCheckInDateColumn";
            bookingsCheckInDateColumnStyle.Format = "dd.MM.yyyy";
            this.bookingsCheckInDateColumn.DefaultCellStyle = bookingsCheckInDateColumnStyle;
            //
            // bookingsCheckOutDateColumn
            //
            this.bookingsCheckOutDateColumn.DataPropertyName = "CheckOutDate";
            this.bookingsCheckOutDateColumn.HeaderText = "CheckOutDate";
            this.bookingsCheckOutDateColumn.MinimumWidth = 111;
            this.bookingsCheckOutDateColumn.Name = "bookingsCheckOutDateColumn";
            bookingsCheckOutDateColumnStyle.Format = "dd.MM.yyyy";
            this.bookingsCheckOutDateColumn.DefaultCellStyle = bookingsCheckOutDateColumnStyle;
            //
            // bookingsGuestCountColumn
            //
            this.bookingsGuestCountColumn.DataPropertyName = "GuestCount";
            this.bookingsGuestCountColumn.HeaderText = "GuestCount";
            this.bookingsGuestCountColumn.MinimumWidth = 111;
            this.bookingsGuestCountColumn.Name = "bookingsGuestCountColumn";
            //
            // bookingsNightRateColumn
            //
            this.bookingsNightRateColumn.DataPropertyName = "NightRate";
            this.bookingsNightRateColumn.HeaderText = "NightRate";
            this.bookingsNightRateColumn.MinimumWidth = 111;
            this.bookingsNightRateColumn.Name = "bookingsNightRateColumn";
            //
            // bookingsStatusColumn
            //
            this.bookingsStatusColumn.DataPropertyName = "Status";
            this.bookingsStatusColumn.HeaderText = "Status";
            this.bookingsStatusColumn.MinimumWidth = 160;
            this.bookingsStatusColumn.Name = "bookingsStatusColumn";
            this.bookingsStatusColumn.Items.AddRange(new object[] {"Забронировано", "Заселён", "Завершено", "Отменено"});
            this.bookingsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.bookingsBookingIDColumn,
                this.bookingsGuestIDColumn,
                this.bookingsRoomIDColumn,
                this.bookingsEmployeeIDColumn,
                this.bookingsCheckInDateColumn,
                this.bookingsCheckOutDateColumn,
                this.bookingsGuestCountColumn,
                this.bookingsNightRateColumn,
                this.bookingsStatusColumn});
            //
            // bookingsToolbar
            //
            this.bookingsToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.bookingsToolbar.Location = new System.Drawing.Point(8, 8);
            this.bookingsToolbar.Name = "bookingsToolbar";
            this.bookingsToolbar.Size = new System.Drawing.Size(1136, 50);
            this.bookingsToolbar.TabIndex = 1;
            this.bookingsToolbar.Controls.Add(this.bookingsSaveButton);
            this.bookingsToolbar.Controls.Add(this.bookingsAddButton);
            this.bookingsToolbar.Controls.Add(this.bookingsDeleteButton);
            this.bookingsToolbar.Controls.Add(this.bookingsRefreshButton);
            //
            // bookingsSaveButton
            //
            this.bookingsSaveButton.AutoSize = true;
            this.bookingsSaveButton.Name = "bookingsSaveButton";
            this.bookingsSaveButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.bookingsSaveButton.Size = new System.Drawing.Size(75, 32);
            this.bookingsSaveButton.TabIndex = 0;
            this.bookingsSaveButton.Text = "Сохранить";
            //
            // bookingsAddButton
            //
            this.bookingsAddButton.AutoSize = true;
            this.bookingsAddButton.Name = "bookingsAddButton";
            this.bookingsAddButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.bookingsAddButton.Size = new System.Drawing.Size(75, 32);
            this.bookingsAddButton.TabIndex = 1;
            this.bookingsAddButton.Text = "Добавить";
            //
            // bookingsDeleteButton
            //
            this.bookingsDeleteButton.AutoSize = true;
            this.bookingsDeleteButton.Name = "bookingsDeleteButton";
            this.bookingsDeleteButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.bookingsDeleteButton.Size = new System.Drawing.Size(75, 32);
            this.bookingsDeleteButton.TabIndex = 2;
            this.bookingsDeleteButton.Text = "Удалить";
            //
            // bookingsRefreshButton
            //
            this.bookingsRefreshButton.AutoSize = true;
            this.bookingsRefreshButton.Name = "bookingsRefreshButton";
            this.bookingsRefreshButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.bookingsRefreshButton.Size = new System.Drawing.Size(75, 32);
            this.bookingsRefreshButton.TabIndex = 3;
            this.bookingsRefreshButton.Text = "Обновить";
            //
            // bookingsStatus
            //
            this.bookingsStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bookingsStatus.ForeColor = System.Drawing.Color.FromArgb(32, 75, 110);
            this.bookingsStatus.Location = new System.Drawing.Point(8, 541);
            this.bookingsStatus.Name = "bookingsStatus";
            this.bookingsStatus.Padding = new System.Windows.Forms.Padding(4, 8, 0, 0);
            this.bookingsStatus.Size = new System.Drawing.Size(1136, 36);
            this.bookingsStatus.TabIndex = 2;
            this.bookingsStatus.Visible = false;
            //
            // Rooms
            //
            this.Rooms.Location = new System.Drawing.Point(4, 26);
            this.Rooms.Name = "Rooms";
            this.Rooms.Padding = new System.Windows.Forms.Padding(8);
            this.Rooms.Size = new System.Drawing.Size(1152, 585);
            this.Rooms.TabIndex = 1;
            this.Rooms.Text = "Номера";
            this.Rooms.Controls.Add(this.roomsGrid);
            this.Rooms.Controls.Add(this.roomsToolbar);
            this.Rooms.Controls.Add(this.roomsStatus);
            //
            // roomsGrid
            //
            this.roomsGrid.AllowUserToAddRows = false;
            this.roomsGrid.AllowUserToDeleteRows = false;
            this.roomsGrid.AutoGenerateColumns = false;
            this.roomsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.roomsGrid.BackgroundColor = System.Drawing.Color.White;
            this.roomsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.roomsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.roomsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roomsGrid.Location = new System.Drawing.Point(8, 58);
            this.roomsGrid.MultiSelect = false;
            this.roomsGrid.Name = "roomsGrid";
            this.roomsGrid.RowHeadersWidth = 36;
            this.roomsGrid.RowTemplate.Height = 29;
            this.roomsGrid.Size = new System.Drawing.Size(1136, 519);
            this.roomsGrid.TabIndex = 0;
            roomsAlternateStyle.BackColor = System.Drawing.Color.FromArgb(242, 247, 252);
            this.roomsGrid.AlternatingRowsDefaultCellStyle = roomsAlternateStyle;
            //
            // roomsRoomIDColumn
            //
            this.roomsRoomIDColumn.DataPropertyName = "RoomID";
            this.roomsRoomIDColumn.HeaderText = "RoomID";
            this.roomsRoomIDColumn.MinimumWidth = 111;
            this.roomsRoomIDColumn.Name = "roomsRoomIDColumn";
            this.roomsRoomIDColumn.ReadOnly = true;
            roomsRoomIDColumnStyle.ForeColor = System.Drawing.Color.SlateGray;
            this.roomsRoomIDColumn.DefaultCellStyle = roomsRoomIDColumnStyle;
            //
            // roomsRoomNumberColumn
            //
            this.roomsRoomNumberColumn.DataPropertyName = "RoomNumber";
            this.roomsRoomNumberColumn.HeaderText = "RoomNumber";
            this.roomsRoomNumberColumn.MinimumWidth = 111;
            this.roomsRoomNumberColumn.Name = "roomsRoomNumberColumn";
            //
            // roomsFloorNumberColumn
            //
            this.roomsFloorNumberColumn.DataPropertyName = "FloorNumber";
            this.roomsFloorNumberColumn.HeaderText = "FloorNumber";
            this.roomsFloorNumberColumn.MinimumWidth = 111;
            this.roomsFloorNumberColumn.Name = "roomsFloorNumberColumn";
            //
            // roomsRoomTypeIDColumn
            //
            this.roomsRoomTypeIDColumn.DataPropertyName = "RoomTypeID";
            this.roomsRoomTypeIDColumn.HeaderText = "RoomTypeID";
            this.roomsRoomTypeIDColumn.MinimumWidth = 111;
            this.roomsRoomTypeIDColumn.Name = "roomsRoomTypeIDColumn";
            //
            // roomsIsInServiceColumn
            //
            this.roomsIsInServiceColumn.DataPropertyName = "IsInService";
            this.roomsIsInServiceColumn.HeaderText = "IsInService";
            this.roomsIsInServiceColumn.MinimumWidth = 111;
            this.roomsIsInServiceColumn.Name = "roomsIsInServiceColumn";
            this.roomsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.roomsRoomIDColumn,
                this.roomsRoomNumberColumn,
                this.roomsFloorNumberColumn,
                this.roomsRoomTypeIDColumn,
                this.roomsIsInServiceColumn});
            //
            // roomsToolbar
            //
            this.roomsToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.roomsToolbar.Location = new System.Drawing.Point(8, 8);
            this.roomsToolbar.Name = "roomsToolbar";
            this.roomsToolbar.Size = new System.Drawing.Size(1136, 50);
            this.roomsToolbar.TabIndex = 1;
            this.roomsToolbar.Controls.Add(this.roomsSaveButton);
            this.roomsToolbar.Controls.Add(this.roomsAddButton);
            this.roomsToolbar.Controls.Add(this.roomsDeleteButton);
            this.roomsToolbar.Controls.Add(this.roomsRefreshButton);
            //
            // roomsSaveButton
            //
            this.roomsSaveButton.AutoSize = true;
            this.roomsSaveButton.Name = "roomsSaveButton";
            this.roomsSaveButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.roomsSaveButton.Size = new System.Drawing.Size(75, 32);
            this.roomsSaveButton.TabIndex = 0;
            this.roomsSaveButton.Text = "Сохранить";
            //
            // roomsAddButton
            //
            this.roomsAddButton.AutoSize = true;
            this.roomsAddButton.Name = "roomsAddButton";
            this.roomsAddButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.roomsAddButton.Size = new System.Drawing.Size(75, 32);
            this.roomsAddButton.TabIndex = 1;
            this.roomsAddButton.Text = "Добавить";
            //
            // roomsDeleteButton
            //
            this.roomsDeleteButton.AutoSize = true;
            this.roomsDeleteButton.Name = "roomsDeleteButton";
            this.roomsDeleteButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.roomsDeleteButton.Size = new System.Drawing.Size(75, 32);
            this.roomsDeleteButton.TabIndex = 2;
            this.roomsDeleteButton.Text = "Удалить";
            //
            // roomsRefreshButton
            //
            this.roomsRefreshButton.AutoSize = true;
            this.roomsRefreshButton.Name = "roomsRefreshButton";
            this.roomsRefreshButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.roomsRefreshButton.Size = new System.Drawing.Size(75, 32);
            this.roomsRefreshButton.TabIndex = 3;
            this.roomsRefreshButton.Text = "Обновить";
            //
            // roomsStatus
            //
            this.roomsStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.roomsStatus.ForeColor = System.Drawing.Color.FromArgb(32, 75, 110);
            this.roomsStatus.Location = new System.Drawing.Point(8, 541);
            this.roomsStatus.Name = "roomsStatus";
            this.roomsStatus.Padding = new System.Windows.Forms.Padding(4, 8, 0, 0);
            this.roomsStatus.Size = new System.Drawing.Size(1136, 36);
            this.roomsStatus.TabIndex = 2;
            this.roomsStatus.Visible = false;
            //
            // RoomTypes
            //
            this.RoomTypes.Location = new System.Drawing.Point(4, 26);
            this.RoomTypes.Name = "RoomTypes";
            this.RoomTypes.Padding = new System.Windows.Forms.Padding(8);
            this.RoomTypes.Size = new System.Drawing.Size(1152, 585);
            this.RoomTypes.TabIndex = 2;
            this.RoomTypes.Text = "Типы номеров";
            this.RoomTypes.Controls.Add(this.roomTypesGrid);
            this.RoomTypes.Controls.Add(this.roomTypesToolbar);
            this.RoomTypes.Controls.Add(this.roomTypesStatus);
            //
            // roomTypesGrid
            //
            this.roomTypesGrid.AllowUserToAddRows = false;
            this.roomTypesGrid.AllowUserToDeleteRows = false;
            this.roomTypesGrid.AutoGenerateColumns = false;
            this.roomTypesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.roomTypesGrid.BackgroundColor = System.Drawing.Color.White;
            this.roomTypesGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.roomTypesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.roomTypesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roomTypesGrid.Location = new System.Drawing.Point(8, 58);
            this.roomTypesGrid.MultiSelect = false;
            this.roomTypesGrid.Name = "roomTypesGrid";
            this.roomTypesGrid.RowHeadersWidth = 36;
            this.roomTypesGrid.RowTemplate.Height = 29;
            this.roomTypesGrid.Size = new System.Drawing.Size(1136, 519);
            this.roomTypesGrid.TabIndex = 0;
            roomTypesAlternateStyle.BackColor = System.Drawing.Color.FromArgb(242, 247, 252);
            this.roomTypesGrid.AlternatingRowsDefaultCellStyle = roomTypesAlternateStyle;
            //
            // roomTypesRoomTypeIDColumn
            //
            this.roomTypesRoomTypeIDColumn.DataPropertyName = "RoomTypeID";
            this.roomTypesRoomTypeIDColumn.HeaderText = "RoomTypeID";
            this.roomTypesRoomTypeIDColumn.MinimumWidth = 111;
            this.roomTypesRoomTypeIDColumn.Name = "roomTypesRoomTypeIDColumn";
            this.roomTypesRoomTypeIDColumn.ReadOnly = true;
            roomTypesRoomTypeIDColumnStyle.ForeColor = System.Drawing.Color.SlateGray;
            this.roomTypesRoomTypeIDColumn.DefaultCellStyle = roomTypesRoomTypeIDColumnStyle;
            //
            // roomTypesTypeNameColumn
            //
            this.roomTypesTypeNameColumn.DataPropertyName = "TypeName";
            this.roomTypesTypeNameColumn.HeaderText = "TypeName";
            this.roomTypesTypeNameColumn.MinimumWidth = 111;
            this.roomTypesTypeNameColumn.Name = "roomTypesTypeNameColumn";
            //
            // roomTypesCapacityColumn
            //
            this.roomTypesCapacityColumn.DataPropertyName = "Capacity";
            this.roomTypesCapacityColumn.HeaderText = "Capacity";
            this.roomTypesCapacityColumn.MinimumWidth = 111;
            this.roomTypesCapacityColumn.Name = "roomTypesCapacityColumn";
            //
            // roomTypesBaseRateColumn
            //
            this.roomTypesBaseRateColumn.DataPropertyName = "BaseRate";
            this.roomTypesBaseRateColumn.HeaderText = "BaseRate";
            this.roomTypesBaseRateColumn.MinimumWidth = 111;
            this.roomTypesBaseRateColumn.Name = "roomTypesBaseRateColumn";
            this.roomTypesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.roomTypesRoomTypeIDColumn,
                this.roomTypesTypeNameColumn,
                this.roomTypesCapacityColumn,
                this.roomTypesBaseRateColumn});
            //
            // roomTypesToolbar
            //
            this.roomTypesToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.roomTypesToolbar.Location = new System.Drawing.Point(8, 8);
            this.roomTypesToolbar.Name = "roomTypesToolbar";
            this.roomTypesToolbar.Size = new System.Drawing.Size(1136, 50);
            this.roomTypesToolbar.TabIndex = 1;
            this.roomTypesToolbar.Controls.Add(this.roomTypesSaveButton);
            this.roomTypesToolbar.Controls.Add(this.roomTypesAddButton);
            this.roomTypesToolbar.Controls.Add(this.roomTypesDeleteButton);
            this.roomTypesToolbar.Controls.Add(this.roomTypesRefreshButton);
            //
            // roomTypesSaveButton
            //
            this.roomTypesSaveButton.AutoSize = true;
            this.roomTypesSaveButton.Name = "roomTypesSaveButton";
            this.roomTypesSaveButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.roomTypesSaveButton.Size = new System.Drawing.Size(75, 32);
            this.roomTypesSaveButton.TabIndex = 0;
            this.roomTypesSaveButton.Text = "Сохранить";
            //
            // roomTypesAddButton
            //
            this.roomTypesAddButton.AutoSize = true;
            this.roomTypesAddButton.Name = "roomTypesAddButton";
            this.roomTypesAddButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.roomTypesAddButton.Size = new System.Drawing.Size(75, 32);
            this.roomTypesAddButton.TabIndex = 1;
            this.roomTypesAddButton.Text = "Добавить";
            //
            // roomTypesDeleteButton
            //
            this.roomTypesDeleteButton.AutoSize = true;
            this.roomTypesDeleteButton.Name = "roomTypesDeleteButton";
            this.roomTypesDeleteButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.roomTypesDeleteButton.Size = new System.Drawing.Size(75, 32);
            this.roomTypesDeleteButton.TabIndex = 2;
            this.roomTypesDeleteButton.Text = "Удалить";
            //
            // roomTypesRefreshButton
            //
            this.roomTypesRefreshButton.AutoSize = true;
            this.roomTypesRefreshButton.Name = "roomTypesRefreshButton";
            this.roomTypesRefreshButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.roomTypesRefreshButton.Size = new System.Drawing.Size(75, 32);
            this.roomTypesRefreshButton.TabIndex = 3;
            this.roomTypesRefreshButton.Text = "Обновить";
            //
            // roomTypesStatus
            //
            this.roomTypesStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.roomTypesStatus.ForeColor = System.Drawing.Color.FromArgb(32, 75, 110);
            this.roomTypesStatus.Location = new System.Drawing.Point(8, 541);
            this.roomTypesStatus.Name = "roomTypesStatus";
            this.roomTypesStatus.Padding = new System.Windows.Forms.Padding(4, 8, 0, 0);
            this.roomTypesStatus.Size = new System.Drawing.Size(1136, 36);
            this.roomTypesStatus.TabIndex = 2;
            this.roomTypesStatus.Visible = false;
            //
            // Guests
            //
            this.Guests.Location = new System.Drawing.Point(4, 26);
            this.Guests.Name = "Guests";
            this.Guests.Padding = new System.Windows.Forms.Padding(8);
            this.Guests.Size = new System.Drawing.Size(1152, 585);
            this.Guests.TabIndex = 3;
            this.Guests.Text = "Гости";
            this.Guests.Controls.Add(this.guestsGrid);
            this.Guests.Controls.Add(this.guestsToolbar);
            this.Guests.Controls.Add(this.guestsStatus);
            //
            // guestsGrid
            //
            this.guestsGrid.AllowUserToAddRows = false;
            this.guestsGrid.AllowUserToDeleteRows = false;
            this.guestsGrid.AutoGenerateColumns = false;
            this.guestsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.guestsGrid.BackgroundColor = System.Drawing.Color.White;
            this.guestsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.guestsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.guestsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guestsGrid.Location = new System.Drawing.Point(8, 58);
            this.guestsGrid.MultiSelect = false;
            this.guestsGrid.Name = "guestsGrid";
            this.guestsGrid.RowHeadersWidth = 36;
            this.guestsGrid.RowTemplate.Height = 29;
            this.guestsGrid.Size = new System.Drawing.Size(1136, 519);
            this.guestsGrid.TabIndex = 0;
            guestsAlternateStyle.BackColor = System.Drawing.Color.FromArgb(242, 247, 252);
            this.guestsGrid.AlternatingRowsDefaultCellStyle = guestsAlternateStyle;
            //
            // guestsGuestIDColumn
            //
            this.guestsGuestIDColumn.DataPropertyName = "GuestID";
            this.guestsGuestIDColumn.HeaderText = "GuestID";
            this.guestsGuestIDColumn.MinimumWidth = 111;
            this.guestsGuestIDColumn.Name = "guestsGuestIDColumn";
            this.guestsGuestIDColumn.ReadOnly = true;
            guestsGuestIDColumnStyle.ForeColor = System.Drawing.Color.SlateGray;
            this.guestsGuestIDColumn.DefaultCellStyle = guestsGuestIDColumnStyle;
            //
            // guestsLastNameColumn
            //
            this.guestsLastNameColumn.DataPropertyName = "LastName";
            this.guestsLastNameColumn.HeaderText = "LastName";
            this.guestsLastNameColumn.MinimumWidth = 111;
            this.guestsLastNameColumn.Name = "guestsLastNameColumn";
            //
            // guestsFirstNameColumn
            //
            this.guestsFirstNameColumn.DataPropertyName = "FirstName";
            this.guestsFirstNameColumn.HeaderText = "FirstName";
            this.guestsFirstNameColumn.MinimumWidth = 111;
            this.guestsFirstNameColumn.Name = "guestsFirstNameColumn";
            //
            // guestsMiddleNameColumn
            //
            this.guestsMiddleNameColumn.DataPropertyName = "MiddleName";
            this.guestsMiddleNameColumn.HeaderText = "MiddleName";
            this.guestsMiddleNameColumn.MinimumWidth = 111;
            this.guestsMiddleNameColumn.Name = "guestsMiddleNameColumn";
            //
            // guestsPhoneColumn
            //
            this.guestsPhoneColumn.DataPropertyName = "Phone";
            this.guestsPhoneColumn.HeaderText = "Phone";
            this.guestsPhoneColumn.MinimumWidth = 111;
            this.guestsPhoneColumn.Name = "guestsPhoneColumn";
            //
            // guestsEmailColumn
            //
            this.guestsEmailColumn.DataPropertyName = "Email";
            this.guestsEmailColumn.HeaderText = "Email";
            this.guestsEmailColumn.MinimumWidth = 111;
            this.guestsEmailColumn.Name = "guestsEmailColumn";
            this.guestsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.guestsGuestIDColumn,
                this.guestsLastNameColumn,
                this.guestsFirstNameColumn,
                this.guestsMiddleNameColumn,
                this.guestsPhoneColumn,
                this.guestsEmailColumn});
            //
            // guestsToolbar
            //
            this.guestsToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.guestsToolbar.Location = new System.Drawing.Point(8, 8);
            this.guestsToolbar.Name = "guestsToolbar";
            this.guestsToolbar.Size = new System.Drawing.Size(1136, 50);
            this.guestsToolbar.TabIndex = 1;
            this.guestsToolbar.Controls.Add(this.guestsSaveButton);
            this.guestsToolbar.Controls.Add(this.guestsAddButton);
            this.guestsToolbar.Controls.Add(this.guestsDeleteButton);
            this.guestsToolbar.Controls.Add(this.guestsRefreshButton);
            //
            // guestsSaveButton
            //
            this.guestsSaveButton.AutoSize = true;
            this.guestsSaveButton.Name = "guestsSaveButton";
            this.guestsSaveButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.guestsSaveButton.Size = new System.Drawing.Size(75, 32);
            this.guestsSaveButton.TabIndex = 0;
            this.guestsSaveButton.Text = "Сохранить";
            //
            // guestsAddButton
            //
            this.guestsAddButton.AutoSize = true;
            this.guestsAddButton.Name = "guestsAddButton";
            this.guestsAddButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.guestsAddButton.Size = new System.Drawing.Size(75, 32);
            this.guestsAddButton.TabIndex = 1;
            this.guestsAddButton.Text = "Добавить";
            //
            // guestsDeleteButton
            //
            this.guestsDeleteButton.AutoSize = true;
            this.guestsDeleteButton.Name = "guestsDeleteButton";
            this.guestsDeleteButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.guestsDeleteButton.Size = new System.Drawing.Size(75, 32);
            this.guestsDeleteButton.TabIndex = 2;
            this.guestsDeleteButton.Text = "Удалить";
            //
            // guestsRefreshButton
            //
            this.guestsRefreshButton.AutoSize = true;
            this.guestsRefreshButton.Name = "guestsRefreshButton";
            this.guestsRefreshButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.guestsRefreshButton.Size = new System.Drawing.Size(75, 32);
            this.guestsRefreshButton.TabIndex = 3;
            this.guestsRefreshButton.Text = "Обновить";
            //
            // guestsStatus
            //
            this.guestsStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.guestsStatus.ForeColor = System.Drawing.Color.FromArgb(32, 75, 110);
            this.guestsStatus.Location = new System.Drawing.Point(8, 541);
            this.guestsStatus.Name = "guestsStatus";
            this.guestsStatus.Padding = new System.Windows.Forms.Padding(4, 8, 0, 0);
            this.guestsStatus.Size = new System.Drawing.Size(1136, 36);
            this.guestsStatus.TabIndex = 2;
            this.guestsStatus.Visible = false;
            //
            // Employees
            //
            this.Employees.Location = new System.Drawing.Point(4, 26);
            this.Employees.Name = "Employees";
            this.Employees.Padding = new System.Windows.Forms.Padding(8);
            this.Employees.Size = new System.Drawing.Size(1152, 585);
            this.Employees.TabIndex = 4;
            this.Employees.Text = "Сотрудники";
            this.Employees.Controls.Add(this.employeesGrid);
            this.Employees.Controls.Add(this.employeesToolbar);
            this.Employees.Controls.Add(this.employeesStatus);
            //
            // employeesGrid
            //
            this.employeesGrid.AllowUserToAddRows = false;
            this.employeesGrid.AllowUserToDeleteRows = false;
            this.employeesGrid.AutoGenerateColumns = false;
            this.employeesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.employeesGrid.BackgroundColor = System.Drawing.Color.White;
            this.employeesGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.employeesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.employeesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.employeesGrid.Location = new System.Drawing.Point(8, 58);
            this.employeesGrid.MultiSelect = false;
            this.employeesGrid.Name = "employeesGrid";
            this.employeesGrid.RowHeadersWidth = 36;
            this.employeesGrid.RowTemplate.Height = 29;
            this.employeesGrid.Size = new System.Drawing.Size(1136, 519);
            this.employeesGrid.TabIndex = 0;
            employeesAlternateStyle.BackColor = System.Drawing.Color.FromArgb(242, 247, 252);
            this.employeesGrid.AlternatingRowsDefaultCellStyle = employeesAlternateStyle;
            //
            // employeesEmployeeIDColumn
            //
            this.employeesEmployeeIDColumn.DataPropertyName = "EmployeeID";
            this.employeesEmployeeIDColumn.HeaderText = "EmployeeID";
            this.employeesEmployeeIDColumn.MinimumWidth = 111;
            this.employeesEmployeeIDColumn.Name = "employeesEmployeeIDColumn";
            this.employeesEmployeeIDColumn.ReadOnly = true;
            employeesEmployeeIDColumnStyle.ForeColor = System.Drawing.Color.SlateGray;
            this.employeesEmployeeIDColumn.DefaultCellStyle = employeesEmployeeIDColumnStyle;
            //
            // employeesFullNameColumn
            //
            this.employeesFullNameColumn.DataPropertyName = "FullName";
            this.employeesFullNameColumn.HeaderText = "FullName";
            this.employeesFullNameColumn.MinimumWidth = 111;
            this.employeesFullNameColumn.Name = "employeesFullNameColumn";
            //
            // employeesJobTitleColumn
            //
            this.employeesJobTitleColumn.DataPropertyName = "JobTitle";
            this.employeesJobTitleColumn.HeaderText = "JobTitle";
            this.employeesJobTitleColumn.MinimumWidth = 111;
            this.employeesJobTitleColumn.Name = "employeesJobTitleColumn";
            //
            // employeesHireDateColumn
            //
            this.employeesHireDateColumn.DataPropertyName = "HireDate";
            this.employeesHireDateColumn.HeaderText = "HireDate";
            this.employeesHireDateColumn.MinimumWidth = 111;
            this.employeesHireDateColumn.Name = "employeesHireDateColumn";
            employeesHireDateColumnStyle.Format = "dd.MM.yyyy";
            this.employeesHireDateColumn.DefaultCellStyle = employeesHireDateColumnStyle;
            this.employeesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.employeesEmployeeIDColumn,
                this.employeesFullNameColumn,
                this.employeesJobTitleColumn,
                this.employeesHireDateColumn});
            //
            // employeesToolbar
            //
            this.employeesToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.employeesToolbar.Location = new System.Drawing.Point(8, 8);
            this.employeesToolbar.Name = "employeesToolbar";
            this.employeesToolbar.Size = new System.Drawing.Size(1136, 50);
            this.employeesToolbar.TabIndex = 1;
            this.employeesToolbar.Controls.Add(this.employeesSaveButton);
            this.employeesToolbar.Controls.Add(this.employeesAddButton);
            this.employeesToolbar.Controls.Add(this.employeesDeleteButton);
            this.employeesToolbar.Controls.Add(this.employeesRefreshButton);
            //
            // employeesSaveButton
            //
            this.employeesSaveButton.AutoSize = true;
            this.employeesSaveButton.Name = "employeesSaveButton";
            this.employeesSaveButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.employeesSaveButton.Size = new System.Drawing.Size(75, 32);
            this.employeesSaveButton.TabIndex = 0;
            this.employeesSaveButton.Text = "Сохранить";
            //
            // employeesAddButton
            //
            this.employeesAddButton.AutoSize = true;
            this.employeesAddButton.Name = "employeesAddButton";
            this.employeesAddButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.employeesAddButton.Size = new System.Drawing.Size(75, 32);
            this.employeesAddButton.TabIndex = 1;
            this.employeesAddButton.Text = "Добавить";
            //
            // employeesDeleteButton
            //
            this.employeesDeleteButton.AutoSize = true;
            this.employeesDeleteButton.Name = "employeesDeleteButton";
            this.employeesDeleteButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.employeesDeleteButton.Size = new System.Drawing.Size(75, 32);
            this.employeesDeleteButton.TabIndex = 2;
            this.employeesDeleteButton.Text = "Удалить";
            //
            // employeesRefreshButton
            //
            this.employeesRefreshButton.AutoSize = true;
            this.employeesRefreshButton.Name = "employeesRefreshButton";
            this.employeesRefreshButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.employeesRefreshButton.Size = new System.Drawing.Size(75, 32);
            this.employeesRefreshButton.TabIndex = 3;
            this.employeesRefreshButton.Text = "Обновить";
            //
            // employeesStatus
            //
            this.employeesStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.employeesStatus.ForeColor = System.Drawing.Color.FromArgb(32, 75, 110);
            this.employeesStatus.Location = new System.Drawing.Point(8, 541);
            this.employeesStatus.Name = "employeesStatus";
            this.employeesStatus.Padding = new System.Windows.Forms.Padding(4, 8, 0, 0);
            this.employeesStatus.Size = new System.Drawing.Size(1136, 36);
            this.employeesStatus.TabIndex = 2;
            this.employeesStatus.Visible = false;
            //
            // Services
            //
            this.Services.Location = new System.Drawing.Point(4, 26);
            this.Services.Name = "Services";
            this.Services.Padding = new System.Windows.Forms.Padding(8);
            this.Services.Size = new System.Drawing.Size(1152, 585);
            this.Services.TabIndex = 5;
            this.Services.Text = "Услуги";
            this.Services.Controls.Add(this.servicesGrid);
            this.Services.Controls.Add(this.servicesToolbar);
            this.Services.Controls.Add(this.servicesStatus);
            //
            // servicesGrid
            //
            this.servicesGrid.AllowUserToAddRows = false;
            this.servicesGrid.AllowUserToDeleteRows = false;
            this.servicesGrid.AutoGenerateColumns = false;
            this.servicesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.servicesGrid.BackgroundColor = System.Drawing.Color.White;
            this.servicesGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.servicesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.servicesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.servicesGrid.Location = new System.Drawing.Point(8, 58);
            this.servicesGrid.MultiSelect = false;
            this.servicesGrid.Name = "servicesGrid";
            this.servicesGrid.RowHeadersWidth = 36;
            this.servicesGrid.RowTemplate.Height = 29;
            this.servicesGrid.Size = new System.Drawing.Size(1136, 519);
            this.servicesGrid.TabIndex = 0;
            servicesAlternateStyle.BackColor = System.Drawing.Color.FromArgb(242, 247, 252);
            this.servicesGrid.AlternatingRowsDefaultCellStyle = servicesAlternateStyle;
            //
            // servicesServiceIDColumn
            //
            this.servicesServiceIDColumn.DataPropertyName = "ServiceID";
            this.servicesServiceIDColumn.HeaderText = "ServiceID";
            this.servicesServiceIDColumn.MinimumWidth = 111;
            this.servicesServiceIDColumn.Name = "servicesServiceIDColumn";
            this.servicesServiceIDColumn.ReadOnly = true;
            servicesServiceIDColumnStyle.ForeColor = System.Drawing.Color.SlateGray;
            this.servicesServiceIDColumn.DefaultCellStyle = servicesServiceIDColumnStyle;
            //
            // servicesServiceNameColumn
            //
            this.servicesServiceNameColumn.DataPropertyName = "ServiceName";
            this.servicesServiceNameColumn.HeaderText = "ServiceName";
            this.servicesServiceNameColumn.MinimumWidth = 111;
            this.servicesServiceNameColumn.Name = "servicesServiceNameColumn";
            //
            // servicesPriceColumn
            //
            this.servicesPriceColumn.DataPropertyName = "Price";
            this.servicesPriceColumn.HeaderText = "Price";
            this.servicesPriceColumn.MinimumWidth = 111;
            this.servicesPriceColumn.Name = "servicesPriceColumn";
            this.servicesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.servicesServiceIDColumn,
                this.servicesServiceNameColumn,
                this.servicesPriceColumn});
            //
            // servicesToolbar
            //
            this.servicesToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.servicesToolbar.Location = new System.Drawing.Point(8, 8);
            this.servicesToolbar.Name = "servicesToolbar";
            this.servicesToolbar.Size = new System.Drawing.Size(1136, 50);
            this.servicesToolbar.TabIndex = 1;
            this.servicesToolbar.Controls.Add(this.servicesSaveButton);
            this.servicesToolbar.Controls.Add(this.servicesAddButton);
            this.servicesToolbar.Controls.Add(this.servicesDeleteButton);
            this.servicesToolbar.Controls.Add(this.servicesRefreshButton);
            //
            // servicesSaveButton
            //
            this.servicesSaveButton.AutoSize = true;
            this.servicesSaveButton.Name = "servicesSaveButton";
            this.servicesSaveButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.servicesSaveButton.Size = new System.Drawing.Size(75, 32);
            this.servicesSaveButton.TabIndex = 0;
            this.servicesSaveButton.Text = "Сохранить";
            //
            // servicesAddButton
            //
            this.servicesAddButton.AutoSize = true;
            this.servicesAddButton.Name = "servicesAddButton";
            this.servicesAddButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.servicesAddButton.Size = new System.Drawing.Size(75, 32);
            this.servicesAddButton.TabIndex = 1;
            this.servicesAddButton.Text = "Добавить";
            //
            // servicesDeleteButton
            //
            this.servicesDeleteButton.AutoSize = true;
            this.servicesDeleteButton.Name = "servicesDeleteButton";
            this.servicesDeleteButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.servicesDeleteButton.Size = new System.Drawing.Size(75, 32);
            this.servicesDeleteButton.TabIndex = 2;
            this.servicesDeleteButton.Text = "Удалить";
            //
            // servicesRefreshButton
            //
            this.servicesRefreshButton.AutoSize = true;
            this.servicesRefreshButton.Name = "servicesRefreshButton";
            this.servicesRefreshButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.servicesRefreshButton.Size = new System.Drawing.Size(75, 32);
            this.servicesRefreshButton.TabIndex = 3;
            this.servicesRefreshButton.Text = "Обновить";
            //
            // servicesStatus
            //
            this.servicesStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.servicesStatus.ForeColor = System.Drawing.Color.FromArgb(32, 75, 110);
            this.servicesStatus.Location = new System.Drawing.Point(8, 541);
            this.servicesStatus.Name = "servicesStatus";
            this.servicesStatus.Padding = new System.Windows.Forms.Padding(4, 8, 0, 0);
            this.servicesStatus.Size = new System.Drawing.Size(1136, 36);
            this.servicesStatus.TabIndex = 2;
            this.servicesStatus.Visible = false;
            //
            // BookingServices
            //
            this.BookingServices.Location = new System.Drawing.Point(4, 26);
            this.BookingServices.Name = "BookingServices";
            this.BookingServices.Padding = new System.Windows.Forms.Padding(8);
            this.BookingServices.Size = new System.Drawing.Size(1152, 585);
            this.BookingServices.TabIndex = 6;
            this.BookingServices.Text = "Услуги по броням";
            this.BookingServices.Controls.Add(this.bookingServicesGrid);
            this.BookingServices.Controls.Add(this.bookingServicesToolbar);
            this.BookingServices.Controls.Add(this.bookingServicesStatus);
            //
            // bookingServicesGrid
            //
            this.bookingServicesGrid.AllowUserToAddRows = false;
            this.bookingServicesGrid.AllowUserToDeleteRows = false;
            this.bookingServicesGrid.AutoGenerateColumns = false;
            this.bookingServicesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.bookingServicesGrid.BackgroundColor = System.Drawing.Color.White;
            this.bookingServicesGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.bookingServicesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.bookingServicesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bookingServicesGrid.Location = new System.Drawing.Point(8, 58);
            this.bookingServicesGrid.MultiSelect = false;
            this.bookingServicesGrid.Name = "bookingServicesGrid";
            this.bookingServicesGrid.RowHeadersWidth = 36;
            this.bookingServicesGrid.RowTemplate.Height = 29;
            this.bookingServicesGrid.Size = new System.Drawing.Size(1136, 519);
            this.bookingServicesGrid.TabIndex = 0;
            bookingServicesAlternateStyle.BackColor = System.Drawing.Color.FromArgb(242, 247, 252);
            this.bookingServicesGrid.AlternatingRowsDefaultCellStyle = bookingServicesAlternateStyle;
            //
            // bookingServicesBookingServiceIDColumn
            //
            this.bookingServicesBookingServiceIDColumn.DataPropertyName = "BookingServiceID";
            this.bookingServicesBookingServiceIDColumn.HeaderText = "BookingServiceID";
            this.bookingServicesBookingServiceIDColumn.MinimumWidth = 111;
            this.bookingServicesBookingServiceIDColumn.Name = "bookingServicesBookingServiceIDColumn";
            this.bookingServicesBookingServiceIDColumn.ReadOnly = true;
            bookingServicesBookingServiceIDColumnStyle.ForeColor = System.Drawing.Color.SlateGray;
            this.bookingServicesBookingServiceIDColumn.DefaultCellStyle = bookingServicesBookingServiceIDColumnStyle;
            //
            // bookingServicesBookingIDColumn
            //
            this.bookingServicesBookingIDColumn.DataPropertyName = "BookingID";
            this.bookingServicesBookingIDColumn.HeaderText = "BookingID";
            this.bookingServicesBookingIDColumn.MinimumWidth = 111;
            this.bookingServicesBookingIDColumn.Name = "bookingServicesBookingIDColumn";
            //
            // bookingServicesServiceIDColumn
            //
            this.bookingServicesServiceIDColumn.DataPropertyName = "ServiceID";
            this.bookingServicesServiceIDColumn.HeaderText = "ServiceID";
            this.bookingServicesServiceIDColumn.MinimumWidth = 111;
            this.bookingServicesServiceIDColumn.Name = "bookingServicesServiceIDColumn";
            //
            // bookingServicesServiceDateColumn
            //
            this.bookingServicesServiceDateColumn.DataPropertyName = "ServiceDate";
            this.bookingServicesServiceDateColumn.HeaderText = "ServiceDate";
            this.bookingServicesServiceDateColumn.MinimumWidth = 111;
            this.bookingServicesServiceDateColumn.Name = "bookingServicesServiceDateColumn";
            bookingServicesServiceDateColumnStyle.Format = "dd.MM.yyyy";
            this.bookingServicesServiceDateColumn.DefaultCellStyle = bookingServicesServiceDateColumnStyle;
            //
            // bookingServicesQuantityColumn
            //
            this.bookingServicesQuantityColumn.DataPropertyName = "Quantity";
            this.bookingServicesQuantityColumn.HeaderText = "Quantity";
            this.bookingServicesQuantityColumn.MinimumWidth = 111;
            this.bookingServicesQuantityColumn.Name = "bookingServicesQuantityColumn";
            //
            // bookingServicesUnitPriceColumn
            //
            this.bookingServicesUnitPriceColumn.DataPropertyName = "UnitPrice";
            this.bookingServicesUnitPriceColumn.HeaderText = "UnitPrice";
            this.bookingServicesUnitPriceColumn.MinimumWidth = 111;
            this.bookingServicesUnitPriceColumn.Name = "bookingServicesUnitPriceColumn";
            this.bookingServicesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.bookingServicesBookingServiceIDColumn,
                this.bookingServicesBookingIDColumn,
                this.bookingServicesServiceIDColumn,
                this.bookingServicesServiceDateColumn,
                this.bookingServicesQuantityColumn,
                this.bookingServicesUnitPriceColumn});
            //
            // bookingServicesToolbar
            //
            this.bookingServicesToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.bookingServicesToolbar.Location = new System.Drawing.Point(8, 8);
            this.bookingServicesToolbar.Name = "bookingServicesToolbar";
            this.bookingServicesToolbar.Size = new System.Drawing.Size(1136, 50);
            this.bookingServicesToolbar.TabIndex = 1;
            this.bookingServicesToolbar.Controls.Add(this.bookingServicesSaveButton);
            this.bookingServicesToolbar.Controls.Add(this.bookingServicesAddButton);
            this.bookingServicesToolbar.Controls.Add(this.bookingServicesDeleteButton);
            this.bookingServicesToolbar.Controls.Add(this.bookingServicesRefreshButton);
            //
            // bookingServicesSaveButton
            //
            this.bookingServicesSaveButton.AutoSize = true;
            this.bookingServicesSaveButton.Name = "bookingServicesSaveButton";
            this.bookingServicesSaveButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.bookingServicesSaveButton.Size = new System.Drawing.Size(75, 32);
            this.bookingServicesSaveButton.TabIndex = 0;
            this.bookingServicesSaveButton.Text = "Сохранить";
            //
            // bookingServicesAddButton
            //
            this.bookingServicesAddButton.AutoSize = true;
            this.bookingServicesAddButton.Name = "bookingServicesAddButton";
            this.bookingServicesAddButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.bookingServicesAddButton.Size = new System.Drawing.Size(75, 32);
            this.bookingServicesAddButton.TabIndex = 1;
            this.bookingServicesAddButton.Text = "Добавить";
            //
            // bookingServicesDeleteButton
            //
            this.bookingServicesDeleteButton.AutoSize = true;
            this.bookingServicesDeleteButton.Name = "bookingServicesDeleteButton";
            this.bookingServicesDeleteButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.bookingServicesDeleteButton.Size = new System.Drawing.Size(75, 32);
            this.bookingServicesDeleteButton.TabIndex = 2;
            this.bookingServicesDeleteButton.Text = "Удалить";
            //
            // bookingServicesRefreshButton
            //
            this.bookingServicesRefreshButton.AutoSize = true;
            this.bookingServicesRefreshButton.Name = "bookingServicesRefreshButton";
            this.bookingServicesRefreshButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.bookingServicesRefreshButton.Size = new System.Drawing.Size(75, 32);
            this.bookingServicesRefreshButton.TabIndex = 3;
            this.bookingServicesRefreshButton.Text = "Обновить";
            //
            // bookingServicesStatus
            //
            this.bookingServicesStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bookingServicesStatus.ForeColor = System.Drawing.Color.FromArgb(32, 75, 110);
            this.bookingServicesStatus.Location = new System.Drawing.Point(8, 541);
            this.bookingServicesStatus.Name = "bookingServicesStatus";
            this.bookingServicesStatus.Padding = new System.Windows.Forms.Padding(4, 8, 0, 0);
            this.bookingServicesStatus.Size = new System.Drawing.Size(1136, 36);
            this.bookingServicesStatus.TabIndex = 2;
            this.bookingServicesStatus.Visible = false;
            //
            // Payments
            //
            this.Payments.Location = new System.Drawing.Point(4, 26);
            this.Payments.Name = "Payments";
            this.Payments.Padding = new System.Windows.Forms.Padding(8);
            this.Payments.Size = new System.Drawing.Size(1152, 585);
            this.Payments.TabIndex = 7;
            this.Payments.Text = "Платежи";
            this.Payments.Controls.Add(this.paymentsGrid);
            this.Payments.Controls.Add(this.paymentsToolbar);
            this.Payments.Controls.Add(this.paymentsStatus);
            //
            // paymentsGrid
            //
            this.paymentsGrid.AllowUserToAddRows = false;
            this.paymentsGrid.AllowUserToDeleteRows = false;
            this.paymentsGrid.AutoGenerateColumns = false;
            this.paymentsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.paymentsGrid.BackgroundColor = System.Drawing.Color.White;
            this.paymentsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.paymentsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.paymentsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.paymentsGrid.Location = new System.Drawing.Point(8, 58);
            this.paymentsGrid.MultiSelect = false;
            this.paymentsGrid.Name = "paymentsGrid";
            this.paymentsGrid.RowHeadersWidth = 36;
            this.paymentsGrid.RowTemplate.Height = 29;
            this.paymentsGrid.Size = new System.Drawing.Size(1136, 519);
            this.paymentsGrid.TabIndex = 0;
            paymentsAlternateStyle.BackColor = System.Drawing.Color.FromArgb(242, 247, 252);
            this.paymentsGrid.AlternatingRowsDefaultCellStyle = paymentsAlternateStyle;
            //
            // paymentsPaymentIDColumn
            //
            this.paymentsPaymentIDColumn.DataPropertyName = "PaymentID";
            this.paymentsPaymentIDColumn.HeaderText = "PaymentID";
            this.paymentsPaymentIDColumn.MinimumWidth = 111;
            this.paymentsPaymentIDColumn.Name = "paymentsPaymentIDColumn";
            this.paymentsPaymentIDColumn.ReadOnly = true;
            paymentsPaymentIDColumnStyle.ForeColor = System.Drawing.Color.SlateGray;
            this.paymentsPaymentIDColumn.DefaultCellStyle = paymentsPaymentIDColumnStyle;
            //
            // paymentsBookingIDColumn
            //
            this.paymentsBookingIDColumn.DataPropertyName = "BookingID";
            this.paymentsBookingIDColumn.HeaderText = "BookingID";
            this.paymentsBookingIDColumn.MinimumWidth = 111;
            this.paymentsBookingIDColumn.Name = "paymentsBookingIDColumn";
            //
            // paymentsPaymentDateColumn
            //
            this.paymentsPaymentDateColumn.DataPropertyName = "PaymentDate";
            this.paymentsPaymentDateColumn.HeaderText = "PaymentDate";
            this.paymentsPaymentDateColumn.MinimumWidth = 111;
            this.paymentsPaymentDateColumn.Name = "paymentsPaymentDateColumn";
            paymentsPaymentDateColumnStyle.Format = "dd.MM.yyyy";
            this.paymentsPaymentDateColumn.DefaultCellStyle = paymentsPaymentDateColumnStyle;
            //
            // paymentsAmountColumn
            //
            this.paymentsAmountColumn.DataPropertyName = "Amount";
            this.paymentsAmountColumn.HeaderText = "Amount";
            this.paymentsAmountColumn.MinimumWidth = 111;
            this.paymentsAmountColumn.Name = "paymentsAmountColumn";
            //
            // paymentsMethodColumn
            //
            this.paymentsMethodColumn.DataPropertyName = "Method";
            this.paymentsMethodColumn.HeaderText = "Method";
            this.paymentsMethodColumn.MinimumWidth = 111;
            this.paymentsMethodColumn.Name = "paymentsMethodColumn";
            this.paymentsMethodColumn.Items.AddRange(new object[] {"Карта", "Наличные", "Перевод"});
            this.paymentsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.paymentsPaymentIDColumn,
                this.paymentsBookingIDColumn,
                this.paymentsPaymentDateColumn,
                this.paymentsAmountColumn,
                this.paymentsMethodColumn});
            //
            // paymentsToolbar
            //
            this.paymentsToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.paymentsToolbar.Location = new System.Drawing.Point(8, 8);
            this.paymentsToolbar.Name = "paymentsToolbar";
            this.paymentsToolbar.Size = new System.Drawing.Size(1136, 50);
            this.paymentsToolbar.TabIndex = 1;
            this.paymentsToolbar.Controls.Add(this.paymentsSaveButton);
            this.paymentsToolbar.Controls.Add(this.paymentsAddButton);
            this.paymentsToolbar.Controls.Add(this.paymentsDeleteButton);
            this.paymentsToolbar.Controls.Add(this.paymentsRefreshButton);
            //
            // paymentsSaveButton
            //
            this.paymentsSaveButton.AutoSize = true;
            this.paymentsSaveButton.Name = "paymentsSaveButton";
            this.paymentsSaveButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.paymentsSaveButton.Size = new System.Drawing.Size(75, 32);
            this.paymentsSaveButton.TabIndex = 0;
            this.paymentsSaveButton.Text = "Сохранить";
            //
            // paymentsAddButton
            //
            this.paymentsAddButton.AutoSize = true;
            this.paymentsAddButton.Name = "paymentsAddButton";
            this.paymentsAddButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.paymentsAddButton.Size = new System.Drawing.Size(75, 32);
            this.paymentsAddButton.TabIndex = 1;
            this.paymentsAddButton.Text = "Добавить";
            //
            // paymentsDeleteButton
            //
            this.paymentsDeleteButton.AutoSize = true;
            this.paymentsDeleteButton.Name = "paymentsDeleteButton";
            this.paymentsDeleteButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.paymentsDeleteButton.Size = new System.Drawing.Size(75, 32);
            this.paymentsDeleteButton.TabIndex = 2;
            this.paymentsDeleteButton.Text = "Удалить";
            //
            // paymentsRefreshButton
            //
            this.paymentsRefreshButton.AutoSize = true;
            this.paymentsRefreshButton.Name = "paymentsRefreshButton";
            this.paymentsRefreshButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.paymentsRefreshButton.Size = new System.Drawing.Size(75, 32);
            this.paymentsRefreshButton.TabIndex = 3;
            this.paymentsRefreshButton.Text = "Обновить";
            //
            // paymentsStatus
            //
            this.paymentsStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.paymentsStatus.ForeColor = System.Drawing.Color.FromArgb(32, 75, 110);
            this.paymentsStatus.Location = new System.Drawing.Point(8, 541);
            this.paymentsStatus.Name = "paymentsStatus";
            this.paymentsStatus.Padding = new System.Windows.Forms.Padding(4, 8, 0, 0);
            this.paymentsStatus.Size = new System.Drawing.Size(1136, 36);
            this.paymentsStatus.TabIndex = 2;
            this.paymentsStatus.Visible = false;
            //
            // Accounts
            //
            this.Accounts.Location = new System.Drawing.Point(4, 26);
            this.Accounts.Name = "Accounts";
            this.Accounts.Padding = new System.Windows.Forms.Padding(8);
            this.Accounts.Size = new System.Drawing.Size(1152, 585);
            this.Accounts.TabIndex = 8;
            this.Accounts.Text = "Учётные записи";
            this.Accounts.Controls.Add(this.accountsGrid);
            this.Accounts.Controls.Add(this.accountsToolbar);
            this.Accounts.Controls.Add(this.accountsStatus);
            //
            // accountsGrid
            //
            this.accountsGrid.AllowUserToAddRows = false;
            this.accountsGrid.AllowUserToDeleteRows = false;
            this.accountsGrid.AutoGenerateColumns = false;
            this.accountsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.accountsGrid.BackgroundColor = System.Drawing.Color.White;
            this.accountsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.accountsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.accountsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.accountsGrid.Location = new System.Drawing.Point(8, 58);
            this.accountsGrid.MultiSelect = false;
            this.accountsGrid.Name = "accountsGrid";
            this.accountsGrid.RowHeadersWidth = 36;
            this.accountsGrid.RowTemplate.Height = 29;
            this.accountsGrid.Size = new System.Drawing.Size(1136, 519);
            this.accountsGrid.TabIndex = 0;
            accountsAlternateStyle.BackColor = System.Drawing.Color.FromArgb(242, 247, 252);
            this.accountsGrid.AlternatingRowsDefaultCellStyle = accountsAlternateStyle;
            //
            // accountsAccountIDColumn
            //
            this.accountsAccountIDColumn.DataPropertyName = "AccountID";
            this.accountsAccountIDColumn.HeaderText = "AccountID";
            this.accountsAccountIDColumn.MinimumWidth = 111;
            this.accountsAccountIDColumn.Name = "accountsAccountIDColumn";
            this.accountsAccountIDColumn.ReadOnly = true;
            accountsAccountIDColumnStyle.ForeColor = System.Drawing.Color.SlateGray;
            this.accountsAccountIDColumn.DefaultCellStyle = accountsAccountIDColumnStyle;
            //
            // accountsEmployeeIDColumn
            //
            this.accountsEmployeeIDColumn.DataPropertyName = "EmployeeID";
            this.accountsEmployeeIDColumn.HeaderText = "EmployeeID";
            this.accountsEmployeeIDColumn.MinimumWidth = 111;
            this.accountsEmployeeIDColumn.Name = "accountsEmployeeIDColumn";
            //
            // accountsLoginColumn
            //
            this.accountsLoginColumn.DataPropertyName = "Login";
            this.accountsLoginColumn.HeaderText = "Login";
            this.accountsLoginColumn.MinimumWidth = 111;
            this.accountsLoginColumn.Name = "accountsLoginColumn";
            //
            // accountsIsActiveColumn
            //
            this.accountsIsActiveColumn.DataPropertyName = "IsActive";
            this.accountsIsActiveColumn.HeaderText = "IsActive";
            this.accountsIsActiveColumn.MinimumWidth = 111;
            this.accountsIsActiveColumn.Name = "accountsIsActiveColumn";
            this.accountsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.accountsAccountIDColumn,
                this.accountsEmployeeIDColumn,
                this.accountsLoginColumn,
                this.accountsIsActiveColumn});
            //
            // accountsToolbar
            //
            this.accountsToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.accountsToolbar.Location = new System.Drawing.Point(8, 8);
            this.accountsToolbar.Name = "accountsToolbar";
            this.accountsToolbar.Size = new System.Drawing.Size(1136, 50);
            this.accountsToolbar.TabIndex = 1;
            this.accountsToolbar.Controls.Add(this.accountsSaveButton);
            this.accountsToolbar.Controls.Add(this.accountsAddButton);
            this.accountsToolbar.Controls.Add(this.accountsDeleteButton);
            this.accountsToolbar.Controls.Add(this.accountsRefreshButton);
            this.accountsToolbar.Controls.Add(this.accountsPasswordButton);
            //
            // accountsSaveButton
            //
            this.accountsSaveButton.AutoSize = true;
            this.accountsSaveButton.Name = "accountsSaveButton";
            this.accountsSaveButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.accountsSaveButton.Size = new System.Drawing.Size(75, 32);
            this.accountsSaveButton.TabIndex = 0;
            this.accountsSaveButton.Text = "Сохранить";
            //
            // accountsAddButton
            //
            this.accountsAddButton.AutoSize = true;
            this.accountsAddButton.Name = "accountsAddButton";
            this.accountsAddButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.accountsAddButton.Size = new System.Drawing.Size(75, 32);
            this.accountsAddButton.TabIndex = 1;
            this.accountsAddButton.Text = "Добавить";
            //
            // accountsDeleteButton
            //
            this.accountsDeleteButton.AutoSize = true;
            this.accountsDeleteButton.Name = "accountsDeleteButton";
            this.accountsDeleteButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.accountsDeleteButton.Size = new System.Drawing.Size(75, 32);
            this.accountsDeleteButton.TabIndex = 2;
            this.accountsDeleteButton.Text = "Удалить";
            //
            // accountsRefreshButton
            //
            this.accountsRefreshButton.AutoSize = true;
            this.accountsRefreshButton.Name = "accountsRefreshButton";
            this.accountsRefreshButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.accountsRefreshButton.Size = new System.Drawing.Size(75, 32);
            this.accountsRefreshButton.TabIndex = 3;
            this.accountsRefreshButton.Text = "Обновить";
            //
            // accountsPasswordButton
            //
            this.accountsPasswordButton.AutoSize = true;
            this.accountsPasswordButton.Name = "accountsPasswordButton";
            this.accountsPasswordButton.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
            this.accountsPasswordButton.Size = new System.Drawing.Size(75, 32);
            this.accountsPasswordButton.TabIndex = 4;
            this.accountsPasswordButton.Text = "Задать пароль";
            //
            // accountsStatus
            //
            this.accountsStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.accountsStatus.ForeColor = System.Drawing.Color.FromArgb(32, 75, 110);
            this.accountsStatus.Location = new System.Drawing.Point(8, 541);
            this.accountsStatus.Name = "accountsStatus";
            this.accountsStatus.Padding = new System.Windows.Forms.Padding(4, 8, 0, 0);
            this.accountsStatus.Size = new System.Drawing.Size(1136, 36);
            this.accountsStatus.TabIndex = 2;
            this.accountsStatus.Visible = false;
            //
            // MainForm
            //
            this.ClientSize = new System.Drawing.Size(1160, 615);
            this.Controls.Add(this._tabs);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(820, 450);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Гостиница / HotelDB";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this._tabs.ResumeLayout(false);
            this.Bookings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bookingsGrid)).EndInit();
            this.bookingsToolbar.ResumeLayout(false);
            this.bookingsToolbar.PerformLayout();
            this.Rooms.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.roomsGrid)).EndInit();
            this.roomsToolbar.ResumeLayout(false);
            this.roomsToolbar.PerformLayout();
            this.RoomTypes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.roomTypesGrid)).EndInit();
            this.roomTypesToolbar.ResumeLayout(false);
            this.roomTypesToolbar.PerformLayout();
            this.Guests.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guestsGrid)).EndInit();
            this.guestsToolbar.ResumeLayout(false);
            this.guestsToolbar.PerformLayout();
            this.Employees.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.employeesGrid)).EndInit();
            this.employeesToolbar.ResumeLayout(false);
            this.employeesToolbar.PerformLayout();
            this.Services.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.servicesGrid)).EndInit();
            this.servicesToolbar.ResumeLayout(false);
            this.servicesToolbar.PerformLayout();
            this.BookingServices.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bookingServicesGrid)).EndInit();
            this.bookingServicesToolbar.ResumeLayout(false);
            this.bookingServicesToolbar.PerformLayout();
            this.Payments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.paymentsGrid)).EndInit();
            this.paymentsToolbar.ResumeLayout(false);
            this.paymentsToolbar.PerformLayout();
            this.Accounts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.accountsGrid)).EndInit();
            this.accountsToolbar.ResumeLayout(false);
            this.accountsToolbar.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl _tabs;
        private System.Windows.Forms.TabPage Bookings;
        private System.Windows.Forms.DataGridView bookingsGrid;
        private System.Windows.Forms.FlowLayoutPanel bookingsToolbar;
        private System.Windows.Forms.Label bookingsStatus;
        private System.Windows.Forms.Button bookingsSaveButton;
        private System.Windows.Forms.Button bookingsAddButton;
        private System.Windows.Forms.Button bookingsDeleteButton;
        private System.Windows.Forms.Button bookingsRefreshButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingsBookingIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingsGuestIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingsRoomIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingsEmployeeIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingsCheckInDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingsCheckOutDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingsGuestCountColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingsNightRateColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn bookingsStatusColumn;
        private System.Windows.Forms.TabPage Rooms;
        private System.Windows.Forms.DataGridView roomsGrid;
        private System.Windows.Forms.FlowLayoutPanel roomsToolbar;
        private System.Windows.Forms.Label roomsStatus;
        private System.Windows.Forms.Button roomsSaveButton;
        private System.Windows.Forms.Button roomsAddButton;
        private System.Windows.Forms.Button roomsDeleteButton;
        private System.Windows.Forms.Button roomsRefreshButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn roomsRoomIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn roomsRoomNumberColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn roomsFloorNumberColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn roomsRoomTypeIDColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn roomsIsInServiceColumn;
        private System.Windows.Forms.TabPage RoomTypes;
        private System.Windows.Forms.DataGridView roomTypesGrid;
        private System.Windows.Forms.FlowLayoutPanel roomTypesToolbar;
        private System.Windows.Forms.Label roomTypesStatus;
        private System.Windows.Forms.Button roomTypesSaveButton;
        private System.Windows.Forms.Button roomTypesAddButton;
        private System.Windows.Forms.Button roomTypesDeleteButton;
        private System.Windows.Forms.Button roomTypesRefreshButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn roomTypesRoomTypeIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn roomTypesTypeNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn roomTypesCapacityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn roomTypesBaseRateColumn;
        private System.Windows.Forms.TabPage Guests;
        private System.Windows.Forms.DataGridView guestsGrid;
        private System.Windows.Forms.FlowLayoutPanel guestsToolbar;
        private System.Windows.Forms.Label guestsStatus;
        private System.Windows.Forms.Button guestsSaveButton;
        private System.Windows.Forms.Button guestsAddButton;
        private System.Windows.Forms.Button guestsDeleteButton;
        private System.Windows.Forms.Button guestsRefreshButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn guestsGuestIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn guestsLastNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn guestsFirstNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn guestsMiddleNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn guestsPhoneColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn guestsEmailColumn;
        private System.Windows.Forms.TabPage Employees;
        private System.Windows.Forms.DataGridView employeesGrid;
        private System.Windows.Forms.FlowLayoutPanel employeesToolbar;
        private System.Windows.Forms.Label employeesStatus;
        private System.Windows.Forms.Button employeesSaveButton;
        private System.Windows.Forms.Button employeesAddButton;
        private System.Windows.Forms.Button employeesDeleteButton;
        private System.Windows.Forms.Button employeesRefreshButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn employeesEmployeeIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn employeesFullNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn employeesJobTitleColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn employeesHireDateColumn;
        private System.Windows.Forms.TabPage Services;
        private System.Windows.Forms.DataGridView servicesGrid;
        private System.Windows.Forms.FlowLayoutPanel servicesToolbar;
        private System.Windows.Forms.Label servicesStatus;
        private System.Windows.Forms.Button servicesSaveButton;
        private System.Windows.Forms.Button servicesAddButton;
        private System.Windows.Forms.Button servicesDeleteButton;
        private System.Windows.Forms.Button servicesRefreshButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn servicesServiceIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn servicesServiceNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn servicesPriceColumn;
        private System.Windows.Forms.TabPage BookingServices;
        private System.Windows.Forms.DataGridView bookingServicesGrid;
        private System.Windows.Forms.FlowLayoutPanel bookingServicesToolbar;
        private System.Windows.Forms.Label bookingServicesStatus;
        private System.Windows.Forms.Button bookingServicesSaveButton;
        private System.Windows.Forms.Button bookingServicesAddButton;
        private System.Windows.Forms.Button bookingServicesDeleteButton;
        private System.Windows.Forms.Button bookingServicesRefreshButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingServicesBookingServiceIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingServicesBookingIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingServicesServiceIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingServicesServiceDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingServicesQuantityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingServicesUnitPriceColumn;
        private System.Windows.Forms.TabPage Payments;
        private System.Windows.Forms.DataGridView paymentsGrid;
        private System.Windows.Forms.FlowLayoutPanel paymentsToolbar;
        private System.Windows.Forms.Label paymentsStatus;
        private System.Windows.Forms.Button paymentsSaveButton;
        private System.Windows.Forms.Button paymentsAddButton;
        private System.Windows.Forms.Button paymentsDeleteButton;
        private System.Windows.Forms.Button paymentsRefreshButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn paymentsPaymentIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn paymentsBookingIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn paymentsPaymentDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn paymentsAmountColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn paymentsMethodColumn;
        private System.Windows.Forms.TabPage Accounts;
        private System.Windows.Forms.DataGridView accountsGrid;
        private System.Windows.Forms.FlowLayoutPanel accountsToolbar;
        private System.Windows.Forms.Label accountsStatus;
        private System.Windows.Forms.Button accountsSaveButton;
        private System.Windows.Forms.Button accountsAddButton;
        private System.Windows.Forms.Button accountsDeleteButton;
        private System.Windows.Forms.Button accountsRefreshButton;
        private System.Windows.Forms.Button accountsPasswordButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn accountsAccountIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn accountsEmployeeIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn accountsLoginColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn accountsIsActiveColumn;
    }
}
