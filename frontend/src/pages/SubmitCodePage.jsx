import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { submitCode } from '../services/api';

const TOPICS = ['Check All', 'OOP', 'Collections', 'LINQ', 'Exception Handling', 'Async Programming'];
const MAX_CODE_LENGTH = 10000;

const SubmitCodePage = () => {
  const [code, setCode] = useState('');
  const [topic, setTopic] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');

    if (!code.trim()) {
      setError('Please enter your C# code.');
      return;
    }
    if (!topic) {
      setError('Please select a topic.');
      return;
    }
    if (code.length > MAX_CODE_LENGTH) {
      setError(`Code must be ${MAX_CODE_LENGTH} characters or less.`);
      return;
    }

    setLoading(true);
    try {
      const res = await submitCode({ code, topic });
      navigate(`/review/${res.data.submissionId}`, { state: { submission: res.data } });
    } catch (err) {
      setError(err.response?.data?.message || err.response?.data || 'Submission failed. Please try again.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="page-container">
      <div className="page-header">
        <h1>Submit Code for Review</h1>
        <p>Paste your C# code below and select the topic</p>
      </div>

      {error && <div className="alert alert-error">{error}</div>}

      <form onSubmit={handleSubmit} className="submit-form">
        <div className="form-group">
          <label htmlFor="topic">Topic Selection</label>
          <div className="topic-quick-select" style={{ display: 'flex', flexWrap: 'wrap', gap: '8px', marginBottom: '10px' }}>
            {['Check All', 'OOP', 'Collections', 'LINQ', 'Exception Handling', 'Async Programming'].map(t => (
              <button
                key={t}
                type="button"
                className={`btn btn-sm ${topic === t ? 'btn-primary' : 'btn-outline'}`}
                style={t === 'Check All' ? { fontWeight: '700', borderColor: '#2563eb' } : {}}
                onClick={() => setTopic(t)}
              >
                {t === 'Check All' ? '✅ Check All (All Topics)' : t}
              </button>
            ))}
          </div>
          <select id="topic" value={topic} onChange={(e) => setTopic(e.target.value)} required>
            <option value="">-- Select Topic --</option>
            <option value="Check All">✅ Check All (All Topics / Full Review)</option>
            <option value="OOP">OOP (Object-Oriented Programming)</option>
            <option value="Collections">Collections</option>
            <option value="LINQ">LINQ</option>
            <option value="Exception Handling">Exception Handling</option>
            <option value="Async Programming">Async Programming</option>
          </select>
        </div>

        <div className="form-group">
          <label htmlFor="code">C# Code</label>
          <textarea
            id="code"
            className="code-editor"
            placeholder={`// Enter your C# code here...\nusing System;\n\npublic class Program\n{\n    public static void Main()\n    {\n        Console.WriteLine("Hello World");\n    }\n}`}
            value={code}
            onChange={(e) => setCode(e.target.value)}
            maxLength={MAX_CODE_LENGTH}
            required
          />
          <div className="char-count">
            <span className={code.length > MAX_CODE_LENGTH * 0.9 ? 'text-warning' : ''}>
              {code.length.toLocaleString()} / {MAX_CODE_LENGTH.toLocaleString()} characters
            </span>
          </div>
        </div>

        <button type="submit" className="btn btn-primary btn-lg" disabled={loading}>
          {loading ? (
            <>
              <span className="spinner-small"></span> Analyzing...
            </>
          ) : (
            '🚀 Submit for Review'
          )}
        </button>
      </form>
    </div>
  );
};

export default SubmitCodePage;
