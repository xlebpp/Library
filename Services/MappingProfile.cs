using AutoMapper;
using Data.Models;
using Services.Dtos.AuthorsDtos;
using Services.Dtos.BooksDto;
using Services.Dtos.GenresDto;
using Services.Dtos.LoansDto;

namespace Services
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<AddAuthorDto, Author>();
            CreateMap<Author, GetAuthorDto>();
            CreateMap<Author, ShowAuthorInBookDto>();
            CreateMap<UpdateAuthorDto, Author>();
            CreateMap<AddBookDto, Book>();
            CreateMap<AddGenreDto,Genre>();
            CreateMap<Book, ShowBookDto>()
            .ForMember(dest => dest.Genres, opt => opt.MapFrom(src => src.Genres))
            .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author));
            CreateMap<Genre, ShowGenreDto>();
            CreateMap<Book, ShowBooksDto>();
            CreateMap<ShowBookInMasterDto, ShowBookDto>();
            CreateMap<UpdateBookDto, Book>().
                ForMember(m => m.Genres, g => g.Ignore());
            CreateMap<AddLoanDto, Loan>();
            CreateMap<Loan, LoansOfTheBookDto>();
            CreateMap<Loan, ShowActiveLoanDto>()
                .ForMember(dest => dest.Book, opt => opt.MapFrom(src => src.Book)); 
            CreateMap<Book, TopBookDto>()
                .ForMember(dest => dest.NumberOfLoans, opt => opt.MapFrom(src => src.Loans.Count));
        }
    }
}
