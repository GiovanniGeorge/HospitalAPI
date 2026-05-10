using HospitalAPI.DTOs;
using HospitalAPI.Models;
using HospitalAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientRepository _repository;

        public PatientsController(IPatientRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPatients()
        {
            var patients = await _repository.GetAllPatientsAsync();
            var patientsDto = patients.Select(p => new PatientReadDto
            {
                Id = p.Id,
                Name = p.Name,
                Age = p.Age,
                Disease = p.Disease,
                IsDischarged = p.IsDischarged
            }).ToList();

            return Ok(patientsDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var patient = await _repository.GetPatientByIdAsync(id);
            if (patient == null) return NotFound("المريض مش موجود!");

            var patientDto = new PatientReadDto
            {
                Id = patient.Id,
                Name = patient.Name,
                Age = patient.Age,
                Disease = patient.Disease,
                IsDischarged = patient.IsDischarged
            };

            return Ok(patientDto);
        }

        [HttpPost]
        public async Task<IActionResult> AddNewPatient(PatientCreateDto dto)
        {
            var newPatient = new Patient
            {
                Name = dto.Name,
                Age = dto.Age,
                Disease = dto.Disease,
                IsDischarged = dto.IsDischarged
            };

            await _repository.AddPatientAsync(newPatient);

            var returnDto = new PatientReadDto
            {
                Id = newPatient.Id,
                Name = newPatient.Name,
                Age = newPatient.Age,
                Disease = newPatient.Disease,
                IsDischarged = newPatient.IsDischarged
            };

            return Ok(returnDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, PatientCreateDto dto)
        {
            var existingPatient = await _repository.GetPatientByIdAsync(id);
            if (existingPatient == null) return NotFound("المريض مش موجود!");

            existingPatient.Name = dto.Name;
            existingPatient.Age = dto.Age;
            existingPatient.Disease = dto.Disease;
            existingPatient.IsDischarged = dto.IsDischarged;

            await _repository.UpdatePatientAsync(existingPatient);

            return Ok("تم التعديل بنجاح");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            var existingPatient = await _repository.GetPatientByIdAsync(id);
            if (existingPatient == null) return NotFound("المريض مش موجود!");

            await _repository.DeletePatientAsync(id);

            return Ok("تم مسح المريض بنجاح");
        }
    }
}