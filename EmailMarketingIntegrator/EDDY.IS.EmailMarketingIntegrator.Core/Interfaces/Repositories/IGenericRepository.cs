using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories
{
    public interface IGenericRepository
    {
        dynamic GetDynamicSPResult(string commandText,int emsLeadId);
    }
}
