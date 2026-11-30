using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Taxi_v2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string baseConn = this.tripsTableAdapter.Connection.ConnectionString;
            if (!baseConn.Contains("OLE DB Services"))
            {
                string safeConn = baseConn.TrimEnd(';') + ";OLE DB Services=-1;";
                this.tripsTableAdapter.Connection.ConnectionString = safeConn;
                this.tariffsTableAdapter.Connection.ConnectionString = safeConn;
                this.driversTableAdapter.Connection.ConnectionString = safeConn;
                this.extraServicesTableAdapter.Connection.ConnectionString = safeConn;
                this.carsTableAdapter.Connection.ConnectionString = safeConn;
            }

            this.tripsTableAdapter.Fill(this.taxi_v2DataSet.Trips);
            this.tariffsTableAdapter.Fill(this.taxi_v2DataSet.Tariffs);
            this.driversTableAdapter.Fill(this.taxi_v2DataSet.Drivers);
            this.extraServicesTableAdapter.Fill(this.taxi_v2DataSet.ExtraServices);
            this.carsTableAdapter.Fill(this.taxi_v2DataSet.Cars);

            textBox1.Text = "10";
            textBox2.Text = "0";
            label1.Text = "Итого: 0,00 руб.";

            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
            comboBox2.SelectedIndexChanged += ComboBox2_SelectedIndexChanged;

            FilterDriversByTariff();
            UpdateStats();
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterDriversByTariff();
        }

        private void ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowDriverCar();
        }

        private void FilterDriversByTariff()
        {
            if (comboBox1.SelectedItem is DataRowView tariffRow)
            {
                string selectedTariff = tariffRow["Tariff_Name"].ToString().Trim();
                DataRow[] matchingCars = this.taxi_v2DataSet.Cars.Select($"Comfort_Class = '{selectedTariff}'");

                string filterStr = "";
                if (matchingCars.Length > 0)
                {
                    List<string> carIds = new List<string>();
                    foreach (DataRow car in matchingCars)
                    {
                        carIds.Add(car["id_Car"].ToString());
                    }
                    filterStr = $"id_Car IN ({string.Join(",", carIds)})";
                }

                // Фильтруем напрямую источник данных самого comboBox2
                if (comboBox2.DataSource is BindingSource bs)
                {
                    bs.Filter = filterStr;
                }
                else if (comboBox2.DataSource is DataTable dt)
                {
                    dt.DefaultView.RowFilter = filterStr;
                }

                ShowDriverCar();
            }
        }


        private void ShowDriverCar()
        {
            if (comboBox2.SelectedItem is DataRowView driverRow)
            {
                int carId = Convert.ToInt32(driverRow["id_Car"]);
                DataRow[] cars = this.taxi_v2DataSet.Cars.Select($"id_Car = {carId}");
                if (cars.Length > 0)
                {
                    DataRow firstCar = (DataRow)cars.GetValue(0);
                    label2.Text = $"Авто: {firstCar["Car_Model"]} ({firstCar["License_Plate"]})";
                }
            }
            else
            {
                label2.Text = "Авто: —";
            }
        }

        private void UpdateStats()
        {
            int count = this.taxi_v2DataSet.Trips.Rows.Count;
            decimal sum = 0;
            foreach (DataRow row in this.taxi_v2DataSet.Trips.Rows)
            {
                sum += Convert.ToDecimal(row["Total_Price"]);
            }
            label3.Text = $"Заказов: {count} | Выручка: {sum:F2} руб.";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text.Replace('.', ','), out double distance) || distance <= 0)
            {
                MessageBox.Show("Введите корректное расстояние (км)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox2.Text, out int waitMin) || waitMin < 0)
            {
                MessageBox.Show("Введите корректное время ожидания (мин)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Нет доступного водителя для выбранного тарифа!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            button1.Enabled = false;
            try
            {
                DataRowView tariffRow = (DataRowView)comboBox1.SelectedItem;
                DataRowView driverRow = (DataRowView)comboBox2.SelectedItem;
                DataRowView serviceRow = (DataRowView)comboBox3.SelectedItem;

                decimal basePrice = Convert.ToDecimal(tariffRow["BasePrice"]);
                decimal pricePerKm = Convert.ToDecimal(tariffRow["PricePerKm"]);
                decimal servicePrice = Convert.ToDecimal(serviceRow["Service_Price"]);

                decimal totalPrice = basePrice + (pricePerKm * (decimal)distance) + (waitMin * 10m) + servicePrice;
                if (checkBox1.Checked) totalPrice *= 1.2m;

                label1.Text = $"Итого: {totalPrice:F2} руб.";

                int tariffId = Convert.ToInt32(tariffRow["id_Tariff"]);
                int driverId = Convert.ToInt32(driverRow["id_Driver"]);
                int serviceId = Convert.ToInt32(serviceRow["id_Service"]);
                decimal finalPrice = Math.Round(totalPrice, 2);

                DateTime now = DateTime.Now;
                DateTime cleanDate = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);

                using (OleDbConnection conn = new OleDbConnection(this.tripsTableAdapter.Connection.ConnectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Trips (Id_Tariff, id_Driver, Id_Service, Distance, Total_Price, Trip_Date) VALUES (?, ?, ?, ?, ?, ?)";
                    using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                    {
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = tariffId;
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = driverId;
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = serviceId;
                        cmd.Parameters.Add("?", OleDbType.Double).Value = distance;
                        cmd.Parameters.Add("?", OleDbType.Currency).Value = finalPrice;
                        cmd.Parameters.Add("?", OleDbType.Date).Value = cleanDate;
                        cmd.ExecuteNonQuery();
                    }
                }

                DataRow newRow = this.taxi_v2DataSet.Trips.NewRow();
                newRow["Id_Tariff"] = tariffId;
                newRow["id_Driver"] = driverId;
                newRow["Id_Service"] = serviceId;
                newRow["Distance"] = distance;
                newRow["Total_Price"] = finalPrice;
                newRow["Trip_Date"] = cleanDate;
                this.taxi_v2DataSet.Trips.Rows.Add(newRow);
                this.taxi_v2DataSet.Trips.AcceptChanges();

                UpdateStats();
            }
            finally
            {
                button1.Enabled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Выберите строку в таблице для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView drv = (DataRowView)dataGridView1.CurrentRow.DataBoundItem;
            int tripId = Convert.ToInt32(drv["id_Trip"]);

            using (OleDbConnection conn = new OleDbConnection(this.tripsTableAdapter.Connection.ConnectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Trips WHERE id_Trip = ?";
                using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                {
                    cmd.Parameters.Add("?", OleDbType.Integer).Value = tripId;
                    cmd.ExecuteNonQuery();
                }
            }

            drv.Row.Delete();
            this.taxi_v2DataSet.Trips.AcceptChanges();
            UpdateStats();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.tripsTableAdapter.Fill(this.taxi_v2DataSet.Trips);
            this.tariffsTableAdapter.Fill(this.taxi_v2DataSet.Tariffs);
            this.driversTableAdapter.Fill(this.taxi_v2DataSet.Drivers);
            this.extraServicesTableAdapter.Fill(this.taxi_v2DataSet.ExtraServices);
            this.carsTableAdapter.Fill(this.taxi_v2DataSet.Cars);
            FilterDriversByTariff();
            UpdateStats();
            MessageBox.Show("Данные из базы успешно обновлены!", "Обновление", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text.Replace('.', ','), out double distance) || distance <= 0)
            {
                MessageBox.Show("Укажите корректное расстояние на первой вкладке!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int.TryParse(textBox2.Text, out int waitMin);
            DataRowView serviceRow = (DataRowView)comboBox3.SelectedItem;
            decimal servicePrice = Convert.ToDecimal(serviceRow["Service_Price"]);
            DataTable compareTable = this.taxi_v2DataSet.Tariffs.Copy();
            compareTable.Columns.Add("Расчетная стоимость (руб.)", typeof(decimal));
            decimal minPrice = decimal.MaxValue;
            decimal maxPrice = 0;
            foreach (DataRow row in compareTable.Rows)
            {
                decimal baseP = Convert.ToDecimal(row["BasePrice"]);
                decimal perKm = Convert.ToDecimal(row["PricePerKm"]);
                decimal cost = baseP + (perKm * (decimal)distance) + (waitMin * 10m) + servicePrice;
                if (checkBox1.Checked) cost *= 1.2m;
                cost = Math.Round(cost, 2);
                row["Расчетная стоимость (руб.)"] = cost;
                if (cost < minPrice) minPrice = cost;
                if (cost > maxPrice) maxPrice = cost;
            }
            dataGridView2.DataSource = compareTable;
            MessageBox.Show(
            $"Сравнение для дистанции {distance} км (ожидание {waitMin} мин.):\n" +
            $"• Минимальная цена: {minPrice:F2} руб.\n" +
            $"• Максимальная цена: {maxPrice:F2} руб.\n" +
            $"• Разница: {(maxPrice - minPrice):F2} руб.",
            "Результаты сравнения тарифов",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
            );
        }
        private void tabPage1_Click(object sender, EventArgs e)
        {
        }
    }
}