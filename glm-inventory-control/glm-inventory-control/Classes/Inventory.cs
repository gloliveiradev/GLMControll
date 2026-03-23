using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace GlmInventoryControl.Classes
{
    internal class Inventory
    {
        DatabaseConnection connection = new DatabaseConnection();

        public int IdInventory { get; set; }
        public string InventoryExpirationDate { get; set; }
        public string BatchNumber { get; set; }
        public int InventoryQuantity { get; set; }
        public int IdProduct { get; set; }
        public int IdSupplier { get; set; }
        public string productName { get; set; }
        public string supplierName { get; set; }

        public void InsertInventory()
        {
            string sql = $"Insert into Inventory (inventoryExpirationDate, batchNumber, inventoryQuantity, idProduct, idSupplier) values ('{InventoryExpirationDate}', '{BatchNumber}', '{InventoryQuantity}', '{IdProduct}', '{IdSupplier}')";
            connection.Execute(sql);
        }
        public void Delete()
        {
            string sql = $"Delete Inventory where idInventory =  {IdInventory.ToString()}";
            connection.Execute(sql);
        }
        public void LoadData()
        {
            string sql = $"Select * from Inventory e inner join Supplier f on e.idSupplier = f.idSupplier inner join Product p on e.idProduct = p.idProduct where idInventory = {IdInventory}";
            connection.Consult(sql);

            if (connection.dr.Read())
            {
                InventoryExpirationDate = connection.dr["InventoryExpirationDate"].ToString();
                BatchNumber = connection.dr["batchNumber"].ToString();
                InventoryQuantity = Convert.ToInt32(connection.dr["inventoryQuantity"].ToString());
                productName = connection.dr["productName"].ToString();
                supplierName = connection.dr["supplierName"].ToString();
                
            }
            connection.Disconnect();
        }
        public DataSet listNotIn()
        {
            string sql = $"select e.idInventory from Inventory e where e.idInventory not in (select e.idInventory from Inventory e inner join OrderItems iprod on e.idInventory = iprod.idInventory)";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }
        public DataSet List()
        {
            string sql = "Select * from Inventory";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }
        public DataSet ListNumLote()
        {
            string sql = "Select * from Inventory";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }
        public void Update()
        {
            string sql = $"Update Inventory set inventoryExpirationDate = '{InventoryExpirationDate}',batchNumber = '{BatchNumber}',inventoryQuantity = '{InventoryQuantity}',idProduct = '{IdProduct}',idSupplier = '{IdSupplier}' Where idInventory =" + IdInventory.ToString();
            connection.Execute(sql);
        }
    }
}




