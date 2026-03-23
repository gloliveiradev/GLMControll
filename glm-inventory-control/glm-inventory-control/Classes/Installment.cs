using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlmInventoryControl.Classes
{
    internal class Installment
    {
        DatabaseConnection connection = new DatabaseConnection();

        public int InstallmentId { get; set; }
        public int IdPayment { get; set; }
        public int InstallmentNumber { get; set; }
        public Decimal InstallmentPrice { get; set; }



        public void InsertInstallment(int qtdInstallments, Decimal totalPrice)
        {
            InstallmentPrice = totalPrice / qtdInstallments;
            for (int i = 0; i < qtdInstallments; i++)
            {
                string sql = $"Insert into Installments (idPayment, installmentNumber, installmentPrice) values ({IdPayment}, {i}, {InstallmentPrice.ToString().Replace(',', '.')})";
                connection.Execute(sql);
            } 
        }

    }
}


