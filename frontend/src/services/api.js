import axios from 'axios';

const API_BASE_URL = 'http://localhost:5000/api';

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

// Auth
export const registerStudent = (data) => api.post('/auth/register', data);
export const loginStudent = (data) => api.post('/auth/login', data);

// Submissions
export const submitCode = (data) => api.post('/submissions', data);
export const getMySubmissions = () => api.get('/submissions/my-submissions');
export const getSubmission = (id) => api.get(`/submissions/${id}`);

// Analytics
export const getMostAttemptedTopics = () => api.get('/analytics/most-attempted-topics');
export const getAverageScore = () => api.get('/analytics/average-score');
export const getWeakAreas = () => api.get('/analytics/weak-areas');
export const getImprovementTrend = () => api.get('/analytics/improvement-trend');
export const getAnalyticsSummary = () => api.get('/analytics/summary');

export default api;
