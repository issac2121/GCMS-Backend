using AutoMapper;
using GCMS.Api.DTOs.ExchangeRate;
using GCMS.Api.Models;
using GCMS.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GCMS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExchangeRatesController : ControllerBase
    {
        private readonly IExchangeRateRepository _repo;
        private readonly ICurrencyRepository _currencyRepo;
        private readonly IMapper _mapper;

        public ExchangeRatesController(
            IExchangeRateRepository repo,
            ICurrencyRepository currencyRepo,
            IMapper mapper)
        {
            _repo = repo;
            _currencyRepo = currencyRepo;
            _mapper = mapper;
        }

        // GET: api/exchangerates
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExchangeRateReadDto>>> GetAll()
        {
            var rates = await _repo.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<ExchangeRateReadDto>>(rates));
        }

        // GET: api/exchangerates/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ExchangeRateReadDto>> GetById(int id)
        {
            var rate = await _repo.GetByIdAsync(id);
            if (rate == null) return NotFound();
            return Ok(_mapper.Map<ExchangeRateReadDto>(rate));
        }

        // POST: api/exchangerates
        [HttpPost]
        public async Task<ActionResult<ExchangeRateReadDto>> Create(ExchangeRateCreateDto dto)
        {
            if (!await _currencyRepo.ExistsAsync(dto.BaseCurrencyId) ||
                !await _currencyRepo.ExistsAsync(dto.TargetCurrencyId))
            {
                return BadRequest("BaseCurrencyId or TargetCurrencyId does not exist.");
            }

            var model = _mapper.Map<ExchangeRate>(dto);
            model.RetrievedAt = DateTime.UtcNow;

            await _repo.AddAsync(model);

            var readDto = _mapper.Map<ExchangeRateReadDto>(model);

            return CreatedAtAction(nameof(GetById),
                new { id = model.ExchangeRateId }, readDto);
        }

        // PUT: api/exchangerates/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ExchangeRateUpdateDto dto)
        {
            var exists = await _repo.ExistsAsync(id);
            if (!exists) return NotFound();

            var model = await _repo.GetByIdAsync(id);
            _mapper.Map(dto, model);

            // timestamp update
            model.RetrievedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(model);
            return NoContent();
        }

        // PATCH: api/exchangerates/{id}
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, ExchangeRateUpdateDto dto)
        {
            var model = await _repo.GetByIdAsync(id);
            if (model == null) return NotFound();

            _mapper.Map(dto, model);
            model.RetrievedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(model);
            return NoContent();
        }

        // DELETE: api/exchangerates/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
