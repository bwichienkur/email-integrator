using EDDY.IS.EmailMarketingIntegrator.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;
using System.Linq;
using EDDY.IS.EmailMarketingIntegrator.Core.Interfaces.Repositories;
using System.Data.SqlClient;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Repositories
{
    public class GenericRepository : IGenericRepository
    {
        private EMSContext _context;
        public GenericRepository(EMSContext context)
        {
            _context = context;
        }

        public VW_ExternalIntegrationLead GetExternalIntegrationLead(long leadId)
        {
            VW_ExternalIntegrationLead lead = (from l in _context.VW_ExternalIntegrationLeads
                                                where l.LeadId == leadId
                                                select l).FirstOrDefault();

            return lead;
        }

        public dynamic GetDynamicSPResult(string commandText, int emsLeadId)
        {
            dynamic result = null;
            var connection = _context.Database.GetDbConnection();

            if (connection.State != System.Data.ConnectionState.Open)
                connection.Open();

            using (var command = connection.CreateCommand())
            {
                command.CommandText = commandText;
                command.Connection = connection;
                command.CommandType = System.Data.CommandType.StoredProcedure;

                var p = new Microsoft.Data.SqlClient.SqlParameter("@leadId", System.Data.SqlDbType.Int);
                p.Value = emsLeadId;
                command.Parameters.Add(p);

                using (var dataReader = command.ExecuteReader())
                {
                    // List for column names
                    var names = new List<string>();

                    if (dataReader.HasRows)
                    {
                        // Add column names to list
                        for (var i = 0; i < dataReader.VisibleFieldCount; i++)
                        {
                            names.Add(dataReader.GetName(i));
                        }

                        while (dataReader.Read())
                        {
                            // Create the dynamic result for each row
                            var row = new ExpandoObject() as IDictionary<string, object>;

                            foreach (var name in names)
                            {
                                row.Add(name, dataReader[name]);
                            }

                            result = (ExpandoObject)row;
                        }
                    }
                }
            }

            return result;
        }
    }
}
