import axios, { AxiosInstance, AxiosResponse } from 'axios';

const axiosInstance: AxiosInstance = axios.create({
  baseURL: 'http://localhost:5114/api/v1',
  timeout: 10000,
  headers: {
    'Content-Type': 'application/json',
  },
});

axiosInstance.interceptors.request.use(
  (config: any) => {
    const token = localStorage.getItem('token');
    if (token && config.headers) {
      config.headers['Authorization'] = `Bearer ${token}`;
    }
    return config;
  },
  error => Promise.reject(error)
);

axiosInstance.interceptors.response.use(
  (response: AxiosResponse) => response,
  error => {
    if (error.response?.status === 401) {
      const refreshToken = localStorage.getItem('refresh_token');
      const res = axios.post('auth/refresh', refreshToken);
      if (res.status === 200) {
        localStorage.setItem('access_token', res.data.AccessToken);
        error.config.headers['Authorization'] =
          `Bearer ${res.data.access_token}`;
        return axios(error.config);
      }
    }
    return Promise.reject(error);
  }
);

export default axiosInstance;
