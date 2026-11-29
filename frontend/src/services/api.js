import axios from 'axios';

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: { 'Content-Type': 'application/json' }
});

// Add JWT token to requests
api.interceptors.request.use(config => {
  const token = localStorage.getItem('token');
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

// Demo data storage key for GitHub Pages preview mode
const DEMO_STORAGE_KEY = 'hcl_demo_submissions';

const getDemoSubmissions = () => {
  try {
    const raw = localStorage.getItem(DEMO_STORAGE_KEY);
    return raw ? JSON.parse(raw) : [];
  } catch {
    return [];
  }
};

const saveDemoSubmissions = (subs) => {
  try {
    localStorage.setItem(DEMO_STORAGE_KEY, JSON.stringify(subs));
  } catch (err) {
    console.error(err);
  }
};

// Client-side rule evaluation fallback for GitHub Pages demo mode
const evaluateDemoCode = (code, topic) => {
  const lower = code.toLowerCase();
  const feedbacks = [];
  const testResults = [];
  let passedCount = 0;

  const runOop = () => {
    const hasClass = lower.includes('class ');
    feedbacks.push({ ruleName: 'OOP - Class Definition', feedbackMessage: hasClass ? 'Class declared properly' : 'No class declaration found', isPassed: hasClass });
    const hasInheritance = code.includes(':');
    feedbacks.push({ ruleName: 'OOP - Inheritance/Interface', feedbackMessage: hasInheritance ? 'Inheritance or interface detected' : 'No inheritance found', isPassed: hasInheritance });
    const hasProps = lower.includes('{ get;') || lower.includes('{ get ;');
    feedbacks.push({ ruleName: 'OOP - Properties', feedbackMessage: hasProps ? 'Properties declared' : 'No properties found', isPassed: hasProps });
    const hasCtor = hasClass && (lower.includes('public ') || lower.includes('private '));
    feedbacks.push({ ruleName: 'OOP - Constructors & Access Modifiers', feedbackMessage: hasCtor ? 'Access modifiers used' : 'No access modifiers found', isPassed: hasCtor });
  };

  const runCollections = () => {
    const hasGeneric = code.includes('List<') || code.includes('Dictionary<') || code.includes('HashSet<');
    feedbacks.push({ ruleName: 'Collections - Generic Collection', feedbackMessage: hasGeneric ? 'Generic collection used' : 'No generic collection found', isPassed: hasGeneric });
    const hasMethod = lower.includes('.add(') || lower.includes('.contains');
    feedbacks.push({ ruleName: 'Collections - Methods', feedbackMessage: hasMethod ? 'Collection operations used' : 'No Add/Contains operations', isPassed: hasMethod });
    const hasLoop = lower.includes('foreach') || lower.includes('for(');
    feedbacks.push({ ruleName: 'Collections - Iteration', feedbackMessage: hasLoop ? 'Collection traversed properly' : 'No loop found', isPassed: hasLoop });
  };

  const runLinq = () => {
    const hasLinq = lower.includes('.where') || lower.includes('.select') || lower.includes('.orderby') || lower.includes('from ');
    feedbacks.push({ ruleName: 'LINQ - Query/Method Syntax', feedbackMessage: hasLinq ? 'LINQ syntax detected' : 'No LINQ methods found', isPassed: hasLinq });
    const hasLambda = code.includes('=>');
    feedbacks.push({ ruleName: 'LINQ - Lambda Expression', feedbackMessage: hasLambda ? 'Lambda expression used' : 'No lambda expression', isPassed: hasLambda });
    const hasToList = lower.includes('.tolist()') || lower.includes('.toarray()');
    feedbacks.push({ ruleName: 'LINQ - Execution', feedbackMessage: hasToList ? 'Query evaluated with ToList()' : 'Add .ToList() to evaluate query', isPassed: hasToList });
  };

  const runExceptions = () => {
    const hasTry = lower.includes('try');
    feedbacks.push({ ruleName: 'Exceptions - Try Block', feedbackMessage: hasTry ? 'Try block found' : 'No try block', isPassed: hasTry });
    const hasCatch = lower.includes('catch');
    feedbacks.push({ ruleName: 'Exceptions - Catch Block', feedbackMessage: hasCatch ? 'Catch block found' : 'No catch block', isPassed: hasCatch });
    const hasThrow = lower.includes('throw');
    feedbacks.push({ ruleName: 'Exceptions - Throw Statement', feedbackMessage: hasThrow ? 'Explicit throw statement used' : 'No throw statement found', isPassed: hasThrow });
  };

  const runAsync = () => {
    const hasAsync = lower.includes('async ');
    feedbacks.push({ ruleName: 'Async - Async Keyword', feedbackMessage: hasAsync ? 'Async keyword present' : 'No async modifier', isPassed: hasAsync });
    const hasAwait = lower.includes('await ');
    feedbacks.push({ ruleName: 'Async - Await Keyword', feedbackMessage: hasAwait ? 'Await keyword present' : 'No await expression', isPassed: hasAwait });
    const hasTask = code.includes('Task') || code.includes('Task<');
    feedbacks.push({ ruleName: 'Async - Task Return Type', feedbackMessage: hasTask ? 'Returns Task/Task<T>' : 'Return Task instead of void', isPassed: hasTask });
  };

  if (topic === 'Check All') {
    runOop();
    runCollections();
    runLinq();
    runExceptions();
    runAsync();
  } else if (topic === 'OOP') {
    runOop();
  } else if (topic === 'Collections') {
    runCollections();
  } else if (topic === 'LINQ') {
    runLinq();
  } else if (topic === 'Exception Handling') {
    runExceptions();
  } else {
    runAsync();
  }

  feedbacks.forEach(f => {
    if (f.isPassed) passedCount++;
    testResults.push({
      testCaseName: f.ruleName,
      expectedOutput: 'Pass',
      actualOutput: f.isPassed ? 'Pass' : 'Fail',
      isPassed: f.isPassed
    });
  });

  const score = Math.round((passedCount / feedbacks.length) * 100);
  return { score, feedbacks, testResults };
};

// Safe API caller with demo mode fallback when backend is unreachable (e.g. on GitHub Pages)
const safeCall = async (apiCall, fallbackFn) => {
  try {
    return await apiCall();
  } catch (err) {
    // If backend is unreachable (Network Error or Mixed Content error on GitHub Pages HTTPS)
    if (!err.response || err.message === 'Network Error' || window.location.hostname.includes('github.io')) {
      console.warn('Backend server unreachable; using client-side evaluator fallback for demo mode.');
      return { data: fallbackFn() };
    }
    throw err;
  }
};

// Auth
export const registerStudent = (data) =>
  safeCall(
    () => api.post('/auth/register', data),
    () => ({ message: 'Registration successful (Demo Mode).' })
  );

export const loginStudent = (data) =>
  safeCall(
    () => api.post('/auth/login', data),
    () => ({
      token: 'demo-jwt-token-hcl-evaluator',
      studentName: data.email.split('@')[0] || 'Student',
      studentId: 1
    })
  );

// Submissions
export const submitCode = (data) =>
  safeCall(
    () => api.post('/submissions', data),
    () => {
      const { score, feedbacks, testResults } = evaluateDemoCode(data.code, data.topic);
      const subs = getDemoSubmissions();
      const newSub = {
        submissionId: Date.now(),
        code: data.code,
        language: 'C#',
        topic: data.topic,
        submissionDate: new Date().toISOString(),
        score,
        feedbacks,
        testResults
      };
      subs.unshift(newSub);
      saveDemoSubmissions(subs);
      return newSub;
    }
  );

export const getMySubmissions = () =>
  safeCall(
    () => api.get('/submissions/my-submissions'),
    () => getDemoSubmissions()
  );

export const getSubmission = (id) =>
  safeCall(
    () => api.get(`/submissions/${id}`),
    () => {
      const subs = getDemoSubmissions();
      return subs.find(s => String(s.submissionId) === String(id)) || subs[0] || null;
    }
  );

// Analytics
export const getMostAttemptedTopics = () =>
  safeCall(
    () => api.get('/analytics/most-attempted-topics'),
    () => {
      const subs = getDemoSubmissions();
      const counts = {};
      subs.forEach(s => { counts[s.topic] = (counts[s.topic] || 0) + 1; });
      return Object.entries(counts)
        .map(([topic, count]) => ({ topic, count }))
        .sort((a, b) => b.count - a.count);
    }
  );

export const getAverageScore = () =>
  safeCall(
    () => api.get('/analytics/average-score'),
    () => {
      const subs = getDemoSubmissions();
      if (!subs.length) return { averageScore: 0 };
      const avg = subs.reduce((acc, s) => acc + s.score, 0) / subs.length;
      return { averageScore: Math.round(avg * 100) / 100 };
    }
  );

export const getWeakAreas = () =>
  safeCall(
    () => api.get('/analytics/weak-areas'),
    () => {
      const subs = getDemoSubmissions();
      if (!subs.length) return [];
      const coreTopics = ['OOP', 'Collections', 'LINQ', 'Exception Handling', 'Async Programming'];
      const topicScores = {};
      coreTopics.forEach(t => { topicScores[t] = []; });

      subs.forEach(s => {
        if (s.topic === 'Check All') {
          coreTopics.forEach(t => {
            const prefix = t === 'Exception Handling' ? 'Exceptions' : t;
            const topicTests = (s.testResults || []).filter(tr => tr.testCaseName.startsWith(prefix));
            if (topicTests.length) {
              const pass = topicTests.filter(tr => tr.isPassed).length;
              topicScores[t].push((pass / topicTests.length) * 100);
            }
          });
        } else if (topicScores[s.topic]) {
          topicScores[s.topic].push(s.score);
        }
      });

      const overallAvg = subs.reduce((acc, s) => acc + s.score, 0) / subs.length;
      const weak = [];
      for (const [topic, scores] of Object.entries(topicScores)) {
        if (scores.length) {
          const topicAvg = scores.reduce((a, b) => a + b, 0) / scores.length;
          if (topicAvg < overallAvg) {
            weak.push({ topic, averageScore: Math.round(topicAvg * 100) / 100 });
          }
        }
      }
      return weak.sort((a, b) => a.averageScore - b.averageScore);
    }
  );

export const getImprovementTrend = () =>
  safeCall(
    () => api.get('/analytics/improvement-trend'),
    () => {
      const subs = getDemoSubmissions();
      return subs.slice(0, 10).reverse().map((s, idx) => ({
        period: `Sub #${idx + 1}`,
        averageScore: s.score
      }));
    }
  );

export const getAnalyticsSummary = () =>
  safeCall(
    () => api.get('/analytics/summary'),
    () => {
      const subs = getDemoSubmissions();
      const allTests = subs.flatMap(s => s.testResults || []);
      const passed = allTests.filter(t => t.isPassed).length;
      return {
        totalSubmissions: subs.length,
        totalTestsRun: allTests.length,
        passedTests: passed,
        passRate: allTests.length ? Math.round((passed / allTests.length) * 1000) / 10 : 0
      };
    }
  );

export default api;
