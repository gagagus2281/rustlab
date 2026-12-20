// Supabase Authentication with Email/Password and Google Sign-In
// No GitHub login. Requires SUPABASE_URL and SUPABASE_KEY in config.

const SUPABASE_URL = process.env.SUPABASE_URL || localStorage.getItem('supabase_url') || '';
const SUPABASE_KEY = process.env.SUPABASE_KEY || localStorage.getItem('supabase_key') || '';

class RustLabAuth {
  constructor() {
    this.user = null;
    this.session = null;
    this.authStateCallbacks = [];
    this.init();
  }

  async init() {
    // Load session from localStorage
    const session = localStorage.getItem('rustlab_session');
    if (session) {
      try {
        this.session = JSON.parse(session);
        this.user = this.session.user;
        this.notifyStateChange();
      } catch (e) {
        console.warn('Invalid session data');
        localStorage.removeItem('rustlab_session');
      }
    }
  }

  isEnabled() {
    return !!(SUPABASE_URL && SUPABASE_KEY);
  }

  async signUpWithEmail(email, password) {
    if (!this.isEnabled()) throw new Error('Auth not configured');
    
    const response = await fetch(`${SUPABASE_URL}/auth/v1/signup`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'apikey': SUPABASE_KEY,
      },
      body: JSON.stringify({ email, password }),
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.error_description || 'Sign up failed');
    }

    const data = await response.json();
    this.session = data;
    this.user = data.user;
    localStorage.setItem('rustlab_session', JSON.stringify(this.session));
    this.notifyStateChange();
    return { user: this.user, session: this.session };
  }

  async signInWithEmail(email, password) {
    if (!this.isEnabled()) throw new Error('Auth not configured');

    const response = await fetch(`${SUPABASE_URL}/auth/v1/token?grant_type=password`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'apikey': SUPABASE_KEY,
      },
      body: JSON.stringify({ email, password }),
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.error_description || 'Sign in failed');
    }

    const data = await response.json();
    this.session = data;
    this.user = data.user;
    localStorage.setItem('rustlab_session', JSON.stringify(this.session));
    this.notifyStateChange();
    return { user: this.user, session: this.session };
  }

  async signInWithGoogle() {
    if (!this.isEnabled()) throw new Error('Auth not configured');

    // Supabase OAuth URL for Google login
    const redirectUrl = `${window.location.origin}/auth-callback`;
    const oauthUrl = `${SUPABASE_URL}/auth/v1/authorize?provider=google&redirect_to=${encodeURIComponent(redirectUrl)}&scopes=openid%20profile%20email`;
    
    window.location.href = oauthUrl;
  }

  async handleAuthCallback() {
    // Extract session from URL hash after OAuth redirect
    const hash = window.location.hash;
    if (!hash) return;

    const params = new URLSearchParams(hash.substring(1));
    const accessToken = params.get('access_token');
    const refreshToken = params.get('refresh_token');
    const expiresIn = params.get('expires_in');

    if (accessToken) {
      this.session = {
        access_token: accessToken,
        refresh_token: refreshToken,
        expires_in: parseInt(expiresIn),
      };
      localStorage.setItem('rustlab_session', JSON.stringify(this.session));
      
      // Fetch user info
      const userResponse = await fetch(`${SUPABASE_URL}/auth/v1/user`, {
        headers: {
          'Authorization': `Bearer ${accessToken}`,
          'apikey': SUPABASE_KEY,
        },
      });

      if (userResponse.ok) {
        this.user = await userResponse.json();
        this.notifyStateChange();
      }

      // Clear hash from URL
      window.history.replaceState({}, document.title, window.location.pathname);
    }
  }

  async signOut() {
    this.user = null;
    this.session = null;
    localStorage.removeItem('rustlab_session');
    this.notifyStateChange();
  }

  onAuthStateChange(callback) {
    this.authStateCallbacks.push(callback);
    // Immediately call with current state
    callback(this.user, this.session);
  }

  notifyStateChange() {
    this.authStateCallbacks.forEach(cb => cb(this.user, this.session));
  }

  getCurrentUser() {
    return this.user;
  }

  getCurrentSession() {
    return this.session;
  }
}

// Singleton instance
const rustlabAuth = new RustLabAuth();

// Handle auth callback on page load
if (window.location.pathname.includes('auth-callback')) {
  rustlabAuth.handleAuthCallback();
}
