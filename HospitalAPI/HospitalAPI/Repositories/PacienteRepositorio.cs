using HospitalAPI.Data;
using HospitalAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HospitalAPI.Repositories
{
	public class PacienteRepositorio : IPacienteRepositorio 
	{
		private readonly ISqlConnectionFactory _factory;
		public PacienteRepositorio(ISqlConnectionFactory factory) => _factory = factory;

		public async Task<int> CreateAsync(Paciente p)
		{
			const string sql = @"
INSERT INTO Pacientes (TipoDocumentoId, NumeroDocumento, Nombre, Nacimiento, Correo, GeneroId, Direccion, Telefono, Activo)
OUTPUT INSERTED.Id
VALUES (@TipoDocumentoId, @NumeroDocumento, @Nombre, @Nacimiento, @Correo, @GeneroId, @Direccion, @Telefono, @Activo);";

			using var cn = (SqlConnection)_factory.Create();
			await cn.OpenAsync();
			using var cmd = new SqlCommand(sql, cn);
			cmd.Parameters.AddWithValue("@TipoDocumentoId", p.TipoDocumentoId);
			cmd.Parameters.AddWithValue("@NumeroDocumento", p.NumeroDocumento);
			cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
			cmd.Parameters.AddWithValue("@Nacimiento", p.Nacimiento.ToDateTime(TimeOnly.MinValue));
			cmd.Parameters.AddWithValue("@Correo", p.Correo);
			cmd.Parameters.AddWithValue("@GeneroId", p.GeneroId);
			cmd.Parameters.AddWithValue("@Direccion", (object?)p.Direccion ?? DBNull.Value);
			cmd.Parameters.AddWithValue("@Telefono", (object?)p.Telefono ?? DBNull.Value);
			cmd.Parameters.AddWithValue("@Activo", p.Activo);
			var idObj = await cmd.ExecuteScalarAsync();
			return Convert.ToInt32(idObj);
		}

		public async Task<IEnumerable<Paciente>> GetAllAsync()
		{
			const string sql = "SELECT * FROM Pacientes WITH (NOLOCK) ORDER BY Id DESC;";
			using var cn = (SqlConnection)_factory.Create();
			await cn.OpenAsync();
			using var cmd = new SqlCommand(sql, cn);
			using var rd = await cmd.ExecuteReaderAsync();
			var list = new List<Paciente>();
			while (await rd.ReadAsync())
				list.Add(Map(rd));
			return list;
		}

		public async Task<Paciente?> GetByIdAsync(int id)
		{
			const string sql = "SELECT * FROM Pacientes WITH (NOLOCK) WHERE Id=@Id;";
			using var cn = (SqlConnection)_factory.Create();
			await cn.OpenAsync();
			using var cmd = new SqlCommand(sql, cn);
			cmd.Parameters.AddWithValue("@Id", id);
			using var rd = await cmd.ExecuteReaderAsync();
			return await rd.ReadAsync() ? Map(rd) : null;
		}

		public async Task<bool> UpdateAsync(int id, Paciente p)
		{
			const string sql = @"
UPDATE Pacientes
SET TipoDocumentoId=@TipoDocumentoId, NumeroDocumento=@NumeroDocumento, Nombre=@Nombre,
    Nacimiento=@Nacimiento, Correo=@Correo, GeneroId=@GeneroId, Direccion=@Direccion, Telefono=@Telefono,
    Activo=@Activo, Actualizado=SYSUTCDATETIME()
WHERE Id=@Id;";
			using var cn = (SqlConnection)_factory.Create();
			await cn.OpenAsync();
			using var cmd = new SqlCommand(sql, cn);
			cmd.Parameters.AddWithValue("@Id", id);
			cmd.Parameters.AddWithValue("@TipoDocumentoId", p.TipoDocumentoId);
			cmd.Parameters.AddWithValue("@NumeroDocumento", p.NumeroDocumento);
			cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
			cmd.Parameters.AddWithValue("@Nacimiento", p.Nacimiento.ToDateTime(TimeOnly.MinValue));
			cmd.Parameters.AddWithValue("@Correo", p.Correo);
			cmd.Parameters.AddWithValue("@GeneroId", p.GeneroId);
			cmd.Parameters.AddWithValue("@Direccion", (object?)p.Direccion ?? DBNull.Value);
			cmd.Parameters.AddWithValue("@Telefono", (object?)p.Telefono ?? DBNull.Value);
			cmd.Parameters.AddWithValue("@Activo", p.Activo);
			var rows = await cmd.ExecuteNonQueryAsync();
			return rows > 0;
		}

		public async Task<bool> DeleteAsync(int id)
		{
			const string sql = "DELETE FROM Pacientes WHERE Id=@Id;";
			using var cn = (SqlConnection)_factory.Create();
			await cn.OpenAsync();
			using var cmd = new SqlCommand(sql, cn);
			cmd.Parameters.AddWithValue("@Id", id);
			var rows = await cmd.ExecuteNonQueryAsync();
			return rows > 0;
		}

		private static Paciente Map(IDataRecord r)
		{
			return new Paciente
			{
				Id = (int)r["Id"],
				TipoDocumentoId = (int)r["TipoDocumentoId"],
				NumeroDocumento = (string)r["NumeroDocumento"],
				Nombre = (string)r["Nombre"],
				Nacimiento = DateOnly.FromDateTime((DateTime)r["Nacimiento"]),
				Correo	 = (string)r["Correo"],
				GeneroId = (int)r["GeneroId"],
				Direccion = r["Direccion"] as string,
				Telefono = r["Telefono"] as string,
				Activo = (bool)r["Activo"],
				Creado = (DateTime)r["Creado"],
				Actualizado = r["Actualizado"] as DateTime?
			};
		}
	}
}
