using HospitalAPI.Models;

namespace HospitalAPI.Repositories
{
	public interface IPacienteRepositorio
	{
		Task<int> CreateAsync(Paciente p);
		Task<IEnumerable<Paciente>> GetAllAsync();
		Task<Paciente?> GetByIdAsync(int id);
		Task<bool> UpdateAsync(int id, Paciente p);
		Task<bool> DeleteAsync(int id);
	}
}
