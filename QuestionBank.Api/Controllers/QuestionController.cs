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
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);
            _nextId = Interlocked.Increment(ref _nextId);
            Question question = new Question()
            {
                Id = _nextId,
                Title = request.Title,
                Options = request.Options,
                CorrectAnswer = request.CorrectAnswer,
            };
            _questions.TryAdd(question.Id, question);
            return CreatedAtAction(nameof(GetQuestionById), new { id = question.Id }, question);
        }

        [HttpGet]
        public IActionResult GetAllQuestions()
        {
            var questions = _questions.Values.ToList();
            return Ok(questions);
        }

        [HttpGet("{id}")]
        public IActionResult GetQuestionById(int id)
        {
            if (_questions.TryGetValue(id, out var question))
            {
                return Ok(question);
            }
            return NotFound();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteQuestion(int id)
        {
            if (_questions.TryRemove(id, out var question))
            {
                return NoContent();
            }
            return NotFound();
        }
    }
}
