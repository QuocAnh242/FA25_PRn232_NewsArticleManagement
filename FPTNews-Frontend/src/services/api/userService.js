import apiClient from '../../config/api'

export const userService = {
  getAll: async () => {
    const response = await apiClient.get('/users')
    return response
  },

  getById: async (id) => {
    const response = await apiClient.get(`/users/${id}`)
    return response
  },

  getByEmail: async (email) => {
    const response = await apiClient.get(`/users/email/${encodeURIComponent(email)}`)
    return response
  },

  getByRole: async (role) => {
    const response = await apiClient.get(`/users/role/${role}`)
    return response
  },

  search: async (searchTerm) => {
    const response = await apiClient.get(`/users/search?searchTerm=${encodeURIComponent(searchTerm)}`)
    return response
  },

  getPaginated: async (pageNumber = 1, pageSize = 10, role = null) => {
    let url = `/users/paginated?pageNumber=${pageNumber}&pageSize=${pageSize}`
    if (role) url += `&role=${role}`
    const response = await apiClient.get(url)
    return response
  },

  create: async (data) => {
    const response = await apiClient.post('/users', data)
    return response
  },

  update: async (id, data) => {
    const response = await apiClient.put(`/users/${id}`, data)
    return response
  },

  updateProfile: async (data) => {
    const response = await apiClient.put('/users/profile', data)
    return response
  },

  delete: async (id) => {
    const response = await apiClient.delete(`/users/${id}`)
    return response
  },
}

