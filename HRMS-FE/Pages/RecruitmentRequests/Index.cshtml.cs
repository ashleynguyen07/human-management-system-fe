using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;

namespace HRMS_FE.Pages.RecruitmentRequests
{
    public class IndexModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public string ApiBaseUrl { get; set; }

        public IndexModel(IConfiguration configuration)
        {
            _configuration = configuration;
            ApiBaseUrl = _configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7001";
        }

        public void OnGet()
        {
        }
    }
}
