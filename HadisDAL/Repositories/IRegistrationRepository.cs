using System;
using System.Collections.Generic;
using System.Text;
using HadisDAL.Models;

namespace HadisDAL.Repositories;

public interface IRegistrationRepository
{
    Task<IEnumerable<Registration>> GetAllRegistrations();
    Task<Registration?> GetRegistrationById(int id);
    Task<Registration> AddRegistration(Registration registration);
}
