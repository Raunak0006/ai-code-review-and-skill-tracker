using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CodeReviewApi.Data;
using CodeReviewApi.DTOs;
using System.Globalization;

namespace CodeReviewApi.Controllers
{
    [Route("api/analytics")]
    [ApiController]
    [Authorize]
    public class AnalyticsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AnalyticsController(AppDbContext context)
        {
            _context = context;
        }

        private int GetStudentId() => int.Parse(User.FindFirst("StudentId")!.Value);

        [HttpGet("summary")]
        public async Task<IActionResult> GetAnalyticsSummary()
        {
            try
            {
                var studentId = GetStudentId();
                var submissions = await _context.Submissions
                    .Where(s => s.StudentId == studentId)
                    .Include(s => s.TestResults)
                    .ToListAsync();

                if (!submissions.Any())
                    return Ok(new { totalSubmissions = 0, totalTestsRun = 0, passedTests = 0, passRate = 0.0 });

                // Demonstrating SelectMany to aggregate all test results across submissions
                var allTests = submissions.SelectMany(s => s.TestResults).ToList();
                var totalTests = allTests.Count();
                var passedTests = allTests.Count(t => t.IsPassed);
                var passRate = totalTests > 0 ? Math.Round((double)passedTests / totalTests * 100, 2) : 0.0;

                return Ok(new
                {
                    totalSubmissions = submissions.Count(),
                    totalTestsRun = totalTests,
                    passedTests = passedTests,
                    passRate = passRate
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        [HttpGet("most-attempted-topics")]
        public async Task<IActionResult> GetMostAttemptedTopics()
        {
            try
            {
                var studentId = GetStudentId();

                var topics = await _context.Submissions
                    .Where(s => s.StudentId == studentId)
                    .GroupBy(s => s.Topic)
                    .Select(g => new TopicCountDto
                    {
                        Topic = g.Key,
                        Count = g.Count()
                    })
                    .OrderByDescending(t => t.Count)
                    .ToListAsync();

                return Ok(topics);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        [HttpGet("average-score")]
        public async Task<IActionResult> GetAverageScore()
        {
            try
            {
                var studentId = GetStudentId();

                var submissions = await _context.Submissions
                    .Where(s => s.StudentId == studentId)
                    .ToListAsync();

                if (!submissions.Any())
                    return Ok(new { averageScore = 0.0 });

                var averageScore = submissions.Average(s => (double)s.Score);

                return Ok(new { averageScore = Math.Round(averageScore, 2) });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        [HttpGet("weak-areas")]
        public async Task<IActionResult> GetWeakAreas()
        {
            try
            {
                var studentId = GetStudentId();

                var submissions = await _context.Submissions
                    .Where(s => s.StudentId == studentId)
                    .ToListAsync();

                if (!submissions.Any())
                    return Ok(new List<WeakAreaDto>());

                var overallAverage = submissions.Average(s => (double)s.Score);

                var weakAreas = submissions
                    .GroupBy(s => s.Topic)
                    .Select(g => new WeakAreaDto
                    {
                        Topic = g.Key,
                        AverageScore = Math.Round(g.Average(s => (double)s.Score), 2)
                    })
                    .Where(w => w.AverageScore < overallAverage)
                    .OrderBy(w => w.AverageScore)
                    .ToList();

                return Ok(weakAreas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        [HttpGet("improvement-trend")]
        public async Task<IActionResult> GetImprovementTrend()
        {
            try
            {
                var studentId = GetStudentId();

                var submissions = await _context.Submissions
                    .Where(s => s.StudentId == studentId)
                    .OrderBy(s => s.SubmissionDate)
                    .ToListAsync();

                if (!submissions.Any())
                    return Ok(new List<ImprovementTrendDto>());

                var trend = submissions
                    .GroupBy(s =>
                    {
                        var cal = CultureInfo.InvariantCulture.Calendar;
                        var week = cal.GetWeekOfYear(s.SubmissionDate, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
                        return $"{s.SubmissionDate.Year}-W{week:D2}";
                    })
                    .Select(g => new ImprovementTrendDto
                    {
                        Period = g.Key,
                        AverageScore = Math.Round(g.Average(s => (double)s.Score), 2)
                    })
                    .OrderBy(t => t.Period)
                    .ToList();

                return Ok(trend);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }
    }
}
