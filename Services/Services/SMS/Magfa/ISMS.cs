using Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Services.SMS.Magfa
{
   public interface ISMS:IScopedDependency
    {
       string send(string number, string message);
    }
}
