using AutoMapper;
using api.Models;
using api.DTO;

namespace api
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Book mappings
            CreateMap<Book, BookDto>();
            CreateMap<CreateBookDto, Book>();
            CreateMap<UpdateBookDto, Book>();

            // Member mappings
            CreateMap<Member, MemberDto>();
            CreateMap<CreateMemberDto, Member>();
            CreateMap<UpdateMemberDto, Member>();

            // Review mappings
            CreateMap<Review, ReviewDto>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name));
            CreateMap<CreateReviewDto, Review>();
            CreateMap<UpdateReviewDto, Review>();
        }
    }
}