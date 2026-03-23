using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace GlmInventoryControl.Classes
{
    class Employee
    {
        DatabaseConnection connection = new DatabaseConnection();

        public int IdEmployee { get; set; }
        public string EmployeeCpf { get; set; }
        public string EmployeeName{ get; set; }
        public string EmployeeBirthDate { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeePhone { get; set; }
        public string EmployeeRole { get; set; }


        public void InsertEmployee()
        {
            string sql = $"Insert into Employee (employeeCpf, employeeName, employeeBirthDate, employeeAddress, employeePhone, employeeRole) values ('{EmployeeCpf}', '{EmployeeName}', '{EmployeeBirthDate}', '{EmployeeAddress}', '{EmployeePhone}', '{EmployeeRole}')";
            connection.Execute(sql);
        }
        public void UpdateEmployee()
        {
            string sql = $"Update Employee set employeeCpf = '{EmployeeCpf}',employeeBirthDate = '{EmployeeBirthDate}',employeeAddress = '{EmployeeAddress}',employeePhone = '{EmployeePhone}', employeeRole = '{EmployeeRole}' where idEmployee = {IdEmployee}";
            connection.Execute(sql);
        }
        public void Delete()
        {
            string sql = $"Delete Employee where idEmployee = {IdEmployee}";
            connection.Execute(sql);
        }

        public DataSet List()
        {
            string sql = "Select * from Employee";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }

        public DataSet ListNotIn()
        {
            string sql = "select f.idEmployee, f.employeeName from Employee f where f.idEmployee not in (select f.idEmployee from Employee f inner join [Order] p on f.idEmployee = p.idEmployee)";
            connection.ListInfo(sql);

            connection.Disconnect();
            return connection.ds;
        }
        public void LoadData()
        {
            string sql = $"Select * from Employee where idEmployee = {IdEmployee}";
            connection.Consult(sql);

            if (connection.dr.Read())
            {
                EmployeeCpf = connection.dr["employeeCpf"].ToString();
                EmployeeBirthDate = connection.dr["employeeBirthDate"].ToString();
                EmployeeAddress = connection.dr["employeeAddress"].ToString();
                EmployeeRole = connection.dr["employeeRole"].ToString();
                EmployeePhone = connection.dr["employeePhone"].ToString();
            }
            connection.Disconnect();
        }
    }
}






