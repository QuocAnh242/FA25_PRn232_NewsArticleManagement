import { useState, useEffect } from 'react'
import { useNavigate } from 'react-router-dom'
import { useAuth } from '../../contexts/AuthContext'
import { useForm } from 'react-hook-form'
import { useQuery, useMutation, useQueryClient } from 'react-query'
import { userService } from '../../services/api/userService'
import toast from 'react-hot-toast'
import './Profile.css'

const Profile = () => {
  const navigate = useNavigate()
  const { user } = useAuth()
  const queryClient = useQueryClient()
  const [isEditing, setIsEditing] = useState(false)

  const { data: userData, isLoading } = useQuery(
    ['user', user?.userId],
    async () => {
      const response = await userService.getById(user.userId)
      return response.data
    },
    {
      enabled: !!user?.userId,
    }
  )

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm()

  // Reset form when user data loads
  useEffect(() => {
    if (userData && !isLoading && !isEditing) {
      reset({
        accountName: userData.accountName,
        accountEmail: userData.accountEmail,
        accountRole: userData.accountRole,
      })
    }
  }, [userData, isLoading, isEditing, reset])

  const updateMutation = useMutation(
    (data) => userService.updateProfile(data),
    {
      onSuccess: (response) => {
        toast.success(response?.message || 'Profile updated successfully')
        queryClient.invalidateQueries(['user', user.userId])
        setIsEditing(false)
        // Update auth context if needed
      },
      onError: (error) => {
        const errorMessage = error.response?.data?.message || 'Failed to update profile'
        toast.error(errorMessage)
      },
    }
  )

  const onSubmit = (data) => {
    // Only send fields that are allowed to be updated
    const updateData = {
      accountName: data.accountName,
      accountEmail: data.accountEmail,
    }
    updateMutation.mutate(updateData)
  }

  const handleCancel = () => {
    setIsEditing(false)
    if (userData) {
      reset({
        accountName: userData.accountName,
        accountEmail: userData.accountEmail,
        accountRole: userData.accountRole,
      })
    }
  }

  if (isLoading) return <div className="loading">Loading profile...</div>
  if (!userData) return <div className="error">User not found</div>

  return (
    <div className="profile-page">
      <div className="profile-header">
        <h1>My Profile</h1>
        <button
          onClick={() => setIsEditing(!isEditing)}
          className="edit-toggle-button"
        >
          {isEditing ? 'Cancel' : 'Edit Profile'}
        </button>
      </div>

      <div className="profile-container">
        <div className="profile-card">
          <div className="profile-avatar-section">
            <div className="profile-avatar-large">
              {userData.accountName?.charAt(0).toUpperCase() || 'U'}
            </div>
            <h2>{userData.accountName}</h2>
            <p className="profile-role">
              {userData.roleName || 
               (userData.accountRole === 1 ? 'Staff' :
                userData.accountRole === 2 ? 'Lecturer' :
                userData.accountRole === 3 ? 'Admin' :
                userData.accountRole === 4 ? 'Member' : 'Guest')}
            </p>
          </div>

          <form onSubmit={handleSubmit(onSubmit)} className="profile-form">
            <div className="form-group">
              <label>Full Name</label>
              <input
                {...register('accountName', {
                  required: 'Name is required',
                  minLength: {
                    value: 2,
                    message: 'Name must be at least 2 characters',
                  },
                })}
                disabled={!isEditing}
                className={errors.accountName ? 'error' : ''}
              />
              {errors.accountName && (
                <span className="error-message">{errors.accountName.message}</span>
              )}
            </div>

            <div className="form-group">
              <label>Email</label>
              <input
                type="email"
                {...register('accountEmail', {
                  required: 'Email is required',
                  pattern: {
                    value: /^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}$/i,
                    message: 'Invalid email address',
                  },
                })}
                disabled={!isEditing}
                className={errors.accountEmail ? 'error' : ''}
              />
              {errors.accountEmail && (
                <span className="error-message">{errors.accountEmail.message}</span>
              )}
            </div>

            <div className="form-group">
              <label>Role</label>
              <input
                value={
                  userData.roleName || 
                  (userData.accountRole === 1 ? 'Staff' :
                   userData.accountRole === 2 ? 'Lecturer' :
                   userData.accountRole === 3 ? 'Admin' :
                   userData.accountRole === 4 ? 'Member' : 'Guest')
                }
                disabled
                className="disabled-input"
              />
              <p className="form-help-text">Role cannot be changed</p>
            </div>

            {userData.createdAt && (
              <div className="form-group">
                <label>Member Since</label>
                <input
                  value={new Date(userData.createdAt).toLocaleDateString('en-US', {
                    year: 'numeric',
                    month: 'long',
                    day: 'numeric',
                  })}
                  disabled
                  className="disabled-input"
                />
              </div>
            )}

            {isEditing && (
              <div className="form-actions">
                <button
                  type="button"
                  onClick={handleCancel}
                  className="cancel-button"
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  className="save-button"
                  disabled={updateMutation.isLoading}
                >
                  {updateMutation.isLoading ? 'Saving...' : 'Save Changes'}
                </button>
              </div>
            )}
          </form>
        </div>
      </div>
    </div>
  )
}

export default Profile

