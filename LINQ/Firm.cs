using System;
using System.Collections.Generic;
using System.Text;

namespace LINQ
{
    internal class SNF
    {
        public string _surname { get; }
        public string _name { get;}
        public string _fathersName { get;}
        public SNF()
        {
            _surname = "None";
            _name = "None";
            _fathersName = "None";
        }
        public SNF(string surname, string name, string fathersName)
        {
            _surname = surname;
            _name = name;
            _fathersName = fathersName;
        }
    }

    internal class Employee
    {
        public SNF _name;
        public string _post;
        public string _phone;
        public string _email;
        public int _salary;

        public Employee()
        {
            _name = new SNF();
            _post = string.Empty;
            _phone = string.Empty;
            _email = string.Empty;
            _salary = 0;
        }

        public Employee(SNF snf, string post, string phone, string email, int salary)
        {
            _name = snf;
            _post = post;
            _phone =phone;
            _email =email;
            _salary = salary;
        }
        public void Print()
        {
            Console.WriteLine($"{_name._surname} {_name._name} {_name._fathersName} - {_post}\n\tPhone - {_phone}\n\tEmail - {_email}\n\tSalary - {_salary}");
        }
    }
    internal class Firm
    {
        public string _name;
        public DateOnly _foundDate;
        public string _busArea;
        public SNF _ownerName;
        public int _amountWorkers;
        public string _adress;
        public List<Employee> _employees;
        public Firm()
        {
            _name = string.Empty;
            _foundDate = new DateOnly(0000, 0, 0);
            _busArea = string.Empty;
            _ownerName = new SNF();
            _amountWorkers = 0;
            _adress = string.Empty;
            _employees = new List<Employee>();
        }
        public Firm(string name, DateOnly foundDate, string busArea, SNF ownerSNF, int amountWorkers, string adress, List<Employee> employees)
        {
            _name = name;
            _foundDate = foundDate;
            _busArea = busArea;
            _ownerName = ownerSNF;
            _amountWorkers = amountWorkers;
            _adress = adress;
            _employees = employees;
        }
        public void Print()
        {
            Console.Write($"{_name}: \n\tFound date - {_foundDate}\n\tBusiness area - {_busArea}\n\tOwner name - {_ownerName._surname} {_ownerName._name} {_ownerName._fathersName}\n\tAdress - {_adress}\n\tWorkers amount - {_amountWorkers}\nEmployees ( ");
            for(int i = 0; i < _employees.Count; i++)
            {
                Console.Write($"Employee {i}: ");
                _employees[i].Print();
            }
            Console.WriteLine(")");
        }
    }
}
