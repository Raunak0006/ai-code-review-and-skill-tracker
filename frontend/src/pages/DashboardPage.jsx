import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { getMySubmissions, getAverageScore, getMostAttemptedTopics } from '../services/api';

const DashboardPage = () => {
  const { studentName } = useAuth();
  const [stats, setStats] = useState({ totalSubmissions: 0, averageScore: 0, topTopic: 'N/A' });
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchData = async () => {
      try {
        const [subsRes, avgRes, topicsRes] = await Promise.all([
          getMySubmissions(),
          getAverageScore().catch(() => ({ data: { averageScore: 0 } })),
          getMostAttemptedTopics().catch(() => ({ data: [] }))
        ]);

        const submissions = subsRes.data || [];
        const avgScore = avgRes.data?.averageScore ?? 0;
        const topics = topicsRes.data || [];
        const topTopic = topics.length > 0 ? topics[0].topic : 'N/A';

        setStats({
          totalSubmissions: submissions.length,
          averageScore: Math.round(avgScore),
          topTopic
        });
      } catch (err) {
        console.error('Failed to load dashboard data', err);
      } finally {
        setLoading(false);
      }
    };
    fetchData();
  }, []);

  if (loading) {
    return <div className="loading-container"><div className="spinner"></div></div>;
  }

  return (
    <div className="page-container">
      <div className="page-header">
        <h1>Welcome, {studentName}! 👋</h1>
        <p>Here's your coding performance overview</p>
      </div>

      <div className="dashboard-cards">
        <div className="stat-card">
          <div className="stat-icon">📝</div>
          <div className="stat-value">{stats.totalSubmissions}</div>
          <div className="stat-label">Total Submissions</div>
        </div>
        <div className="stat-card">
          <div className="stat-icon">📊</div>
          <div className="stat-value">{stats.averageScore}%</div>
          <div className="stat-label">Average Score</div>
        </div>
        <div className="stat-card">
          <div className="stat-icon">🏆</div>
          <div className="stat-value">{stats.topTopic}</div>
          <div className="stat-label">Most Attempted Topic</div>
        </div>
      </div>

      <div className="quick-links">
        <h2>Quick Actions</h2>
        <div className="links-grid">
          <Link to="/submit" className="quick-link-card">
            <span className="quick-link-icon">🚀</span>
            <span className="quick-link-text">Submit Code</span>
            <span className="quick-link-desc">Submit C# code for review</span>
          </Link>
          <Link to="/history" className="quick-link-card">
            <span className="quick-link-icon">📋</span>
            <span className="quick-link-text">View History</span>
            <span className="quick-link-desc">See all past submissions</span>
          </Link>
          <Link to="/analytics" className="quick-link-card">
            <span className="quick-link-icon">📈</span>
            <span className="quick-link-text">Analytics</span>
            <span className="quick-link-desc">Track your progress</span>
          </Link>
        </div>
      </div>
    </div>
  );
};

export default DashboardPage;
