import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from 'react-query'
import { categoryService } from '../../services/api/categoryService'
import toast from 'react-hot-toast'
import { useForm } from 'react-hook-form'
import Modal from '../../components/Modal/Modal'
import './Categories.css'

const Categories = () => {
  const [editingId, setEditingId] = useState(null)
  const [isEditModalOpen, setIsEditModalOpen] = useState(false)
  const [editingCategory, setEditingCategory] = useState(null)
  const queryClient = useQueryClient()
  const { register, handleSubmit, reset, formState: { errors } } = useForm()
  const { register: registerEdit, handleSubmit: handleEditSubmit, reset: resetEdit, formState: { errors: editErrors } } = useForm()

  const { data, isLoading } = useQuery('categories', async () => {
    const response = await categoryService.getAll()
    return response.data || []
  })

  const createMutation = useMutation(
    (data) => categoryService.create(data),
    {
      onSuccess: (response) => {
        toast.success(response?.message || 'Category created successfully')
        queryClient.invalidateQueries('categories')
        reset()
      },
      onError: (error) => {
        const errorMessage = error.response?.data?.message || 'Failed to create category'
        toast.error(errorMessage)
      },
    }
  )

  const updateMutation = useMutation(
    ({ id, data }) => categoryService.update(id, data),
    {
      onSuccess: (response) => {
        toast.success(response?.message || 'Category updated successfully')
        queryClient.invalidateQueries('categories')
        setEditingId(null)
        setIsEditModalOpen(false)
        setEditingCategory(null)
        resetEdit()
      },
      onError: (error) => {
        const errorMessage = error.response?.data?.message || 'Failed to update category'
        toast.error(errorMessage)
      },
    }
  )

  const deleteMutation = useMutation(
    (id) => categoryService.delete(id),
    {
      onSuccess: (response) => {
        toast.success(response?.message || 'Category deleted successfully')
        queryClient.invalidateQueries('categories')
      },
      onError: (error) => {
        const errorMessage = error.response?.data?.message || 'Failed to delete category'
        toast.error(errorMessage)
      },
    }
  )

  const onSubmit = (data) => {
    // For create, all required fields must be present
    const submitData = {
      categoryName: data.categoryName,
      categoryDescription: data.categoryDescription || null,
      parentCategoryId: data.parentCategoryId && data.parentCategoryId !== '' 
        ? parseInt(data.parentCategoryId) 
        : null,
      isActive: Boolean(data.isActive),
    }
    createMutation.mutate(submitData)
  }

  const onEditSubmit = (data) => {
    // For update, all fields are optional
    const submitData = {
      categoryName: data.categoryName || undefined,
      categoryDescription: data.categoryDescription || null,
      parentCategoryId: data.parentCategoryId && data.parentCategoryId !== '' 
        ? parseInt(data.parentCategoryId) 
        : null,
      isActive: data.isActive !== undefined ? Boolean(data.isActive) : undefined,
    }

    // Remove undefined fields
    Object.keys(submitData).forEach(key => {
      if (submitData[key] === undefined) {
        delete submitData[key]
      }
    })

    updateMutation.mutate({ id: editingId, data: submitData })
  }

  const handleEdit = (category) => {
    setEditingId(category.categoryId)
    setEditingCategory(category)
    setIsEditModalOpen(true)
    resetEdit({
      categoryName: category.categoryName,
      categoryDescription: category.categoryDescription,
      parentCategoryId: category.parentCategoryId || '',
      isActive: category.isActive,
    })
  }

  const handleCloseEditModal = () => {
    setIsEditModalOpen(false)
    setEditingId(null)
    setEditingCategory(null)
    resetEdit()
  }

  const handleDelete = (id) => {
    if (window.confirm('Are you sure you want to delete this category?')) {
      deleteMutation.mutate(id)
    }
  }

  if (isLoading) return <div className="loading">Loading categories...</div>

  return (
    <div className="categories-page">
      <h1>Categories Management</h1>

      <div className="category-form-section">
        <h2>Create New Category</h2>
        <form onSubmit={handleSubmit(onSubmit)} className="category-form">
          <div className="form-group">
            <label>Category Name *</label>
            <input
              {...register('categoryName', { required: 'Category name is required' })}
              className={errors.categoryName ? 'error' : ''}
            />
            {errors.categoryName && (
              <span className="error-message">{errors.categoryName.message}</span>
            )}
          </div>

          <div className="form-group">
            <label>Description</label>
            <textarea
              {...register('categoryDescription')}
              rows={3}
            />
          </div>

          <div className="form-group">
            <label>Parent Category</label>
            <select {...register('parentCategoryId')}>
              <option value="">None</option>
              {data?.map((cat) => (
                <option key={cat.categoryId} value={cat.categoryId}>
                  {cat.categoryName}
                </option>
              ))}
            </select>
          </div>

          <div className="form-group checkbox-group">
            <label>
              <input type="checkbox" {...register('isActive')} defaultChecked />
              Active
            </label>
          </div>

          <div className="form-actions">
            <button
              type="submit"
              className="submit-button"
              disabled={createMutation.isLoading}
            >
              Create
            </button>
          </div>
        </form>
      </div>

      <div className="categories-list-section">
        <h2>All Categories</h2>
        <div className="categories-table">
          <table>
            <thead>
              <tr>
                <th>Name</th>
                <th>Description</th>
                <th>Parent</th>
                <th>Status</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {data?.map((category) => (
                <tr key={category.categoryId}>
                  <td>{category.categoryName}</td>
                  <td>{category.categoryDescription || '-'}</td>
                  <td>{category.parentCategoryName || '-'}</td>
                  <td>
                    <span className={`status-badge ${category.isActive ? 'active' : 'inactive'}`}>
                      {category.isActive ? 'Active' : 'Inactive'}
                    </span>
                  </td>
                  <td>
                    <div className="action-buttons">
                      <button
                        onClick={() => handleEdit(category)}
                        className="edit-button"
                      >
                        Edit
                      </button>
                      <button
                        onClick={() => handleDelete(category.categoryId)}
                        className="delete-button"
                        disabled={deleteMutation.isLoading}
                      >
                        Delete
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      <Modal
        isOpen={isEditModalOpen}
        onClose={handleCloseEditModal}
        title="Edit Category"
      >
        <form onSubmit={handleEditSubmit(onEditSubmit)} className="category-form">
          <div className="form-group">
            <label>Category Name *</label>
            <input
              {...registerEdit('categoryName', { required: 'Category name is required' })}
              className={editErrors.categoryName ? 'error' : ''}
            />
            {editErrors.categoryName && (
              <span className="error-message">{editErrors.categoryName.message}</span>
            )}
          </div>

          <div className="form-group">
            <label>Description</label>
            <textarea
              {...registerEdit('categoryDescription')}
              rows={3}
            />
          </div>

          <div className="form-group">
            <label>Parent Category</label>
            <select {...registerEdit('parentCategoryId')}>
              <option value="">None</option>
              {data?.filter(c => c.categoryId !== editingId).map((cat) => (
                <option key={cat.categoryId} value={cat.categoryId}>
                  {cat.categoryName}
                </option>
              ))}
            </select>
          </div>

          <div className="form-group checkbox-group">
            <label>
              <input type="checkbox" {...registerEdit('isActive')} />
              Active
            </label>
          </div>

          <div className="form-actions">
            <button
              type="button"
              onClick={handleCloseEditModal}
              className="cancel-button"
            >
              Cancel
            </button>
            <button
              type="submit"
              className="submit-button"
              disabled={updateMutation.isLoading}
            >
              Update
            </button>
          </div>
        </form>
      </Modal>
    </div>
  )
}

export default Categories

