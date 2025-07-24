using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PART02
{
    enum Gender { M, F }

    enum SecurityLevel { Guest, Developer, Secretary, DBA, SecurityOfficer }

    class HireDate
    {
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public HireDate(int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;
        }

        public override string ToString()
        {
            return $"{Day:D2}/{Month:D2}/{Year}";
        }
    }

    class Employee
    {
        
        private int id;
        private static List<int> usedIDs = new List<int>();
        private string name;
        private Gender gender;
        private double salary;
        private HireDate hireDate;
        private SecurityLevel securityLevel;


        public int ID
        {
            get { return id; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("ID must be positive.");

                if (usedIDs.Contains(value))
                    throw new ArgumentException("This ID is already used.");

                if (id != 0)
                    usedIDs.Remove(id);

                id = value;
                usedIDs.Add(value);
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
                else
                    throw new ArgumentException("Name cannot be empty.");
            }
        }

        public Gender Gender
        {
            get { return gender; }
            set
            {
                if (value == Gender.M || value == Gender.F)
                    gender = value;
                else
                    throw new ArgumentException("Gender must be M or F.");
            }
        }

        public double Salary
        {
            get { return salary; }
            set
            {
                if (value >= 0)
                    salary = value;
                else
                    throw new ArgumentException("Salary cannot be negative.");
            }
        }

        public HireDate HireDate
        {
            get { return hireDate; }
            set
            {
                if (value != null)
                    hireDate = value;
                else
                    throw new ArgumentException("Hire date cannot be null.");
            }
        }

        public SecurityLevel Security
        {
            get { return securityLevel; }
            set { securityLevel = value; }
        }

        
        public Employee(int id, string name, Gender gender, double salary, HireDate hireDate, SecurityLevel security)
        {
            ID = id;
            Name = name;
            Gender = gender;
            Salary = salary;
            HireDate = hireDate;
            Security = security;
        }

        
        public override string ToString()
        {
            return $"ID: {ID}, Name: {Name}, Gender: {Gender}, Salary: {String.Format("{0:C}", Salary)}, " +
                   $"Hire Date: {HireDate}, Security Level: {Security}";
        }
    }
}
