using AutoMapper;
using HealthPilot.Ability.Docking.UserApp.Dto.Request;
using HealthPilot.Ability.Docking.UserApp.Dto.Response;
using HealthPilot.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Application.UserApp
{
    public class UserAppProfile : Profile
    {
        public UserAppProfile()
        {
            CreateMap<UserCreateRequest, User>().ConstructUsing((dto, ctx) => new User(Guid.NewGuid().ToString("N")));

            CreateMap<User, UserDto>();

            CreateMap<UserProfile, UserProfileDto>()
            .ForMember(dest => dest.Gender,
                opt => opt.MapFrom(src =>
                    src.Gender.HasValue
                        ? src.Gender.Value.ToString()
                        : null));
        }
    }
}
