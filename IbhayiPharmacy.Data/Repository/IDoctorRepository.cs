using IbhayiPharmacy.Data.Models.PharmacyManager;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IDoctorRepository
    {
        Task<bool> AddDoctorAsync(Doctor doctor);
        Task<IEnumerable<Doctor>> GetAllDoctors();
        Task<bool> UpdateDoctorAsync(Doctor doctor);
        Task<Doctor?> GetDoctorByIdAsync(int id);
        Task<bool> DeleteDoctorAsync(int id);
        Task<int> CountDoctorsAsync();
        Task<IEnumerable<Doctor>> SearchAsync(string searchTerm);
        Task<Doctor?> GetByPracticeNumberAsync(string practiceNumber);
        Task<Doctor?> GetByEmailAsync(string email);
        Task<Doctor?> GetByContactNumber(string contactNumber);
        Task<IEnumerable<Doctor>> GetInactiveDoctorsAsync();
        Task<IEnumerable<Doctor>> SearchInactiveDoctorsAsync(string searchTerm);
        Task<bool> RestoreDoctorAsync(int doctorID);
    }
}