using KycManagement.DTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace KycManagement.ApiClient
{
    public class KycApiService
    {
        private readonly HttpClient _http = ApiHttpClient.Client;

        public async Task<int> CreateAsync(KycCreateDto dto)
        {
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var res = await _http.PostAsync("/api/kyc/create", content);
            res.EnsureSuccessStatusCode();

            var body = await res.Content.ReadAsStringAsync();
            int.TryParse(body, out int id);
            return id;
        }

        public async Task<List<KycListDto>> ListAsync()
        {
            var res = await _http.GetAsync("/api/kyc/list");
            res.EnsureSuccessStatusCode();

            var body = await res.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<KycListDto>>(body);
        }

        public async Task<KycListDto> GetByIdAsync(int id)
        {
            var res = await _http.GetAsync($"/api/kyc/get/{id}");
            res.EnsureSuccessStatusCode();

            var body = await res.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<KycListDto>(body);
        }

        public async Task<HttpStatusCode> UpdateWithStatusAsync(int id, KycListDto dto)
        {
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var res = await _http.PutAsync($"/api/kyc/update/{id}", content);
            return res.StatusCode;
        }


        public async Task<bool> ApproveAsync(int id)
        {
            var res = await _http.PutAsync($"/api/kyc/approve/{id}", null);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var res = await _http.DeleteAsync($"/api/kyc/delete/{id}");
            return res.IsSuccessStatusCode;
        }
    }
}