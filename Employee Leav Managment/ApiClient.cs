
using System.Net.Http;

namespace EmployeeLeaveManagment.Desktop
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;

        public ApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


    }
}
