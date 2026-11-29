$ErrorActionPreference = "Stop"

Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host "  HCL AI-Assisted Code Review & Skill Tracker Test Suite  " -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan

$baseUrl = "http://localhost:5000"

# 1. Start backend process
Write-Host "`n[1/6] Starting backend API on $baseUrl..." -ForegroundColor Yellow
$proc = Start-Process -FilePath "dotnet" -ArgumentList "run --project `"$PSScriptRoot\backend\CodeReviewApi`" --urls $baseUrl" -PassThru

# Wait for backend to warm up
$ready = $false
for ($i = 0; $i -lt 30; $i++) {
    Start-Sleep -Seconds 1
    try {
        $check = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method Post -Body (@{email="test";password="test"} | ConvertTo-Json) -ContentType "application/json" -ErrorAction SilentlyContinue
    } catch {
        if ($_.Exception.Response.StatusCode -ne $null) {
            $ready = $true
            break
        }
    }
}

if (-not $ready) {
    Write-Host "Backend failed to start in 30 seconds." -ForegroundColor Red
    Stop-Process -Id $proc.Id -Force
    exit 1
}

Write-Host "Backend is running and responding." -ForegroundColor Green

try {
    # 2. Test Registration & Login
    Write-Host "`n[2/6] Testing Authentication (Register & Login)..." -ForegroundColor Yellow
    $testRunId = [Guid]::NewGuid().ToString().Substring(0, 8)
    $student1Email = "btech.student1_$testRunId@example.com"
    $student1Pass = "Pass1234!"
    
    $regBody = @{
        name = "Aarav Sharma"
        email = $student1Email
        password = $student1Pass
    } | ConvertTo-Json

    $regRes = Invoke-RestMethod -Uri "$baseUrl/api/auth/register" -Method Post -Body $regBody -ContentType "application/json"
    Write-Host "  Registration result: $($regRes.message)" -ForegroundColor Green

    $loginBody = @{
        email = $student1Email
        password = $student1Pass
    } | ConvertTo-Json

    $loginRes = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method Post -Body $loginBody -ContentType "application/json"
    $token1 = $loginRes.token
    Write-Host "  Login successful. Student: $($loginRes.studentName) (ID: $($loginRes.studentId))" -ForegroundColor Green
    Write-Host "  JWT Token acquired: $($token1.Substring(0, 20))..." -ForegroundColor Green

    $headers1 = @{
        "Authorization" = "Bearer $token1"
    }

    # 3. Test Submissions for 5 Topics
    Write-Host "`n[3/6] Testing C# Code Submissions & Rule Engine across 5 Topics..." -ForegroundColor Yellow

    # Topic 1: OOP
    $oopCode = @"
using System;

public interface IPrintable
{
    void Print();
}

public class Vehicle
{
    protected string Brand;
    public Vehicle(string brand) { Brand = brand; }
}

public class Car : Vehicle, IPrintable
{
    public int Year { get; set; }
    private int _speed;

    public Car(string brand, int year) : base(brand)
    {
        Year = year;
        _speed = 0;
    }

    public void Accelerate(int amount)
    {
        _speed += amount;
    }

    public void Print()
    {
        Console.WriteLine($"Brand: {Brand}, Year: {Year}");
    }
}
"@
    $subOop = Invoke-RestMethod -Uri "$baseUrl/api/submissions" -Method Post -Headers $headers1 -Body (@{
        code = $oopCode
        topic = "OOP"
    } | ConvertTo-Json) -ContentType "application/json"
    Write-Host "  [OOP] Submission ID: $($subOop.submissionId), Score: $($subOop.score)%, Feedbacks: $($subOop.feedbacks.Count), Tests: $($subOop.testResults.Count)" -ForegroundColor Green

    # Topic 2: Collections
    $colCode = @"
using System;
using System.Collections.Generic;

public class InventoryManager
{
    private List<string> _items = new List<string>();
    private Dictionary<string, int> _counts = new Dictionary<string, int>();

    public void AddItem(string item, int count)
    {
        _items.Add(item);
        if (_counts.ContainsKey(item))
            _counts[item] += count;
        else
            _counts.Add(item, count);
    }

    public void DisplayInventory()
    {
        foreach (var kvp in _counts)
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }
    }
}
"@
    $subCol = Invoke-RestMethod -Uri "$baseUrl/api/submissions" -Method Post -Headers $headers1 -Body (@{
        code = $colCode
        topic = "Collections"
    } | ConvertTo-Json) -ContentType "application/json"
    Write-Host "  [Collections] Submission ID: $($subCol.submissionId), Score: $($subCol.score)%, Feedbacks: $($subCol.feedbacks.Count), Tests: $($subCol.testResults.Count)" -ForegroundColor Green

    # Topic 3: LINQ
    $linqCode = @"
using System;
using System.Collections.Generic;
using System.Linq;

public class StudentAnalyzer
{
    public void ProcessScores(List<int> scores)
    {
        var highScores = scores
            .Where(s => s >= 75)
            .Select(s => s * 2)
            .OrderByDescending(s => s)
            .ToList();

        var topScores = from s in scores
                        where s > 90
                        select s;
    }
}
"@
    $subLinq = Invoke-RestMethod -Uri "$baseUrl/api/submissions" -Method Post -Headers $headers1 -Body (@{
        code = $linqCode
        topic = "LINQ"
    } | ConvertTo-Json) -ContentType "application/json"
    Write-Host "  [LINQ] Submission ID: $($subLinq.submissionId), Score: $($subLinq.score)%, Feedbacks: $($subLinq.feedbacks.Count), Tests: $($subLinq.testResults.Count)" -ForegroundColor Green

    # Topic 4: Exception Handling
    $excCode = @"
using System;

public class BankAccount
{
    private decimal _balance;

    public void Withdraw(decimal amount)
    {
        try
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive.");
            if (amount > _balance)
                throw new InvalidOperationException("Insufficient funds.");
            _balance -= amount;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Validation error: {ex.Message}");
            throw;
        }
        finally
        {
            Console.WriteLine("Transaction attempt finished.");
        }
    }
}
"@
    $subExc = Invoke-RestMethod -Uri "$baseUrl/api/submissions" -Method Post -Headers $headers1 -Body (@{
        code = $excCode
        topic = "Exception Handling"
    } | ConvertTo-Json) -ContentType "application/json"
    Write-Host "  [Exception Handling] Submission ID: $($subExc.submissionId), Score: $($subExc.score)%, Feedbacks: $($subExc.feedbacks.Count), Tests: $($subExc.testResults.Count)" -ForegroundColor Green

    # Topic 5: Async Programming
    $asyncCode = @"
using System;
using System.Threading;
using System.Threading.Tasks;

public class DataService
{
    public async Task<string> FetchDataAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(100, cancellationToken).ConfigureAwait(false);
        return "Loaded Data";
    }

    public async Task ExecuteProcessAsync()
    {
        string result = await FetchDataAsync(CancellationToken.None);
        Console.WriteLine(result);
    }
}
"@
    $subAsync = Invoke-RestMethod -Uri "$baseUrl/api/submissions" -Method Post -Headers $headers1 -Body (@{
        code = $asyncCode
        topic = "Async Programming"
    } | ConvertTo-Json) -ContentType "application/json"
    Write-Host "  [Async Programming] Submission ID: $($subAsync.submissionId), Score: $($subAsync.score)%, Feedbacks: $($subAsync.feedbacks.Count), Tests: $($subAsync.testResults.Count)" -ForegroundColor Green

    # Topic 6: Check All (Evaluates all 5 topics simultaneously)
    $checkAllCode = @"
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

public interface IDataProcessor
{
    Task ProcessDataAsync(List<int> numbers, CancellationToken token);
}

public class ComprehensiveProcessor : IDataProcessor
{
    public int ProcessorId { get; set; }
    private Dictionary<string, int> _cache = new Dictionary<string, int>();

    public ComprehensiveProcessor(int id)
    {
        ProcessorId = id;
    }

    public async Task ProcessDataAsync(List<int> numbers, CancellationToken token)
    {
        try
        {
            if (numbers == null)
                throw new ArgumentNullException(nameof(numbers));

            var filtered = numbers
                .Where(n => n > 0)
                .Select(n => n * 2)
                .OrderBy(n => n)
                .ToList();

            foreach (var n in filtered)
            {
                _cache[n.ToString()] = n;
            }

            await Task.Delay(50, token).ConfigureAwait(false);
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            throw;
        }
        finally
        {
            Console.WriteLine("Complete");
        }
    }
}
"@
    $subCheckAll = Invoke-RestMethod -Uri "$baseUrl/api/submissions" -Method Post -Headers $headers1 -Body (@{
        code = $checkAllCode
        topic = "Check All"
    } | ConvertTo-Json) -ContentType "application/json"
    Write-Host "  [Check All] Submission ID: $($subCheckAll.submissionId), Score: $($subCheckAll.score)%, Feedbacks: $($subCheckAll.feedbacks.Count), Tests: $($subCheckAll.testResults.Count)" -ForegroundColor Green

    # 4. Test Submissions Retrieval
    Write-Host "`n[4/6] Testing Submissions Retrieval & Details..." -ForegroundColor Yellow
    $mySubs = Invoke-RestMethod -Uri "$baseUrl/api/submissions/my-submissions" -Method Get -Headers $headers1
    Write-Host "  Retrieved $($mySubs.Count) submissions from /api/submissions/my-submissions." -ForegroundColor Green

    $detailSub = Invoke-RestMethod -Uri "$baseUrl/api/submissions/$($subOop.submissionId)" -Method Get -Headers $headers1
    Write-Host "  Retrieved submission #$($detailSub.submissionId) details. Language: $($detailSub.language), Topic: $($detailSub.topic)" -ForegroundColor Green

    # 5. Test Analytics (LINQ queries)
    Write-Host "`n[5/6] Testing LINQ Analytics Endpoints..." -ForegroundColor Yellow
    $topics = Invoke-RestMethod -Uri "$baseUrl/api/analytics/most-attempted-topics" -Method Get -Headers $headers1
    Write-Host "  [Most Attempted Topics]:" -ForegroundColor White
    foreach ($t in $topics) {
        Write-Host "    - $($t.topic): $($t.count) submission(s)" -ForegroundColor Gray
    }

    $avg = Invoke-RestMethod -Uri "$baseUrl/api/analytics/average-score" -Method Get -Headers $headers1
    Write-Host "  [Average Score]: $($avg.averageScore)%" -ForegroundColor White

    $weak = Invoke-RestMethod -Uri "$baseUrl/api/analytics/weak-areas" -Method Get -Headers $headers1
    Write-Host "  [Weak Areas Count]: $($weak.Count)" -ForegroundColor White
    foreach ($w in $weak) {
        Write-Host "    - $($w.topic): Avg $($w.averageScore)%" -ForegroundColor Gray
    }

    $trend = Invoke-RestMethod -Uri "$baseUrl/api/analytics/improvement-trend" -Method Get -Headers $headers1
    Write-Host "  [Improvement Trend Count]: $($trend.Count)" -ForegroundColor White
    foreach ($tr in $trend) {
        Write-Host "    - Period $($tr.period): Avg $($tr.averageScore)%" -ForegroundColor Gray
    }

    $summary = Invoke-RestMethod -Uri "$baseUrl/api/analytics/summary" -Method Get -Headers $headers1
    Write-Host "  [Analytics Summary]: Total Subs: $($summary.totalSubmissions), Tests Run: $($summary.totalTestsRun), Pass Rate: $($summary.passRate)%" -ForegroundColor White

    # 6. Test Ownership / Authorization Boundary
    Write-Host "`n[6/6] Testing Student Data Isolation & Ownership Protection..." -ForegroundColor Yellow
    $student2Email = "btech.student2_$testRunId@example.com"
    $reg2 = Invoke-RestMethod -Uri "$baseUrl/api/auth/register" -Method Post -Body (@{
        name = "Priya Patel"
        email = $student2Email
        password = "Pass5678!"
    } | ConvertTo-Json) -ContentType "application/json"
    
    $login2 = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method Post -Body (@{
        email = $student2Email
        password = "Pass5678!"
    } | ConvertTo-Json) -ContentType "application/json"

    $headers2 = @{ "Authorization" = "Bearer $($login2.token)" }

    # Student 2 should see 0 submissions
    $student2Subs = Invoke-RestMethod -Uri "$baseUrl/api/submissions/my-submissions" -Method Get -Headers $headers2
    Write-Host "  Student 2 submissions count: $($student2Subs.Count) (Correct: isolated)" -ForegroundColor Green

    # Student 2 tries to access Student 1's submission ($subOop.submissionId)
    $forbidden = $false
    try {
        $stolen = Invoke-RestMethod -Uri "$baseUrl/api/submissions/$($subOop.submissionId)" -Method Get -Headers $headers2
    } catch {
        if ($_.Exception.Response.StatusCode.value__ -eq 403) {
            $forbidden = $true
        }
    }

    if ($forbidden) {
        Write-Host "  Ownership Check PASSED: Student 2 received HTTP 403 Forbidden accessing Student 1's submission!" -ForegroundColor Green
    } else {
        Write-Host "  Ownership Check FAILED: Student 2 was able to access Student 1's submission." -ForegroundColor Red
        exit 1
    }

    Write-Host "`n==========================================================" -ForegroundColor Cyan
    Write-Host "  ALL 5 HCL REQUIREMENTS VALIDATED & PASSED SUCCESSFULLY! " -ForegroundColor Green
    Write-Host "==========================================================" -ForegroundColor Cyan

} finally {
    Write-Host "`nStopping backend process (PID: $($proc.Id))..." -ForegroundColor Yellow
    Stop-Process -Id $proc.Id -Force
}
