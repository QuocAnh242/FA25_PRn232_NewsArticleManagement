import apiClient from '../../config/api'

export const categoryService = {
  getAll: async () => {
    const response = await apiClient.get('/categories')
    return response
  },

  getActive: async () => {
    const response = await apiClient.get('/categories/active')
    return response
  },

  getById: async (id) => {
    const response = await apiClient.get(`/categories/${id}`)
    return response
  },

  create: async (data) => {
    const response = await apiClient.post('/categories', data)
    return response
  },

  update: async (id, data) => {
    const response = await apiClient.put(`/categories/${id}`, data)
    return response
  },

  delete: async (id) => {
    const response = await apiClient.delete(`/categories/${id}`)
    return response
  },
}

