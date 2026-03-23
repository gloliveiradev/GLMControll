using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace GlmInventoryControl.Classes
{
    internal class Customer
    {
        DatabaseConnection connection = new DatabaseConnection();

        public int IdCustomer { get; set; }
        public string CustomerCpf { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public string CustomerPhone { get; set; }


        public void InsertCustomer()
        {
            string sql = $"Insert into Customer (customerCpf, customerName, customerAddress, customerPhone) values ('{CustomerCpf}', '{CustomerName}', '{CustomerAddress}', '{CustomerPhone}')";
            connection.Execute(sql);
        }
        public void UpdateCustomer()
        {
            string sql = $"Update Customer set customerName = '{CustomerName}', customerCpf = '{CustomerCpf}',customerAddress = '{CustomerAddress}', customerPhone = '{CustomerPhone}' where idCustomer = {IdCustomer}";
            connection.Execute(sql);
        }

        public void Delete()
        {
            string sql = $"Delete Customer where idCustomer = {IdCustomer}";
            connection.Execute(sql);
        }
        public DataSet List()
        {
            string sql = "Select * from Customer";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }
        public DataSet ListNotIn()
        {
            string sql = "select c.idCustomer, c.customerName from Customer c where c.idCustomer not in (select c.idCustomer from Customer c inner join [Order] p on c.idCustomer = p.idCustomer)";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }

        public void LoadData()
        {
            string sql = $"Select * from Customer where idCustomer = {IdCustomer}";
            connection.Consult(sql);

            if (connection.dr.Read())
            {
                CustomerCpf = connection.dr["customerCpf"].ToString();
                CustomerAddress = connection.dr["customerAddress"].ToString();
                CustomerPhone = connection.dr["customerPhone"].ToString();

            }
            connection.Disconnect();
        }
    }
}




