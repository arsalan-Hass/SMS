using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.Account
{
    public class ChequeBook
    {
        public Entity.ChequeBookIssue ChequeBookIssues { get; set; }
        public string AccountTitle { get; set; }
        public string AccountBalance { get; set; }
        public bool CheckPoint { get; set; }

    }
}
