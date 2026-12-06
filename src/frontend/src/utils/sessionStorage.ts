import type { UserRole } from '../types/api';

export interface StoredSession {
  token: string;
  role: UserRole;
  customerId: number | null;
  email: string;
  expiresAt: string;
}

const SESSION_KEY = 'yui.session';

// Browser storage can be unavailable (privacy mode, blocked storage); the app then simply asks for login again.
export function loadSession(): StoredSession | null {
  try {
    const raw = localStorage.getItem(SESSION_KEY);
    if (!raw) {
      return null;
    }

    const session = JSON.parse(raw) as StoredSession;
    if (new Date(session.expiresAt).getTime() <= Date.now()) {
      localStorage.removeItem(SESSION_KEY);
      return null;
    }

    return session;
  } catch {
    return null;
  }
}

export function saveSession(session: StoredSession): void {
  try {
    localStorage.setItem(SESSION_KEY, JSON.stringify(session));
  } catch {
    // Not persisted; the session still lives in memory.
  }
}

export function clearSession(): void {
  try {
    localStorage.removeItem(SESSION_KEY);
  } catch {
    // Nothing to clear.
  }
}
