using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRManagementSystem.Application.Interfaces;
using HRManagementSystem.Domain.Entities;
using HRManagementSystem.Infrastructure.Data;

namespace HRManagementSystem.Infrastructure.Repositories
{
    public class EmployeeRepository :GeneralRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(Context context) : base(context)
        {

        }

    }
}
