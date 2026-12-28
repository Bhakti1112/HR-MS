using HR_MS.Application.Features.Department.Commands.CreateDepartment;
using HR_MS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_MS.Application.Shared.IRepositories
{
    public interface IDepartmentRepository
    {
        Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken);
        Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken);

        Task AddAsync(Department department, CancellationToken cancellationToken);
    }
}
