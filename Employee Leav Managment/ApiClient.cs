using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;

        public ApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public LoginResponseDto? CurrentLogin { get; set; }


        private async Task<List<T>> GetListAsync<T>(string url)
        {
            return await _httpClient.GetFromJsonAsync<List<T>>(url) ?? new List<T>();
        }

        private async Task<T?> GetAsync<T>(string url) where T : class
        {
            return await _httpClient.GetFromJsonAsync<T>(url);
        }

        private async Task<bool> PostAsync<T>(string url, T body)
        {
            var response = await _httpClient.PostAsJsonAsync(url, body);
            return response.IsSuccessStatusCode;
        }

        private async Task<bool> PutAsync<T>(string url, T body)
        {
            var response = await _httpClient.PutAsJsonAsync(url, body);
            return response.IsSuccessStatusCode;
        }

        private async Task<bool> DeleteAsync(string url)
        {
            var response = await _httpClient.DeleteAsync(url);
            return response.IsSuccessStatusCode;
        }

        // ================= AUTH =================

        public async Task<LoginResponseDto?> LoginAsync(LoginDto loginDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auths/login", loginDto);
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<LoginResponseDto>()
                : null;
        }

        // ================= DEPARTMENTS =================

        public Task<List<DepartmentDto>> GetAllDepartmentsAsync() =>
            GetListAsync<DepartmentDto>("api/departments");

        public Task<bool> CreateDepartmentAsync(CreateDepartmentDto departmentDto) =>
            PostAsync("api/departments", departmentDto);

        // ================= EMPLOYEES =================

        public Task<List<EmployeeDto>> GetAllEmployeesAsync() =>
            GetListAsync<EmployeeDto>("api/employees");

        public Task<bool> CreateEmployeeAsync(CreateEmployeeDto employeeDto) =>
            PostAsync("api/employees", employeeDto);

        public Task<bool> UpdateEmployeeAsync(int id, UpdateEmployeeDto employeeDto) =>
            PutAsync($"api/employees/{id}", employeeDto);

        public Task<bool> DeleteEmployeeAsync(int id) =>
            DeleteAsync($"api/employees/{id}");

        // ================= ROLES =================

        public Task<List<RoleDto>> GetAllRolesAsync() =>
            GetListAsync<RoleDto>("api/roles");

        public Task<bool> CreateRoleAsync(CreateRoleDto roleDto) =>
            PostAsync("api/roles", roleDto);

        // ================= USER ROLES =================

        public Task<List<UserRoleDto>> GetAllUserRolesAsync() =>
            GetListAsync<UserRoleDto>("api/userroles");

        // ================= PERMISSIONS =================

        public Task<List<PermissionDto>> GetAllPermissionsAsync() =>
            GetListAsync<PermissionDto>("api/permissions");

        public Task<List<PermissionDto>> GetPermissionsByRoleIdAsync(int roleId) =>
            GetListAsync<PermissionDto>($"api/permissions/role/{roleId}");

        // ================= LEAVE TYPES =================

        public Task<List<LeaveTypeDto>> GetAllLeaveTypesAsync() =>
            GetListAsync<LeaveTypeDto>("api/leavetypes");

        public Task<bool> CreateLeaveTypeAsync(CreateLeaveTypeDto leaveTypeDto) =>
            PostAsync("api/leavetypes", leaveTypeDto);

        public Task<bool> UpdateLeaveTypeAsync(int id, UpdateLeaveTypeDto leaveTypeDto) =>
            PutAsync($"api/leavetypes/{id}", leaveTypeDto);

        // ================= LEAVE BALANCES =================

        public Task<List<LeaveBalanceDto>> GetAllLeaveBalancesAsync() =>
            GetListAsync<LeaveBalanceDto>("api/leavebalances");

        public Task<List<LeaveBalanceDto>> GetLeaveBalancesByEmployeeIdAsync(int employeeId) =>
            GetListAsync<LeaveBalanceDto>($"api/leavebalances/employee/{employeeId}");

        // ================= LEAVE REQUESTS =================

        public Task<List<LeaveRequestDto>> GetAllLeaveRequestsAsync() =>
            GetListAsync<LeaveRequestDto>("api/leaverequests");

        public Task<LeaveRequestDto?> GetLeaveRequestByIdAsync(int id) =>
            GetAsync<LeaveRequestDto>($"api/leaverequests/{id}");

        public Task<bool> CreateLeaveRequestAsync(CreateLeaveRequestDto leaveRequestDto) =>
            PostAsync("api/leaverequests", leaveRequestDto);

        public Task<bool> UpdateLeaveRequestAsync(int id, UpdateLeaveRequestDto leaveRequestDto) =>
            PutAsync($"api/leaverequests/{id}", leaveRequestDto);

        // ================= USERS =================

        public Task<List<UserDto>> GetAllUsersAsync() =>
            GetListAsync<UserDto>("api/users");

        // ================= APPROVAL WORKFLOWS =================

        public Task<List<ApprovalWorkflowDto>> GetAllApprovalWorkflowsAsync() =>
            GetListAsync<ApprovalWorkflowDto>("api/approvalworkflows");

        public Task<bool> CreateApprovalWorkflowAsync(CreateApprovalWorkflowDto workflowDto) =>
            PostAsync("api/approvalworkflows", workflowDto);

        public Task<List<ApprovalStepDto>> GetApprovalStepsByWorkflowAsync(int workflowId) =>
            GetListAsync<ApprovalStepDto>($"api/approvalsteps/workflow/{workflowId}");

        public Task<bool> CreateApprovalStepAsync(CreateApprovalStepDto stepDto) =>
            PostAsync("api/approvalsteps", stepDto);

        public Task<bool> DeleteApprovalStepAsync(int id) =>
            DeleteAsync($"api/approvalsteps/{id}");

        // ================= APPROVALS =================

        public Task<List<ApprovalDto>> GetAllApprovalsAsync() =>
            GetListAsync<ApprovalDto>("api/approvals");

        public Task<List<ApprovalDto>> GetApprovalsByLeaveRequestIdAsync(int leaveRequestId) =>
            GetListAsync<ApprovalDto>($"api/approvals/leave-request/{leaveRequestId}");

        public Task<bool> UpdateApprovalAsync(int id, UpdateApprovalDto approvalDto) =>
            PutAsync($"api/approvals/{id}", approvalDto);

        // ================= CLEARANCES =================

        public Task<List<ClearanceDto>> GetAllClearancesAsync() =>
            GetListAsync<ClearanceDto>("api/clearances");

        public Task<bool> UpdateClearanceAsync(int id, UpdateClearanceDto clearanceDto) =>
            PutAsync($"api/clearances/{id}", clearanceDto);

        // ================= CLEARANCE DEPARTMENTS =================

        public Task<List<ClearanceDepartmentDto>> GetAllClearanceDepartmentsAsync() =>
            GetListAsync<ClearanceDepartmentDto>("api/clearancedepartments");

        public Task<bool> CreateClearanceDepartmentAsync(CreateClearanceDepartmentDto departmentDto) =>
            PostAsync("api/clearancedepartments", departmentDto);

        public Task<bool> AddClearanceItemAsync(int clearanceDepartmentId, CreateClearanceItemDto itemDto) =>
            PostAsync($"api/clearancedepartments/{clearanceDepartmentId}/items", itemDto);

        // ================= SETTINGS =================

        public Task<List<SettingDto>> GetSettingsAsync(string category) =>
            GetListAsync<SettingDto>($"api/configuration/{category}");

        public Task<bool> CreateSettingAsync(string category, SettingInputDto settingDto) =>
            PostAsync($"api/configuration/{category}", settingDto);

        public Task<bool> UpdateSettingAsync(int id, SettingInputDto settingDto) =>
            PutAsync($"api/configuration/{id}", settingDto);
>>>>>>> master
    }
}
