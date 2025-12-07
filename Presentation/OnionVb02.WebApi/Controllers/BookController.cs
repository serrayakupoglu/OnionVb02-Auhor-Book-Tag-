using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.WebApi.RequestModels.Books;
using OnionVb02.WebApi.ResponseModels.Books;

namespace OnionVb02.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookManager _bookManager;
        private readonly IMapper _mapper;

        public BookController(IBookManager bookManager, IMapper mapper)
        {
            _bookManager = bookManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> BookList()
        {
            List<BookDto> values = await _bookManager.GetAllAsync();
            return Ok(_mapper.Map<List<BookResponseModel>>(values));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBook(int id)
        {
            BookDto value = await _bookManager.GetByIdAsync(id);
            return Ok(_mapper.Map<BookResponseModel>(value));
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook(CreateBookRequestModel model)
        {
            BookDto book = _mapper.Map<BookDto>(model);
            await _bookManager.CreateAsync(book);
            return Ok("Veri eklendi");
        }
    }
}
