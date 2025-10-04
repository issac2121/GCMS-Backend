using AutoMapper;
using GCMS.Api.DTOs.Conversion;
using GCMS.Api.Models;
using GCMS.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GCMS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConversionsController : ControllerBase
    {
        private readonly IConversionRepository _repo;
        private readonly IExchangeRateRepository _rateRepo;
        private readonly ICurrencyRepository _currencyRepo;
        private readonly IMapper _mapper;

        public ConversionsController(
            IConversionRepository repo,
            IExchangeRateRepository rateRepo,
            ICurrencyRepository currencyRepo,
            IMapper mapper)
        {
            _repo = repo;
            _rateRepo = rateRepo;
            _currencyRepo = currencyRepo;
            _mapper = mapper;
        }

        // GET: api/conversions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ConversionReadDto>>> GetAll()
        {
            var conversions = await _repo.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<ConversionReadDto>>(conversions));
        }

        // GET: api/conversions/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ConversionReadDto>> GetById(int id)
        {
            var conversion = await _repo.GetByIdAsync(id);
            if (conversion == null) return NotFound();

            return Ok(_mapper.Map<ConversionReadDto>(conversion));
        }

        // POST: api/conversions
        [HttpPost]
        public async Task<ActionResult<ConversionReadDto>> Create(ConversionCreateDto dto)
        {
            // Validate currencies exist
            if (!await _currencyRepo.ExistsAsync(dto.FromCurrencyId) ||
                !await _currencyRepo.ExistsAsync(dto.ToCurrencyId))
            {
                return BadRequest("FromCurrencyId or ToCurrencyId does not exist.");
            }

            // Find latest exchange rate for the pair
            var allRates = await _rateRepo.GetAllAsync();
            var rate = allRates
                .Where(r => r.BaseCurrencyId == dto.FromCurrencyId
                         && r.TargetCurrencyId == dto.ToCurrencyId
                         && r.IsLatest)
                .OrderByDescending(r => r.RetrievedAt)
                .FirstOrDefault();

            if (rate == null)
                return BadRequest("No latest exchange rate found for this currency pair.");

            // Build conversion record
            var model = new Conversion
            {
                FromCurrencyId = dto.FromCurrencyId,
                ToCurrencyId = dto.ToCurrencyId,
                Amount = dto.Amount,
                RateUsed = rate.Rate,
                ConvertedAmount = dto.Amount * rate.Rate,
                ConvertedAt = DateTime.UtcNow,
                Notes = dto.Notes
            };

            await _repo.AddAsync(model);

            var readDto = _mapper.Map<ConversionReadDto>(model);
            return CreatedAtAction(nameof(GetById),
                new { id = model.ConversionId }, readDto);
        }

        // PUT: api/conversions/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ConversionUpdateDto dto)
        {
            var model = await _repo.GetByIdAsync(id);
            if (model == null) return NotFound();

            // Update only allowed fields
            model.Amount = dto.Amount;
            model.Notes = dto.Notes;

            // Recalculate using stored RateUsed
            model.ConvertedAmount = model.Amount * model.RateUsed;
            model.ConvertedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(model);
            return NoContent();
        }

        // PATCH: api/conversions/{id}
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, ConversionUpdateDto dto)
        {
            var model = await _repo.GetByIdAsync(id);
            if (model == null) return NotFound();

            model.Amount = dto.Amount;
            model.Notes = dto.Notes;
            model.ConvertedAmount = model.Amount * model.RateUsed;
            model.ConvertedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(model);
            return NoContent();
        }

        // DELETE: api/conversions/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
