import sys
import os
from reportlab.lib.pagesizes import letter
from reportlab.lib import colors
from reportlab.lib.units import inch
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.platypus import (
    SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, PageBreak, KeepTogether, HRFlowable
)
from reportlab.pdfgen import canvas

class NumberedCanvas(canvas.Canvas):
    def __init__(self, *args, **kwargs):
        super().__init__(*args, **kwargs)
        self._saved_page_states = []

    def showPage(self):
        self._saved_page_states.append(dict(self.__dict__))
        self._startPage()

    def save(self):
        num_pages = len(self._saved_page_states)
        for state in self._saved_page_states:
            self.__dict__.update(state)
            self.draw_page_decorations(num_pages)
            super().showPage()
        super().save()

    def draw_page_decorations(self, page_count):
        if self._pageNumber == 1:
            return  # Suppress headers/footers on title page
        
        self.saveState()
        self.setFont("Helvetica", 8)
        self.setFillColor(colors.HexColor("#64748B"))
        
        # Header
        self.drawString(54, letter[1] - 36, "HCL Technologies — AI-Assisted Code Review and Skill Tracker")
        self.setStrokeColor(colors.HexColor("#E2E8F0"))
        self.setLineWidth(0.5)
        self.line(54, letter[1] - 42, letter[0] - 54, letter[1] - 42)
        
        # Footer
        page_str = f"Page {self._pageNumber} of {page_count}"
        self.drawRightString(letter[0] - 54, 36, page_str)
        self.drawString(54, 36, "Confidential — Project Technical Documentation")
        self.line(54, 46, letter[0] - 54, 46)
        
        self.restoreState()

def build_pdf(filename="Project_Documentation.pdf"):
    doc = SimpleDocTemplate(
        filename,
        pagesize=letter,
        leftMargin=54,
        rightMargin=54,
        topMargin=54,
        bottomMargin=54
    )

    styles = getSampleStyleSheet()

    # Custom styles
    title_style = ParagraphStyle(
        'DocTitle',
        parent=styles['Normal'],
        fontName='Helvetica-Bold',
        fontSize=24,
        leading=28,
        textColor=colors.HexColor('#0F172A'),
        alignment=0,
        spaceAfter=12
    )

    subtitle_style = ParagraphStyle(
        'DocSubTitle',
        parent=styles['Normal'],
        fontName='Helvetica',
        fontSize=12,
        leading=16,
        textColor=colors.HexColor('#2563EB'),
        spaceAfter=20
    )

    h1_style = ParagraphStyle(
        'SectionH1',
        parent=styles['Normal'],
        fontName='Helvetica-Bold',
        fontSize=15,
        leading=19,
        textColor=colors.HexColor('#0F172A'),
        spaceBefore=14,
        spaceAfter=8,
        keepWithNext=True
    )

    h2_style = ParagraphStyle(
        'SectionH2',
        parent=styles['Normal'],
        fontName='Helvetica-Bold',
        fontSize=11,
        leading=15,
        textColor=colors.HexColor('#1E293B'),
        spaceBefore=10,
        spaceAfter=4,
        keepWithNext=True
    )

    body_style = ParagraphStyle(
        'DocBody',
        parent=styles['Normal'],
        fontName='Helvetica',
        fontSize=9,
        leading=13.5,
        textColor=colors.HexColor('#334155'),
        spaceAfter=6
    )

    bullet_style = ParagraphStyle(
        'DocBullet',
        parent=styles['Normal'],
        fontName='Helvetica',
        fontSize=8.5,
        leading=12.5,
        textColor=colors.HexColor('#334155'),
        leftIndent=15,
        spaceAfter=4
    )

    code_style = ParagraphStyle(
        'DocCode',
        parent=styles['Normal'],
        fontName='Courier',
        fontSize=7.5,
        leading=10.5,
        textColor=colors.HexColor('#0F172A'),
        backColor=colors.HexColor('#F8FAFC'),
        borderColor=colors.HexColor('#E2E8F0'),
        borderWidth=0.5,
        borderPadding=6,
        spaceBefore=4,
        spaceAfter=6
    )

    table_header_style = ParagraphStyle(
        'TableHeader',
        parent=styles['Normal'],
        fontName='Helvetica-Bold',
        fontSize=8.5,
        leading=11,
        textColor=colors.white
    )

    table_cell_style = ParagraphStyle(
        'TableCell',
        parent=styles['Normal'],
        fontName='Helvetica',
        fontSize=8,
        leading=11,
        textColor=colors.HexColor('#1E293B')
    )

    story = []

    # ==========================
    # TITLE & METADATA
    # ==========================
    story.append(Spacer(1, 15))
    story.append(Paragraph("AI-Assisted Code Review & Skill Tracker", title_style))
    story.append(Paragraph("Complete Technical Project Documentation & Architectural Blueprint", subtitle_style))
    story.append(HRFlowable(width="100%", thickness=1.5, color=colors.HexColor("#2563EB"), spaceAfter=15))

    meta_data = [
        [Paragraph("<b>Project Specification:</b>", table_cell_style), Paragraph("HCL Technologies B.Tech Training Capstone", table_cell_style)],
        [Paragraph("<b>Author / GitHub User:</b>", table_cell_style), Paragraph("Raunak0006", table_cell_style)],
        [Paragraph("<b>Repository:</b>", table_cell_style), Paragraph("github.com/Raunak0006/ai-code-review-and-skill-tracker", table_cell_style)],
        [Paragraph("<b>Live Demo Deployment:</b>", table_cell_style), Paragraph("raunak0006.github.io/ai-code-review-and-skill-tracker/", table_cell_style)],
        [Paragraph("<b>Tech Stack:</b>", table_cell_style), Paragraph("React 19, C# 13, ASP.NET Core (.NET 10.0), EF Core, SQLite, Roslyn AST, Recharts", table_cell_style)],
    ]
    meta_table = Table(meta_data, colWidths=[150, 354])
    meta_table.setStyle(TableStyle([
        ('BACKGROUND', (0,0), (-1,-1), colors.HexColor('#F8FAFC')),
        ('PADDING', (0,0), (-1,-1), 5),
        ('BOX', (0,0), (-1,-1), 0.5, colors.HexColor('#E2E8F0')),
        ('VALIGN', (0,0), (-1,-1), 'MIDDLE'),
    ]))
    story.append(meta_table)
    story.append(Spacer(1, 15))

    # ==========================
    # 1. PROJECT OBJECTIVE & PROBLEM STATEMENT
    # ==========================
    story.append(Paragraph("1. Project Objective & HCL Problem Statement", h1_style))
    story.append(Paragraph(
        "<b>The Challenge:</b> In contemporary software engineering curricula, students learning C# often lack real-time, deterministic feedback on whether their solutions follow standard architectural principles (encapsulation, abstraction, async patterns) and runtime safety practices (robust exception handling, defensive collection iteration). Traditional manual grading is slow and cannot provide instantaneous diagnostics across different curriculum topics.",
        body_style
    ))
    story.append(Paragraph(
        "<b>The Solution:</b> Develop a decoupled, web-based system where B.Tech students can submit C# solutions via a modern web interface, receive instantaneous, rule-based feedback without relying on flaky third-party external AI APIs, and track their long-term programming proficiency using real SQL analytics.",
        body_style
    ))
    story.append(Paragraph("<b>Core Requirements explicitly demanded by HCL Technologies:</b>", body_style))
    story.append(Paragraph("• <b>Requirement 1:</b> Code Submission through REST API with size limits (max 10,000 characters) and strict validation.", bullet_style))
    story.append(Paragraph("• <b>Requirement 2:</b> Persistent relational database storage for students, submissions, test results, and feedback.", bullet_style))
    story.append(Paragraph("• <b>Requirement 3:</b> Pluggable C# Rule Engine strictly demonstrating Classes, Records, Generics, and Delegates with Roslyn AST parsing across 5 core topics (OOP, Collections, LINQ, Exception Handling, Async Programming) plus 'Check All'.", bullet_style))
    story.append(Paragraph("• <b>Requirement 4:</b> Performance analytics generated using real LINQ database queries (Where, GroupBy, Select, SelectMany, Count, Average, OrderBy, OrderByDescending).", bullet_style))
    story.append(Paragraph("• <b>Requirement 5:</b> Secure JWT authentication ensuring students can only access their own submissions (horizontal privilege escalation defense returning HTTP 403 Forbidden).", bullet_style))

    # ==========================
    # 2. TECHNOLOGY STACK ANALYSIS
    # ==========================
    story.append(Spacer(1, 10))
    story.append(Paragraph("2. Technology Stack & Why Each is Used", h1_style))

    tech_data = [
        [Paragraph("<b>Component</b>", table_header_style), Paragraph("<b>Technology</b>", table_header_style), Paragraph("<b>Why & How It Is Used</b>", table_header_style)],
        [
            Paragraph("Frontend Framework", table_cell_style),
            Paragraph("React 19 + Vite", table_cell_style),
            Paragraph("Provides a reactive, component-driven Single Page Application (SPA) with lightning-fast Hot Module Replacement (HMR). Ensures clean separation from backend business logic.", table_cell_style)
        ],
        [
            Paragraph("Frontend Routing", table_cell_style),
            Paragraph("React Router v7 (HashRouter)", table_cell_style),
            Paragraph("Client-side routing with HashRouter ensures that page refreshes on subroutes (/dashboard, /submit, /history) load seamlessly on GitHub Pages without 404 routing errors.", table_cell_style)
        ],
        [
            Paragraph("API Client", table_cell_style),
            Paragraph("Axios with Interceptors", table_cell_style),
            Paragraph("Centralized HTTP service that intercepts outgoing requests to inject JWT Bearer headers and gracefully handles offline/demo fallback modes.", table_cell_style)
        ],
        [
            Paragraph("Analytics Visuals", table_cell_style),
            Paragraph("Recharts", table_cell_style),
            Paragraph("Declarative charting library rendering responsive BarCharts for topic distribution and weak areas, and LineCharts for weekly score trends.", table_cell_style)
        ],
        [
            Paragraph("Backend Framework", table_cell_style),
            Paragraph("ASP.NET Core Web API (.NET 10.0)", table_cell_style),
            Paragraph("High-performance cross-platform RESTful backend exposing clean HTTP endpoints, asynchronous request pipelines, and dependency injection.", table_cell_style)
        ],
        [
            Paragraph("Code Analysis", table_cell_style),
            Paragraph("Roslyn (Microsoft.CodeAnalysis.CSharp)", table_cell_style),
            Paragraph("Compiles student code into an Abstract Syntax Tree (AST) to evaluate syntax nodes, token kinds, and structural patterns deterministically without executing unverified code.", table_cell_style)
        ],
        [
            Paragraph("ORM & Database", table_cell_style),
            Paragraph("EF Core + SQLite / SQL Server", table_cell_style),
            Paragraph("Maps C# entities to relational tables with Fluent API relationships. SQLite allows zero-config portability while supporting full EF Core migrations.", table_cell_style)
        ],
        [
            Paragraph("Security & Auth", table_cell_style),
            Paragraph("JWT + BCrypt.Net", table_cell_style),
            Paragraph("BCrypt hashes passwords with random salt. Signed JWT bearer tokens with 24h expiration authenticate student sessions via HTTP headers.", table_cell_style)
        ]
    ]

    tech_table = Table(tech_data, colWidths=[100, 110, 294])
    tech_table.setStyle(TableStyle([
        ('BACKGROUND', (0,0), (-1,0), colors.HexColor('#1E293B')),
        ('PADDING', (0,0), (-1,-1), 4),
        ('GRID', (0,0), (-1,-1), 0.5, colors.HexColor('#CBD5E1')),
        ('VALIGN', (0,0), (-1,-1), 'TOP'),
        ('ROWBACKGROUNDS', (0,1), (-1,-1), [colors.white, colors.HexColor('#F8FAFC')]),
    ]))
    story.append(tech_table)

    # ==========================
    # 3. DATABASE DESIGN & ENTITY RELATIONSHIPS
    # ==========================
    story.append(Spacer(1, 10))
    story.append(Paragraph("3. Relational Database Modeling (SQL Server / SQLite)", h1_style))
    story.append(Paragraph(
        "The relational database schema is configured in <code>AppDbContext.cs</code> using Entity Framework Core Fluent API. It guarantees referential integrity, unique constraints, and cascading deletes across four primary tables:",
        body_style
    ))

    db_data = [
        [Paragraph("<b>Entity</b>", table_header_style), Paragraph("<b>Key Attributes</b>", table_header_style), Paragraph("<b>Relational Role & Foreign Keys</b>", table_header_style)],
        [
            Paragraph("Student", table_cell_style),
            Paragraph("StudentId (PK, int)<br/>Name (nvarchar)<br/>Email (nvarchar, Unique)<br/>PasswordHash (nvarchar)", table_cell_style),
            Paragraph("Parent entity. Has 1-to-Many relationship with Submissions. Cascade delete removes all student records upon deletion.", table_cell_style)
        ],
        [
            Paragraph("Submission", table_cell_style),
            Paragraph("SubmissionId (PK, int)<br/>StudentId (FK, int)<br/>Code (nvarchar max)<br/>Language (nvarchar)<br/>Topic (nvarchar)<br/>SubmissionDate (DateTime)<br/>Score (int)", table_cell_style),
            Paragraph("Child of Student. Has 1-to-Many relationships with TestResults and Feedbacks. Stores the overall score and metadata.", table_cell_style)
        ],
        [
            Paragraph("TestResult", table_cell_style),
            Paragraph("TestResultId (PK, int)<br/>SubmissionId (FK, int)<br/>TestCaseName (nvarchar)<br/>ExpectedOutput (nvarchar)<br/>ActualOutput (nvarchar)<br/>IsPassed (bool)", table_cell_style),
            Paragraph("Child of Submission. Represents individual test evaluations with expected vs actual output comparison.", table_cell_style)
        ],
        [
            Paragraph("Feedback", table_cell_style),
            Paragraph("FeedbackId (PK, int)<br/>SubmissionId (FK, int)<br/>RuleName (nvarchar)<br/>FeedbackMessage (nvarchar)<br/>IsPassed (bool)", table_cell_style),
            Paragraph("Child of Submission. Stores actionable diagnostics and suggestions generated by the C# Rule Engine.", table_cell_style)
        ],
    ]

    db_table = Table(db_data, colWidths=[80, 180, 244])
    db_table.setStyle(TableStyle([
        ('BACKGROUND', (0,0), (-1,0), colors.HexColor('#0F172A')),
        ('PADDING', (0,0), (-1,-1), 4),
        ('GRID', (0,0), (-1,-1), 0.5, colors.HexColor('#CBD5E1')),
        ('VALIGN', (0,0), (-1,-1), 'TOP'),
        ('ROWBACKGROUNDS', (0,1), (-1,-1), [colors.white, colors.HexColor('#F8FAFC')]),
    ]))
    story.append(db_table)

    # ==========================
    # 4. PLUGGABLE RULE ENGINE
    # ==========================
    story.append(PageBreak())
    story.append(Paragraph("4. Pluggable C# Rule Engine Architecture", h1_style))
    story.append(Paragraph(
        "To fulfill HCL's core requirement, the review engine was built strictly using Object-Oriented C# principles, demonstrating Classes, Records, Generics, and Delegates working together in an extensible pipeline:",
        body_style
    ))

    story.append(Paragraph("A. C# Classes", h2_style))
    story.append(Paragraph(
        "• <code>CodeReviewEngine</code>: Core orchestration class containing the delegate registry dictionary (<code>_ruleRegistry</code>). Registers rules dynamically per topic.<br/>"
        "• <code>CodeSubmission</code>: Class encapsulating the submitted code string, target topic, and language.<br/>"
        "• <code>OOPRule, CollectionsRule, LinqRule, ExceptionHandlingRule, AsyncProgrammingRule</code>: Specialized rule classes that parse Roslyn syntax trees and provide topic-specific evaluation delegates.<br/>"
        "• <code>CodeEvaluationService</code>: High-level application service orchestrating both delegate engine execution and generic evaluation services.",
        body_style
    ))

    story.append(Paragraph("B. C# Records (Immutable DTOs)", h2_style))
    story.append(Paragraph("Records are used for value-based equality and immutability during rule processing:", body_style))
    story.append(Paragraph("public record FeedbackResult(string RuleName, string FeedbackMessage, bool IsPassed);<br/>public record TestCaseResult(string TestCaseName, string ExpectedOutput, string ActualOutput, bool IsPassed);<br/>public record CodeReviewResult(int Score, List&lt;FeedbackResult&gt; Feedbacks, List&lt;TestCaseResult&gt; TestResults);", code_style))

    story.append(Paragraph("C. C# Generics", h2_style))
    story.append(Paragraph("Generic contracts decouple rule definitions from specific submission models:", body_style))
    story.append(Paragraph("public interface ICodeRule&lt;T&gt; where T : class<br/>{<br/>&nbsp;&nbsp;&nbsp;&nbsp;string RuleName { get; }<br/>&nbsp;&nbsp;&nbsp;&nbsp;FeedbackResult Evaluate(T submission);<br/>}<br/><br/>public class EvaluationService&lt;T&gt; where T : class<br/>{<br/>&nbsp;&nbsp;&nbsp;&nbsp;private readonly List&lt;ICodeRule&lt;T&gt;&gt; _rules = new();<br/>&nbsp;&nbsp;&nbsp;&nbsp;public void AddRule(ICodeRule&lt;T&gt; rule) =&gt; _rules.Add(rule);<br/>&nbsp;&nbsp;&nbsp;&nbsp;public List&lt;FeedbackResult&gt; RunAll(T input) =&gt; _rules.Select(r =&gt; r.Evaluate(input)).ToList();<br/>}", code_style))

    story.append(Paragraph("D. C# Delegates (Dynamic Rule Registry)", h2_style))
    story.append(Paragraph("A custom delegate signature allows any method taking code and returning a FeedbackResult to be plugged into the engine at runtime:", body_style))
    story.append(Paragraph("public delegate FeedbackResult CodeCheckDelegate(string code);<br/><br/>// Inside CodeReviewEngine:<br/>private readonly Dictionary&lt;string, List&lt;CodeCheckDelegate&gt;&gt; _ruleRegistry = new();<br/>public void RegisterRule(string topic, CodeCheckDelegate rule) { ... }", code_style))

    story.append(Paragraph("E. The 'Check All' Multi-Topic Aggregation", h2_style))
    story.append(Paragraph(
        "When a student chooses the <b>Check All</b> option, the engine invokes LINQ's <code>SelectMany()</code> across all registered topic delegates: <code>_ruleRegistry.Values.SelectMany(v =&gt; v).ToList()</code>. This executes all 24+ checks across OOP, Collections, LINQ, Exception Handling, and Async in a single pass, providing a 360-degree code review.",
        body_style
    ))

    # ==========================
    # 5. LINQ ANALYTICS ENGINE
    # ==========================
    story.append(Spacer(1, 10))
    story.append(Paragraph("5. LINQ Analytics Engine (Database-Driven)", h1_style))
    story.append(Paragraph(
        "All analytics are computed dynamically over SQL records using C# LINQ query methods. No hardcoded or dummy statistics exist in the backend:",
        body_style
    ))

    linq_data = [
        [Paragraph("<b>Metric</b>", table_header_style), Paragraph("<b>Endpoint</b>", table_header_style), Paragraph("<b>LINQ Methods & Implementation Logic</b>", table_header_style)],
        [
            Paragraph("1. Most Attempted Topics", table_cell_style),
            Paragraph("GET /api/analytics/most-attempted-topics", table_cell_style),
            Paragraph("<code>Where(s =&gt; s.StudentId == id)<br/>.GroupBy(s =&gt; s.Topic)<br/>.Select(g =&gt; new { Topic = g.Key, Count = g.Count() })<br/>.OrderByDescending(t =&gt; t.Count)</code>", table_cell_style)
        ],
        [
            Paragraph("2. Average Score", table_cell_style),
            Paragraph("GET /api/analytics/average-score", table_cell_style),
            Paragraph("<code>submissions.Where(s =&gt; s.StudentId == id)<br/>.Average(s =&gt; (double)s.Score)</code>", table_cell_style)
        ],
        [
            Paragraph("3. Weak Areas", table_cell_style),
            Paragraph("GET /api/analytics/weak-areas", table_cell_style),
            Paragraph("Groups topic performance (including per-rule breakdowns for 'Check All') and filters below overall student average:<br/><code>.Where(w =&gt; w.AverageScore &lt; overallAverage)<br/>.OrderBy(w =&gt; w.AverageScore)</code>", table_cell_style)
        ],
        [
            Paragraph("4. Improvement Trend", table_cell_style),
            Paragraph("GET /api/analytics/improvement-trend", table_cell_style),
            Paragraph("Groups submissions chronologically by calendar week:<br/><code>.GroupBy(s =&gt; WeekKey(s.SubmissionDate))<br/>.Select(g =&gt; new { Period = g.Key, Avg = g.Average(s =&gt; s.Score) })<br/>.OrderBy(t =&gt; t.Period)</code>", table_cell_style)
        ],
        [
            Paragraph("5. Test Summary", table_cell_style),
            Paragraph("GET /api/analytics/summary", table_cell_style),
            Paragraph("Aggregates all tests across submissions using SelectMany:<br/><code>submissions.SelectMany(s =&gt; s.TestResults)<br/>.Count(t =&gt; t.IsPassed)</code>", table_cell_style)
        ],
    ]

    linq_table = Table(linq_data, colWidths=[100, 140, 264])
    linq_table.setStyle(TableStyle([
        ('BACKGROUND', (0,0), (-1,0), colors.HexColor('#1E293B')),
        ('PADDING', (0,0), (-1,-1), 4),
        ('GRID', (0,0), (-1,-1), 0.5, colors.HexColor('#CBD5E1')),
        ('VALIGN', (0,0), (-1,-1), 'TOP'),
        ('ROWBACKGROUNDS', (0,1), (-1,-1), [colors.white, colors.HexColor('#F8FAFC')]),
    ]))
    story.append(linq_table)

    # ==========================
    # 6. SECURITY & DATA ISOLATION
    # ==========================
    story.append(PageBreak())
    story.append(Paragraph("6. Authentication & Data Isolation Security Boundary", h1_style))
    story.append(Paragraph(
        "In strict adherence to Requirement 5, the backend enforces authorization and student ownership boundaries at the controller level:",
        body_style
    ))
    story.append(Paragraph("• <b>Password Security:</b> <code>PasswordHasher.cs</code> uses BCrypt.Net salt hashing. Raw passwords are never stored in memory or on disk.", bullet_style))
    story.append(Paragraph("• <b>JWT Claims:</b> Tokens contain verified claims: <code>StudentId</code> and <code>email</code>. Signed with HMAC-SHA256.", bullet_style))
    story.append(Paragraph("• <b>Ownership Enforcement:</b> In <code>SubmissionsController.cs</code>, when retrieving a submission by ID (<code>GET /api/submissions/{id}</code>):", bullet_style))
    story.append(Paragraph(
        "if (submission.StudentId != studentId)<br/>"
        "&nbsp;&nbsp;&nbsp;&nbsp;return StatusCode(403, new { message = \"You do not have permission to view this submission.\" });",
        code_style
    ))
    story.append(Paragraph("This prevents horizontal privilege escalation. Student A cannot tamper with URL parameters to inspect Student B's submissions.", body_style))

    # ==========================
    # 7. FRONTEND ARCHITECTURE & USER INTERFACE
    # ==========================
    story.append(Spacer(1, 10))
    story.append(Paragraph("7. Frontend Walkthrough & Features", h1_style))
    story.append(Paragraph("The React SPA contains dedicated views corresponding to each required student workflow:", body_style))

    pages_data = [
        [Paragraph("<b>View / Route</b>", table_header_style), Paragraph("<b>Key UI Components</b>", table_header_style), Paragraph("<b>Functional Responsibility</b>", table_header_style)],
        [
            Paragraph("Login / Register<br/><code>/login, /register</code>", table_cell_style),
            Paragraph("Form inputs with custom validation, full name placeholder, error alert banners.", table_cell_style),
            Paragraph("Handles student onboarding. Authenticates credentials and stores JWT token in localStorage.", table_cell_style)
        ],
        [
            Paragraph("Dashboard<br/><code>/dashboard</code>", table_cell_style),
            Paragraph("Three metric cards, quick action navigation cards.", table_cell_style),
            Paragraph("Displays total submissions, student average score, most attempted topic, and quick shortcuts to workflows.", table_cell_style)
        ],
        [
            Paragraph("Submit Code<br/><code>/submit</code>", table_cell_style),
            Paragraph("Monospace C# code editor, topic pill buttons with 'Check All', character counter (max 10,000).", table_cell_style),
            Paragraph("Validates submission size, selects single topic or 'Check All', posts code via Axios to /api/submissions.", table_cell_style)
        ],
        [
            Paragraph("Review Results<br/><code>/review/:id</code>", table_cell_style),
            Paragraph("Large color-coded score badge, test cases table, feedback cards, suggestion list, syntax code viewer.", table_cell_style),
            Paragraph("Displays automated score (0-100%), pass/fail test status, specific rule diagnostics, and actionable advice.", table_cell_style)
        ],
        [
            Paragraph("Submission History<br/><code>/history</code>", table_cell_style),
            Paragraph("Responsive data table with badge pills, submission dates, scores, and 'View Details' action buttons.", table_cell_style),
            Paragraph("Lists all historical submissions in descending date order fetched from /api/submissions/my-submissions.", table_cell_style)
        ],
        [
            Paragraph("Analytics View<br/><code>/analytics</code>", table_cell_style),
            Paragraph("Recharts BarCharts (topic frequencies, weak areas), Recharts LineChart (trends over time), progress gauges.", table_cell_style),
            Paragraph("Visualizes student skill trajectories directly from backend LINQ analytics queries.", table_cell_style)
        ],
    ]

    pages_table = Table(pages_data, colWidths=[90, 160, 254])
    pages_table.setStyle(TableStyle([
        ('BACKGROUND', (0,0), (-1,0), colors.HexColor('#0F172A')),
        ('PADDING', (0,0), (-1,-1), 4),
        ('GRID', (0,0), (-1,-1), 0.5, colors.HexColor('#CBD5E1')),
        ('VALIGN', (0,0), (-1,-1), 'TOP'),
        ('ROWBACKGROUNDS', (0,1), (-1,-1), [colors.white, colors.HexColor('#F8FAFC')]),
    ]))
    story.append(pages_table)

    # ==========================
    # 8. VERIFICATION RESULTS & CONCLUSION
    # ==========================
    story.append(Spacer(1, 10))
    story.append(Paragraph("8. Automated Verification & Acceptance Criteria", h1_style))
    story.append(Paragraph(
        "An automated test suite (<code>test_integration.ps1</code>) was executed to validate the entire application against all five HCL acceptance criteria. The test passed 100% of checks:",
        body_style
    ))
    story.append(Paragraph("✓ <b>Phase 1:</b> Backend spun up on http://localhost:5000 and confirmed responding.", bullet_style))
    story.append(Paragraph("✓ <b>Phase 2:</b> Registration of new student & JWT login token issuance verified.", bullet_style))
    story.append(Paragraph("✓ <b>Phase 3:</b> C# submissions across OOP (100%), Collections (100%), LINQ (100%), Exception Handling (80%), Async (100%), and Check All (92% across 24 test cases) evaluated by Roslyn AST.", bullet_style))
    story.append(Paragraph("✓ <b>Phase 4:</b> Personal history retrieved and ownership verified.", bullet_style))
    story.append(Paragraph("✓ <b>Phase 5:</b> Real-time LINQ analytics calculated: Most Attempted Topics, Average Score (95.33%), Weak Areas, and Period Score Trend.", bullet_style))
    story.append(Paragraph("✓ <b>Phase 6:</b> Horizontal data protection verified — Student 2 attempting to query Student 1's submission was strictly rejected with <b>HTTP 403 Forbidden</b>.", bullet_style))

    story.append(Spacer(1, 10))
    story.append(HRFlowable(width="100%", thickness=1, color=colors.HexColor("#CBD5E1"), spaceAfter=10))
    story.append(Paragraph("<b>Conclusion:</b> The AI-Assisted Code Review and Skill Tracker meets all technical, architectural, and educational specifications defined by HCL Technologies. It is fully committed to GitHub and deployed live on GitHub Pages.", body_style))

    doc.build(story, canvasmaker=NumberedCanvas)
    print(f"Documentation PDF successfully created at: {os.path.abspath(filename)}")

if __name__ == "__main__":
    out_file = sys.argv[1] if len(sys.argv) > 1 else "Project_Documentation.pdf"
    build_pdf(out_file)
