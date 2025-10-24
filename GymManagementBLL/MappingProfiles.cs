using AutoMapper;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementSystemBLL.ViewModels.SessionViewModels;
using GYMMANGMENTDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            //CreateMap<Source, Destination>(); default

            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.CategoryName, Option => Option.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.TrainerName, Option => Option.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.AvailableSlots, Option => Option.Ignore());


            CreateMap<CreateSessionViewModel, Session>();


            CreateMap<Session , UpdateSessionViewModel>().ReverseMap();
            
        }
    }
}
