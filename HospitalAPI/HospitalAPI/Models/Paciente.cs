namespace HospitalAPI.Models
{
	public class Paciente
	{
		public int Id { get; set; }
		public int TipoDocumentoId { get; set; }
		public string NumeroDocumento { get; set; } = default!;
		public string Nombre { get; set; } = default!;
		public DateOnly Nacimiento { get; set; }
		public string Correo { get; set; } = default!;
		public int GeneroId { get; set; }
		public string? Direccion { get; set; }
		public string? Telefono { get; set; }
		public bool Activo { get; set; } = true;
		public DateTime Creado { get; set; }
		public DateTime? Actualizado { get; set; }
	}
}
