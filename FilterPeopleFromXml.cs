using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace PusulaGorev
{
    public static class FilterPeopleFromXml
    {
        public static string filterPeopleFromXml(string xmlData)
        {
            if (string.IsNullOrWhiteSpace(xmlData))
                return JsonSerializer.Serialize(new { Names = new string[0], TotalSalary = 0, AverageSalary = 0, MaxSalary = 0, Count = 0 });

            XDocument doc = XDocument.Parse(xmlData);
            var cutoffDate = new DateTime(2019, 1, 1);

            var filteredPeople = doc.Descendants("Person")
                .Select(p => new
                {
                    Name = (string)p.Element("Name"),
                    Age = int.Parse((string)p.Element("Age")),
                    Department = (string)p.Element("Department"),
                    Salary = int.Parse((string)p.Element("Salary")),
                    HireDate = DateTime.Parse((string)p.Element("HireDate"), CultureInfo.InvariantCulture)
                })
                .Where(p => p.Age > 30 && p.Department == "IT" && p.Salary > 5000 && p.HireDate < cutoffDate)
                .ToList();

            var names = filteredPeople.Select(p => p.Name).OrderBy(n => n).ToArray();
            var totalSalary = filteredPeople.Sum(p => p.Salary);
            var count = filteredPeople.Count;
            var averageSalary = count > 0 ? filteredPeople.Average(p => p.Salary) : 0;
            var maxSalary = count > 0 ? filteredPeople.Max(p => p.Salary) : 0;

            var result = new
            {
                Names = names,
                TotalSalary = totalSalary,
                AverageSalary = averageSalary,
                MaxSalary = maxSalary,
                Count = count
            };

            return JsonSerializer.Serialize(result);
        }
    }
}
