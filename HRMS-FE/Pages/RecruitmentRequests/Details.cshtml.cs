using HRMS_FE.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HRMS_FE.Pages.RecruitmentRequests
{
    public class DetailsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        // Dùng để lưu trữ đối tượng được tải về
        public RecruitmentRequestDto Request { get; set; } = new();

        [TempData]
        public string ErrorMessage { get; set; }

        public DetailsModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Hàm này được gọi khi tải trang, nhận 'id' từ URL
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");

            try
            {
                // Gọi API GET /api/RecruitmentRequest/{id}
                var response = await client.GetAsync($"api/RecruitmentRequest/{id}");

                if (response.IsSuccessStatusCode)
                {
                    Request = await response.Content.ReadFromJsonAsync<RecruitmentRequestDto>() ?? new();
                    return Page();
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    ErrorMessage = "Request not found.";
                    return RedirectToPage("./Index");
                }
                else
                {
                    ErrorMessage = $"Error fetching data: {response.StatusCode}";
                    return RedirectToPage("./Index");
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An exception occurred: {ex.Message}";
                return RedirectToPage("./Index");
            }
        }
    }
}