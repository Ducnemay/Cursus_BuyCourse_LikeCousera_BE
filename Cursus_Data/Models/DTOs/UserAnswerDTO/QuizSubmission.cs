using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.UserAnswerDTO
{
    public class QuizSubmission
    {
        public int quizId { get; set; }
        public List<ICollection<UserAnswerDTO>> UserAnswers { get; set; }
    }
}
