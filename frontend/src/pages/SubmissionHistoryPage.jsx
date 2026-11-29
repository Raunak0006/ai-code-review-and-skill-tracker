import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { getMySubmissions } from '../services/api';

const SubmissionHistoryPage = () => {
  const [submissions, setSubmissions] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const fetchHistory = async () => {
      try {
        const res = await getMySubmissions();
        setSubmissions(res.data || []);
      } catch (err) {
        setError(err.response?.data?.message || 'Failed to load submission history.');
      } finally {
        setLoading(false);
      }
    };
    fetchHistory();
  }, []);

  if (loading) {
    return (
      <div className="loading-container">
        <div className="spinner"></div>
        <p>Loading submission history...</p>
      </div>
    );
  }

  const getScoreBadgeClass = (score) => {
    if (score >= 70) return 'score-pill-green';
    if (score >= 40) return 'score-pill-yellow';
    return 'score-pill-red';
  };

  return (
    <div className="page-container">
      <div className="page-header history-header">
        <div>
          <h1>Submission History</h1>
          <p>Review all your previously submitted solutions and evaluation scores</p>
        </div>
        <Link to="/submit" className="btn btn-primary">
          + New Submission
        </Link>
      </div>

      {error && <div className="alert alert-error">{error}</div>}

      {submissions.length === 0 ? (
        <div className="empty-state-card">
          <div className="empty-icon">📁</div>
          <h3>No submissions yet!</h3>
          <p>You haven't submitted any C# solutions for evaluation yet.</p>
          <Link to="/submit" className="btn btn-primary">Submit Your First Solution</Link>
        </div>
      ) : (
        <div className="section-card">
          <div className="table-responsive">
            <table className="data-table">
              <thead>
                <tr>
                  <th>#</th>
                  <th>Topic</th>
                  <th>Language</th>
                  <th>Submission Date</th>
                  <th>Score</th>
                  <th>Action</th>
                </tr>
              </thead>
              <tbody>
                {submissions.map((sub, index) => (
                  <tr key={sub.submissionId}>
                    <td><strong>#{submissions.length - index}</strong></td>
                    <td>
                      <span className="badge badge-topic">{sub.topic}</span>
                    </td>
                    <td>{sub.language}</td>
                    <td>{new Date(sub.submissionDate).toLocaleString()}</td>
                    <td>
                      <span className={`score-pill ${getScoreBadgeClass(sub.score)}`}>
                        {sub.score}%
                      </span>
                    </td>
                    <td>
                      <Link to={`/review/${sub.submissionId}`} className="btn btn-sm btn-outline">
                        View Details →
                      </Link>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
};

export default SubmissionHistoryPage;
