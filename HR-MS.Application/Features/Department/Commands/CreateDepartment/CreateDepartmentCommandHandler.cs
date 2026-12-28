using HR_MS.Application.Features.Department.DTOs;
using HR_MS.Application.Shared;
using HR_MS.Application.Shared.IRepositories;
using MediatR;
using DepartmentEntity = HR_MS.Domain.Entities.Department;

namespace HR_MS.Application.Features.Department.Commands.CreateDepartment
{
    public class CreateDepartmentCommandHandler
        : IRequestHandler<CreateDepartmentCommand, CreateDepartmentResponse>
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateDepartmentCommandHandler(
            IDepartmentRepository departmentRepository,
            IUnitOfWork unitOfWork)
        {
            _departmentRepository = departmentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateDepartmentResponse> Handle(
            CreateDepartmentCommand request,
            CancellationToken cancellationToken)
        {
            var departmentName = request.Name.Trim();
            var departmentCode = request.Code.Trim().ToUpperInvariant();

            var nameExists = await _departmentRepository
                .ExistsByNameAsync(departmentName, cancellationToken);

            if (nameExists)
            {
                throw new InvalidOperationException("Department name already exists.");
            }

            var codeExists = await _departmentRepository
                .ExistsByCodeAsync(departmentCode, cancellationToken);

            if (codeExists)
            {
                throw new InvalidOperationException("Department code already exists.");
            }

            var department = new DepartmentEntity
            {
                Name = departmentName,
                Code = departmentCode,
                Description = request.Description?.Trim(),
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = null
            };

            await _departmentRepository.AddAsync(department, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new CreateDepartmentResponse
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                IsActive = department.IsActive,
                CreatedAt = department.CreatedAt
            };
        }
    }
}
