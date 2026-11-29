import { useState, useEffect } from 'react';
import {
  ResponsiveContainer,
  BarChart,
  Bar,
  LineChart,
  Line,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend,
  Cell
} from 'recharts';
import {
  getMostAttemptedTopics,
  getAverageScore,
  getWeakAreas,
  getImprovementTrend,
  getAnalyticsSummary
} from '../services/api';

const COLORS = ['#2563eb', '#3b82f6', '#60a5fa', '#93c5fd', '#bfdbfe'];

const AnalyticsPage = () => {
  const [mostAttempted, setMostAttempted] = useState([]);
  const [averageScore, setAverageScore] = useState(0);
  const [weakAreas, setWeakAreas] = useState([]);
  const [improvementTrend, setImprovementTrend] = useState([]);
  const [summary, setSummary] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const fetchAnalytics = async () => {
      try {
        const [topicsRes, avgRes, weakRes, trendRes, summaryRes] = await Promise.all([
          getMostAttemptedTopics().catch(() => ({ data: [] })),
          getAverageScore().catch(() => ({ data: { averageScore: 0 } })),
          getWeakAreas().catch(() => ({ data: [] })),
          getImprovementTrend().catch(() => ({ data: [] })),
          getAnalyticsSummary().catch(() => ({ data: null }))
        ]);

        setMostAttempted(topicsRes.data || []);
        setAverageScore(avgRes.data?.averageScore || 0);
        setWeakAreas(weakRes.data || []);
        setImprovementTrend(trendRes.data || []);
        setSummary(summaryRes.data || null);
      } catch (err) {
        setError('Failed to load performance analytics.');
      } finally {
        setLoading(false);
      }
    };
    fetchAnalytics();
  }, []);

  if (loading) {
    return (
      <div className="loading-container">
        <div className="spinner"></div>
        <p>Crunching analytics with LINQ data...</p>
      </div>
    );
  }

  const hasData = mostAttempted.length > 0 || improvementTrend.length > 0;

  return (
    <div className="page-container">
      <div className="page-header">
        <h1>Student Skill & Performance Analytics</h1>
        <p>Real-time analytics computed directly via backend C# LINQ queries on your submissions</p>
      </div>

      {error && <div className="alert alert-error">{error}</div>}

      {!hasData ? (
        <div className="empty-state-card">
          <div className="empty-icon">📊</div>
          <h3>No Analytics Available Yet</h3>
          <p>Submit coding exercises across topics to see your personalized analytics, weak areas, and score trends.</p>
        </div>
      ) : (
        <>
          {/* Summary Metric Cards */}
          <div className="analytics-summary-grid">
            <div className="metric-box">
              <span className="metric-title">Overall Average Score</span>
              <span className="metric-number score-accent">{averageScore}%</span>
              <div className="progress-bar-bg">
                <div
                  className="progress-bar-fill"
                  style={{ width: `${Math.min(100, averageScore)}%` }}
                ></div>
              </div>
            </div>

            {summary && (
              <>
                <div className="metric-box">
                  <span className="metric-title">Total Submissions</span>
                  <span className="metric-number">{summary.totalSubmissions}</span>
                  <span className="metric-sub">Across all C# topics</span>
                </div>
                <div className="metric-box">
                  <span className="metric-title">Test Cases Passed</span>
                  <span className="metric-number">
                    {summary.passedTests} / {summary.totalTestsRun}
                  </span>
                  <span className="metric-sub">Pass Rate: {summary.passRate}%</span>
                </div>
              </>
            )}
          </div>

          <div className="charts-grid">
            {/* Chart 1: Most Attempted Topics */}
            <div className="chart-card">
              <div className="chart-card-header">
                <h3>📌 1. Most Attempted Topics</h3>
                <span className="linq-badge">LINQ: GroupBy & Count</span>
              </div>
              <p className="chart-desc">Shows the frequency of submissions by programming topic</p>
              <div className="chart-wrapper">
                <ResponsiveContainer width="100%" height={280}>
                  <BarChart data={mostAttempted} margin={{ top: 20, right: 20, left: -10, bottom: 20 }}>
                    <CartesianGrid strokeDasharray="3 3" vertical={false} />
                    <XAxis dataKey="topic" angle={-15} textAnchor="end" height={50} />
                    <YAxis allowDecimals={false} />
                    <Tooltip />
                    <Bar dataKey="count" name="Submissions" fill="#2563eb" radius={[6, 6, 0, 0]}>
                      {mostAttempted.map((entry, index) => (
                        <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                      ))}
                    </Bar>
                  </BarChart>
                </ResponsiveContainer>
              </div>
            </div>

            {/* Chart 2: Improvement Trend */}
            <div className="chart-card">
              <div className="chart-card-header">
                <h3>📈 2. Improvement Trend Over Time</h3>
                <span className="linq-badge">LINQ: GroupBy & Average</span>
              </div>
              <p className="chart-desc">Tracks your average score progression across time periods</p>
              <div className="chart-wrapper">
                <ResponsiveContainer width="100%" height={280}>
                  <LineChart data={improvementTrend} margin={{ top: 20, right: 20, left: -10, bottom: 20 }}>
                    <CartesianGrid strokeDasharray="3 3" vertical={false} />
                    <XAxis dataKey="period" />
                    <YAxis domain={[0, 100]} />
                    <Tooltip formatter={(value) => [`${value}%`, 'Average Score']} />
                    <Legend />
                    <Line
                      type="monotone"
                      dataKey="averageScore"
                      name="Score Trend (%)"
                      stroke="#10b981"
                      strokeWidth={3}
                      dot={{ r: 5, fill: '#10b981' }}
                      activeDot={{ r: 8 }}
                    />
                  </LineChart>
                </ResponsiveContainer>
              </div>
            </div>

            {/* Chart 3: Weak Areas */}
            <div className="chart-card full-width-chart">
              <div className="chart-card-header">
                <h3>⚠️ 3. Weak Areas (Needs Attention)</h3>
                <span className="linq-badge">LINQ: Where(Score &lt; OverallAvg)</span>
              </div>
              <p className="chart-desc">
                Topics where your average performance is below your overall benchmark ({averageScore}%)
              </p>
              {weakAreas.length === 0 ? (
                <div className="all-clear-box">
                  <span className="all-clear-icon">🎉</span>
                  <h4>Great Job! No Weak Areas Detected</h4>
                  <p>All your topic averages meet or exceed your overall average performance.</p>
                </div>
              ) : (
                <div className="chart-wrapper">
                  <ResponsiveContainer width="100%" height={260}>
                    <BarChart data={weakAreas} margin={{ top: 20, right: 20, left: -10, bottom: 20 }}>
                      <CartesianGrid strokeDasharray="3 3" vertical={false} />
                      <XAxis dataKey="topic" />
                      <YAxis domain={[0, 100]} />
                      <Tooltip formatter={(value) => [`${value}%`, 'Topic Average']} />
                      <Bar dataKey="averageScore" name="Topic Avg Score (%)" fill="#ef4444" radius={[6, 6, 0, 0]}>
                        {weakAreas.map((entry, index) => (
                          <Cell key={`cell-weak-${index}`} fill="#f97316" />
                        ))}
                      </Bar>
                    </BarChart>
                  </ResponsiveContainer>
                  <div className="weak-topic-tags">
                    {weakAreas.map((w, idx) => (
                      <span key={idx} className="weak-tag">
                        ⚠️ <strong>{w.topic}</strong>: Average Score {w.averageScore}%
                      </span>
                    ))}
                  </div>
                </div>
              )}
            </div>
          </div>
        </>
      )}
    </div>
  );
};

export default AnalyticsPage;
