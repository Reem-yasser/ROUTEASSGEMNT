namespace PART02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] EmpArr = new Employee[3];

            EmpArr[0] = new Employee(
                id: 1,
                name: "Reem",
                gender: Gender.F,
                salary: 10000,
                hireDate: new HireDate(1, 3, 2023),
                security: SecurityLevel.DBA
            );

            EmpArr[1] = new Employee(
                id: 2,
                name: "SEDA",
                gender: Gender.F,
                salary: 5000,
                hireDate: new HireDate(10, 1, 2024),
                security: SecurityLevel.Guest
            );

            EmpArr[2] = new Employee(
                id: 3,
                name: "AHMED",
                gender: Gender.M,
                salary: 15000,
                hireDate: new HireDate(5, 7, 2022),
                security: SecurityLevel.SecurityOfficer
            );

            Console.WriteLine("Employee Data");
            foreach (var emp in EmpArr)
            {
                Console.WriteLine(emp);
            }
        }
    }
}
