using AutoMapper;

namespace ApiTasks
{
    public class TaskProfile : Profile
    {
        public TaskProfile()
        {
            // Mapeia do DTO para a entidade
            CreateMap<TaskItemDTO, TaskItem>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()); // Ignora o Id para não sobrescrever a chave primária
        }
    }
}
