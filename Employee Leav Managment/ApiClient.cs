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

        // ================= AUTH =================

        public async Task<LoginResponseDto?> LoginAsync(LoginDto loginDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auths/login", loginDto);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        }

        // ================= DEPARTMENTS =================

        public async Task<List<DepartmentDto>> GetAllDepartmentsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<DepartmentDto>>("api/departments")
                   ?? new List<DepartmentDto>();
        }

        public async Task<DepartmentDto?> GetDepartmentByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<DepartmentDto>($"api/departments/{id}");
        }

        public async Task<bool> CreateDepartmentAsync(CreateDepartmentDto departmentDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/departments", departmentDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateDepartmentAsync(int id, UpdateDepartmentDto departmentDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/departments/{id}", departmentDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/departments/{id}");
            return response.IsSuccessStatusCode;
        }

        // ================= EMPLOYEES =================

        public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<EmployeeDto>>("api/employees")
                   ?? new List<EmployeeDto>();
        }

        public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<EmployeeDto>($"api/employees/{id}");
        }

        public async Task<bool> CreateEmployeeAsync(CreateEmployeeDto employeeDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/employees", employeeDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateEmployeeAsync(int id, UpdateEmployeeDto employeeDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/employees/{id}", employeeDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/employees/{id}");
            return response.IsSuccessStatusCode;
        }

        // ================= ROLES =================

        public async Task<List<RoleDto>> GetAllRolesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<RoleDto>>("api/roles")
                   ?? new List<RoleDto>();
        }

        public async Task<RoleDto?> GetRoleByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<RoleDto>($"api/roles/{id}");
        }

        public async Task<bool> CreateRoleAsync(CreateRoleDto roleDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/roles", roleDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateRoleAsync(int id, UpdateRoleDto roleDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/roles/{id}", roleDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteRoleAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/roles/{id}");
            return response.IsSuccessStatusCode;
        }

        // ================= USER ROLES =================

        public async Task<List<UserRoleDto>> GetAllUserRolesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<UserRoleDto>>("api/userroles")
                   ?? new List<UserRoleDto>();
        }

        public async Task<bool> AssignUserRoleAsync(CreateUserRoleDto userRoleDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/userroles", userRoleDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RemoveUserRoleAsync(int userId, int roleId)
        {
            var response = await _httpClient.DeleteAsync($"api/userroles/{userId}/{roleId}");
            return response.IsSuccessStatusCode;
        }

        // ================= PERMISSIONS =================

        public async Task<List<PermissionDto>> GetAllPermissionsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<PermissionDto>>("api/permissions")
                   ?? new List<PermissionDto>();
        }

        public async Task<List<PermissionDto>> GetPermissionsByRoleIdAsync(int roleId)
        {
            return await _httpClient.GetFromJsonAsync<List<PermissionDto>>($"api/permissions/role/{roleId}")
                   ?? new List<PermissionDto>();
        }

        public async Task<bool> CreatePermissionAsync(CreatePermissionDto permissionDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/permissions", permissionDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeletePermissionAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/permissions/{id}");
            return response.IsSuccessStatusCode;
        }

        // ================= LEAVE TYPES =================

        public async Task<List<LeaveTypeDto>> GetAllLeaveTypesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<LeaveTypeDto>>("api/leavetypes")
                   ?? new List<LeaveTypeDto>();
        }

        public async Task<LeaveTypeDto?> GetLeaveTypeByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<LeaveTypeDto>($"api/leavetypes/{id}");
        }

        public async Task<bool> CreateLeaveTypeAsync(CreateLeaveTypeDto leaveTypeDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/leavetypes", leaveTypeDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateLeaveTypeAsync(int id, UpdateLeaveTypeDto leaveTypeDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/leavetypes/{id}", leaveTypeDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteLeaveTypeAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/leavetypes/{id}");
            return response.IsSuccessStatusCode;
        }

        // ================= LEAVE BALANCES =================

        public async Task<List<LeaveBalanceDto>> GetAllLeaveBalancesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<LeaveBalanceDto>>("api/leavebalances")
                   ?? new List<LeaveBalanceDto>();
        }

        public async Task<List<LeaveBalanceDto>> GetLeaveBalancesByEmployeeIdAsync(int employeeId)
        {
            return await _httpClient.GetFromJsonAsync<List<LeaveBalanceDto>>($"api/leavebalances/employee/{employeeId}")
                   ?? new List<LeaveBalanceDto>();
        }

        // ================= LEAVE REQUESTS =================

        public async Task<List<LeaveRequestDto>> GetAllLeaveRequestsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<LeaveRequestDto>>("api/leaverequests")
                   ?? new List<LeaveRequestDto>();
        }

        public async Task<LeaveRequestDto?> GetLeaveRequestByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<LeaveRequestDto>($"api/leaverequests/{id}");
        }

        public async Task<bool> CreateLeaveRequestAsync(CreateLeaveRequestDto leaveRequestDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/leaverequests", leaveRequestDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateLeaveRequestAsync(int id, UpdateLeaveRequestDto leaveRequestDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/leaverequests/{id}", leaveRequestDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteLeaveRequestAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/leaverequests/{id}");
            return response.IsSuccessStatusCode;
        }

        // ================= USERS =================

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<UserDto>>("api/users")
                   ?? new List<UserDto>();
        }

        public async Task<bool> CreateUserAsync(CreateUserDto userDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/users", userDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/users/{id}");
            return response.IsSuccessStatusCode;
        }

        // ================= APPROVAL WORKFLOWS =================

        public async Task<List<ApprovalWorkflowDto>> GetAllApprovalWorkflowsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ApprovalWorkflowDto>>("api/approvalworkflows")
                   ?? new List<ApprovalWorkflowDto>();
        }

        public async Task<bool> CreateApprovalWorkflowAsync(CreateApprovalWorkflowDto workflowDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/approvalworkflows", workflowDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateApprovalWorkflowAsync(int id, UpdateApprovalWorkflowDto workflowDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/approvalworkflows/{id}", workflowDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteApprovalWorkflowAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/approvalworkflows/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ApprovalStepDto>> GetApprovalStepsByWorkflowAsync(int workflowId)
        {
            return await _httpClient.GetFromJsonAsync<List<ApprovalStepDto>>($"api/approvalsteps/workflow/{workflowId}")
                   ?? new List<ApprovalStepDto>();
        }

        public async Task<bool> CreateApprovalStepAsync(CreateApprovalStepDto stepDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/approvalsteps", stepDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteApprovalStepAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/approvalsteps/{id}");
            return response.IsSuccessStatusCode;
        }

        // ================= APPROVALS =================

        public async Task<List<ApprovalDto>> GetAllApprovalsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ApprovalDto>>("api/approvals")
                   ?? new List<ApprovalDto>();
        }

        public async Task<List<ApprovalDto>> GetApprovalsByLeaveRequestIdAsync(int leaveRequestId)
        {
            return await _httpClient.GetFromJsonAsync<List<ApprovalDto>>($"api/approvals/leave-request/{leaveRequestId}")
                   ?? new List<ApprovalDto>();
        }

        public async Task<bool> UpdateApprovalAsync(int id, UpdateApprovalDto approvalDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/approvals/{id}", approvalDto);
            return response.IsSuccessStatusCode;
        }

        // ================= CLEARANCES =================

        public async Task<List<ClearanceDto>> GetAllClearancesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ClearanceDto>>("api/clearances")
                   ?? new List<ClearanceDto>();
        }

        public async Task<bool> CreateClearanceAsync(CreateClearanceDto clearanceDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/clearances", clearanceDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateClearanceAsync(int id, UpdateClearanceDto clearanceDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/clearances/{id}", clearanceDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteClearanceAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/clearances/{id}");
            return response.IsSuccessStatusCode;
        }

        // ================= CLEARANCE DEPARTMENTS =================

        public async Task<List<ClearanceDepartmentDto>> GetAllClearanceDepartmentsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ClearanceDepartmentDto>>("api/clearancedepartments")
                   ?? new List<ClearanceDepartmentDto>();
        }

        public async Task<bool> CreateClearanceDepartmentAsync(CreateClearanceDepartmentDto departmentDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/clearancedepartments", departmentDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AddClearanceItemAsync(int clearanceDepartmentId, CreateClearanceItemDto itemDto)
        {
            var response = await _httpClient.PostAsJsonAsync($"api/clearancedepartments/{clearanceDepartmentId}/items", itemDto);
            return response.IsSuccessStatusCode;
        }

        // ================= SETTINGS =================

        public async Task<List<SettingDto>> GetSettingsAsync(string category)
        {
            return await _httpClient.GetFromJsonAsync<List<SettingDto>>($"api/configuration/{category}")
                   ?? new List<SettingDto>();
        }

        public async Task<bool> CreateSettingAsync(string category, SettingInputDto settingDto)
        {
            var response = await _httpClient.PostAsJsonAsync($"api/configuration/{category}", settingDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateSettingAsync(int id, SettingInputDto settingDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/configuration/{id}", settingDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteSettingAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/configuration/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
