using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace airplanes
{
    public class ServerConnection
    {
        HttpClient client;
        public ServerConnection(string url)
        {
            client.BaseAddress = new Uri(url);
        }
        public async Task<bool> Login(string username,string password)
        {
            try
            {
                User newUser = new User(username, password);
                string jsonstring = JsonSerializer.Serialize(newUser);
                StringContent sendThis=new StringContent(jsonstring, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync("/login", sendThis);
                response.EnsureSuccessStatusCode();
                string responsestring =await response.Content.ReadAsStringAsync();
                Token result=JsonSerializer.Deserialize<Token>(responsestring);
                client.DefaultRequestHeaders.Add("Authorization", result.token);
                return true;

            }
            catch (Exception e)
            {
                Console.WriteLine("Sikertelen bejelentkezes",e);
                return false;
            }
        }
        public async Task<bool> CreatePlane(string name, string planeType,int capacity,int range)
        {
            try
            {
                Planes newPlane = new Planes(name, planeType,capacity,range);
                string jsonstring = JsonSerializer.Serialize(newPlane);
                StringContent sendThis = new StringContent(jsonstring, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync("/planes", sendThis);
                response.EnsureSuccessStatusCode();
                string responsestring = await response.Content.ReadAsStringAsync();
                ServerResponse result = JsonSerializer.Deserialize<ServerResponse>(responsestring);
                Console.WriteLine(result.message);
                return true;

            }
            catch (Exception e)
            {
                Console.WriteLine("Sikertelen letrehozas", e);
                return false;
            }
        }
        public async Task<List<Planes>> GetPlanes()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/planes");
                response.EnsureSuccessStatusCode();
                string responsestring = await response.Content.ReadAsStringAsync();
                List<Planes> result = JsonSerializer.Deserialize<List<Planes>>(responsestring);
                return result;
            }
            catch (Exception e)
            {
                return null;
            }
        }
        public async Task<List<Planes>> GetMyPlanes()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/myplanes");
                response.EnsureSuccessStatusCode();
                string responsestring = await response.Content.ReadAsStringAsync();
                List<Planes> result = JsonSerializer.Deserialize<List<Planes>>(responsestring);
                return result;
            }
            catch (Exception e)
            {
                return null;
            }

        }
    }
}
