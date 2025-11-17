using AutoMapper;
using api.Core.Models;
using api.Application.DTOs;

namespace api.Application.Mappings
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

            // Loan mappings
            CreateMap<Loan, LoanDto>()
                .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src => src.Book.Title))
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.ReturnDate == null));
        }
    }
}
