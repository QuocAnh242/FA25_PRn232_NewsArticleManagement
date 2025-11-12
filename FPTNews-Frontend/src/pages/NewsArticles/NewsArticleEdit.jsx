import { useEffect } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { useForm } from 'react-hook-form'
import { useQuery, useMutation, useQueryClient } from 'react-query'
import { newsArticleService } from '../../services/api/newsArticleService'
import { categoryService } from '../../services/api/categoryService'
import toast from 'react-hot-toast'
import './NewsArticleForm.css'

const NewsArticleEdit = () => {
  const { id } = useParams()
  const navigate = useNavigate()
  const queryClient = useQueryClient()

  const { data: article, isLoading: articleLoading } = useQuery(
    ['article', id],
    async () => {
      const response = await newsArticleService.getById(id)
      return response.data
    }
  )

  const { data: categoriesData } = useQuery('categories', async () => {
    const response = await categoryService.getAll()
    return response.data || []
  })

  const {
    register,
    handleSubmit,
    formState: { errors },
    reset,
  } = useForm()

  // Reset form when article data loads
  useEffect(() => {
    if (article && !articleLoading) {
      reset({
        newsTitle: article.newsTitle,
        headline: article.headline || '',
        newsContent: article.newsContent,
        categoryId: article.categoryId?.toString(),
        newsStatus: article.newsStatus,
        newsSource: article.newsSource || '',
        isActive: article.isActive,
      })
    }
  }, [article, articleLoading, reset])

  const updateMutation = useMutation(
    (data) => newsArticleService.update(id, data),
    {
      onSuccess: (response) => {
        toast.success(response?.message || 'Article updated successfully')
        queryClient.invalidateQueries('articles')
        queryClient.invalidateQueries(['article', id])
        navigate(`/news/${id}`)
      },
      onError: (error) => {
        const errorMessage = error.response?.data?.message || 'Failed to update article'
        toast.error(errorMessage)
        console.error('Update article error:', error.response?.data)
      },
    }
  )

  const onSubmit = (data) => {
    // Prepare data for API - only send fields that are provided
    const submitData = {
      newsTitle: data.newsTitle || undefined,
      newsContent: data.newsContent || undefined,
      headline: data.headline || null,
      newsSource: data.newsSource || null,
      categoryId: data.categoryId ? parseInt(data.categoryId) : undefined,
      newsStatus: data.newsStatus || undefined,
      tagIds: [], // Add tag selection UI if needed
      isActive: Boolean(data.isActive),
    }

    // Remove undefined fields
    Object.keys(submitData).forEach(key => {
      if (submitData[key] === undefined) {
        delete submitData[key]
      }
    })

    updateMutation.mutate(submitData)
  }

  if (articleLoading) return <div className="loading">Loading...</div>
  if (!article) return <div className="error">Article not found</div>

  return (
    <div className="article-form-page">
      <h1>Edit News Article</h1>
      <form onSubmit={handleSubmit(onSubmit)} className="article-form">
        <div className="form-row">
          <div className="form-group">
            <label>Title *</label>
            <input
              {...register('newsTitle', {
                required: 'Title is required',
                minLength: { value: 5, message: 'Title must be at least 5 characters' },
              })}
              className={errors.newsTitle ? 'error' : ''}
            />
            {errors.newsTitle && (
              <span className="error-message">{errors.newsTitle.message}</span>
            )}
          </div>
        </div>

        <div className="form-row">
          <div className="form-group">
            <label>Headline</label>
            <input {...register('headline')} />
          </div>
        </div>

        <div className="form-row">
          <div className="form-group">
            <label>Content *</label>
            <textarea
              {...register('newsContent', {
                required: 'Content is required',
                minLength: { value: 10, message: 'Content must be at least 10 characters' },
              })}
              rows={10}
              className={errors.newsContent ? 'error' : ''}
            />
            {errors.newsContent && (
              <span className="error-message">{errors.newsContent.message}</span>
            )}
          </div>
        </div>

        <div className="form-row">
          <div className="form-group">
            <label>Category *</label>
            <select
              {...register('categoryId', { required: 'Category is required' })}
              className={errors.categoryId ? 'error' : ''}
            >
              <option value="">Select Category</option>
              {categoriesData?.map((cat) => (
                <option key={cat.categoryId} value={cat.categoryId}>
                  {cat.categoryName}
                </option>
              ))}
            </select>
            {errors.categoryId && (
              <span className="error-message">{errors.categoryId.message}</span>
            )}
          </div>

          <div className="form-group">
            <label>Status *</label>
            <select {...register('newsStatus', { required: true })}>
              <option value="Draft">Draft</option>
              <option value="Published">Published</option>
              <option value="Archived">Archived</option>
            </select>
          </div>
        </div>

        <div className="form-row">
          <div className="form-group">
            <label>Source</label>
            <input {...register('newsSource')} />
          </div>
        </div>

        <div className="form-row">
          <div className="form-group checkbox-group">
            <label>
              <input type="checkbox" {...register('isActive')} />
              Active
            </label>
          </div>
        </div>

        <div className="form-actions">
          <button
            type="button"
            onClick={() => navigate(`/news/${id}`)}
            className="cancel-button"
          >
            Cancel
          </button>
          <button
            type="submit"
            className="submit-button"
            disabled={updateMutation.isLoading}
          >
            {updateMutation.isLoading ? 'Updating...' : 'Update Article'}
          </button>
        </div>
      </form>
    </div>
  )
}

export default NewsArticleEdit

