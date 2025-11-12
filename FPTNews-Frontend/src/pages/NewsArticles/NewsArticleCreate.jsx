import { useNavigate } from 'react-router-dom'
import { useForm } from 'react-hook-form'
import { useMutation, useQuery, useQueryClient } from 'react-query'
import { useAuth } from '../../contexts/AuthContext'
import { newsArticleService } from '../../services/api/newsArticleService'
import { categoryService } from '../../services/api/categoryService'
import toast from 'react-hot-toast'
import './NewsArticleForm.css'

const NewsArticleCreate = () => {
  const navigate = useNavigate()
  const { user } = useAuth()
  const queryClient = useQueryClient()

  const { data: categoriesData } = useQuery('categories', async () => {
    const response = await categoryService.getAll()
    return response.data || []
  })

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm({
    defaultValues: {
      isActive: true,
      newsStatus: 'Draft',
    },
  })

  const createMutation = useMutation(
    (data) => newsArticleService.create(data),
    {
      onSuccess: (response) => {
        toast.success(response?.message || 'Article created successfully')
        queryClient.invalidateQueries('articles')
        queryClient.invalidateQueries(['articles'])
        navigate('/news')
      },
      onError: (error) => {
        const errorMessage = error.response?.data?.message || 'Failed to create article'
        toast.error(errorMessage)
        console.error('Create article error:', error.response?.data)
      },
    }
  )

  const onSubmit = (data) => {
    // Get userId from auth context (can be 0 for admin account)
    const userId = user?.userId ?? 0

    const submitData = {
      newsTitle: data.newsTitle,
      newsContent: data.newsContent,
      headline: data.headline || null,
      newsSource: data.newsSource || null,
      categoryId: parseInt(data.categoryId),
      newsStatus: data.newsStatus,
      createdById: userId, // Backend will use JWT token if userId is 0
      tagIds: [], // Add tag selection UI if needed
      isActive: Boolean(data.isActive),
    }
    createMutation.mutate(submitData)
  }

  return (
    <div className="article-form-page">
      <h1>Create News Article</h1>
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
            onClick={() => navigate('/news')}
            className="cancel-button"
          >
            Cancel
          </button>
          <button
            type="submit"
            className="submit-button"
            disabled={createMutation.isLoading}
          >
            {createMutation.isLoading ? 'Creating...' : 'Create Article'}
          </button>
        </div>
      </form>
    </div>
  )
}

export default NewsArticleCreate

