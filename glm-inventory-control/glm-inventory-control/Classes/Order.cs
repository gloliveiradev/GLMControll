using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;

namespace GlmInventoryControl.Classes
{
    internal class Order
    {
        DatabaseConnection connection = new DatabaseConnection();

        public int OrderId { get; set; }
        public string OrderDate { get; set; }
        public Decimal TotalPrice { get; set; }
        public int IdEmployee { get; set; }
        public int IdCustomer { get; set; }

        public string customerName { get; set; }
        public string employeeName { get; set; }


        public void InsertOrder()
        {
            string sql = $"Insert into [Order] (orderDate, totalPrice, idEmployee, idCustomer) values ('{OrderDate}', '{TotalPrice.ToString().Replace(',', '.')}', '{IdEmployee}', '{IdCustomer}')";
            connection.Execute(sql);
        }
        public DataSet ListOrders()
        {
            string sql = $"select p.idOrder, f.employeeName, c.customerName, p.totalPrice from Employee f inner join [Order] p on f.idEmployee = p.idEmployee inner join Customer c on p.idCustomer = c.idCustomer";
            connection.ListInfo(sql);
            connection.Disconnect();
            return connection.ds;
        }
        public void DeleteOrder()
        {
            string sql = $"Delete [Order] where idOrder = {OrderId.ToString()}";
            connection.Execute(sql);
        }
        public object getLastOrderId()
        {
            string sql = "select top 1 * from [Order] order by idOrder desc";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds.Tables[0].Rows[0].ItemArray[0];
        }

        public void LoadOrderPrice()
        {
            string sql = $"Select * from [Order] where idOrder = {OrderId}";

            connection.Consult(sql);
            if (connection.dr.Read())
            {
                TotalPrice = Decimal.Parse(connection.dr["totalPrice"].ToString());
            }
            connection.Disconnect();
        }

        public void DeleteLastOrder()
        {
            string sql = $"Delete [Order] where idOrder = {OrderId}";
            connection.Execute(sql);
        }

        public void LoadData()
        {
            string sql = $"Select * from [Order] p inner join Customer c on p.idCustomer = c.idCustomer inner join Employee f on p.idEmployee = f.idEmployee where idOrder = {OrderId}";
            connection.Consult(sql);

            if (connection.dr.Read())
            {
                customerName = connection.dr["customerName"].ToString();
                employeeName = connection.dr["employeeName"].ToString();
                OrderDate = connection.dr["orderDate"].ToString();
                TotalPrice = Decimal.Parse(connection.dr["totalPrice"].ToString());
            }
            connection.Disconnect();
        }
    }
}




