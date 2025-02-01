using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public enum TypeResultDecisionRoles
    {
        StringentAcceptance_StringentRejection = 0,
        SimpleAcceptance_SimpleRejection = 1,
        StringentAcceptance_RelaxedRejection = 2,
        RelaxedAcceptance_StringentRejection = 3,
        StringentAcceptance_SimpleRejection = 4,
        SimpleAcceptance_StringentRejection = 5
    }
}
