import { useParams, Link, useNavigate } from 'react-router-dom'
import { useQuery, useMutation, useQueryClient } from 'react-query'
import { useAuth } from '../../contexts/AuthContext'
import { newsArticleService } from '../../services/api/newsArticleService'
import { format } from 'date-fns'
import toast from 'react-hot-toast'
import './NewsArticleDetail.css'

const NewsArticleDetail = () => {
  const { id } = useParams()
  const navigate = useNavigate()
  const { user } = useAuth()
  const queryClient = useQueryClient()

  const { data, isLoading } = useQuery(
    ['article', id],
    async () => {
      const response = await newsArticleService.getById(id)
      return response.data
    }
  )

  const deleteMutation = useMutation(
    () => newsArticleService.delete(id),
    {
      onSuccess: (response) => {
        toast.success(response?.message || 'Article deleted successfully')
        queryClient.invalidateQueries('articles')
        navigate('/news')
      },
      onError: (error) => {
        const errorMessage = error.response?.data?.message || 'Failed to delete article'
        toast.error(errorMessage)
      },
    }
  )

  const handleDelete = () => {
    if (window.confirm('Are you sure you want to delete this article?')) {
      deleteMutation.mutate()
    }
  }

  if (isLoading) return <div className="loading">Loading...</div>
  if (!data) return <div className="error">Article not found</div>

  return (
    <div className="article-detail">
      <div className="article-detail-header">
        <Link to="/news" className="back-link">← Back to Articles</Link>
        {user?.role === 'Admin' && (
          <div className="article-actions">
            <Link
              to={`/news/${id}/edit`}
              className="edit-button"
            >
              Edit
            </Link>
            <button
              onClick={handleDelete}
              className="delete-button"
              disabled={deleteMutation.isLoading}
            >
              Delete
            </button>
          </div>
        )}
      </div>

      <article className="article-content">
        <div className="article-meta-header">
          <span className="article-category">{data.categoryName}</span>
          <span className={`article-status ${data.newsStatus.toLowerCase()}`}>
            {data.newsStatus}
          </span>
        </div>

        <h1 className="article-title">{data.newsTitle}</h1>

        {data.headline && (
          <p className="article-headline">{data.headline}</p>
        )}

        <div className="article-info">
          <div className="article-author">
            <strong>Author:</strong> {data.createdByName}
          </div>
          <div className="article-date">
            <strong>Published:</strong>{' '}
            {data.createdDate
              ? format(new Date(data.createdDate), 'MMMM dd, yyyy')
              : 'N/A'}
          </div>
          {data.newsSource && (
            <div className="article-source">
              <strong>Source:</strong> {data.newsSource}
            </div>
          )}
        </div>

        <div className="article-body">
          <p className="article-content-text">{data.newsContent}</p>
        </div>

        {data.tags && data.tags.length > 0 && (
          <div className="article-tags">
            <strong>Tags:</strong>
            <div className="tags-list">
              {data.tags.map((tag, index) => (
                <span key={index} className="tag">
                  {tag}
                </span>
              ))}
            </div>
          </div>
        )}
      </article>
    </div>
  )
}

export default NewsArticleDetail

