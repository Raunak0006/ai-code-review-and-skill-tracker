using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CodeReviewApi.Data;
using CodeReviewApi.DTOs;
using CodeReviewApi.Models;
using CodeReviewApi.Services;
using CodeReviewApi.Validators;

namespace CodeReviewApi.Controllers
{
    [Route("api/submissions")]
    [ApiController]
    [Authorize]
    public class SubmissionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly CodeEvaluationService _evaluationService;

        public SubmissionsController(AppDbContext context, CodeEvaluationService evaluationService)
        {
            _context = context;
            _evaluationService = evaluationService;
        }

        private int GetStudentId() => int.Parse(User.FindFirst("StudentId")!.Value);

        [HttpPost]
        public async Task<IActionResult> CreateSubmission([FromBody] SubmissionRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var validator = new SubmissionValidator();
                var (isValid, errorMessage) = validator.Validate(dto.Code, dto.Topic);
                if (!isValid)
                    return BadRequest(new { message = errorMessage });

                var normalizedTopic = validator.NormalizeTopic(dto.Topic);
                var studentId = GetStudentId();

                // Run code evaluation
                var reviewResult = _evaluationService.EvaluateSubmission(dto.Code, normalizedTopic);

                // Create submission
                var submission = new Submission
                {
                    StudentId = studentId,
                    Code = dto.Code,
                    Language = "C#",
                    Topic = normalizedTopic,
                    SubmissionDate = DateTime.UtcNow,
                    Score = reviewResult.Score
                };

                _context.Submissions.Add(submission);
                await _context.SaveChangesAsync();

                // Save test results
                foreach (var tr in reviewResult.TestResults)
                {
                    var testResult = new TestResult
                    {
                        SubmissionId = submission.SubmissionId,
                        TestCaseName = tr.TestCaseName,
                        ExpectedOutput = tr.ExpectedOutput,
                        ActualOutput = tr.ActualOutput,
                        IsPassed = tr.IsPassed
                    };
                    _context.TestResults.Add(testResult);
                }

                // Save feedback
                foreach (var fb in reviewResult.Feedbacks)
                {
                    var feedback = new Feedback
                    {
                        SubmissionId = submission.SubmissionId,
                        RuleName = fb.RuleName,
                        FeedbackMessage = fb.FeedbackMessage,
                        IsPassed = fb.IsPassed
                    };
                    _context.Feedbacks.Add(feedback);
                }

                await _context.SaveChangesAsync();

                // Build response
                var response = new SubmissionResponseDto
                {
                    SubmissionId = submission.SubmissionId,
                    Code = submission.Code,
                    Language = submission.Language,
                    Topic = submission.Topic,
                    SubmissionDate = submission.SubmissionDate,
                    Score = submission.Score,
                    TestResults = reviewResult.TestResults.Select(tr => new TestResultDto
                    {
                        TestCaseName = tr.TestCaseName,
                        ExpectedOutput = tr.ExpectedOutput,
                        ActualOutput = tr.ActualOutput,
                        IsPassed = tr.IsPassed
                    }).ToList(),
                    Feedbacks = reviewResult.Feedbacks.Select(fb => new FeedbackDto
                    {
                        RuleName = fb.RuleName,
                        FeedbackMessage = fb.FeedbackMessage,
                        IsPassed = fb.IsPassed
                    }).ToList()
                };

                return CreatedAtAction(nameof(GetSubmission), new { id = submission.SubmissionId }, response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing submission.", error = ex.Message });
            }
        }

        [HttpGet("my-submissions")]
        public async Task<IActionResult> GetMySubmissions()
        {
            try
            {
                var studentId = GetStudentId();
                var submissions = await _context.Submissions
                    .Where(s => s.StudentId == studentId)
                    .OrderByDescending(s => s.SubmissionDate)
                    .Select(s => new SubmissionListDto
                    {
                        SubmissionId = s.SubmissionId,
                        Language = s.Language,
                        Topic = s.Topic,
                        SubmissionDate = s.SubmissionDate,
                        Score = s.Score
                    })
                    .ToListAsync();

                return Ok(submissions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSubmission(int id)
        {
            try
            {
                var studentId = GetStudentId();
                var submission = await _context.Submissions
                    .Include(s => s.TestResults)
                    .Include(s => s.Feedbacks)
                    .FirstOrDefaultAsync(s => s.SubmissionId == id);

                if (submission == null)
                    return NotFound(new { message = "Submission not found." });

                // Ownership check
                if (submission.StudentId != studentId)
                    return StatusCode(403, new { message = "You do not have permission to view this submission." });

                var response = new SubmissionResponseDto
                {
                    SubmissionId = submission.SubmissionId,
                    Code = submission.Code,
                    Language = submission.Language,
                    Topic = submission.Topic,
                    SubmissionDate = submission.SubmissionDate,
                    Score = submission.Score,
                    TestResults = submission.TestResults.Select(tr => new TestResultDto
                    {
                        TestCaseName = tr.TestCaseName,
                        ExpectedOutput = tr.ExpectedOutput,
                        ActualOutput = tr.ActualOutput,
                        IsPassed = tr.IsPassed
                    }).ToList(),
                    Feedbacks = submission.Feedbacks.Select(fb => new FeedbackDto
                    {
                        RuleName = fb.RuleName,
                        FeedbackMessage = fb.FeedbackMessage,
                        IsPassed = fb.IsPassed
                    }).ToList()
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }
    }
}
