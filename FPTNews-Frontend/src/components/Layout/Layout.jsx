import { useState, useRef, useEffect } from 'react'
import { Outlet, Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../../contexts/AuthContext'
import './Layout.css'

const Layout = () => {
  const { user, logout, isAuthenticated } = useAuth()
  const navigate = useNavigate()
  const [isMenuOpen, setIsMenuOpen] = useState(false)
  const menuRef = useRef(null)

  const handleLogout = () => {
    logout()
    navigate('/login')
    setIsMenuOpen(false)
  }

  // Close menu when clicking outside
  useEffect(() => {
    const handleClickOutside = (event) => {
      if (menuRef.current && !menuRef.current.contains(event.target)) {
        setIsMenuOpen(false)
      }
    }

    if (isMenuOpen) {
      document.addEventListener('mousedown', handleClickOutside)
    }

    return () => {
      document.removeEventListener('mousedown', handleClickOutside)
    }
  }, [isMenuOpen])

  return (
    <div className="layout">
      <header className="header">
        <div className="header-content">
          <div className="header-left">
            <Link to="/" className="logo">
              <img src="/images/fptlogo.png" alt="FPT University" className="logo-image" />
              <span className="logo-text">FPT University</span>
            </Link>
          </div>

          <nav className="nav">
            <Link to="/" className="nav-link">Home</Link>
            <Link to="/news" className="nav-link">News</Link>
            {user?.role === 'Admin' && (
              <>
                <Link to="/categories" className="nav-link">Categories</Link>
                <Link to="/users" className="nav-link">Users</Link>
              </>
            )}
          </nav>

          <div className="header-right">
            {isAuthenticated ? (
              <div className="user-menu" ref={menuRef}>
                <div className="user-greeting">
                  <span className="greeting-text">Hello,</span>
                  <span className="user-name-text">{user?.userName || 'User'}</span>
                </div>
                <button
                  className="user-menu-toggle"
                  onClick={() => setIsMenuOpen(!isMenuOpen)}
                  aria-label="Toggle user menu"
                >
                  <div className="user-avatar">
                    {user?.userName?.charAt(0).toUpperCase() || 'U'}
                  </div>
                  <svg
                    className={`menu-arrow ${isMenuOpen ? 'open' : ''}`}
                    width="12"
                    height="12"
                    viewBox="0 0 12 12"
                    fill="none"
                    xmlns="http://www.w3.org/2000/svg"
                  >
                    <path
                      d="M2 4L6 8L10 4"
                      stroke="currentColor"
                      strokeWidth="2"
                      strokeLinecap="round"
                      strokeLinejoin="round"
                    />
                  </svg>
                </button>
                <div className={`user-dropdown ${isMenuOpen ? 'open' : ''}`}>
                  <Link
                    to="/profile"
                    className="dropdown-item"
                    onClick={() => setIsMenuOpen(false)}
                  >
                    Profile
                  </Link>
                  <button
                    onClick={handleLogout}
                    className="dropdown-item logout-item"
                  >
                    Logout
                  </button>
                </div>
              </div>
            ) : (
              <Link to="/login" className="login-button">
                Login
              </Link>
            )}
          </div>
        </div>
      </header>

      <main className="main-content">
        <Outlet />
      </main>

      <footer className="footer">
        <p>&copy; 2024 FPT University. All rights reserved.</p>
      </footer>
    </div>
  )
}

export default Layout

