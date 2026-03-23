using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace GlmInventoryControl.Classes
{
    internal class Department
    {
        DatabaseConnection connection = new DatabaseConnection();

        public int IdDepartment { get; set; }
        public string DepartmentName { get; set; }


        public void InsertDepartment()
        {
            string sql = $"Insert into Department (departmentName) values ('{DepartmentName}')";
            connection.Execute(sql);
        }
        public void Consult()
        {
            string sql = $"Select * from Department where idDepartment = {IdDepartment}";

            connection.Consult(sql);
            if (connection.dr.Read())
            {
                DepartmentName = connection.dr["departmentName"].ToString();
            }
            connection.Disconnect();
        }

        public DataSet List()
        {
            string sql = "Select * from Department";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }
    }
}


