
export interface RegisterRequest {
  fullName: string;
  email: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

// Complete response received from backend
export interface AuthResponse {
  token: string;
  expiresAt: string;
  userId: number;
  fullName: string;
  email: string;
  role: string;
}

// User information stored in localStorage
export interface AuthUser {
  userId: number;
  fullName: string;
  email: string;
  role: string;
}
