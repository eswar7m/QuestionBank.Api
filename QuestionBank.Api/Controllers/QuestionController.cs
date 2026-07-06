using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuestionBank.Api.Models;
using System.Collections.Concurrent;

namespace QuestionBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionController : ControllerBase
    {
        private static ConcurrentDictionary<int, Question> _questions = new();
        private static int _nextId;

        [HttpPost]
        public IActionResult AddQuestion([FromBody] QuestionRequest request)
        {
            throw new NotImplementedException();
        }

        [HttpGet]
        public IActionResult GetAllQuestions()
        {
            throw new NotImplementedException();
        }

        [HttpGet("{id}")]
        public IActionResult GetQuestionById(int id)
        {
            throw new NotImplementedException();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteQuestion(int id)
        {
            throw new NotImplementedException();
        }
    }
}
