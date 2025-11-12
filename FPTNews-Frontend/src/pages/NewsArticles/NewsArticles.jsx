import { useState } from 'react'
import { Link } from 'react-router-dom'
import { useQuery } from 'react-query'
import { useAuth } from '../../contexts/AuthContext'
import { newsArticleService } from '../../services/api/newsArticleService'
import { format } from 'date-fns'
import './NewsArticles.css'

const NewsArticles = () => {
  const { user } = useAuth()
  const [page, setPage] = useState(1)
  const [status, setStatus] = useState('')
  const [categoryId, setCategoryId] = useState('')

  const { data, isLoading } = useQuery(
    ['articles', page, status, categoryId],
    async () => {
      const response = await newsArticleService.getPaginated(
        page,
        12,
        status || null,
        categoryId || null
      )
      return response.data
    }
  )

  const articles = data?.articles || []
  const totalPages = data?.totalPages || 1

  return (
    <div className="news-articles-page">
      <div className="page-header">
        <h1>News Articles</h1>
        {user?.role === 'Admin' && (
          <Link to="/news/create" className="create-button">
            + Create Article
          </Link>
        )}
      </div>

      <div className="filters">
        <select
          value={status}
          onChange={(e) => {
            setStatus(e.target.value)
            setPage(1)
          }}
          className="filter-select"
        >
          <option value="">All Status</option>
          <option value="Published">Published</option>
          <option value="Draft">Draft</option>
          <option value="Archived">Archived</option>
        </select>
      </div>

      {isLoading ? (
        <div className="loading">Loading articles...</div>
      ) : articles.length === 0 ? (
        <div className="no-articles">No articles found.</div>
      ) : (
        <>
          <div className="articles-list">
            {articles.map((article) => (
              <Link
                key={article.newsArticleId}
                to={`/news/${article.newsArticleId}`}
                className="article-item"
              >
                <div className="article-item-header">
                  <span className="article-category">{article.categoryName}</span>
                  <span className={`article-status ${article.newsStatus.toLowerCase()}`}>
                    {article.newsStatus}
                  </span>
                </div>
                <h3>{article.newsTitle}</h3>
                {article.headline && <p className="article-headline">{article.headline}</p>}
                <div className="article-item-meta">
                  <span>By {article.createdByName}</span>
                  <span>
                    {article.createdDate
                      ? format(new Date(article.createdDate), 'MMM dd, yyyy')
                      : 'N/A'}
                  </span>
                </div>
              </Link>
            ))}
          </div>

          {totalPages > 1 && (
            <div className="pagination">
              <button
                onClick={() => setPage((p) => Math.max(1, p - 1))}
                disabled={page === 1}
                className="pagination-button"
              >
                Previous
              </button>
              <span className="pagination-info">
                Page {page} of {totalPages}
              </span>
              <button
                onClick={() => setPage((p) => Math.min(totalPages, p + 1))}
                disabled={page === totalPages}
                className="pagination-button"
              >
                Next
              </button>
            </div>
          )}
        </>
      )}
    </div>
  )
}

export default NewsArticles

