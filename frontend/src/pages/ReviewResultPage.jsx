import { useState, useEffect } from 'react';
import { useParams, useLocation, Link } from 'react-router-dom';
import { getSubmission } from '../services/api';

const ReviewResultPage = () => {
  const { id } = useParams();
  const location = useLocation();
  const [submission, setSubmission] = useState(location.state?.submission || null);
  const [loading, setLoading] = useState(!location.state?.submission);
  const [error, setError] = useState('');

  useEffect(() => {
    if (!submission && id) {
      const fetchSubmission = async () => {
        try {
          const res = await getSubmission(id);
          setSubmission(res.data);
        } catch (err) {
          setError(err.response?.data?.message || 'Failed to load submission details.');
        } finally {
          setLoading(false);
        }
      };
      fetchSubmission();
    }
  }, [id, submission]);

  if (loading) {
    return (
      <div className="loading-container">
        <div className="spinner"></div>
        <p>Loading code review results...</p>
      </div>
    );
  }

  if (error || !submission) {
    return (
      <div className="page-container">
        <div className="alert alert-error">{error || 'Submission not found.'}</div>
        <Link to="/history" className="btn btn-secondary">Back to History</Link>
      </div>
    );
  }

  const getScoreColor = (score) => {
    if (score >= 70) return 'score-green';
    if (score >= 40) return 'score-yellow';
    return 'score-red';
  };

  const failedFeedbacks = submission.feedbacks?.filter(f => !f.isPassed) || [];

  return (
    <div className="page-container">
      <div className="page-header review-header">
        <div>
          <h1>Code Review Results</h1>
          <p className="subtitle">
            Topic: <span className="badge badge-topic">{submission.topic}</span> | Language: {submission.language} | Submitted on: {new Date(submission.submissionDate).toLocaleString()}
          </p>
        </div>
        <div className={`score-badge ${getScoreColor(submission.score)}`}>
          <div className="score-num">{submission.score}%</div>
          <div className="score-label">Evaluation Score</div>
        </div>
      </div>

      {/* Test Cases Results */}
      <div className="section-card">
        <h2>🧪 Test Case Evaluations</h2>
        {submission.testResults && submission.testResults.length > 0 ? (
          <div className="table-responsive">
            <table className="data-table">
              <thead>
                <tr>
                  <th>Test Case</th>
                  <th>Expected Output</th>
                  <th>Actual Output</th>
                  <th>Status</th>
                </tr>
              </thead>
              <tbody>
                {submission.testResults.map((tr, idx) => (
                  <tr key={idx}>
                    <td><strong>{tr.testCaseName}</strong></td>
                    <td><code>{tr.expectedOutput}</code></td>
                    <td><code>{tr.actualOutput}</code></td>
                    <td>
                      <span className={`status-pill ${tr.isPassed ? 'pass' : 'fail'}`}>
                        {tr.isPassed ? '✓ Passed' : '✗ Failed'}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : (
          <p className="empty-text">No test results recorded.</p>
        )}
      </div>

      {/* Automated Rule Feedback */}
      <div className="section-card">
        <h2>📋 Automated Rule Feedback</h2>
        <div className="feedback-grid">
          {submission.feedbacks && submission.feedbacks.length > 0 ? (
            submission.feedbacks.map((fb, idx) => (
              <div key={idx} className={`feedback-card ${fb.isPassed ? 'card-pass' : 'card-fail'}`}>
                <div className="feedback-card-header">
                  <span className="feedback-rule-name">{fb.ruleName}</span>
                  <span className={`status-pill ${fb.isPassed ? 'pass' : 'fail'}`}>
                    {fb.isPassed ? '✓ Passed' : '✗ Failed'}
                  </span>
                </div>
                <p className="feedback-message">{fb.feedbackMessage}</p>
              </div>
            ))
          ) : (
            <p className="empty-text">No feedback items recorded.</p>
          )}
        </div>
      </div>

      {/* Suggested Improvements */}
      {failedFeedbacks.length > 0 && (
        <div className="section-card suggestions-card">
          <h2>💡 Suggested Improvements</h2>
          <ul className="suggestions-list">
            {failedFeedbacks.map((fb, idx) => (
              <li key={idx}>
                <strong>{fb.ruleName}:</strong> {fb.feedbackMessage}
              </li>
            ))}
          </ul>
        </div>
      )}

      {/* Submitted Code */}
      <div className="section-card">
        <h2>💻 Submitted Solution</h2>
        <pre className="code-display">
          <code>{submission.code}</code>
        </pre>
      </div>

      {/* Actions */}
      <div className="button-group">
        <Link to="/submit" className="btn btn-primary">Submit Another Solution</Link>
        <Link to="/history" className="btn btn-secondary">View Submission History</Link>
        <Link to="/analytics" className="btn btn-outline">Check Analytics</Link>
      </div>
    </div>
  );
};

export default ReviewResultPage;
