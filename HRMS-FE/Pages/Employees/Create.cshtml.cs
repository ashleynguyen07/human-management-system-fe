using HRMS_FE.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace HRMS_FE.Pages.Employees
{
    public class CreateModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        [BindProperty]
        public CreateEmployeeDto Employee { get; set; } = new();

        [TempData]
        public string SuccessMessage { get; set; } = string.Empty; 
        public string ErrorMessage { get; set; } = string.Empty; 
        public CreateModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var response = await client.PostAsJsonAsync("api/Employee", Employee);

                if (response.IsSuccessStatusCode)
                {
                    var newEmployee = await response.Content.ReadFromJsonAsync<EmployeeDto>();
                    SuccessMessage = $"Successfully created employee: {newEmployee.FirstName} {newEmployee.LastName} (ID: {newEmployee.Id}).";
                    return RedirectToPage("./Index");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    ModelState.AddModelError(string.Empty, "Username or Email already exists.");
                    ErrorMessage = "Username or Email already exists.";
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, $"An error occurred: {response.StatusCode} - {errorContent}");
                    ErrorMessage = $"An error occurred: {response.StatusCode}";
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An exception occurred: {ex.Message}");
                ErrorMessage = "An unexpected error occurred. Please try again.";
            }

            return Page();
        }
    }
}