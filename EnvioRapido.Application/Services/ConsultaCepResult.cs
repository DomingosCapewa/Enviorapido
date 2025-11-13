using EnvioRapido.Domain.Models;

namespace EnvioRapido.Application.Services
{
    public class ConsultaCepResult
    {
        private ConsultaCepResult() { }

        public bool Success { get; private set; }
        public bool IsInvalid => !Success && Reason == ConsultaCepFailureReason.InvalidInput;
        public bool IsNotFound => !Success && Reason == ConsultaCepFailureReason.NotFound;
        public CepResponse? Cep { get; private set; }
        public string? Message { get; private set; }
        public ConsultaCepFailureReason? Reason { get; private set; }

        public static ConsultaCepResult Ok(CepResponse cep) => new ConsultaCepResult { Success = true, Cep = cep };
        public static ConsultaCepResult Invalid(string? message = null) => new ConsultaCepResult { Success = false, Reason = ConsultaCepFailureReason.InvalidInput, Message = message };
        public static ConsultaCepResult NotFound(string? message = null) => new ConsultaCepResult { Success = false, Reason = ConsultaCepFailureReason.NotFound, Message = message };
        public static ConsultaCepResult Failure(string? message = null) => new ConsultaCepResult { Success = false, Reason = ConsultaCepFailureReason.Other, Message = message };
    }

    public enum ConsultaCepFailureReason
    {
        InvalidInput,
        NotFound,
        Other
    }
}
