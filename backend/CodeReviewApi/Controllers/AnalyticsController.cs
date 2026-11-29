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
                    .Include(s => s.TestResults)
                    .ToListAsync();

                if (!submissions.Any())
                    return Ok(new List<WeakAreaDto>());

                var overallAverage = submissions.Average(s => (double)s.Score);

                // Analyze performance across the core C# topics, including Check All breakdowns
                var coreTopics = new[] { "OOP", "Collections", "LINQ", "Exception Handling", "Async Programming" };
                var topicScores = new Dictionary<string, List<double>>(StringComparer.OrdinalIgnoreCase);
                foreach (var t in coreTopics) topicScores[t] = new List<double>();

                foreach (var sub in submissions)
                {
                    if (string.Equals(sub.Topic, "Check All", StringComparison.OrdinalIgnoreCase))
                    {
                        // Extract topic breakdown from test results
                        foreach (var t in coreTopics)
                        {
                            string prefix = t == "Exception Handling" ? "Exception" : t;
                            var testsForTopic = sub.TestResults
                                .Where(tr => tr.TestCaseName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                                .ToList();

                            if (testsForTopic.Any())
                            {
                                double topicScore = (double)testsForTopic.Count(tr => tr.IsPassed) / testsForTopic.Count * 100;
                                topicScores[t].Add(topicScore);
                            }
                        }
                    }
                    else if (topicScores.ContainsKey(sub.Topic))
                    {
                        topicScores[sub.Topic].Add(sub.Score);
                    }
                }

                var weakAreas = topicScores
                    .Where(kvp => kvp.Value.Any())
                    .Select(g => new WeakAreaDto
                    {
                        Topic = g.Key,
                        AverageScore = Math.Round(g.Value.Average(), 2)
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
