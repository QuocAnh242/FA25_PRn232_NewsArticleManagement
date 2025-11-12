import apiClient from '../../config/api'

export const newsArticleService = {
  getAll: async () => {
    const response = await apiClient.get('/news-articles')
    return response
  },

  getById: async (id) => {
    const response = await apiClient.get(`/news-articles/${id}`)
    return response
  },

  getByCategory: async (categoryId) => {
    const response = await apiClient.get(`/news-articles/category/${categoryId}`)
    return response
  },

  getByStatus: async (status) => {
    const response = await apiClient.get(`/news-articles/status/${status}`)
    return response
  },

  search: async (searchTerm) => {
    const response = await apiClient.get(`/news-articles/search?searchTerm=${encodeURIComponent(searchTerm)}`)
    return response
  },

  getPaginated: async (pageNumber = 1, pageSize = 10, status = null, categoryId = null) => {
    let url = `/news-articles/paginated?pageNumber=${pageNumber}&pageSize=${pageSize}`
    if (status) url += `&status=${status}`
    if (categoryId) url += `&categoryId=${categoryId}`
    const response = await apiClient.get(url)
    return response
  },

  getRecent: async (count = 10) => {
    const response = await apiClient.get(`/news-articles/recent?count=${count}`)
    return response
  },

  create: async (data) => {
    const response = await apiClient.post('/news-articles', data)
    return response
  },

  update: async (id, data) => {
    const response = await apiClient.put(`/news-articles/${id}`, data)
    return response
  },

  delete: async (id) => {
    const response = await apiClient.delete(`/news-articles/${id}`)
    return response
  },
}

