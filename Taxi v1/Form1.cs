using System;
using System.Data;
using System.Windows.Forms;

namespace Taxi_v1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnCalculate.Click += BtnCalculate_Click;
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            this.tariffsTableAdapter.Fill(this.taxi_v1DataSet.Tariffs);
            this.tripsTableAdapter.Fill(this.taxi_v1DataSet.Trips);
            this.driversTableAdapter.Fill(this.taxi_v1DataSet.Drivers);
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtDistance.Text.Replace('.', ','), out double distance) || distance <= 0)
            {
                MessageBox.Show("Введите корректное расстояние!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Берем цены из выбранного тарифа
            DataRowView tariffRow = (DataRowView)cmbTariff.SelectedItem;
            decimal basePrice = Convert.ToDecimal(tariffRow["BasePrice"]);
            decimal pricePerKm = Convert.ToDecimal(tariffRow["PricePerKm"]);

            // Считаем стоимость
            decimal totalPrice = basePrice + (pricePerKm * (decimal)distance);
            lblResult.Text = $"Итого: {totalPrice:F2} руб.";

            // Сохраняем в базу через стандартный TableAdapter
            int tariffId = Convert.ToInt32(tariffRow["Id_Tariff"]);
            int driverId = Convert.ToInt32(((DataRowView)cmbDriver.SelectedItem)["Id_Driver"]);

            this.tripsTableAdapter.Insert(tariffId, driverId, distance, totalPrice, DateTime.Now);
            this.tripsTableAdapter.Fill(this.taxi_v1DataSet.Trips);
        }

        // Кнопка "Удалить" (она у тебя привязана к button1_Click)
        private void button1_Click(object sender, EventArgs e)
        {
            if (tripsBindingSource.Current == null)
            {
                MessageBox.Show("Выберите строку для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tripsBindingSource.RemoveCurrent();
            this.tripsTableAdapter.Update(this.taxi_v1DataSet.Trips);
        }

        private void lblResult_Click(object sender, EventArgs e)
        {
        }

        private void dgvTrips_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void DistanceZZZ_Click(object sender, EventArgs e)
        {

        }
    }
}
