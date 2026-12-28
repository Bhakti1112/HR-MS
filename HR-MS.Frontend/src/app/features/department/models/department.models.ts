
export interface Department {
  id: number;
  name: string;
  code: string;
  description: string | null;
  isActive: boolean;
  createdAt: string;
}

export interface CreateDepartmentRequest {
  name: string;
  code: string;
  description: string;
}

export interface UpdateDepartmentRequest {
  name: string;
  code: string;
  description: string;
}
