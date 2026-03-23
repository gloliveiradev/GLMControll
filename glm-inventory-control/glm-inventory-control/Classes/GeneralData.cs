using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace GlmInventoryControl.Classes
{
    internal class GeneralData
    {
        DatabaseConnection connection = new DatabaseConnection();

        public string TargetTable { get; set; }
        public string SearchText { get; set; }
        public string BatchNumber { get; set; }
        public int IdInventory { get; set; }
        public int IdProduct { get; set; }
        public string ProductName { get; set; }
        public string DailyOrderDate { get; set; }
        public Decimal DailyOrderTotal { get; set; }


        public DataSet ListBy()
        {
            string sql = $"Select * from {TargetTable}";
            connection.ListInfo(sql);
            connection.Disconnect();
            return connection.ds;
        }
        public DataSet ListProductAndBatchNumber()
        {
            string sql = $"Select * from ProductAndBatchNumber";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }

        public DataSet ListNumLote()
        {
            string sql = $"Select * from ProductAndBatchNumber where idInventory = {IdInventory}";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }

        public DataSet ListBatchNumber()
        {
            string sql = $"select e.idInventory, e.batchNumber from Inventory e inner join Product p on e.idProduct = p.idProduct where e.idProduct = {IdProduct}";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }

        public DataSet ListOrderItemsByProductName(int i)
        {
            string sql = $"select top {i} iprod.orderItemQuantity as 'Quantity', p.productName as 'Name', iprod.orderItemPrice as 'Price' from OrderItems iprod inner join Inventory e on iprod.idInventory = e.idInventory inner join Product p on p.idProduct = e.idProduct order by iprod.idOrderItem desc";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }

        public DataSet ListDailyOrders()
        {
            string sql = $"select p.idOrder, f.employeeName, c.customerName, p.totalPrice from Employee f inner join [Order] p on f.idEmployee = p.idEmployee inner join Customer c on p.idCustomer = c.idCustomer where p.orderDate = '{DailyOrderDate}' and p.totalPrice > 0";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }
        public void CalculateDailyOrdersTotal()
        {
            string sql = $"select SUM(p.totalPrice) as 'total' from [Order] p where p.orderDate = '{DailyOrderDate}' and p.totalPrice > 0";
            connection.Consult(sql);

            if (connection.dr.Read())
            {
                try
                {
                    DailyOrderTotal = Decimal.Parse(connection.dr["total"].ToString());

                }
                catch (Exception)
                {
                    DailyOrderTotal = 0;
                }
            }
            connection.Disconnect();
        }

        public DataSet ListReport()
        {
            string sql = $"select f.employeeName, c.customerName, p.totalPrice, p.orderDate from Employee f inner join [Order] p on f.idEmployee = p.idEmployee inner join Customer c on p.idCustomer = c.idCustomer where p.orderDate = '{DailyOrderDate}' and p.totalPrice > 0";
            connection.ListInfo(sql);
            connection.Disconnect();
            return connection.ds;
        }

    }
}






