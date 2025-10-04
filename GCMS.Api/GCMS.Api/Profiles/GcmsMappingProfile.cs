using AutoMapper;
using GCMS.Api.DTOs.Conversion;
using GCMS.Api.DTOs.Currency;
using GCMS.Api.DTOs.ExchangeRate;
using GCMS.Api.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GCMS.Api.Profiles
{
    public class GcmsMappingProfile : Profile
    {
        public GcmsMappingProfile()
        {
            // Currency
            CreateMap<Currency, CurrencyReadDto>();
            CreateMap<CurrencyCreateDto, Currency>();
            CreateMap<CurrencyUpdateDto, Currency>();

            // ExchangeRate
            CreateMap<ExchangeRate, ExchangeRateReadDto>();
            CreateMap<ExchangeRateCreateDto, ExchangeRate>();
            CreateMap<ExchangeRateUpdateDto, ExchangeRate>();

            // Conversion
            CreateMap<Conversion, ConversionReadDto>();
            CreateMap<ConversionCreateDto, Conversion>();
            CreateMap<ConversionUpdateDto, Conversion>();
        }
    }
}
