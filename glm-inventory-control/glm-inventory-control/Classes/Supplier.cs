using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace GlmInventoryControl.Classes
{
    internal class Supplier
    {
        DatabaseConnection connection = new DatabaseConnection();

        public int IdSupplier { get; set; }
        public string SupplierCnpj { get; set; }
        public string SupplierName { get; set; }
        public string SupplierPhone { get; set; }


        public void InsertSupplier()
        {
            string sql = $"Insert into Supplier (supplierCnpj, supplierName, supplierPhone) values ('{SupplierCnpj}', '{SupplierName}', '{SupplierPhone}')";
            connection.Execute(sql);
        }
        public void AlterSupplier()
        {
            string sql = $"Update Supplier set supplierCnpj = '{SupplierCnpj}',supplierPhone = '{SupplierPhone}' Where idSupplier = {IdSupplier} ";
            connection.Execute(sql);
        }
        public void Delete()
        {
            string sql = $"Delete Supplier where idSupplier = {IdSupplier.ToString()}";
            connection.Execute(sql);
        }
        public DataSet List()
        {
            string sql = "Select * from Supplier";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }
        public DataSet ListNotIn()
        {
            string sql = "select f.idSupplier, f.supplierName from Supplier f where f.supplierName not in (select f.supplierName from Supplier f inner join Inventory e on f.idSupplier = e.idSupplier)";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }
        public void LoadData()
        {
            string sql = $"Select * from Supplier where idSupplier = {IdSupplier}";
            connection.Consult(sql);
            if (connection.dr.Read())
            {
                SupplierCnpj = connection.dr["supplierCnpj"].ToString();
                SupplierPhone = connection.dr["supplierPhone"].ToString();
            }
            connection.Disconnect();
        }
    }
}



