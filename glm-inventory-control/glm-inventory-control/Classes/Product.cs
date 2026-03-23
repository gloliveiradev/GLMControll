using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace GlmInventoryControl.Classes
{
    class Product
    {
        DatabaseConnection connection = new DatabaseConnection();

        public int IdProduct { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public Decimal ProductPrice { get; set; }
        public int IdDepartment { get; set; }
        public byte[] ProductPhoto { get; set; }
        public string departmentName { get; set; }

        public void InsertProduct()
        {
            string sql = $"Insert into Product (productName, productDescription, productPrice, idDepartment, productPhoto) values ('{ProductName}', '{ProductDescription}', '{ProductPrice.ToString().Replace(',','.')}', '{IdDepartment}', @BINARIO)";
            connection.ExecuteFoto(sql,ProductPhoto);
        }
        public void Update()
        {
            string sql = $"Update Product set productDescription = '{ProductDescription}',productPrice = '{ProductPrice.ToString().Replace(',','.')}',idDepartment = '{IdDepartment}', productPhoto = @Binario Where idProduct =" + IdProduct.ToString();
            connection.ExecuteFoto(sql, ProductPhoto);
        }
        public DataSet List()
        {
            string sql = "Select * from Product";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }
        public DataSet ListNotIn()
        {
            string sql = "select p.idProduct, p.productName from Product p where p.idProduct in (select p.idProduct from Product p inner join Inventory e on p.idProduct = e.idProduct)";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }

        public void Consult()
        {
            string sql = $"Select * from Product p inner join Department s on p.idDepartment = s.idDepartment where idProduct = {IdProduct}";

            connection.Consult(sql);
            if (connection.dr.Read())
            {
                ProductPrice = Decimal.Parse(connection.dr["productPrice"].ToString());
                ProductDescription = connection.dr["productDescription"].ToString();
                departmentName = connection.dr["departmentName"].ToString();
                ProductPhoto = (byte[])connection.dr["productPhoto"];
            }
            connection.Disconnect();
        }
    }
}


