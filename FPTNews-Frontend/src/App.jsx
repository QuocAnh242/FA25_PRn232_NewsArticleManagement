import { Routes, Route, Navigate } from 'react-router-dom'
import { useAuth } from './contexts/AuthContext'
import Layout from './components/Layout/Layout'
import Home from './pages/Home/Home'
import Login from './pages/Auth/Login'
import Register from './pages/Auth/Register'
import NewsArticles from './pages/NewsArticles/NewsArticles'
import NewsArticleDetail from './pages/NewsArticles/NewsArticleDetail'
import NewsArticleCreate from './pages/NewsArticles/NewsArticleCreate'
import NewsArticleEdit from './pages/NewsArticles/NewsArticleEdit'
import Categories from './pages/Categories/Categories'
import Users from './pages/Users/Users'
import Profile from './pages/Profile/Profile'

function PrivateRoute({ children }) {
  const { isAuthenticated } = useAuth()
  return isAuthenticated ? children : <Navigate to="/login" />
}

function AdminRoute({ children }) {
  const { isAuthenticated, user } = useAuth()
  if (!isAuthenticated) return <Navigate to="/login" />
  if (user?.role !== 'Admin') return <Navigate to="/" />
  return children
}

function App() {
  return (
    <Routes>
      <Route path="/login" element={<Login />} />
      <Route path="/register" element={<Register />} />
      
      <Route path="/" element={<Layout />}>
        <Route index element={<Home />} />
        <Route path="news" element={<NewsArticles />} />
        <Route path="news/:id" element={<NewsArticleDetail />} />
        
        <Route
          path="news/create"
          element={
            <AdminRoute>
              <NewsArticleCreate />
            </AdminRoute>
          }
        />
        <Route
          path="news/:id/edit"
          element={
            <AdminRoute>
              <NewsArticleEdit />
            </AdminRoute>
          }
        />
        
        <Route
          path="categories"
          element={
            <AdminRoute>
              <Categories />
            </AdminRoute>
          }
        />
        
        <Route
          path="users"
          element={
            <AdminRoute>
              <Users />
            </AdminRoute>
          }
        />
        
        <Route
          path="profile"
          element={
            <PrivateRoute>
              <Profile />
            </PrivateRoute>
          }
        />
      </Route>
    </Routes>
  )
}

export default App

