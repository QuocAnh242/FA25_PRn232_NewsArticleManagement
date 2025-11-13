import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from 'react-query'
import { userService } from '../../services/api/userService'
import toast from 'react-hot-toast'
import { useForm } from 'react-hook-form'
import Modal from '../../components/Modal/Modal'
import './Users.css'

const Users = () => {
  const [editingId, setEditingId] = useState(null)
  const [isEditModalOpen, setIsEditModalOpen] = useState(false)
  const [page, setPage] = useState(1)
  const queryClient = useQueryClient()
  const { register, handleSubmit, reset, formState: { errors } } = useForm()
  const { register: registerEdit, handleSubmit: handleEditSubmit, reset: resetEdit, formState: { errors: editErrors } } = useForm()

  const { data, isLoading } = useQuery(
    ['users', page],
    async () => {
      const response = await userService.getPaginated(page, 10)
      return response.data
    }
  )

  const createMutation = useMutation(
    (data) => userService.create(data),
    {
      onSuccess: (response) => {
        toast.success(response?.message || 'User created successfully')
        queryClient.invalidateQueries('users')
        reset()
      },
      onError: (error) => {
        const errorMessage = error.response?.data?.message || 'Failed to create user'
        toast.error(errorMessage)
      },
    }
  )

  const updateMutation = useMutation(
    ({ id, data }) => userService.update(id, data),
    {
      onSuccess: (response) => {
        toast.success(response?.message || 'User updated successfully')
        queryClient.invalidateQueries('users')
        setEditingId(null)
        setIsEditModalOpen(false)
        resetEdit()
      },
      onError: (error) => {
        const errorMessage = error.response?.data?.message || 'Failed to update user'
        toast.error(errorMessage)
      },
    }
  )

  const deleteMutation = useMutation(
    (id) => userService.delete(id),
    {
      onSuccess: (response) => {
        toast.success(response?.message || 'User deleted successfully')
        queryClient.invalidateQueries('users')
      },
      onError: (error) => {
        const errorMessage = error.response?.data?.message || 'Failed to delete user'
        toast.error(errorMessage)
      },
    }
  )

  const onSubmit = (data) => {
    createMutation.mutate(data)
  }

  const onEditSubmit = (data) => {
    updateMutation.mutate({ id: editingId, data })
  }

  const handleEdit = (user) => {
    setEditingId(user.accountId)
    setIsEditModalOpen(true)
    resetEdit({
      accountName: user.accountName,
      accountEmail: user.accountEmail,
      accountRole: user.accountRole,
    })
  }

  const handleCloseEditModal = () => {
    setIsEditModalOpen(false)
    setEditingId(null)
    resetEdit()
  }

  const handleDelete = (id) => {
    if (window.confirm('Are you sure you want to delete this user?')) {
      deleteMutation.mutate(id)
    }
  }

  const getRoleName = (role) => {
    const roles = {
      1: 'Staff',
      2: 'Lecturer',
      3: 'Admin',
      4: 'Member',
    }
    return roles[role] || 'Guest'
  }

  if (isLoading) return <div className="loading">Loading users...</div>

  const users = data?.users || []
  const totalPages = data?.totalPages || 1

  return (
    <div className="users-page">
      <h1>Users Management</h1>

      <div className="user-form-section">
        <h2>Create New User</h2>
        <form onSubmit={handleSubmit(onSubmit)} className="user-form">
          <div className="form-row">
            <div className="form-group">
              <label>Name *</label>
              <input
                {...register('accountName', { required: 'Name is required' })}
                className={errors.accountName ? 'error' : ''}
              />
              {errors.accountName && (
                <span className="error-message">{errors.accountName.message}</span>
              )}
            </div>

            <div className="form-group">
              <label>Email *</label>
              <input
                type="email"
                {...register('accountEmail', {
                  required: 'Email is required',
                  pattern: {
                    value: /^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}$/i,
                    message: 'Invalid email address',
                  },
                })}
                className={errors.accountEmail ? 'error' : ''}
              />
              {errors.accountEmail && (
                <span className="error-message">{errors.accountEmail.message}</span>
              )}
            </div>
          </div>

          <div className="form-group">
            <label>Password *</label>
            <input
              type="password"
              {...register('accountPassword', {
                required: 'Password is required',
                minLength: {
                  value: 6,
                  message: 'Password must be at least 6 characters',
                },
              })}
              className={errors.accountPassword ? 'error' : ''}
            />
            {errors.accountPassword && (
              <span className="error-message">{errors.accountPassword.message}</span>
            )}
          </div>

          <div className="form-group">
            <label>Role *</label>
            <select
              {...register('accountRole', { required: 'Role is required' })}
              className={errors.accountRole ? 'error' : ''}
            >
              <option value="">Select Role</option>
              <option value="1">Staff</option>
              <option value="2">Lecturer</option>
              <option value="3">Admin</option>
              <option value="4">Member</option>
            </select>
            {errors.accountRole && (
              <span className="error-message">{errors.accountRole.message}</span>
            )}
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

      <div className="users-list-section">
        <h2>All Users</h2>
        <div className="users-table">
          <table>
            <thead>
              <tr>
                <th>ID</th>
                <th>Name</th>
                <th>Email</th>
                <th>Role</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {users.map((user) => (
                <tr key={user.accountId}>
                  <td>{user.accountId}</td>
                  <td>{user.accountName}</td>
                  <td>{user.accountEmail}</td>
                  <td>
                    <span className={`role-badge role-${user.accountRole}`}>
                      {getRoleName(user.accountRole)}
                    </span>
                  </td>
                  <td>
                    <div className="action-buttons">
                      <button
                        onClick={() => handleEdit(user)}
                        className="edit-button"
                      >
                        Edit
                      </button>
                      <button
                        onClick={() => handleDelete(user.accountId)}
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
      </div>

      <Modal
        isOpen={isEditModalOpen}
        onClose={handleCloseEditModal}
        title="Edit User"
      >
        <form onSubmit={handleEditSubmit(onEditSubmit)} className="user-form">
          <div className="form-row">
            <div className="form-group">
              <label>Name *</label>
              <input
                {...registerEdit('accountName', { required: 'Name is required' })}
                className={editErrors.accountName ? 'error' : ''}
              />
              {editErrors.accountName && (
                <span className="error-message">{editErrors.accountName.message}</span>
              )}
            </div>

            <div className="form-group">
              <label>Email *</label>
              <input
                type="email"
                {...registerEdit('accountEmail', {
                  required: 'Email is required',
                  pattern: {
                    value: /^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}$/i,
                    message: 'Invalid email address',
                  },
                })}
                className={editErrors.accountEmail ? 'error' : ''}
              />
              {editErrors.accountEmail && (
                <span className="error-message">{editErrors.accountEmail.message}</span>
              )}
            </div>
          </div>

          <div className="form-group">
            <label>Role *</label>
            <select
              {...registerEdit('accountRole', { required: 'Role is required' })}
              className={editErrors.accountRole ? 'error' : ''}
            >
              <option value="">Select Role</option>
              <option value="1">Staff</option>
              <option value="2">Lecturer</option>
              <option value="3">Admin</option>
              <option value="4">Member</option>
            </select>
            {editErrors.accountRole && (
              <span className="error-message">{editErrors.accountRole.message}</span>
            )}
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

export default Users

