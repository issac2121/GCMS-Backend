using AutoMapper;
using GCMS.Api.DTOs.Currency;
using GCMS.Api.Models;
using GCMS.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GCMS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CurrenciesController : ControllerBase
    {
        private readonly ICurrencyRepository _repo;
        private readonly IMapper _mapper;

        public CurrenciesController(ICurrencyRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // GET: api/currencies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CurrencyReadDto>>> GetAll()
        {
            var currencies = await _repo.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<CurrencyReadDto>>(currencies));
        }

        // GET: api/currencies/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CurrencyReadDto>> GetById(int id)
        {
            var currency = await _repo.GetByIdAsync(id);
            if (currency == null) return NotFound();
            return Ok(_mapper.Map<CurrencyReadDto>(currency));
        }

        // POST: api/currencies
        [HttpPost]
        public async Task<ActionResult<CurrencyReadDto>> Create(CurrencyCreateDto dto)
        {
            var model = _mapper.Map<Currency>(dto);
            await _repo.AddAsync(model);

            var readDto = _mapper.Map<CurrencyReadDto>(model);

            return CreatedAtAction(nameof(GetById), new { id = model.CurrencyId }, readDto);
        }

        // PUT: api/currencies/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CurrencyUpdateDto dto)
        {
            var exists = await _repo.ExistsAsync(id);
            if (!exists) return NotFound();

            var model = await _repo.GetByIdAsync(id);
            _mapper.Map(dto, model);

            await _repo.UpdateAsync(model);
            return NoContent();
        }

        // PATCH: api/currencies/{id}
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, CurrencyUpdateDto dto)
        {
            var model = await _repo.GetByIdAsync(id);
            if (model == null) return NotFound();

            _mapper.Map(dto, model);
            await _repo.UpdateAsync(model);

            return NoContent();
        }

        // DELETE: api/currencies/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
