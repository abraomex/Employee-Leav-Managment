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

<<<<<<< HEAD

=======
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

        // ================= LEAVE ENTITLEMENTS =================

        public async Task<List<LeaveEntitlementDto>> GetAllLeaveEntitlementsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<LeaveEntitlementDto>>("api/leaveentitlements")
                   ?? new List<LeaveEntitlementDto>();
        }

        public async Task<LeaveEntitlementDto?> GetLeaveEntitlementByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<LeaveEntitlementDto>($"api/leaveentitlements/{id}");
        }

        public async Task<bool> CreateLeaveEntitlementAsync(CreateLeaveEntitlementDto entitlementDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/leaveentitlements", entitlementDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateLeaveEntitlementAsync(int id, CreateLeaveEntitlementDto entitlementDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/leaveentitlements/{id}", entitlementDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteLeaveEntitlementAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/leaveentitlements/{id}");
            return response.IsSuccessStatusCode;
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
>>>>>>> b086f9e5225f0e5041bf55e92a5520df269f95da
    }
}
