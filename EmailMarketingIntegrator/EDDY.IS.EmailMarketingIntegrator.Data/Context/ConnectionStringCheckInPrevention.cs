using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Context
{
    public partial class EMSContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // This overridden method is only required in order to generate a compiler error after scaffold.
            // To solve the error delete the 'OnConfiguring' method in the generated dbcontext (EMSContext.cs).
        }
    }

    //partial class NexusContext
    //{
    //    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //    {
    //        // This overridden method is only required in order to generate a compiler error after scaffold.
    //        // To solve the error delete the 'OnConfiguring' method in the generated dbcontext (NexusContext.cs).
    //    }
    //}
}
