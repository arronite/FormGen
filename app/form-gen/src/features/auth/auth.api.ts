import axiosInstance from '@utils/axiosInstance';
import { LoginDtoType } from './auth.types';

export const authApi = {
  Login: (loginDto: LoginDtoType) =>
    axiosInstance.post('Authentication/login', loginDto).then(res => res.data),
};
