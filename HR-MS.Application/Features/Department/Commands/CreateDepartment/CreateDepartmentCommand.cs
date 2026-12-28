using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using HR_MS.Application.Features.Department.DTOs;
namespace HR_MS.Application.Features.Department.Commands.CreateDepartment
{
    // This is the one way to create a command using class. Another way is to use record type.
    //public class CreateDepartmentCommand : IRequest<CreateDepartmentResponse> --instead of DTO we can also write int if we want to just return id--
    //{
    //    public string Name { get; set; } = string.Empty;
    //    public string Code { get; set; } = string.Empty;
    //    public string? Description { get; set; }

    //}

    public record CreateDepartmentCommand(
        string Name,
        string Code,
        string? Description
    ) : IRequest<CreateDepartmentResponse>;
}
