using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace konzol2
{
    public class ServerConnection
    {
        HttpClient client = new HttpClient();
        string baseUrl = "";
        public ServerConnection(string url)
        {
            //http://
            if (!url.StartsWith("http://")) throw new Exception("Hibás URL, http://-vel kell kezdődnie!");
            baseUrl = url;
        }
    
        public async Task<List<Subject>> GetSubjects()
        {
            List<Subject> result = new List<Subject>();
            //const request = new XMLHttpRequest();
            //request.open("GET", "/subjects");
            string url = baseUrl + "/subjects";
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);    
            }
            
            return result;
        }
    }
}