using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.WebApi.RequestModels.Tags;
using OnionVb02.WebApi.ResponseModels.Tags;

namespace OnionVb02.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly ITagManager _tagManager;
        private readonly IMapper _mapper;

        public TagController(ITagManager tagManager, IMapper mapper)
        {
            _tagManager = tagManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> TagList()
        {
            List<TagDto> values = await _tagManager.GetAllAsync();
            return Ok(_mapper.Map<List<TagResponseModel>>(values));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTag(int id)
        {
            TagDto value = await _tagManager.GetByIdAsync(id);
            return Ok(_mapper.Map<TagResponseModel>(value));
        }

        [HttpPost]
        public async Task<IActionResult> CreateTag(CreateTagRequestModel model)
        {
            TagDto tag = _mapper.Map<TagDto>(model);
            await _tagManager.CreateAsync(tag);
            return Ok("Veri eklendi");
        }
    }
}
