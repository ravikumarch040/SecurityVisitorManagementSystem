import apiClient from './client';

export interface LocationDto {
  id: string;
  name: string;
  address?: string;
  city?: string;
  state?: string;
  country?: string;
  zipCode?: string;
  phoneNumber?: string;
  timeZone?: string;
  isActive: boolean;
  defaultLanguage?: string;
  entryPointCount: number;
}

export interface CreateLocationRequest {
  name: string;
  address?: string;
  city?: string;
  state?: string;
  country?: string;
  zipCode?: string;
  phoneNumber?: string;
  timeZone?: string;
  defaultLanguage?: string;
}

export const locationsApi = {
  getAll: () => apiClient.get<LocationDto[]>('/locations'),
  create: (data: CreateLocationRequest) => apiClient.post<LocationDto>('/locations', data),
};
