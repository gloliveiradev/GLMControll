using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace GlmInventoryControl.Classes
{
    internal class Payment
    {
        DatabaseConnection connection = new DatabaseConnection();

        public int IdPayment { get; set; }
        public int OrderId { get; set; }
        public string PaymentMethod { get; set; }
        public int InstallmentCount { get; set; }
        public string TotalPrice { get; set; }

        public void InsertPayment()
        {
            string sql = $"Insert into Payment ( idOrder, paymentMethod, installmentCount, totalPrice) values ('{OrderId}', '{PaymentMethod}', {InstallmentCount}, {TotalPrice.ToString().Replace(',', '.')})";
            connection.Execute(sql);
        }

        public void ConsultLastIdPayment()
        {
            string sql = $"select top 1 * from Payment order by idPayment desc";

            connection.Consult(sql);
            if (connection.dr.Read())
            {
                IdPayment = int.Parse(connection.dr["idPayment"].ToString());
            }
            connection.Disconnect();
        }

    }
}


