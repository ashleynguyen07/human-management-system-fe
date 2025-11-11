using HRMS_FE.DTOs; // --- THÊM DÒNG NÀY ---
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;

namespace HRMS_FE.Pages.Employees
{
    public class EditModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<EditModel> _logger;

        [BindProperty]
        public UpdateEmployeeDto Employee { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        [TempData]
        public string SuccessMessage { get; set; }
        [TempData]
        public string ErrorMessage { get; set; }

        public SelectList DepartmentOptions { get; set; } = new SelectList(new List<DepartmentDto>(), "Id", "Name");
        public SelectList ManagerOptions { get; set; } = new SelectList(new List<EmployeeDto>(), "Id", "FullName");

        public EditModel(IHttpClientFactory httpClientFactory, ILogger<EditModel> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Id = id;
            var client = _httpClientFactory.CreateClient("ApiClient"); // Khai báo client ở đây

            try
            {
                var employeeTask = client.GetFromJsonAsync<EmployeeDto>($"api/Employee/{id}");
                var dropdownTask = LoadDropdownDataAsync(client); // --- SỬA LỖI: Truyền 'client' vào ---

                await Task.WhenAll(employeeTask, dropdownTask);

                var employeeDto = await employeeTask;
                if (employeeDto == null)
                {
                    ErrorMessage = "Employee not found.";
                    return RedirectToPage("./Index");
                }

                Employee = MapToUpdateDto(employeeDto);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error loading employee data: {ex.Message}";
                _logger.LogError(ex, "Error loading employee data for ID {Id}", id);
                return RedirectToPage("./Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var client = _httpClientFactory.CreateClient("ApiClient"); // Khai báo client ở đây

            if (!ModelState.IsValid)
            {
                await LoadDropdownDataAsync(client); // --- SỬA LỖI: Truyền 'client' vào ---
                return Page();
            }

            try
            {
                var response = await client.PutAsJsonAsync($"api/Employee/{Id}", Employee);

                if (response.IsSuccessStatusCode)
                {
                    SuccessMessage = "Employee updated successfully.";
                    return RedirectToPage("./Index");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    ModelState.AddModelError(string.Empty, "Email already exists.");
                    ErrorMessage = "Email already exists.";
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
                _logger.LogError(ex, "Error saving employee data for ID {Id}", Id);
            }

            await LoadDropdownDataAsync(client); // --- SỬA LỖI: Truyền 'client' vào ---
            return Page();
        }

        // --- SỬA LỖI: Nhận HttpClient làm tham số ---
        private async Task LoadDropdownDataAsync(HttpClient client)
        {
            try
            {
                var departments = await client.GetFromJsonAsync<List<DepartmentDto>>("api/Department");
                DepartmentOptions = new SelectList(departments, "Id", "Name", Employee?.DepartmentId);

                var employees = await client.GetFromJsonAsync<List<EmployeeDto>>("api/Employee");
                ManagerOptions = new SelectList(employees, "Id", "FullName", Employee?.ManagerId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load dropdown data.");
                ErrorMessage = "Failed to load selection lists. Please try again.";
            }
        }

        private UpdateEmployeeDto MapToUpdateDto(EmployeeDto dto)
        {
            return new UpdateEmployeeDto
            {
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                DateOfBirth = dto.DateOfBirth,
                DepartmentId = dto.DepartmentId,
                HireDate = dto.HireDate,
                TerminationDate = dto.TerminationDate,
                Salary = dto.Salary,
                ManagerId = dto.ManagerId,
                Address = dto.Address,
                EmergencyContactName = dto.EmergencyContactName,
                EmergencyContactPhone = dto.EmergencyContactPhone,
                IsActive = dto.IsActive ?? false
            };
        }
    }
}