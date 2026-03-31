using AutoMapper;
using _01_Entities.Core;
using _01_Entities.DTOs;

namespace _03_Business.Mappers;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // Article mapping
        CreateMap<ArticleCreateDto, Article>();
        CreateMap<ArticleUpdateDto, Article>();

        // Comment mapping
        CreateMap<CommentCreateDto, Comment>();

        // User mapping
        CreateMap<UserRegisterDto, User>();
    }
}
