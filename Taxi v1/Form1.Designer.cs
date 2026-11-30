namespace Taxi_v1
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmbDriver = new System.Windows.Forms.ComboBox();
            this.driversBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.taxi_v1DataSet = new Taxi_v1.Taxi_v1DataSet();
            this.cmbTariff = new System.Windows.Forms.ComboBox();
            this.tariffsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.txtDistance = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.dgvTrips = new System.Windows.Forms.DataGridView();
            this.idTripDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idTariffDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idDriverDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.distanceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tripDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tripsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.btnDelete = new System.Windows.Forms.Button();
            this.driversBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.driversTableAdapter = new Taxi_v1.Taxi_v1DataSetTableAdapters.DriversTableAdapter();
            this.tripsTableAdapter = new Taxi_v1.Taxi_v1DataSetTableAdapters.TripsTableAdapter();
            this.tariffsTableAdapter = new Taxi_v1.Taxi_v1DataSetTableAdapters.TariffsTableAdapter();
            this.DistanceZZZ = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.driversBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.taxi_v1DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tariffsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrips)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tripsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.driversBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbDriver
            // 
            this.cmbDriver.DataSource = this.driversBindingSource1;
            this.cmbDriver.DisplayMember = "Full_Name";
            this.cmbDriver.FormattingEnabled = true;
            this.cmbDriver.Location = new System.Drawing.Point(12, 421);
            this.cmbDriver.Name = "cmbDriver";
            this.cmbDriver.Size = new System.Drawing.Size(243, 21);
            this.cmbDriver.TabIndex = 0;
            // 
            // driversBindingSource1
            // 
            this.driversBindingSource1.DataMember = "Drivers";
            this.driversBindingSource1.DataSource = this.taxi_v1DataSet;
            // 
            // taxi_v1DataSet
            // 
            this.taxi_v1DataSet.DataSetName = "Taxi_v1DataSet";
            this.taxi_v1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // cmbTariff
            // 
            this.cmbTariff.DataSource = this.tariffsBindingSource;
            this.cmbTariff.DisplayMember = "Tariff_Name";
            this.cmbTariff.FormattingEnabled = true;
            this.cmbTariff.Location = new System.Drawing.Point(12, 388);
            this.cmbTariff.Name = "cmbTariff";
            this.cmbTariff.Size = new System.Drawing.Size(243, 21);
            this.cmbTariff.TabIndex = 1;
            // 
            // tariffsBindingSource
            // 
            this.tariffsBindingSource.DataMember = "Tariffs";
            this.tariffsBindingSource.DataSource = this.taxi_v1DataSet;
            // 
            // txtDistance
            // 
            this.txtDistance.Location = new System.Drawing.Point(271, 412);
            this.txtDistance.Name = "txtDistance";
            this.txtDistance.Size = new System.Drawing.Size(156, 20);
            this.txtDistance.TabIndex = 2;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(438, 396);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(153, 37);
            this.btnCalculate.TabIndex = 3;
            this.btnCalculate.Text = "Рассчитать и сохранить";
            this.btnCalculate.UseVisualStyleBackColor = true;
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblResult.Location = new System.Drawing.Point(701, 408);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(85, 13);
            this.lblResult.TabIndex = 4;
            this.lblResult.Text = "Итого: 0 руб.";
            this.lblResult.Click += new System.EventHandler(this.lblResult_Click);
            // 
            // dgvTrips
            // 
            this.dgvTrips.AutoGenerateColumns = false;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTrips.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvTrips.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrips.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idTripDataGridViewTextBoxColumn,
            this.idTariffDataGridViewTextBoxColumn,
            this.idDriverDataGridViewTextBoxColumn,
            this.distanceDataGridViewTextBoxColumn,
            this.totalPriceDataGridViewTextBoxColumn,
            this.tripDateDataGridViewTextBoxColumn});
            this.dgvTrips.DataSource = this.tripsBindingSource;
            this.dgvTrips.Location = new System.Drawing.Point(12, 12);
            this.dgvTrips.Name = "dgvTrips";
            this.dgvTrips.Size = new System.Drawing.Size(776, 369);
            this.dgvTrips.TabIndex = 5;
            this.dgvTrips.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTrips_CellContentClick);
            // 
            // idTripDataGridViewTextBoxColumn
            // 
            this.idTripDataGridViewTextBoxColumn.DataPropertyName = "id_Trip";
            this.idTripDataGridViewTextBoxColumn.HeaderText = "Номер поездки";
            this.idTripDataGridViewTextBoxColumn.Name = "idTripDataGridViewTextBoxColumn";
            // 
            // idTariffDataGridViewTextBoxColumn
            // 
            this.idTariffDataGridViewTextBoxColumn.DataPropertyName = "id_Tariff";
            this.idTariffDataGridViewTextBoxColumn.HeaderText = "Код тарифа";
            this.idTariffDataGridViewTextBoxColumn.Name = "idTariffDataGridViewTextBoxColumn";
            // 
            // idDriverDataGridViewTextBoxColumn
            // 
            this.idDriverDataGridViewTextBoxColumn.DataPropertyName = "id_Driver";
            this.idDriverDataGridViewTextBoxColumn.HeaderText = "Код водителя";
            this.idDriverDataGridViewTextBoxColumn.Name = "idDriverDataGridViewTextBoxColumn";
            // 
            // distanceDataGridViewTextBoxColumn
            // 
            this.distanceDataGridViewTextBoxColumn.DataPropertyName = "Distance";
            this.distanceDataGridViewTextBoxColumn.HeaderText = "Расстояние (км)";
            this.distanceDataGridViewTextBoxColumn.Name = "distanceDataGridViewTextBoxColumn";
            // 
            // totalPriceDataGridViewTextBoxColumn
            // 
            this.totalPriceDataGridViewTextBoxColumn.DataPropertyName = "Total_Price";
            this.totalPriceDataGridViewTextBoxColumn.HeaderText = "Стоимость";
            this.totalPriceDataGridViewTextBoxColumn.Name = "totalPriceDataGridViewTextBoxColumn";
            // 
            // tripDateDataGridViewTextBoxColumn
            // 
            this.tripDateDataGridViewTextBoxColumn.DataPropertyName = "Trip_Date";
            this.tripDateDataGridViewTextBoxColumn.HeaderText = "Дата";
            this.tripDateDataGridViewTextBoxColumn.Name = "tripDateDataGridViewTextBoxColumn";
            // 
            // tripsBindingSource
            // 
            this.tripsBindingSource.DataMember = "Trips";
            this.tripsBindingSource.DataSource = this.taxi_v1DataSet;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(597, 396);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(98, 37);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Удалить поездку";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.button1_Click);
            // 
            // driversBindingSource
            // 
            this.driversBindingSource.DataMember = "Drivers";
            this.driversBindingSource.DataSource = this.taxi_v1DataSet;
            // 
            // driversTableAdapter
            // 
            this.driversTableAdapter.ClearBeforeFill = true;
            // 
            // tripsTableAdapter
            // 
            this.tripsTableAdapter.ClearBeforeFill = true;
            // 
            // tariffsTableAdapter
            // 
            this.tariffsTableAdapter.ClearBeforeFill = true;
            // 
            // DistanceZZZ
            // 
            this.DistanceZZZ.AutoSize = true;
            this.DistanceZZZ.BackColor = System.Drawing.Color.White;
            this.DistanceZZZ.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DistanceZZZ.ForeColor = System.Drawing.Color.Black;
            this.DistanceZZZ.Location = new System.Drawing.Point(270, 396);
            this.DistanceZZZ.Name = "DistanceZZZ";
            this.DistanceZZZ.Size = new System.Drawing.Size(157, 12);
            this.DistanceZZZ.TabIndex = 7;
            this.DistanceZZZ.Text = "Укажите расстояние поездки";
            this.DistanceZZZ.Click += new System.EventHandler(this.DistanceZZZ_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(568, 384);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 13);
            this.label1.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Taxi_v1.Properties.Resources.taxi;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(852, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DistanceZZZ);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dgvTrips);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtDistance);
            this.Controls.Add(this.cmbTariff);
            this.Controls.Add(this.cmbDriver);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.driversBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.taxi_v1DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tariffsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrips)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tripsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.driversBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbDriver;
        private System.Windows.Forms.ComboBox cmbTariff;
        private System.Windows.Forms.TextBox txtDistance;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.DataGridView dgvTrips;
        private System.Windows.Forms.Button btnDelete;
        private Taxi_v1DataSet taxi_v1DataSet;
        private System.Windows.Forms.BindingSource driversBindingSource;
        private Taxi_v1DataSetTableAdapters.DriversTableAdapter driversTableAdapter;
        private System.Windows.Forms.BindingSource tripsBindingSource;
        private Taxi_v1DataSetTableAdapters.TripsTableAdapter tripsTableAdapter;
        private System.Windows.Forms.BindingSource tariffsBindingSource;
        private Taxi_v1DataSetTableAdapters.TariffsTableAdapter tariffsTableAdapter;
        private System.Windows.Forms.BindingSource driversBindingSource1;
        private System.Windows.Forms.Label DistanceZZZ;
        private System.Windows.Forms.DataGridViewTextBoxColumn idTripDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idTariffDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDriverDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn distanceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalPriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tripDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label label1;
    }
}

