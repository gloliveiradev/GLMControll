using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlmInventoryControl.Classes
{
    internal class OrderItem
    {
        DatabaseConnection connection = new DatabaseConnection();

        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int IdInventory { get; set; }
        public int OrderItemQuantity { get; set; }
        public Decimal OrderItemPrice { get; set; }
        


        public void InsertOrderItem()
        {
            string sql = $"Insert into OrderItems (idOrder, idInventory, orderItemQuantity, orderItemPrice) values ('{OrderId}', '{IdInventory}', '{OrderItemQuantity}', '{OrderItemPrice.ToString().Replace(',', '.')}')";
            connection.Execute(sql);
        }

        
    }
}



