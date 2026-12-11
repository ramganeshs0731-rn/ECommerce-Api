export interface AppEnvironment {
  production: boolean;
  apiUrl: string;
}

export const environment: AppEnvironment = {
  production: false,
  apiUrl: 'https://localhost:7001/api'
};