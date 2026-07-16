using Newtonsoft.Json;

namespace VillaClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7015/api/VillaAPI");

            //Get All Villas
            var response = client.GetAsync("VillaAPI").Result;
            var content = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(content);
            Console.ReadLine();

            //Get Villa based on Id
            var response2 = client.GetAsync("VillaAPI/id?id=2").Result;
            var content2 = response2.Content.ReadAsStringAsync().Result;
            Console.WriteLine(content2);
            Console.ReadLine();

            Villa villa = new Villa()
            {
                Id = 3,
                Name = "Villa 3"
            };

            //Create Villa  
            string data = JsonConvert.SerializeObject(villa);
            StringContent newcontent = new StringContent(data, System.Text.Encoding.UTF8, "application/json");
            HttpResponseMessage newResponse = client.PostAsync("VillaAPI", newcontent).Result;
            Console.WriteLine("New Villa Posted to API");
            //Get the new Villa Created
            var response4 = client.GetAsync("VillaAPI").Result;
            var content4 = response4.Content.ReadAsStringAsync().Result;
            Console.WriteLine(content4);
            Console.ReadLine();


            //Get Villa Object to Edit
            Villa v = new Villa();
            var response5 = client.GetAsync("VillaAPI/id?id=2").Result;
            var content5 = response5.Content.ReadAsStringAsync().Result;
            var villadata = JsonConvert.DeserializeObject<Villa>(content5);
            v = villadata;
            v.Name = "Updated Beach View";

            //Edit the Villa Object and post the request
            string editdata = JsonConvert.SerializeObject(v);
            StringContent editcontent = new StringContent(editdata, System.Text.Encoding.UTF8, "application/json");
            HttpResponseMessage editResponse = client.PutAsync("https://localhost:7015/api/VillaAPI/id=2", editcontent).Result; ;
            Console.WriteLine("Beach view got edited");

            //Get the new Villa Created
            var response6 = client.GetAsync("VillaAPI").Result;
            var content6 = response6.Content.ReadAsStringAsync().Result;
            Console.WriteLine(content6);
            Console.ReadLine();
        }
    }
}
