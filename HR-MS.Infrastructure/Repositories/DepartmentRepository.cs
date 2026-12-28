using HR_MS.Application.Shared.IRepositories;
using HR_MS.Domain.Entities;
using HR_MS.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace HR_MS.Infrastructure.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDBContext _context;

        public DepartmentRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Department department, CancellationToken cancellationToken)
        {
            await _context.Departments.AddAsync(department, cancellationToken);
        }

        public Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken)
        {
            return _context.Departments
                .AnyAsync(department => department.Code == code, cancellationToken);
        }

        public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
        {
            return _context.Departments
                .AnyAsync(department => department.Name == name, cancellationToken);
        }
    }
}
