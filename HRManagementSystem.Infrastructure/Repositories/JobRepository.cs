using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRManagementSystem.Domain.Entities;
using HRManagementSystem.Infrastructure.Data;

namespace HRManagementSystem.Infrastructure.Repositories
{
    public class JobRepository : GeneralRepository<Job>
    {
        public JobRepository(Context context) : base(context) { }
    }
}
