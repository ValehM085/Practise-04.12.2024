using AutoMapper;
using Domain.Models;
using Service.Helpers.DTOs.Actor;
using Service.Helpers.DTOs.Category;
using Service.Helpers.DTOs.Film;
using Service.Helpers.DTOs.Producer;

namespace Service.Helpers.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Actor
            CreateMap<Actor,ActorDto>();
            CreateMap<ActorCreateDto, Actor>();
            CreateMap<ActorEditDto, Actor>();
            #endregion

            #region Category
            CreateMap<Category, CategoryDto>();
            CreateMap<CategoryCreateDto, Category>();
            CreateMap<CategoryEditDto, Category>();
            #endregion

            #region Producer
            CreateMap<Producer, ProducerDto>();
            CreateMap<ProducerCreateDto, Producer>();
            CreateMap<ProducerEditDto, Producer>();
            #endregion

            #region Film
            CreateMap<Film, FilmDto>()
                .ForMember(x=>x.ActorNames,x=>x.MapFrom(x=>x.filmActors.Select(x=>x.Actor.Name)))
                .ForMember(x=>x.ProducerNames,x=>x.MapFrom(x=>x.FilmProducers.Select(x=>x.Producer.Name)))
                .ForMember(x=>x.CategoryNames,x=>x.MapFrom(x=>x.FilmCategories.Select(x=>x.Category.Name)))
                ;
            CreateMap<FilmCreateDto, Film>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Year, opt => opt.MapFrom(src => src.Year))
                .ForMember(dest => dest.filmActors, opt => opt.MapFrom(src => src.ActorIds.Select(actorId => new FilmActor { ActorId = actorId })))
                .ForMember(dest => dest.FilmCategories, opt => opt.MapFrom(src => src.CategoryIds.Select(categoryId => new FilmCategory { CategoryId = categoryId })))
                .ForMember(dest => dest.FilmProducers, opt => opt.MapFrom(src => src.ProducerIds.Select(producerId => new FilmProducer { ProducerId = producerId })))
                ;
            CreateMap<FilmEditDto, Film>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Year, opt => opt.MapFrom(src => src.Year))
                .ForMember(dest => dest.filmActors, opt => opt.MapFrom(src => src.ActorIds.Select(actorId => new FilmActor { ActorId = actorId })))
                .ForMember(dest => dest.FilmCategories, opt => opt.MapFrom(src => src.CategoryIds.Select(categoryId => new FilmCategory { CategoryId = categoryId })))
                .ForMember(dest => dest.FilmProducers, opt => opt.MapFrom(src => src.ProducerIds.Select(producerId => new FilmProducer { ProducerId = producerId })))
                ;
            #endregion
        }
    }
}
