using AutoMapper;
using EnvioRapido.Application.DTOs;
using EnvioRapido.Domain.Models;

namespace EnvioRapido.Application.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<EnviosDTO, Envio>()
                .ForMember(dest => dest.LarguraCaixa, opt => opt.MapFrom(src => (int)System.Math.Ceiling(src.LarguraCaixa)))
                .ForMember(dest => dest.AlturaCaixa, opt => opt.MapFrom(src => (int)System.Math.Ceiling(src.AlturaCaixa)))
                .ForMember(dest => dest.ComprimentoCaixa, opt => opt.MapFrom(src => (int)System.Math.Ceiling(src.ComprimentoCaixa)))
                .ForMember(dest => dest.NomeRemetente, opt => opt.MapFrom(src => src.NomeRemetente))
                .ForMember(dest => dest.Endereco, opt => opt.MapFrom(src => src.Endereco))
                .ForMember(dest => dest.CepOrigem, opt => opt.MapFrom(src => src.CepOrigem))
                .ForMember(dest => dest.CepDestino, opt => opt.MapFrom(src => src.CepDestino))
                .ForMember(dest => dest.DataEnvio, opt => opt.Ignore())
                .ForMember(dest => dest.UsuarioId, opt => opt.Ignore())
                .ForMember(dest => dest.Frete, opt => opt.Ignore())
                .ForMember(dest => dest.FreteId, opt => opt.Ignore());

            CreateMap<Envio, EnvioResponseDTO>()
                .ForMember(dest => dest.Frete, opt => opt.MapFrom(src => src.Frete))
                .ForSourceMember(src => src.UsuarioId, opt => opt.DoNotValidate());

            CreateMap<Frete, FreteResponseDTO>()
                .ForMember(dest => dest.ValorPAC, opt => opt.MapFrom(src => src.ValorPAC.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)))
                .ForMember(dest => dest.ValorSEDEX, opt => opt.MapFrom(src => src.ValorSEDEX.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)))
                .ForMember(dest => dest.PrazoPAC, opt => opt.MapFrom(src => src.PrazoPAC.ToString()))
                .ForMember(dest => dest.PrazoSEDEX, opt => opt.MapFrom(src => src.PrazoSEDEX.ToString()));

            CreateMap<CepResponse, CepResponseDTO>();
        }
    }
}
