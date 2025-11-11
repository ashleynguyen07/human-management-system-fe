using HRMS_FE.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HRMS_FE.Pages.RecruitmentRequests
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        // Danh sách để hiển thị lên bảng (table)
        public List<RecruitmentRequestDto> Requests { get; set; } = new();

        [TempData]
        public string SuccessMessage { get; set; }
        [TempData]
        public string ErrorMessage { get; set; }

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Hàm này được gọi khi tải trang
        public async Task<IActionResult> OnGetAsync()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");

            try
            {
                // Gọi API GET /api/RecruitmentRequest
                var response = await client.GetAsync("api/RecruitmentRequest");

                if (response.IsSuccessStatusCode)
                {
                    // Đọc dữ liệu JSON và gán vào danh sách
                    Requests = await response.Content.ReadFromJsonAsync<List<RecruitmentRequestDto>>() ?? new List<RecruitmentRequestDto>();
                }
                else
                {
                    ErrorMessage = $"Error fetching data: {response.StatusCode}";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An exception occurred: {ex.Message}";
            }

            return Page();
        }
    }
}