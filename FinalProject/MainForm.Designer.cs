namespace FinalProject
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            tabMain = new TabControl();
            tabBooking = new TabPage();
            panel1 = new Panel();
            label9 = new Label();
            btnRented = new Button();
            btnLogout = new Button();
            btnDashBoard = new Button();
            gridAvailable = new DataGridView();
            panel4 = new Panel();
            btnBook = new Button();
            btnCancel = new Button();
            label1 = new Label();
            lblTotalRevenue = new Label();
            label2 = new Label();
            label8 = new Label();
            txtFristName = new TextBox();
            label3 = new Label();
            label7 = new Label();
            chkBreakDown = new CheckBox();
            txtDays = new TextBox();
            label4 = new Label();
            txtSurName = new TextBox();
            chkMileage = new CheckBox();
            label6 = new Label();
            chkLicense = new CheckBox();
            label5 = new Label();
            tabRented = new TabPage();
            gridRented = new DataGridView();
            panel2 = new Panel();
            panel3 = new Panel();
            label10 = new Label();
            btnReturn = new Button();
            button1 = new Button();
            btnReturnDash = new Button();
            tabMain.SuspendLayout();
            tabBooking.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridAvailable).BeginInit();
            panel4.SuspendLayout();
            tabRented.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridRented).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Appearance = TabAppearance.FlatButtons;
            tabMain.Controls.Add(tabBooking);
            tabMain.Controls.Add(tabRented);
            tabMain.Dock = DockStyle.Fill;
            tabMain.HotTrack = true;
            tabMain.ItemSize = new Size(0, 1);
            tabMain.Location = new Point(0, 0);
            tabMain.Multiline = true;
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1748, 753);
            tabMain.SizeMode = TabSizeMode.Fixed;
            tabMain.TabIndex = 0;
            // 
            // tabBooking
            // 
            tabBooking.BackColor = Color.WhiteSmoke;
            tabBooking.Controls.Add(panel1);
            tabBooking.Controls.Add(gridAvailable);
            tabBooking.Controls.Add(panel4);
            tabBooking.Location = new Point(4, 5);
            tabBooking.Name = "tabBooking";
            tabBooking.Padding = new Padding(3);
            tabBooking.Size = new Size(1740, 744);
            tabBooking.TabIndex = 0;
            tabBooking.Text = "Booking DashBoard";
            tabBooking.Click += tabBooking_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(30, 42, 56);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(btnRented);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnDashBoard);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(436, 738);
            panel1.TabIndex = 36;
            panel1.Paint += panel1_Paint;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.Control;
            label9.Location = new Point(52, 89);
            label9.Name = "label9";
            label9.Size = new Size(301, 60);
            label9.TabIndex = 34;
            label9.Text = "WEARECAR'S";
            // 
            // btnRented
            // 
            btnRented.FlatAppearance.BorderSize = 0;
            btnRented.FlatStyle = FlatStyle.Flat;
            btnRented.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRented.ForeColor = SystemColors.Control;
            btnRented.Location = new Point(82, 300);
            btnRented.Name = "btnRented";
            btnRented.Size = new Size(236, 75);
            btnRented.TabIndex = 33;
            btnRented.Text = "RENTED CARS";
            btnRented.UseVisualStyleBackColor = true;
            btnRented.Click += btnRented_Click_1;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(192, 64, 0);
            btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = SystemColors.Control;
            btnLogout.Location = new Point(92, 619);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(214, 55);
            btnLogout.TabIndex = 32;
            btnLogout.Text = "LOGOUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click_1;
            // 
            // btnDashBoard
            // 
            btnDashBoard.BackgroundImageLayout = ImageLayout.None;
            btnDashBoard.FlatAppearance.BorderSize = 0;
            btnDashBoard.FlatStyle = FlatStyle.Flat;
            btnDashBoard.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashBoard.ForeColor = SystemColors.Control;
            btnDashBoard.Location = new Point(82, 227);
            btnDashBoard.Name = "btnDashBoard";
            btnDashBoard.Size = new Size(236, 62);
            btnDashBoard.TabIndex = 32;
            btnDashBoard.Text = "DASHBOARD";
            btnDashBoard.UseVisualStyleBackColor = true;
            btnDashBoard.Click += btnDashBoard_Click_1;
            // 
            // gridAvailable
            // 
            gridAvailable.AllowUserToAddRows = false;
            gridAvailable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridAvailable.BackgroundColor = SystemColors.Window;
            gridAvailable.BorderStyle = BorderStyle.None;
            gridAvailable.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 42, 56);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            gridAvailable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            gridAvailable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.White;
            dataGridViewCellStyle2.SelectionForeColor = Color.DodgerBlue;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            gridAvailable.DefaultCellStyle = dataGridViewCellStyle2;
            gridAvailable.EnableHeadersVisualStyles = false;
            gridAvailable.Location = new Point(459, 71);
            gridAvailable.Name = "gridAvailable";
            gridAvailable.RowHeadersVisible = false;
            gridAvailable.RowHeadersWidth = 62;
            gridAvailable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAvailable.Size = new Size(862, 581);
            gridAvailable.TabIndex = 0;
            gridAvailable.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panel4
            // 
            panel4.BackColor = Color.SeaShell;
            panel4.Controls.Add(btnBook);
            panel4.Controls.Add(btnCancel);
            panel4.Controls.Add(label1);
            panel4.Controls.Add(lblTotalRevenue);
            panel4.Controls.Add(label2);
            panel4.Controls.Add(label8);
            panel4.Controls.Add(txtFristName);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(chkBreakDown);
            panel4.Controls.Add(txtDays);
            panel4.Controls.Add(label4);
            panel4.Controls.Add(txtSurName);
            panel4.Controls.Add(chkMileage);
            panel4.Controls.Add(label6);
            panel4.Controls.Add(chkLicense);
            panel4.Controls.Add(label5);
            panel4.Location = new Point(1356, 71);
            panel4.Name = "panel4";
            panel4.Size = new Size(349, 581);
            panel4.TabIndex = 37;
            // 
            // btnBook
            // 
            btnBook.Location = new Point(29, 524);
            btnBook.Name = "btnBook";
            btnBook.Size = new Size(112, 34);
            btnBook.TabIndex = 31;
            btnBook.Text = "BOOK";
            btnBook.UseVisualStyleBackColor = true;
            btnBook.Click += btnBook_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(205, 524);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 34;
            btnCancel.Text = "CANCEL";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 49);
            label1.Name = "label1";
            label1.Size = new Size(319, 32);
            label1.TabIndex = 16;
            label1.Text = "CUSTOMER INFORMATION";
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Location = new Point(38, 474);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(65, 25);
            lblTotalRevenue.TabIndex = 30;
            lblTotalRevenue.Text = "TOTAL:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 147);
            label2.Name = "label2";
            label2.Size = new Size(106, 25);
            label2.TabIndex = 17;
            label2.Text = "FIRSTNAME";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(70, 422);
            label8.Name = "label8";
            label8.Size = new Size(121, 25);
            label8.TabIndex = 29;
            label8.Text = "BREAKDOWN";
            // 
            // txtFristName
            // 
            txtFristName.Location = new Point(167, 144);
            txtFristName.Name = "txtFristName";
            txtFristName.Size = new Size(107, 31);
            txtFristName.TabIndex = 19;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(38, 207);
            label3.Name = "label3";
            label3.Size = new Size(95, 25);
            label3.TabIndex = 18;
            label3.Text = "SURNAME";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(70, 384);
            label7.Name = "label7";
            label7.Size = new Size(83, 25);
            label7.TabIndex = 28;
            label7.Text = "MILEAGE";
            // 
            // chkBreakDown
            // 
            chkBreakDown.AutoSize = true;
            chkBreakDown.Location = new Point(42, 425);
            chkBreakDown.Name = "chkBreakDown";
            chkBreakDown.Size = new Size(22, 21);
            chkBreakDown.TabIndex = 27;
            chkBreakDown.UseVisualStyleBackColor = true;
            // 
            // txtDays
            // 
            txtDays.Location = new Point(167, 253);
            txtDays.Name = "txtDays";
            txtDays.Size = new Size(107, 31);
            txtDays.TabIndex = 22;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(38, 256);
            label4.Name = "label4";
            label4.Size = new Size(56, 25);
            label4.TabIndex = 21;
            label4.Text = "DAYS";
            // 
            // txtSurName
            // 
            txtSurName.Location = new Point(167, 201);
            txtSurName.Name = "txtSurName";
            txtSurName.Size = new Size(107, 31);
            txtSurName.TabIndex = 20;
            // 
            // chkMileage
            // 
            chkMileage.AutoSize = true;
            chkMileage.Location = new Point(42, 388);
            chkMileage.Name = "chkMileage";
            chkMileage.Size = new Size(22, 21);
            chkMileage.TabIndex = 26;
            chkMileage.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(38, 348);
            label6.Name = "label6";
            label6.Size = new Size(74, 25);
            label6.TabIndex = 25;
            label6.Text = "EXTRAS";
            // 
            // chkLicense
            // 
            chkLicense.AutoSize = true;
            chkLicense.Location = new Point(120, 306);
            chkLicense.Name = "chkLicense";
            chkLicense.Size = new Size(22, 21);
            chkLicense.TabIndex = 24;
            chkLicense.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(38, 302);
            label5.Name = "label5";
            label5.Size = new Size(85, 25);
            label5.TabIndex = 23;
            label5.Text = "LICENSE?";
            // 
            // tabRented
            // 
            tabRented.Controls.Add(gridRented);
            tabRented.Controls.Add(panel2);
            tabRented.Location = new Point(4, 5);
            tabRented.Name = "tabRented";
            tabRented.Padding = new Padding(3);
            tabRented.Size = new Size(1740, 744);
            tabRented.TabIndex = 1;
            tabRented.Text = "Rented";
            tabRented.UseVisualStyleBackColor = true;
            tabRented.Click += tabRented_Click;
            // 
            // gridRented
            // 
            gridRented.AllowUserToAddRows = false;
            gridRented.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridRented.BackgroundColor = SystemColors.Control;
            gridRented.BorderStyle = BorderStyle.None;
            gridRented.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(30, 42, 56);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            gridRented.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            gridRented.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.White;
            dataGridViewCellStyle4.SelectionForeColor = Color.DodgerBlue;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            gridRented.DefaultCellStyle = dataGridViewCellStyle4;
            gridRented.EnableHeadersVisualStyles = false;
            gridRented.Location = new Point(459, 71);
            gridRented.Name = "gridRented";
            gridRented.RowHeadersVisible = false;
            gridRented.RowHeadersWidth = 62;
            gridRented.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridRented.Size = new Size(1252, 580);
            gridRented.TabIndex = 1;
            gridRented.CellContentClick += gridRented_CellContentClick;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(30, 42, 56);
            panel2.Controls.Add(panel3);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(436, 738);
            panel2.TabIndex = 36;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(30, 42, 56);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(btnReturn);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(btnReturnDash);
            panel3.Dock = DockStyle.Left;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(436, 738);
            panel3.TabIndex = 36;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.Control;
            label10.Location = new Point(52, 89);
            label10.Name = "label10";
            label10.Size = new Size(301, 60);
            label10.TabIndex = 34;
            label10.Text = "WEARECAR'S";
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.FromArgb(192, 64, 0);
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReturn.ForeColor = SystemColors.Control;
            btnReturn.Location = new Point(92, 619);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(214, 55);
            btnReturn.TabIndex = 2;
            btnReturn.Text = "Return";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click_1;
            // 
            // button1
            // 
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.Control;
            button1.Location = new Point(82, 300);
            button1.Name = "button1";
            button1.Size = new Size(236, 75);
            button1.TabIndex = 33;
            button1.Text = "RENTED CARS";
            button1.UseVisualStyleBackColor = true;
            // 
            // btnReturnDash
            // 
            btnReturnDash.BackgroundImageLayout = ImageLayout.None;
            btnReturnDash.FlatAppearance.BorderSize = 0;
            btnReturnDash.FlatStyle = FlatStyle.Flat;
            btnReturnDash.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReturnDash.ForeColor = SystemColors.Control;
            btnReturnDash.Location = new Point(82, 227);
            btnReturnDash.Name = "btnReturnDash";
            btnReturnDash.Size = new Size(236, 62);
            btnReturnDash.TabIndex = 32;
            btnReturnDash.Text = "DASHBOARD";
            btnReturnDash.UseVisualStyleBackColor = true;
            btnReturnDash.Click += btnReturnDashboard_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1748, 753);
            Controls.Add(tabMain);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            Load += MainForm_Load;
            tabMain.ResumeLayout(false);
            tabBooking.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridAvailable).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            tabRented.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridRented).EndInit();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabRented;
        private Panel panel;
        private Panel pnlHeader;
        private TextBox txtSearch;
        private Button btnReturn;
        private Panel panel2;
        private Panel panel3;
        private Label label10;
        private Button button1;
        private Button btnReturnDash;
        private DataGridView gridRented;
        private TabPage tabBooking;
        private Panel panel1;
        private Label label9;
        private Button btnRented;
        private Button btnLogout;
        private Button btnDashBoard;
        private DataGridView gridAvailable;
        private Panel panel4;
        private Button btnBook;
        private Button btnCancel;
        private Label label1;
        private Label lblTotalRevenue;
        private Label label2;
        private Label label8;
        private TextBox txtFristName;
        private Label label3;
        private Label label7;
        private CheckBox chkBreakDown;
        private TextBox txtDays;
        private Label label4;
        private TextBox txtSurName;
        private CheckBox chkMileage;
        private Label label6;
        private CheckBox chkLicense;
        private Label label5;
    }
}