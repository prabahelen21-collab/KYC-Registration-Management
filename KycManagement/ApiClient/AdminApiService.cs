using System;  
using System.Collections.Generic;
using System.Linq;
using System.Web;
using KycManagement.DTO;  
using Newtonsoft.Json;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace KycManagement.ApiClient
{
    public class AdminApiService
    {
        private readonly HttpClient _http = ApiHttpClient.Client;

        public async Task<bool> LoginAsync(AdminLoginDto dto)
        {
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var res = await _http.PostAsync("/api/admin/login", content);
            return res.StatusCode == HttpStatusCode.OK;
        }
    }
} 