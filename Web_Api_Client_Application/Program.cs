using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Web_Api_Client_Application
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string Apiurl = "http://localhost:5074/api/Employee";
            HttpClient client = new HttpClient();
            try
            {
                Console.WriteLine("Fetching data from the web Api .....");

                List<Employee> employees = await client.GetFromJsonAsync<List<Employee>>(Apiurl);
                if(employees!=null && employees.Count>0)
                {
                    foreach (Employee emp in employees)
                    {
                        Console.WriteLine($"emp id: {emp.Id} name:{emp.Name}  dept:{emp.Dept}  MobileNo: {emp.MobileNo}");
                    }
                }
                else
                {
                    Console.WriteLine("no employees found !");
                }
            }
            catch(HttpRequestException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
