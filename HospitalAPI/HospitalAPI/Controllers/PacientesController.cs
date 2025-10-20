
using HospitalAPI.DTOs;
using HospitalAPI.Models;
using HospitalAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PacientesController : ControllerBase
{
	private readonly IPacienteRepositorio _repo;
	public PacientesController(IPacienteRepositorio repo) => _repo = repo;

	[HttpPost]
	public async Task<IActionResult> Create([FromBody] PacienteCrearActualizarDto dto)
	{
		if (!ModelState.IsValid) return ValidationProblem(ModelState);
		var p = ToModel(dto);
		try
		{
			var id = await _repo.CreateAsync(p);
			var created = await _repo.GetByIdAsync(id);
			return CreatedAtAction(nameof(GetById), new { id }, created);
		}
		catch (Exception ex)
		{
			return BadRequest(new { message = "No se pudo crear el paciente.", detail = ex.Message });
		}
	}

	[HttpGet]
	public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());

	[HttpGet("{id:int}")]
	public async Task<IActionResult> GetById([FromRoute] int id)
		=> (await _repo.GetByIdAsync(id)) is { } p ? Ok(p) : NotFound();

	[HttpPut("{id:int}")]
	public async Task<IActionResult> Update([FromRoute] int id, [FromBody] PacienteCrearActualizarDto dto)
	{
		if (!ModelState.IsValid) return ValidationProblem(ModelState);
		if (await _repo.GetByIdAsync(id) is null) return NotFound();

		var ok = await _repo.UpdateAsync(id, ToModel(dto));
		if (!ok) return BadRequest(new { message = "No se actualizó el paciente." });
		return Ok(await _repo.GetByIdAsync(id));
	}

	[HttpDelete("{id:int}")]
	public async Task<IActionResult> Delete([FromRoute] int id)
	{
		if (await _repo.GetByIdAsync(id) is null) return NotFound();
		return await _repo.DeleteAsync(id) ? NoContent() : BadRequest(new { message = "No se eliminó el registro." });
	}

	private static Paciente ToModel(PacienteCrearActualizarDto d) => new()
	{
		TipoDocumentoId = d.TipoDocumentoId,
		NumeroDocumento = d.NumeroDocumento.Trim(),
		Nombre = d.Nombre.Trim(),
		Nacimiento = d.Nacimiento,
		Correo = d.Correo.Trim(),
		GeneroId = d.GeneroId,
		Direccion = d.Direccion?.Trim(),
		Telefono = d.Telefono?.Trim(),
		Activo = d.Activo
	};
}
