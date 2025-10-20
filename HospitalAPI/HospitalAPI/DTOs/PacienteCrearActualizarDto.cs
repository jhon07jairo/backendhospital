using System.ComponentModel.DataAnnotations;

namespace HospitalAPI.DTOs
{
	public class PacienteCrearActualizarDto
	{
		[Required] public int TipoDocumentoId { get; set; }

		[Required, StringLength(30)]
		public string NumeroDocumento { get; set; } = default!;

		[Required, StringLength(120)]
		public string Nombre { get; set; } = default!;

		[Required] public DateOnly Nacimiento { get; set; }

		[Required, EmailAddress, StringLength(120)]
		public string Correo { get; set; } = default!;

		[Required] public int GeneroId { get; set; }

		[StringLength(180)] public string? Direccion { get; set; }
		[StringLength(30)] public string? Telefono { get; set; }

		public bool Activo { get; set; } = true;
	}
}
