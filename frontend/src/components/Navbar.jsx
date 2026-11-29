import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const Navbar = () => {
  const { isAuthenticated, studentName, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <nav className="navbar">
      <div className="navbar-brand">
        <Link to="/">🔍 Code Review & Skill Tracker</Link>
      </div>
      {isAuthenticated && (
        <div className="navbar-links">
          <Link to="/dashboard">Dashboard</Link>
          <Link to="/submit">Submit Code</Link>
          <Link to="/history">History</Link>
          <Link to="/analytics">Analytics</Link>
        </div>
      )}
      <div className="navbar-user">
        <a
          href="./AI_Assisted_Code_Review_and_Skill_Tracker_Documentation.pdf"
          target="_blank"
          rel="noopener noreferrer"
          className="btn btn-sm btn-outline"
          title="Open Complete Project Documentation PDF"
        >
          📄 Docs (PDF)
        </a>
        {isAuthenticated ? (
          <>
            <span className="user-name">👤 {studentName}</span>
            <button className="btn btn-logout" onClick={handleLogout}>Logout</button>
          </>
        ) : (
          <Link to="/login" className="btn btn-primary">Login</Link>
        )}
      </div>
    </nav>
  );
};

export default Navbar;
