using AutoMapper;
using OnionVb02.Application.DTOClasses;
using OnionVb02.WebApi.RequestModels.Categories;
using OnionVb02.WebApi.ResponseModels.Categories;
using OnionVb02.WebApi.RequestModels.Authors;
using OnionVb02.WebApi.ResponseModels.Authors;
using OnionVb02.WebApi.RequestModels.Books;
using OnionVb02.WebApi.ResponseModels.Books;
using OnionVb02.WebApi.RequestModels.Tags;
using OnionVb02.WebApi.ResponseModels.Tags;

namespace OnionVb02.WebApi.MappingProfiles
{
    public class VmMappingProfile : Profile
    {
        public VmMappingProfile()
        {
            CreateMap<CreateCategoryRequestModel, CategoryDto>();
            CreateMap<UpdateCategoryRequestModel,CategoryDto>();
            CreateMap<CategoryDto, CategoryResponseModel>();
            CreateMap<CreateAuthorRequestModel, AuthorDto>();
            CreateMap<UpdateAuthorRequestModel, AuthorDto>();
            CreateMap<AuthorDto, AuthorResponseModel>();
            CreateMap<CreateBookRequestModel, BookDto>();
            CreateMap<UpdateBookRequestModel, BookDto>();
            CreateMap<BookDto, BookResponseModel>();
            CreateMap<CreateTagRequestModel, TagDto>();
            CreateMap<UpdateTagRequestModel, TagDto>();
            CreateMap<TagDto, TagResponseModel>();
        }
    }
}