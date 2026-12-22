export interface AccountSession {
  id: string;
  createdAt: string;
  lastRefreshedAt: string;
  expiresAt: string;
  absoluteExpiresAt: string;
  revokedAt: string | null;
  isCurrent: boolean;
}
