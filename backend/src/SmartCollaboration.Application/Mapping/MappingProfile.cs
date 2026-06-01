using AutoMapper;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Department, DepartmentResponse>()
            .ForMember(d => d.ManagerName, o => o.MapFrom(s => s.Manager != null ? s.Manager.Name : null))
            .ForMember(d => d.EmployeeCount, o => o.MapFrom(s => s.Employees.Count));

        CreateMap<CreateDepartmentRequest, Department>();
        CreateMap<UpdateDepartmentRequest, Department>();

        CreateMap<Employee, EmployeeResponse>()
            .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department != null ? s.Department.Name : null))
            .ForMember(d => d.Roles, o => o.Ignore())
            .ForMember(d => d.UserId, o => o.Ignore());

        CreateMap<CreateEmployeeRequest, Employee>();
        CreateMap<UpdateEmployeeRequest, Employee>();

        CreateMap<CreateTaskRequest, Domain.Entities.TaskItem>();
        CreateMap<UpdateTaskRequest, Domain.Entities.TaskItem>();

        CreateMap<Notice, NoticeResponse>()
            .ForMember(d => d.PublisherName, o => o.MapFrom(s => s.Publisher != null ? s.Publisher.Username : null));

        CreateMap<CreateNoticeRequest, Notice>();
        CreateMap<UpdateNoticeRequest, Notice>();

        CreateMap<Domain.Entities.Attendance, AttendanceResponse>();
    }
}
