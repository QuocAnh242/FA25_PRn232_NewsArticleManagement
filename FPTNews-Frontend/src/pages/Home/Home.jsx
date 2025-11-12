import { useState, useEffect } from 'react'
import { Link } from 'react-router-dom'
import { useQuery } from 'react-query'
import { newsArticleService } from '../../services/api/newsArticleService'
import { categoryService } from '../../services/api/categoryService'
import { format } from 'date-fns'
import './Home.css'

const Home = () => {
  const [selectedCategory, setSelectedCategory] = useState(null)
  const [searchTerm, setSearchTerm] = useState('')

  const { data: categoriesData, isLoading: categoriesLoading, error: categoriesError } = useQuery(
    'categories',
    async () => {
      const response = await categoryService.getActive()
      return response.data || []
    },
    {
      retry: 1,
      refetchOnWindowFocus: false,
    }
  )

  const { data: articlesData, isLoading: articlesLoading, error: articlesError } = useQuery(
    ['articles', selectedCategory, searchTerm],
    async () => {
      if (searchTerm) {
        const response = await newsArticleService.search(searchTerm)
        return response.data || []
      }
      if (selectedCategory) {
        const response = await newsArticleService.getByCategory(selectedCategory)
        return response.data || []
      }
      const response = await newsArticleService.getRecent(12)
      return response.data || []
    },
    {
      retry: 1,
      refetchOnWindowFocus: false,
    }
  )

  const categories = categoriesData || []
  const articles = articlesData || []

  return (
    <div className="home">
      <div className="home-header">
        <h1 className="home-title">FPT News - Education News Platform</h1>
        <p className="home-subtitle">
          Stay updated with the latest news and announcements from FPT University
        </p>
      </div>

      <div className="home-filters">
        <div className="filter-group">
          <select
            value={selectedCategory || ''}
            onChange={(e) => setSelectedCategory(e.target.value || null)}
            className="filter-select"
          >
            <option value="">All Categories</option>
            {categories.map((cat) => (
              <option key={cat.categoryId} value={cat.categoryId}>
                {cat.categoryName}
              </option>
            ))}
          </select>
        </div>

        <div className="search-group">
          <input
            type="text"
            placeholder="Search articles..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            className="search-input"
          />
        </div>
      </div>

      {(categoriesError || articlesError) && (
        <div className="error-message">
          <p>⚠️ Cannot connect to server. Please make sure the backend is running on https://localhost:7260</p>
          <p style={{ fontSize: '14px', marginTop: '10px', color: 'var(--gray-600)' }}>
            Start the backend API and refresh this page.
          </p>
        </div>
      )}

      {categoriesLoading || articlesLoading ? (
        <div className="loading">Loading...</div>
      ) : articles.length === 0 && !articlesError ? (
        <div className="no-articles">
          <p>No articles found.</p>
        </div>
      ) : !articlesError ? (
        <>
          <div className="categories-section">
            <h2 className="section-title">Categories</h2>
            <div className="categories-grid">
              {categories.map((category) => (
                <button
                  key={category.categoryId}
                  onClick={() => setSelectedCategory(category.categoryId)}
                  className={`category-card ${
                    selectedCategory === category.categoryId ? 'active' : ''
                  }`}
                >
                  <h3>{category.categoryName}</h3>
                  {category.categoryDescription && (
                    <p>{category.categoryDescription}</p>
                  )}
                </button>
              ))}
            </div>
          </div>

          <div className="articles-section">
            <h2 className="section-title">
              {selectedCategory
                ? `Articles in ${categories.find((c) => c.categoryId === selectedCategory)?.categoryName || 'Category'}`
                : searchTerm
                ? `Search Results for "${searchTerm}"`
                : 'Latest News'}
            </h2>
            <div className="articles-grid">
              {articles.map((article) => (
                <Link
                  key={article.newsArticleId}
                  to={`/news/${article.newsArticleId}`}
                  className="article-card"
                >
                  <div className="article-header">
                    <span className="article-category">
                      {article.categoryName}
                    </span>
                    <span className={`article-status ${article.newsStatus.toLowerCase()}`}>
                      {article.newsStatus}
                    </span>
                  </div>
                  <h3 className="article-title">{article.newsTitle}</h3>
                  {article.headline && (
                    <p className="article-headline">{article.headline}</p>
                  )}
                  <div className="article-meta">
                    <span className="article-author">
                      By {article.createdByName}
                    </span>
                    <span className="article-date">
                      {article.createdDate
                        ? format(new Date(article.createdDate), 'MMM dd, yyyy')
                        : 'N/A'}
                    </span>
                  </div>
                  {article.tags && article.tags.length > 0 && (
                    <div className="article-tags">
                      {article.tags.slice(0, 3).map((tag, index) => (
                        <span key={index} className="tag">
                          {tag}
                        </span>
                      ))}
                    </div>
                  )}
                </Link>
              ))}
            </div>
          </div>
        </>
      ) : null}
    </div>
  )
}

export default Home

