using AutoMapper;
using LearningWebAPI.Models;
using LearningWebAPI.DTOs;

namespace LearningWebAPI.ProfileMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<User, UserDto>();
            CreateMap<CreateUserDto, User>()
                .ForMember(dest => dest.PasswordHash, 
                    opt => opt.MapFrom(src => "hashed_" + src.Password));
            CreateMap<UpdateUserDto, User>();

            // Post mappings
            CreateMap<Post, PostDto>()
                .ForMember(dest => dest.AuthorName, 
                    opt => opt.MapFrom(src => src.User.Username))
                .ForMember(dest => dest.AuthorId, 
                    opt => opt.MapFrom(src => src.UserId));
            CreateMap<CreatePostDto, Post>();
            CreateMap<UpdatePostDto, Post>();
        }
    }
}