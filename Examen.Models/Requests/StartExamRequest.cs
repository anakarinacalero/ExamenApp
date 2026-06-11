using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Models.Requests
{
    public class StartExamRequest
    {
        public int UserId { get; set; }
        public int Cantidad { get; set; }
    }
}
