using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Models.Requests
{
    public class SubmitAnswerRequest
    {
        public int CompetencyId { get; set; }
        public string AnswerText { get; set; } = string.Empty;
    }
}
